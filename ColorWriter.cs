namespace RayTracer;

public static class ColorWriter
{
    private static readonly Interval Intensity = new(0.000, 0.999);

    private static double LinearToGamma(double x)
    {
        if (x > 0)
        {
            return Math.Sqrt(x);
        }

        return 0;
    }

    public static void WriteColor(TextWriter output, Vec3 color)
    {
        
        double r = LinearToGamma(color.X);
        double g = LinearToGamma(color.Y);
        double b = LinearToGamma(color.Z);
        
        int rC = (int)(256 * Intensity.Clamp(color.X));
        int gC = (int)(256 * Intensity.Clamp(color.Y));
        int bC = (int)(256 * Intensity.Clamp(color.Z));
           
      

        output.Write($"{rC} {gC} {bC}\n");
        }
}