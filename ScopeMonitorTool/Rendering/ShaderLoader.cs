using System.Collections.Concurrent;
using System.IO;
using Vortice.D3DCompiler;

namespace ScopeMonitorTool.Rendering
{
    internal static class ShaderLoader
    {
        private const string FileName = "Scopes.hlsl";

        private static readonly Lazy<byte[]> source = new(ReadSource);
        private static readonly ConcurrentDictionary<string, byte[]> bytecodes = new();

        public static byte[] Load(string entryPoint) => bytecodes.GetOrAdd(entryPoint, Compile);

        private static byte[] Compile(string entryPoint)
        {
            var result = Compiler.Compile(source.Value, entryPoint, FileName, "cs_5_0", out var blob, out var errorBlob);
            using (blob)
            using (errorBlob)
            {
                if (result.Failure)
                    throw new InvalidOperationException($"{FileName} {entryPoint}: {errorBlob?.AsString()}");
                return blob.AsBytes();
            }
        }

        private static byte[] ReadSource()
        {
            using var stream = typeof(ShaderLoader).Assembly.GetManifestResourceStream($"ScopeMonitorTool.Shaders.{FileName}")!;
            using var memory = new MemoryStream();
            stream.CopyTo(memory);
            return memory.ToArray();
        }
    }
}
