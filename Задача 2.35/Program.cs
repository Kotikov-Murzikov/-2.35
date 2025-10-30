
Console.Write("Введите скорость первого автомобиля в километрах в час: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите скорость второго автомобиля в километрах в час: ");
double y = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите растояние между автомобилями в начале в километрах: ");
double b = Convert.ToDouble(Console.ReadLine());

double g;
g = b + 0.5 * (x - y);
double r = Math.Round(g, 2);

Console.WriteLine($"Растояние между автомобилями равно: {r} км.");
