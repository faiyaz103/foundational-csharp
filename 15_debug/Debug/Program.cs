int num1 = 23, num2 = 0;

try
{
    Console.WriteLine(num1 / num2);
}
catch (DivideByZeroException e) // Specific exception type
{
    Console.WriteLine($"Handled error: {e.Message}");
}

Console.WriteLine("Program continues running safely...");