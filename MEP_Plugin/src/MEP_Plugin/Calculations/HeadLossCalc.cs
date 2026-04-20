using System;

namespace MEP_Plugin.Calculations
{
    public class HeadLossCalc
    {
        // Hazen-Williams
        // Q in m3/s, D in meters, J in m/m
        public double CalculateHazenWilliamsGradient(double q_m3s, double d_m, double c)
        {
            if (q_m3s <= 0 || d_m <= 0 || c <= 0) return 0;
            
            // J = (Q / (0.2785 * C * D^2.63))^(1/0.54)  <-- User provided this formula in the requirements!
            double j = Math.Pow(q_m3s / (0.2785 * c * Math.Pow(d_m, 2.63)), 1.0 / 0.54);
            return j;
        }

        // Darcy-Weisbach
        // hf = f * (L/D) * (V^2 / 2g)
        public double CalculateDarcyWeisbachLoss(double f, double l_m, double d_m, double v_ms)
        {
            if (d_m <= 0) return 0;
            double g = 9.81;
            return f * (l_m / d_m) * (Math.Pow(v_ms, 2) / (2 * g));
        }

        // Churchill (1977) Friction Factor
        public double CalculateChurchillFriction(double re, double roughness_m, double d_m)
        {
            if (re <= 0 || d_m <= 0) return 0;

            if (re < 2300)
            {
                return 64.0 / re;
            }

            double eps_d = roughness_m / d_m;
            double a1 = Math.Pow(7.0 / re, 0.9) + 0.27 * eps_d;
            double A = Math.Pow(-2.457 * Math.Log(a1), 16);
            double B = Math.Pow(37530.0 / re, 16);
            
            double term1 = Math.Pow(8.0 / re, 12);
            double term2 = Math.Pow(A + B, -1.5);
            
            double f = 8.0 * Math.Pow(term1 + term2, 1.0 / 12.0);
            return f;
        }

        // Kinematic Viscosity (Vogel)
        public double GetKinematicViscosity(double tempC)
        {
            // ν(T) = 1.787e-6 * exp(-0.02575*T + 8.286e-5 * T^2) [m2/s]
            return 1.787e-6 * Math.Exp(-0.02575 * tempC + 8.286e-5 * tempC * tempC);
        }
        
        // Equivalent Length (Le) lookup (Sample NBR 5626 Annex C)
        public double GetEquivalentLength(string fittingType, int dn)
        {
            // Simple mapping for common Le/D ratios
            double le_d = fittingType switch
            {
                "Elbow90" => 30,
                "Elbow45" => 16,
                "TeeBranch" => 60,
                "TeeThrough" => 20,
                "GateValve" => 3,
                _ => 0
            };
            return le_d * (dn / 1000.0); // Assuming DN in mm, returning Le in m
        }
    }
}
