global using Color = RayTracer.Vec3;
global using Point3 = RayTracer.Vec3;

namespace RayTracer;

class Program
{
    static bool hitSphere(Point3 center, double radius, Ray r)
    {
        Vec3 oc = r.Origin - center;
        double a = Vec3.Dot(r.Direction, r.Direction);
        double b = 2.0 * Vec3.Dot(oc, r.Direction);
        double c = Vec3.Dot(oc, oc) - radius * radius;
        double discriminant = b * b - 4 * a * c;
        return (discriminant > 0);
    }
 
    
    static Color rayColor(Ray r)
    { 
        if (hitSphere(new Point3(0, 0, -5), 1.5, r))
        {
            return new Color(1.0, 0.0, 0.0);
        }
        
        Vec3 unitDirection = Vec3.UnitVector(r.Direction);
        double a = 0.5*(unitDirection.Y + 1.0);
        return (1.0 - a) * new Color(1.0, 1.0, 1.0) + a * new Color(0.5, 0.7, 1.0);
    }
    
    static void Main(string[] args)
    {
        double aspectRatio = 16.0 / 9.0;
        
        int imageWidth = 800;
        int imageHeight = (int)(imageWidth / aspectRatio);
        imageHeight = (imageHeight < 1) ? 1 : imageHeight;
        
        
        // camera 
        
        double focalLength = 1.0;
        int viewportHeight = 2;
        double viewportWidth = viewportHeight * ((double)(imageWidth) / imageHeight);
        Point3 cameraCenter = new Point3(0, 0, 0);
        
        Vec3 viewportU = new Vec3(viewportWidth, 0, 0);
        Vec3 viewportV = new Vec3(0, -viewportHeight, 0);

        Vec3 viewportDeltaU = viewportU / imageWidth;
        Vec3 viewportDeltaV = viewportV / imageHeight;
        
        
        Vec3 upperLeftCorner = cameraCenter - viewportU / 2 - viewportV / 2 - new Vec3(0, 0, focalLength);

        Vec3 firstPixelCenter = upperLeftCorner + 0.5 * (viewportDeltaU + viewportDeltaV);
        
        
        // rendering
        
        using var output = new StreamWriter("image.ppm");
        output.Write($"P3\n{imageWidth} {imageHeight}\n255\n");

        for (int y = 0; y < imageHeight; y++)
        {
            Console.Error.Write($"\rScanlines remaining: {imageHeight - y} ");
            for (int x = 0; x < imageWidth; x++)
            {
                Vec3 pixelCenter = firstPixelCenter + (x * viewportDeltaU + y * viewportDeltaV);
                Vec3 rayDirection = pixelCenter - cameraCenter;
                
                Ray r = new Ray(cameraCenter, rayDirection);
                Color pixelColor = rayColor(r);
                
                ColorWriter.WriteColor(output, pixelColor);
            }
        }
    }
}
