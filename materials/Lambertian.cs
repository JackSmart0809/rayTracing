namespace RayTracer;

public class Lambertian(Color albedo) : IMaterial
{
    public bool Scatter(Ray rayIn, HitRecord rec, out Color attenuation, out Ray scattered)
    {
        Vec3 scatterDirection = rec.Normal + Vec3.RandomUnitVector();

        // Catch degenerate scatter direction
        if (scatterDirection.NearZero())
            scatterDirection = rec.Normal;

        scattered = new Ray(rec.P, scatterDirection);
        attenuation = albedo;
        return true;
    }
}