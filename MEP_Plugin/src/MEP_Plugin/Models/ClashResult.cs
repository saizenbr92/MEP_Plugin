namespace MEP_Plugin.Models
{
    public enum ClashSeverity { HARD, SOFT }

    public class ClashResult
    {
        public string ElementIdA { get; set; } = string.Empty;
        public string ElementIdB { get; set; } = string.Empty;
        public string SystemA { get; set; } = string.Empty;
        public string SystemB { get; set; } = string.Empty;
        public double PointX { get; set; }
        public double PointY { get; set; }
        public double PointZ { get; set; }
        public ClashSeverity Severity { get; set; }
    }
}
