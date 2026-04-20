using System;
using System.Collections.Generic;
using System.Linq;
using MEP_Plugin.Models;

namespace MEP_Plugin.Calculations
{
    public class ElecSizing
    {
        private static readonly double[] CopperSections = { 1.5, 2.5, 4, 6, 10, 16, 25, 35, 50, 70, 95, 120 };
        private static readonly double[] CopperCurrentsB2 = { 15, 21, 28, 36, 50, 68, 89, 110, 134, 171, 207, 239 };
        
        public double GetCurrentCapacityB2(double section)
        {
            int idx = Array.IndexOf(CopperSections, section);
            if (idx >= 0) return CopperCurrentsB2[idx];
            return 0;
        }

        public double GetGroupingFactor(int circuits)
        {
            if (circuits <= 1) return 1.00;
            if (circuits == 2) return 0.80;
            if (circuits == 3) return 0.70;
            if (circuits <= 5) return 0.65;
            if (circuits <= 8) return 0.60;
            return 0.55;
        }

        public double GetTemperatureFactor(double tempC)
        {
            if (tempC <= 25) return 1.22;
            if (tempC <= 30) return 1.15;
            if (tempC <= 35) return 1.08;
            if (tempC <= 40) return 1.00;
            if (tempC <= 45) return 0.91;
            return 0.82;
        }

        public double AutoSizeConductor(double ib, int groupedCircuits = 1, double tempC = 40, bool isLighting = false)
        {
            double kg = GetGroupingFactor(groupedCircuits);
            double kt = GetTemperatureFactor(tempC);
            double iz_req = ib / (kg * kt);

            double minSection = isLighting ? 1.5 : 2.5;

            for (int i = 0; i < CopperSections.Length; i++)
            {
                if (CopperSections[i] >= minSection && CopperCurrentsB2[i] >= iz_req)
                {
                    return CopperSections[i];
                }
            }
            return CopperSections.Last();
        }

        public double CalculateVoltageDrop(double section_mm2, double ib, double l_m, double vn = 220, bool threePhase = false)
        {
            if (section_mm2 <= 0) return 0;

            // Simplified: R = rho * L / S, ignoring reactance and using cos(phi) = 1 for simplicity here
            double rho = 0.0172; // ohm.mm2/m
            double r = rho * 1.0 / section_mm2; // ohm/m
            double x = 0;
            double cosPhi = 1.0;
            double sinPhi = 0.0;
            
            double dropVolts = threePhase 
                ? (Math.Sqrt(3) * ib * l_m * (r * cosPhi + x * sinPhi))
                : (2 * ib * l_m * (r * cosPhi + x * sinPhi));
            
            return (dropVolts / vn) * 100.0;
        }

        private static readonly int[] ConduitDNs = { 16, 20, 25, 32, 40, 50, 63, 75, 100 };
        
        public int AutoSizeConduit(List<Conductor> conductors)
        {
            int count = conductors.Count;
            if (count == 0) return ConduitDNs[0];

            double maxFill = count == 1 ? 0.53 : (count == 2 ? 0.31 : 0.40);

            // Estimate total area of conductors including insulation (rough approx)
            double totalCondArea = conductors.Sum(c => c.CrossSection_MM2 * 1.5); 

            foreach (int dn in ConduitDNs)
            {
                double conduitArea = Math.PI * Math.Pow((dn * 0.9) / 2.0, 2);
                if ((totalCondArea / conduitArea) <= maxFill)
                {
                    return dn;
                }
            }
            return ConduitDNs.Last();
        }
    }
}
