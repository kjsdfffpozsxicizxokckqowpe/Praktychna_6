using System.Text;

abstract class Shape : IResizable, IDrawable, IPrintable
{
    protected Shape(string name, string color)
    {
        Name = name;
        Color = color;
    }

    public string Name { get; protected set; }
    public string Color { get; protected set; }

    public virtual double CalculateArea()
    {
        return 0;
    }

    public virtual double CalculatePerimeter()
    {
        return 0;
    }

    public abstract string GetDescription();

    public abstract void Resize(double factor);

    public virtual void Draw()
    {
        Console.WriteLine($"Малювання: {GetDescription()}");
    }

    public virtual string GetPrintInfo()
    {
        return $"{Name}, колір: {Color}, площа: {CalculateArea():F2}, периметр: {CalculatePerimeter():F2}";
    }
}

