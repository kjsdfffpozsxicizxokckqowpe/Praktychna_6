using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var group = DemoData.CreateGroup();

while (true)
{
    PrintMenu(group);
    var choice = Read("Ваш вибір: ");

    switch (choice)
    {
        case "31":
            AddShape(group);
            break;
        case "32":
            Console.WriteLine(group.GetAllShapesInfo());
            break;
        case "33":
            Console.WriteLine($"Загальна площа: {group.GetTotalAreaOfAllShapes():F2}");
            break;
        case "34":
            group.ResizeAllShapes(ReadDouble("Коефіцієнт: "));
            Console.WriteLine("Розміри змінено.");
            break;
        case "35":
            group.DrawAllShapes();
            break;
        case "36":
            Console.WriteLine(group.GetPrintableShapesInfo());
            break;
        case "37":
            DemoDynamicBinding(group);
            break;
        case "38":
            DemoPayments();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Пункти 1-30 належать попереднім практичним. У цій роботі активні пункти 31-38.");
            break;
    }

    Pause();
}

static void PrintMenu(StudentGroup group)
{
    Console.Clear();
    Console.WriteLine("Student Group Management System: поліморфізм");
    Console.WriteLine($"Група: {group.Name}, студентів: {group.Students.Count}, фігур: {group.ShapesCount}");
    Console.WriteLine("1-30. Пункти попередніх практичних");
    Console.WriteLine("31. Додати нову фігуру");
    Console.WriteLine("32. Вивести всі фігури");
    Console.WriteLine("33. Розрахувати загальну площу всіх фігур");
    Console.WriteLine("34. Змінити розмір всіх фігур");
    Console.WriteLine("35. Намалювати всі фігури");
    Console.WriteLine("36. Інформація через IPrintable");
    Console.WriteLine("37. Демонстрація динамічного зв'язування");
    Console.WriteLine("38. Варіант 2: поліморфізм платежів");
    Console.WriteLine("0. Вийти");
}

static void AddShape(StudentGroup group)
{
    var student = group.Students[0];
    Console.WriteLine("1. Circle 2. Rectangle 3. Triangle 4. Square");
    var choice = Read("Тип: ");
    Shape shape = choice switch
    {
        "1" => new Circle("Коло", "Синій", ReadDouble("Радіус: ")),
        "2" => new Rectangle("Прямокутник", "Зелений", ReadDouble("Ширина: "), ReadDouble("Висота: ")),
        "3" => new Triangle("Трикутник", "Червоний", ReadDouble("A: "), ReadDouble("B: "), ReadDouble("C: ")),
        _ => new Square("Квадрат", "Жовтий", ReadDouble("Сторона: "))
    };
    student.Shapes.Add(shape);
    Console.WriteLine($"Фігуру додано студенту {student.FullName}");
}

static void DemoDynamicBinding(StudentGroup group)
{
    List<Shape> shapes = group.Students.SelectMany(student => student.Shapes).ToList();
    foreach (var shape in shapes)
    {
        Console.WriteLine(shape.GetDescription());
        Console.WriteLine($"Площа: {shape.CalculateArea():F2}");
        Console.WriteLine($"Периметр: {shape.CalculatePerimeter():F2}");
    }
}

static void DemoPayments()
{
    List<Payment> payments =
    [
        new CardPayment(1200m, "UAH", "Monobank"),
        new CashPayment(450m, "UAH", "Каса університету"),
        new CryptoPayment(75m, "USDT", "TRC20")
    ];

    foreach (var payment in payments)
    {
        payment.Process();
        Console.WriteLine(payment.GetReceipt());
    }
}

static string Read(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim() ?? string.Empty;
}

static double ReadDouble(string prompt)
{
    var text = Read(prompt).Replace(',', '.');
    return double.TryParse(text, System.Globalization.CultureInfo.InvariantCulture, out var value)
        ? Math.Max(value, 0)
        : 0;
}

static void Pause()
{
    Console.WriteLine();
    Console.Write("Enter...");
    Console.ReadLine();
}

