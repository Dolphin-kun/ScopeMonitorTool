static const uint Levels = 256;
static const uint SourceTileSize = 64;
static const float DotEdgeIntensity = 0.6;

cbuffer Constants : register(b0)
{
    uint2 SourceSize;
    uint2 OutputSize;
    uint PanelCount;
};

Texture2D<float4> Source : register(t0);
StructuredBuffer<uint> Palette : register(t1);
RWStructuredBuffer<uint> Counts : register(u0);
RWStructuredBuffer<uint> Max : register(u1);
RWTexture2D<uint> Output : register(u2);

groupshared uint TileCounts[Levels * 3];

uint3 LoadLevels(uint2 position)
{
    return uint3(Source[position].rgb * 255 + 0.5);
}

uint GetLuma(uint3 levels)
{
    return (dot(levels, uint3(2126, 7152, 722)) + 5000) / 10000;
}

uint GetColumns()
{
    return OutputSize.x / PanelCount;
}

uint GetUsedColumns()
{
    return min(GetColumns(), SourceSize.x);
}

float GetIntensity(uint count)
{
    return sqrt(log(count + 1.0) / log(Max[0] + 1.0));
}

uint3 GetTrace(uint channel, float intensity)
{
    uint color = Palette[channel];
    return uint3((uint3(color >> 16, color >> 8, color) & 255) * intensity + 0.5);
}

uint Pack(uint3 color)
{
    color = min(color, 255);
    return color.r << 16 | color.g << 8 | color.b;
}

uint GetStartRow(uint2 id)
{
    return id.y * SourceTileSize;
}

uint GetEndRow(uint2 id)
{
    return id.x < SourceSize.x ? min(GetStartRow(id) + SourceTileSize, SourceSize.y) : 0;
}

void AddCount(uint index, inout uint current, inout uint count)
{
    if (index != current)
    {
        InterlockedAdd(Counts[current], count);
        current = index;
        count = 0;
    }
    count++;
}

[numthreads(SourceTileSize, 1, 1)]
void CountHistogram(uint2 id : SV_DispatchThreadID, uint thread : SV_GroupIndex)
{
    uint i;
    for (i = thread; i < Levels * 3; i += SourceTileSize)
        TileCounts[i] = 0;
    GroupMemoryBarrierWithGroupSync();

    for (uint y = GetStartRow(id); y < GetEndRow(id); y++)
    {
        uint3 levels = LoadLevels(uint2(id.x, y));
        InterlockedAdd(TileCounts[levels.r], 1);
        InterlockedAdd(TileCounts[Levels + levels.g], 1);
        InterlockedAdd(TileCounts[Levels * 2 + levels.b], 1);
    }
    GroupMemoryBarrierWithGroupSync();

    for (i = thread; i < Levels * 3; i += SourceTileSize)
        InterlockedAdd(Counts[i], TileCounts[i]);
}

[numthreads(SourceTileSize, 1, 1)]
void CountLuma(uint2 id : SV_DispatchThreadID)
{
    uint column = id.x * GetUsedColumns() / SourceSize.x * Levels;
    uint current = 0;
    uint count = 0;
    for (uint y = GetStartRow(id); y < GetEndRow(id); y++)
        AddCount(column + GetLuma(LoadLevels(uint2(id.x, y))), current, count);
    InterlockedAdd(Counts[current], count);
}

[numthreads(SourceTileSize, 1, 1)]
void CountRgb(uint2 id : SV_DispatchThreadID)
{
    uint column = id.x * GetUsedColumns() / SourceSize.x * Levels;
    uint channel = GetColumns() * Levels;
    uint3 current = 0;
    uint3 count = 0;
    for (uint y = GetStartRow(id); y < GetEndRow(id); y++)
    {
        uint3 levels = LoadLevels(uint2(id.x, y));
        AddCount(column + levels.r, current.r, count.r);
        AddCount(channel + column + levels.g, current.g, count.g);
        AddCount(channel * 2 + column + levels.b, current.b, count.b);
    }
    InterlockedAdd(Counts[current.r], count.r);
    InterlockedAdd(Counts[current.g], count.g);
    InterlockedAdd(Counts[current.b], count.b);
}

[numthreads(SourceTileSize, 1, 1)]
void CountChroma(uint2 id : SV_DispatchThreadID)
{
    uint current = 0;
    uint count = 0;
    for (uint y = GetStartRow(id); y < GetEndRow(id); y++)
    {
        float3 levels = LoadLevels(uint2(id.x, y));
        float luma = dot(levels, float3(0.2126, 0.7152, 0.0722));
        int2 chroma = int2(round(float2((levels.b - luma) / 1.8556, (luma - levels.r) / 1.5748)));
        uint2 position = int2(OutputSize / 2) + chroma;
        AddCount(position.y * OutputSize.x + position.x, current, count);
    }
    InterlockedAdd(Counts[current], count);
}

[numthreads(256, 1, 1)]
void FindMax(uint id : SV_DispatchThreadID)
{
    uint count = Counts[id];
    uint level = id % Levels;
    InterlockedMax(Max[0], count);
    if (level > 0 && level < Levels - 1)
        InterlockedMax(Max[1], count);
}

[numthreads(16, 16, 1)]
void DrawHistogram(uint2 id : SV_DispatchThreadID)
{
    uint maxCount = Max[1] > 0 ? Max[1] : Max[0];
    uint3 color = 0;
    for (uint channel = 0; channel < 3; channel++)
    {
        if ((OutputSize.y - 1 - id.y) * maxCount < Counts[channel * Levels + id.x] * OutputSize.y)
            color += GetTrace(channel, 1);
    }
    Output[id] = Pack(color);
}

[numthreads(16, 16, 1)]
void DrawWaveform(uint2 id : SV_DispatchThreadID)
{
    uint channelCount, stride;
    Palette.GetDimensions(channelCount, stride);

    uint columns = GetColumns();
    uint index = id.x % columns * GetUsedColumns() / columns * Levels + Levels - 1 - id.y;
    uint3 color = 0;
    for (uint channel = id.x / columns; channel < channelCount; channel += PanelCount)
        color += GetTrace(channel, GetIntensity(Counts[channel * columns * Levels + index]));
    Output[id] = Pack(color);
}

[numthreads(16, 16, 1)]
void DrawVectorscope(uint2 id : SV_DispatchThreadID)
{
    float intensity = 0;
    for (int y = -1; y <= 1; y++)
    {
        for (int x = -1; x <= 1; x++)
        {
            uint2 position = int2(id) + int2(x, y);
            if (any(position >= OutputSize))
                continue;

            float scale = x == 0 && y == 0 ? 1 : DotEdgeIntensity;
            intensity = max(intensity, GetIntensity(Counts[position.y * OutputSize.x + position.x]) * scale);
        }
    }
    Output[id] = Pack(GetTrace(0, intensity));
}

[numthreads(16, 16, 1)]
void DrawFalseColor(uint2 id : SV_DispatchThreadID)
{
    uint2 position = (id * 2 + 1) * SourceSize / (OutputSize * 2);
    Output[id] = Palette[GetLuma(LoadLevels(position))];
}
