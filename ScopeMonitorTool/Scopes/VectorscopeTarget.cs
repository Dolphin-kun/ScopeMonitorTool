namespace ScopeMonitorTool.Scopes
{
    internal sealed class VectorscopeTarget(string name, double center, double x, double y)
    {
        private const double BoxLevel = 0.75;
        private const double LabelDistance = 10;

        private readonly double length = Math.Sqrt(x * x + y * y);

        public string Name { get; } = name;

        public double Center { get; } = center;

        public double LineX => Center + x;

        public double LineY => Center + y;

        public double BoxSize { get; } = 12;

        public double BoxLeft => Center + x * BoxLevel - BoxSize / 2;

        public double BoxTop => Center + y * BoxLevel - BoxSize / 2;

        public double LabelX => LineX + x / length * LabelDistance;

        public double LabelY => LineY + y / length * LabelDistance;
    }
}
