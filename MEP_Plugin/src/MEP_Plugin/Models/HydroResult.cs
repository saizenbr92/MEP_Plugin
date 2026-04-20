namespace MEP_Plugin.Models
{
    public class HydroResult
    {
        public string ElementId { get; set; } = string.Empty;
        public int RecommendedDN { get; set; }
        public double CalculatedVelocity { get; set; }
        public double CalculatedHeadLoss { get; set; }
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
