using System.Text;

sealed class StudentGroup
{
    private readonly List<Student> _students = [];

    public StudentGroup(string name)
    {
        Name = name;
    }

    public string Name { get; }
    public IReadOnlyList<Student> Students => _students;
    public int ShapesCount => _students.Sum(student => student.Shapes.Count);

    public void AddStudent(Student student)
    {
        _students.Add(student);
    }

    public double GetTotalAreaOfAllShapes()
    {
        return _students.SelectMany(student => student.Shapes).Sum(shape => shape.CalculateArea());
    }

    public void DrawAllShapes()
    {
        foreach (var shape in _students.SelectMany(student => student.Shapes))
        {
            shape.Draw();
        }
    }

    public void ResizeAllShapes(double factor)
    {
        foreach (var shape in _students.SelectMany(student => student.Shapes))
        {
            shape.Resize(factor);
        }
    }

    public string GetAllShapesInfo()
    {
        var builder = new StringBuilder();
        foreach (var student in _students)
        {
            builder.AppendLine(student.FullName);
            foreach (var shape in student.Shapes)
            {
                builder.AppendLine(shape.GetDescription());
            }
        }

        return builder.ToString();
    }

    public string GetPrintableShapesInfo()
    {
        var builder = new StringBuilder();
        foreach (IPrintable printable in _students.SelectMany(student => student.Shapes))
        {
            builder.AppendLine(printable.GetPrintInfo());
        }

        return builder.ToString();
    }
}

