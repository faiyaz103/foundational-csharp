Console.WriteLine("=== FOR LOOP ===");
for(int i=1; i<=10; i++)
{
    if(i%3==0 && i % 5 == 0)
    {
        Console.WriteLine($"{i}. FizzBuzz");
    }
    else if(i%3==0)
    {
        Console.WriteLine($"{i}. Fizz");
    }
    else if(i%5==0)
    {
        Console.WriteLine($"{i}. Buzz");
    }
    else
    {
        Console.WriteLine($"{i}. _");
    }
}

Console.WriteLine("\n=== WHILE LOOP ===");
int j = 1;
while (j <= 10)
{
    if(j%3==0 && j % 5 == 0)
    {
        Console.WriteLine($"{j}. FizzBuzz");
    }
    else if(j%3==0)
    {
        Console.WriteLine($"{j}. Fizz");
    }
    else if(j%5==0)
    {
        Console.WriteLine($"{j}. Buzz");
    }
    else
    {
        Console.WriteLine($"{j}. _");
    }
    j++;
}

Console.WriteLine("\n=== DO WHILE LOOP ===");
string? readResult;
Console.WriteLine("Enter a string:");
do
{
    readResult = Console.ReadLine();
} while(readResult=="cat");