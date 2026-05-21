using System.Text;

static class DemoData
{
    public static StudentGroup CreateGroup()
    {
        var group = new StudentGroup("КН-41");
        var first = new Student("Куцевич Андрій Сергійович");
        first.Shapes.Add(new Circle("Діаграма успішності", "Синій", 4));
        first.Shapes.Add(new Rectangle("План лабораторії", "Зелений", 5, 3));
        var second = new Student("Петренко Іван Олегович");
        second.Shapes.Add(new Triangle("Проєктна модель", "Червоний", 3, 4, 5));
        second.Shapes.Add(new Square("Сітка оцінок", "Жовтий", 6));
        group.AddStudent(first);
        group.AddStudent(second);
        return group;
    }
}

