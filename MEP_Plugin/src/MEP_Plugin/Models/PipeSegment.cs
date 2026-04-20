using System;

namespace MEP_Plugin.Models
{
    public class PipeSegment
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string SystemType { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public int NominalDN { get; set; }
        public double Length { get; set; } // in meters
        
        // Results
        public double FlowRate_LS { get; set; }
        public double Velocity_MS { get; set; }
        public double HeadLoss_M { get; set; }
        
        public double HunterUnits { get; set; }
    }
}
