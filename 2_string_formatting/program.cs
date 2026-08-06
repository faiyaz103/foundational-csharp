// --------------char escape sequence--------------
Console.WriteLine("Hello\nWorld");
Console.WriteLine("Hello\tWorld");

Console.WriteLine("This is the \"Quote\"."); //double quotation
Console.WriteLine("c:\\source\\repo"); //filepath

// verbatim string literal
/*
A verbatim string literal will keep all whitespace and characters without the need to escape the backslash.
*/
Console.WriteLine(@"    c:\source\repos
        (this is where your code goes)"
);

// --------------string concatenation-------------
string firstName = "Bob";
string greeting = "Hello";
string message = greeting + " " + firstName + "!";
Console.WriteLine(message);

// ---------------string interpolation-------------
string newMessage = $"{greeting} {firstName}!";
Console.WriteLine(newMessage);