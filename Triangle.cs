using System.Text;

sealed class Triangle : Shape
{
    public Triangle(string name, string color, double a, double b, double c)
        : base(name, color)
    {
        A = Math.Max(a, 0);
        B = Math.Max(b, 0);
        C = Math.Max(c, 0);
        if (A + B <= C || A + C <= B || B + C <= A)
        {
            A = 3;
            B = 4;
            C = 5;
        }
    }

    public double A { get; private set; }
    public double B { get; private set; }
    public double C { get; private set; }

    public override double CalculateArea()
    {
        var p = CalculatePerimeter() / 2;
        return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
    }

    public override double CalculatePerimeter()
    {
        return A + B + C;
    }

    public override string GetDescription()
    {
        return $"{Name}: трикутник {A:F2}, {B:F2}, {C:F2}";
    }

    public override void Resize(double factor)
    {
        var normalized = Math.Max(factor, 0);
        A *= normalized;
        B *= normalized;
        C *= normalized;
    }
}

