namespace MEP_Plugin.Helpers
{
    public static class UnitConverter
    {
        // Revit internal units are usually Imperial (decimal feet)
        public static double FeetToMeters(double feet) => feet * 0.3048;
        public static double MetersToFeet(double meters) => meters / 0.3048;
        public static double MmToFeet(double mm) => mm / 304.8;
        public static double FeetToMm(double feet) => feet * 304.8;
    }
}
