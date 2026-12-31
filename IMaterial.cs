namespace RayTracer;

public interface IMaterial
{
    bool Scatter(Ray rayIn, HitRecord rec, out Color attenuation, out Ray scattered);
}