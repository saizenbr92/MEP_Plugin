using System;

namespace MEP_Plugin.Calculations
{
    public class RainfallCalc
    {
        // NBR 10844 - Stormwater
        public double CalculateDesignFlow(double area_m2, double intensity_mmh = 150)
        {
            // Q = r * A / 60000 [L/s]
            return (intensity_mmh * area_m2) / 60000.0;
        }
    }
}
