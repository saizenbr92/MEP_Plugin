using System;
using MEP_Plugin.Models;

namespace MEP_Plugin.Calculations
{
    public class HydraulicCalc
    {
        private HeadLossCalc _headLossCalc = new HeadLossCalc();

        public double GetInternalDiameter(int dn)
        {
            // Rough approximation for internal diameter from Nominal Diameter
            // E.g., for PVC, ID is slightly less than OD
            return dn > 0 ? (dn * 0.9) / 1000.0 : 0; // m
        }

        public double CalculateVelocity(double flow_ls, double internalDiameter_m)
        {
            if (internalDiameter_m <= 0) return 0;
            double flow_m3s = flow_ls / 1000.0;
            double area = Math.PI * Math.Pow(internalDiameter_m / 2.0, 2);
            return flow_m3s / area;
        }

        public HydroResult CalculatePipe(PipeSegment pipe, double tempC = 20)
        {
            var res = new HydroResult { ElementId = pipe.Id, RecommendedDN = pipe.NominalDN };

            double id_m = GetInternalDiameter(pipe.NominalDN);
            if (id_m <= 0)
            {
                res.IsValid = false;
                res.Message = "Invalid DN";
                return res;
            }

            double v = CalculateVelocity(pipe.FlowRate_LS, id_m);
            res.CalculatedVelocity = v;

            double q_m3s = pipe.FlowRate_LS / 1000.0;
            
            // Assume C coefficient based on Material
            double c = pipe.Material.ToUpper().Contains("PVC") || pipe.Material.ToUpper().Contains("PPR") ? 150 : 130;

            // Hazen-Williams
            double j = _headLossCalc.CalculateHazenWilliamsGradient(q_m3s, id_m, c);
            res.CalculatedHeadLoss = j * pipe.Length;

            res.IsValid = v <= 3.0 && j <= 0.020;
            if (!res.IsValid) res.Message = "Velocity > 3.0 or Gradient > 0.020";

            return res;
        }
    }
}
