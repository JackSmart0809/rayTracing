namespace RayTracer;

public class Camera
{
    public double aspectRatio { get; set; } = 16.0 / 9.0;
    public int imageWidth { get; set; } = 800;
    
    public int samplesPerPixel { get; set; } = 10;
    public int maxDepth { get; set; } = 50;

    private Random random = new Random();
    private double RandomDouble() => random.NextDouble();
    
    private double pixelSampleScale;
    private int imageHeight;
    private Point3 cameraCenter;
    private Point3 firstPixelCenter;
    private Vec3 viewportDeltaU;
    private Vec3 viewportDeltaV;
    
    
    private void Init()
    {
        pixelSampleScale = 1.0 / samplesPerPixel;
        
        imageHeight = Math.Max(1, (int)(imageWidth / aspectRatio));
        cameraCenter = new Point3(0, 0, 0);

        double focalLength = 1.0;
        double viewportHeight = 2.0;
        double viewportWidth = viewportHeight * ((double)imageWidth / imageHeight);

        Vec3 viewportU = new Vec3(viewportWidth, 0, 0);
        Vec3 viewportV = new Vec3(0, -viewportHeight, 0);

        viewportDeltaU = viewportU / imageWidth;
        viewportDeltaV = viewportV / imageHeight;

        Point3 upperLeftCorner = cameraCenter - viewportU / 2 - viewportV / 2 - new Vec3(0, 0, focalLength);
        firstPixelCenter = upperLeftCorner + 0.5 * (viewportDeltaU + viewportDeltaV);
    }
    
    private Vec3 SampleSquare() =>
        new Vec3(RandomDouble() - 0.5, RandomDouble() - 0.5, 0);

    private Ray GetRay(int x, int y)
    {
        Vec3 offset = SampleSquare();
        Point3 pixelSample = firstPixelCenter
                             + (x + offset.X) * viewportDeltaU
                             + (y + offset.Y) * viewportDeltaV;

        return new Ray(cameraCenter, pixelSample - cameraCenter);
    }
    
    Color GetRayColor(Ray r, int depth, IHittable world)
    {
        if (depth <= 0)
        {
            return new Color(0, 0, 0);
        }
        
        if (world.Hit(r, new Interval(0.001, double.PositiveInfinity), out HitRecord rec))
        {
            if (rec.Material.Scatter(r, rec, out Color attenuation, out Ray scattered))
            {
                return attenuation * GetRayColor(scattered, depth - 1, world);
            }

            return new Color(0, 0, 0);
        }
        
        Vec3 unitDirection = Vec3.UnitVector(r.Direction);
        
        // Interpolate the color based on the direction of the ray
        double a = 0.5*(unitDirection.Y + 1.0);
        return (1.0 - a) * new Color(1.0, 1.0, 1.0) + a * new Color(0.5, 0.7, 1.0);
    }
    
    
    
    public void Render(IHittable world)
    {
        Init();

        using var output = new StreamWriter("image.ppm");
        output.Write($"P3\n{imageWidth} {imageHeight}\n255\n");

        for (int y = 0; y < imageHeight; y++)
        {
            Console.Error.Write($"\r Scanline's remaining: {imageHeight - y} ");
            for (int x = 0; x < imageWidth; x++)
            {
                Color pixelColor = new Color(0, 0, 0);

                for (int s = 0; s < samplesPerPixel; s++)
                {
                    pixelColor += GetRayColor(GetRay(x, y),maxDepth , world);
                }

                ColorWriter.WriteColor(output, pixelSampleScale * pixelColor);
            }
        }
    }
}