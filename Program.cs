global using Color = RayTracer.Vec3;
global using Point3 = RayTracer.Vec3;

namespace RayTracer;

class Program
{
    static Color RayColor(Ray r, IHittable world)
    {
        if (world.Hit(r, new Interval(0, double.PositiveInfinity), out HitRecord rec))
        {
            return 0.5 * (rec.Normal + new Color(1, 1, 1));
        }
        
        Vec3 unitDirection = Vec3.UnitVector(r.Direction);
        double a = 0.5*(unitDirection.Y + 1.0);
        return (1.0 - a) * new Color(1.0, 1.0, 1.0) + a * new Color(0.5, 0.7, 1.0);
    }
    
    static void Main(string[] args)
    {
        // camera
        
        Camera cam = new Camera();
        
        // render
        
        cam.aspectRatio = 16.0 / 9.0;
        cam.imageWidth = 800;
        cam.samplesPerPixel = 100;
        cam.maxDepth = 100;
        
        cam.Render(TestWorld.world());
        
    }
}
