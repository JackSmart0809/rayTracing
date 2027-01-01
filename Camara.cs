namespace RayTracer;

public class Camera
{
    public double aspectRatio { get; set; } = 16.0 / 9.0;
    public int imageWidth { get; set; } = 800;
    
    public int samplesPerPixel { get; set; } = 10;
    public int maxDepth { get; set; } = 50;
    public double vFov { get; set; } = 90.0;
    public Vec3 LookFrom { get; set; } = new Vec3(0, 0, 0);
    public Vec3 LookAt { get; set; } = new Vec3(0, 0, -1);
    public Vec3 Up { get; set; } = new Vec3(0, 1, 0);
    public double defocusAngle { get; set; } = 10.0; 
    public double focusDistance { get; set; } = 10.0;
    
    

    private double RandomDouble() => Random.Shared.NextDouble();
    
    private double pixelSampleScale;
    private int imageHeight;
    private Point3 cameraCenter;
    private Point3 firstPixelCenter;
    private Vec3 viewportDeltaU;
    private Vec3 viewportDeltaV;
    private Vec3 u,v,w;
    private Vec3 defocusDiskU;
    private Vec3 defocusDiskV;
    
    
    private void Init()
    {
        pixelSampleScale = 1.0 / samplesPerPixel;
        
        Vec3 Center = LookFrom;
        imageHeight = Math.Max(1, (int)(imageWidth / aspectRatio));
        cameraCenter = LookFrom;

        
        double theta = Math.PI * vFov / 180.0;
        double h = Math.Tan(theta / 2);
       
        double viewportHeight = 2.0 * h * focusDistance;
        double viewportWidth = viewportHeight * ((double)imageWidth / imageHeight);

        
        w = Vec3.UnitVector(LookFrom - LookAt);
        u = Vec3.UnitVector(Vec3.Cross(Up, w));
        v = Vec3.Cross(w, u);
        
        Vec3 viewportU = viewportWidth * u;
        Vec3 viewportV = -viewportHeight * v;

        viewportDeltaU = viewportU / imageWidth;
        viewportDeltaV = viewportV / imageHeight;

        Point3 upperLeftCorner = cameraCenter - focusDistance * w - 0.5 * viewportU - 0.5 * viewportV;
        firstPixelCenter = upperLeftCorner + 0.5 * (viewportDeltaU + viewportDeltaV);
        
        double defocusRadius = focusDistance * Math.Tan(defocusAngle * Math.PI / 180.0 / 2.0);
        defocusDiskU = defocusRadius * u;
        defocusDiskV = defocusRadius * v;
    }
    
    private Vec3 SampleSquare() =>
        new Vec3(RandomDouble() - 0.5, RandomDouble() - 0.5, 0);

    private Ray GetRay(int x, int y)
    {
        Vec3 offset = SampleSquare();
        Point3 pixelSample = firstPixelCenter
                             + (x + offset.X) * viewportDeltaU
                             + (y + offset.Y) * viewportDeltaV;
        Point3 origin = defocusAngle <= 0 ? cameraCenter : DefocusDiskSample();
        return new Ray(origin, pixelSample - origin);
    }
    
    Vec3 DefocusDiskSample()
    {
        Vec3 diskSample = Vec3.RandomInUnitDisk();
        return cameraCenter + diskSample.X * defocusDiskU + diskSample.Y * defocusDiskV;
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
    
    
    
    public void Render(IHittable world, string outputFileName = "image.ppm") 
    {
        Init();

    

        var pixels = new Color[imageWidth * imageHeight];
        int remaining = imageHeight;

        Parallel.For(0, imageHeight, y =>
        {
            for (int x = 0; x < imageWidth; x++)
            {
                Color pixelColor = new Color(0, 0, 0);

                for (int s = 0; s < samplesPerPixel; s++)
                {
                    pixelColor += GetRayColor(GetRay(x, y), maxDepth, world);
                }

                pixels[y * imageWidth + x] = pixelSampleScale * pixelColor;
            }

            int left = Interlocked.Decrement(ref remaining);
            Console.Error.Write($"\rScanline's remaining: {left}   ");
        });
        
        using var output = new StreamWriter(outputFileName);
        output.Write($"P3\n{imageWidth} {imageHeight}\n255\n");

        foreach (Color pixel in pixels)
        {
            ColorWriter.WriteColor(output, pixel);
        }
        
       
    }
}