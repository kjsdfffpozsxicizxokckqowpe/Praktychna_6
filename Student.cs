using System.Text;

sealed class Student
{
    public Student(string fullName)
    {
        FullName = fullName;
    }

    public string FullName { get; }
    public List<Shape> Shapes { get; } = [];
}

