using task2;

Console.Write("Введите радиус окружности: ");
double r = Convert.ToDouble(Console.ReadLine());

Circle circle = new Circle(r);

Console.WriteLine($"Площадь: {circle.GetArea()}");
Console.WriteLine($"Диаметр: {circle.GetDiameter()}");
Console.WriteLine($"Длина окружности: {circle.GetCircumference()}");
