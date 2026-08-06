char firstLetter = 'a';
string firstName = "Faiyaz";
int num = 123;
double fare = 2.90;

// char
Console.WriteLine(firstLetter);
Console.WriteLine(firstLetter.GetType()); // Output: System.Char
Console.WriteLine(sizeof(char));         // Output: 2 (bytes)

// string
Console.WriteLine(firstName);
Console.WriteLine(firstName.GetType());   // Output: System.String
Console.WriteLine(firstName.Length);      // Output: 6 (characters)

// int
Console.WriteLine(num);
Console.WriteLine(num.GetType());         // Output: System.Int32
Console.WriteLine(sizeof(int));           // Output: 4 (bytes)

// double
Console.WriteLine(fare);
Console.WriteLine(fare.GetType());        // Output: System.Double
Console.WriteLine(sizeof(double));        // Output: 8 (bytes)