using System.Text;

class Rectangle : Shape
{
    public Rectangle(string name, string color, double width, double height)
        : base(name, color)
    {
        Width = Math.Max(width, 0);
        Height = Math.Max(height, 0);
    }

    public double Width { get; protected set; }
    public double Height { get; protected set; }

    public override double CalculateArea()
    {
        return Width * Height;
    }

    public override double CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }

    public override string GetDescription()
    {
        return $"{Name}: прямокутник {Width:F2}x{Height:F2}";
    }

    public override void Resize(double factor)
    {
        var normalized = Math.Max(factor, 0);
        Width *= normalized;
        Height *= normalized;
    }
}

