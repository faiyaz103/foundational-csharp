/*
An implicitly typed local variable is created by using the var keyword followed by a variable initialization.
*/

var msg="Hello";
Console.WriteLine(msg);
Console.WriteLine(msg.GetType());

msg="XYZ";
Console.WriteLine(msg);
Console.WriteLine(msg.GetType());

// msg=123;
// Console.WriteLine(msg);
// Console.WriteLine(msg.GetType());