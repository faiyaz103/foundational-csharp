// ---------addition with implicit data conversion----------
// Add two numeric values
int num1=12, num2=34;
Console.WriteLine(num1+num2);

// Mix data types to force implicit type conversions
string firstName="Helen";
int numOfRedEggs=34;
int numOfWhiteEggs=2;

Console.WriteLine(firstName+" sold "+numOfRedEggs+" eggs ");

Console.WriteLine(firstName+" sold "+numOfRedEggs+numOfWhiteEggs+" eggs ");

Console.WriteLine(firstName+" sold "+(numOfRedEggs+numOfWhiteEggs)+" eggs ");

// -----------------basic math operations---------------
decimal num = 7.0m/5;
Console.WriteLine(num);

decimal res = num2/(decimal)num1;
Console.WriteLine(res);

// format the result using interpolation
Console.WriteLine($"{res:f4}");
// Alternative using .ToString()
Console.WriteLine(res.ToString("0.00"));
// Round the actual numeric value
Console.WriteLine(Math.Round(res, 3));