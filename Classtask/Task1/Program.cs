using Task1;
System.Console.Write("Take a number: ");
double num1 = Convert.ToInt32(Console.ReadLine());
System.Console.Write("Take a number2: ");
double num2 = Convert.ToInt32(Console.ReadLine());

Calculator calculator = new Calculator(num1,num2);

Console.WriteLine($"The Sum of your number: {calculator.Sum()}");
Console.WriteLine($"The Subtuct of your number: {calculator.Subtruct()}");
Console.WriteLine($"The Multi of your number: {calculator.Multiplication()}");
Console.WriteLine($"The Division of your number: {calculator.Division()}");

