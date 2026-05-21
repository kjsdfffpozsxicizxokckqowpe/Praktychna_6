using System.Text;

sealed class Square : Rectangle
{
    public Square(string name, string color, double side)
        : base(name, color, side, side)
    {
    }

    public override string GetDescription()
    {
        return $"{Name}: квадрат зі стороною {Width:F2}";
    }
}

