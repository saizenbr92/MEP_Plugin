namespace MEP_Plugin.Models
{
    public class ElecResult
    {
        public string ElementId { get; set; } = string.Empty;
        public double RecommendedSection_MM2 { get; set; }
        public int RecommendedConduitDN { get; set; }
        public double CalculatedVoltageDrop { get; set; }
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
