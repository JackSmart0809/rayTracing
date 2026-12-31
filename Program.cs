global using Color = RayTracer.Vec3;
global using Point3 = RayTracer.Vec3;

namespace RayTracer;

class Program
{
    static void Main(string[] args)
    {
        // camera
        
        Camera cam = new Camera();
        
        // render
        
        cam.aspectRatio = 16.0 / 9.0;
        cam.imageWidth = 800;
        cam.samplesPerPixel = 100;
        cam.maxDepth = 200;
        
        cam.Render(ThreeSpheres.world());
        
    }
}
