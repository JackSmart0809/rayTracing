namespace RayTracer;

public class Metal(Color albedo, double fuzz = 0) : IMaterial
{
    private readonly double fuzz = Math.Clamp(fuzz, 0, 1);

    public bool Scatter(Ray rayIn, HitRecord rec, out Color attenuation, out Ray scattered)
    {
        Vec3 reflected = Vec3.UnitVector(Vec3.Reflect(rayIn.Direction, rec.Normal));

        scattered = new Ray(rec.P, reflected + fuzz * Vec3.RandomUnitVector());
        attenuation = albedo;
        return Vec3.Dot(scattered.Direction, rec.Normal) > 0;
    }
}