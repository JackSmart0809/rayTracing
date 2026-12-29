namespace RayTracer;

public readonly record struct Ray(Point3 Origin, Vec3 Direction)
{
    public Point3 At(double t) => Origin + t * Direction;
}