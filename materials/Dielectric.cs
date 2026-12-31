namespace RayTracer;

public class Dielectric(double refractionIndex) : IMaterial
{
    private static double Reflectance(double cosTheta, double ratio)
    {
        double r0 = (1 - ratio) / (1 + ratio);
        r0 *= r0;
        return r0 + (1 - r0) * Math.Pow(1 - cosTheta, 5);
    }
    
    public bool Scatter(Ray rayIn, HitRecord rec, out Color attenuation, out Ray scattered)
    {
        attenuation = new Color(1.0, 1.0, 1.0);
        double ratio = rec.FrontFace ? 1.0 / refractionIndex : refractionIndex;

        Vec3 unitDirection = Vec3.UnitVector(rayIn.Direction);
        double cosTheta = Math.Min(Vec3.Dot(-unitDirection, rec.Normal), 1.0);
        double sinTheta = Math.Sqrt(1.0 - cosTheta * cosTheta);

        Vec3 direction = ratio * sinTheta > 1.0 || Reflectance(cosTheta, ratio) > Random.Shared.NextDouble()
            ? Vec3.Reflect(unitDirection, rec.Normal)
            : Vec3.Refract(unitDirection, rec.Normal, ratio);

        scattered = new Ray(rec.P, direction);
        return true;
    }
}