using System;
using System.Collections.Generic;
using System.Linq;

namespace MEP_Plugin.Calculations
{
    public class HydroSizing
    {
        // NBR 5626 Table 2 (Hunter to L/s)
        public double HunterToFlow(double uh)
        {
            if (uh <= 0) return 0;
            if (uh <= 3) return 0.30;
            if (uh <= 6) return 0.40;
            if (uh <= 12) return 0.50;
            if (uh <= 20) return 0.70;
            if (uh <= 30) return 0.90;
            if (uh <= 40) return 1.10;
            if (uh <= 55) return 1.30;
            if (uh <= 75) return 1.60;
            if (uh <= 100) return 1.90;
            
            // Linear extrapolation > 100
            // Rough approximation from the table trend
            return 1.90 + (uh - 100) * 0.012; 
        }

        private static readonly int[] WaterDNs = { 15, 20, 25, 32, 40, 50, 60, 75, 100, 125, 150 };

        public int AutoSizeWaterSupply(double flow_ls, string material, double maxVelocity = 3.0, double maxGradient = 0.020)
        {
            HydraulicCalc calc = new HydraulicCalc();
            HeadLossCalc hlCalc = new HeadLossCalc();
            
            double q_m3s = flow_ls / 1000.0;
            double c = material.ToUpper().Contains("PVC") || material.ToUpper().Contains("PPR") ? 150 : 130;

            foreach (int dn in WaterDNs)
            {
                double id_m = calc.GetInternalDiameter(dn);
                double v = calc.CalculateVelocity(flow_ls, id_m);
                double j = hlCalc.CalculateHazenWilliamsGradient(q_m3s, id_m, c);

                if (v <= maxVelocity && j <= maxGradient)
                {
                    return dn;
                }
            }
            return WaterDNs.Last(); // Return max if none pass
        }

        // NBR 8160 - Sewage minimum DN based on Drainage Units (UD)
        public int GetSewageMinDN(double ud)
        {
            if (ud <= 1) return 40;
            if (ud <= 3) return 50;
            if (ud <= 6) return 75;
            if (ud <= 20) return 100;
            if (ud <= 160) return 150;
            return 200;
        }
    }
}
