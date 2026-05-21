using System.Text;

sealed class Circle : Shape
{
    public Circle(string name, string color, double radius)
        : base(name, color)
    {
        Radius = Math.Max(radius, 0);
    }

    public double Radius { get; private set; }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }

    public override double CalculatePerimeter()
    {
        return 2 * Math.PI * Radius;
    }

    public override string GetDescription()
    {
        return $"{Name}: коло радіуса {Radius:F2}";
    }

    public override void Resize(double factor)
    {
        Radius *= Math.Max(factor, 0);
    }
}

