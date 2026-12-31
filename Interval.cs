namespace RayTracer;

public readonly record struct Interval(double Min, double Max)
{
    public static readonly Interval Empty = new(double.PositiveInfinity, double.NegativeInfinity);
    public static readonly Interval Universe = new(double.NegativeInfinity, double.PositiveInfinity);

    public double Size => Max - Min;

    public bool Contains(double x) => Min <= x && x <= Max;
    public bool Surrounds(double x) => Min < x && x < Max;

    public double Clamp(double x)
    {
        if (x < Min) return Min;
        if (x > Max) return Max;
        return x;
    }
}