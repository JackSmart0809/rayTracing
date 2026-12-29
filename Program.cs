global using Color = RayTracer.Vec3;
global using Point3 = RayTracer.Vec3;

namespace RayTracer;

class Program
{
    static Color ray_color(Ray r)
    {
        return new Color(0,0,0);
    }
    
    static void Main(string[] args)
    {
        double aspectRatio = 16/9;
        
        int imageWidth = 800;
        int imageHeight = (int)(imageWidth / aspectRatio);
        imageHeight = (imageHeight < 1) ? 1 : imageHeight;
        
        
        // camera 
        
        double focalLength = 1.0;
        int viewportHeight = 2;
        double viewportWidth = viewportHeight * ((double)(imageWidth) / imageHeight);
        Point3 cameraCenter = new Point3(0, 0, 0);
        
        var viewportU = new Vec3(viewportWidth, 0, 0);
        var viewportV = new Vec3(0, -viewportHeight, 0);

        var viewportDeltaU = viewportU / imageWidth;
        var viewportDeltaV = viewportV / imageHeight;

        var ray = new Ray(new Point3(0, 2, 0), new Vec3(1, -1, -2));
        Console.WriteLine(ray.At(2));
        
        using var output = new StreamWriter("image.ppm");
        output.Write($"P3\n{imageWidth} {imageHeight}\n255\n");

        for (int y = 0; y < imageHeight; y++)
        {
            Console.Error.Write($"\rScanlines remaining: {imageHeight - y} ");
            for (int x = 0; x < imageWidth; x++)
            {
                var pixel = new Color((double)x / (imageWidth - 1), (double)y / (imageHeight - 1), 255.0 / 255.0);
                ColorWriter.WriteColor(output, pixel);
            }
        }
    }
}
