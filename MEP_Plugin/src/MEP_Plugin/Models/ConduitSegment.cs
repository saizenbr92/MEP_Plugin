using System;
using System.Collections.Generic;

namespace MEP_Plugin.Models
{
    public class ConduitSegment
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CircuitName { get; set; } = string.Empty;
        public int NominalDN { get; set; }
        public double Length { get; set; } // in meters
        
        // Conductors in this conduit
        public List<Conductor> Conductors { get; set; } = new List<Conductor>();
        
        // Results
        public double FillRatio_PCT { get; set; }
    }

    public class Conductor
    {
        public string CircuitName { get; set; } = string.Empty;
        public double CrossSection_MM2 { get; set; }
        public double CircuitCurrent_A { get; set; }
        public double VoltageDrop_PCT { get; set; }
    }
}
