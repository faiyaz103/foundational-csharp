// Signed Integral Types
Console.WriteLine("Signed integral types:");

Console.WriteLine($"sbyte  : {sbyte.MinValue} to {sbyte.MaxValue}");
Console.WriteLine($"short  : {short.MinValue} to {short.MaxValue}");
Console.WriteLine($"int    : {int.MinValue} to {int.MaxValue}");
Console.WriteLine($"long   : {long.MinValue} to {long.MaxValue}");

// Unsigned integral types
Console.WriteLine("");
Console.WriteLine("Unsigned integral types:");

Console.WriteLine($"byte   : {byte.MinValue} to {byte.MaxValue}");
Console.WriteLine($"ushort : {ushort.MinValue} to {ushort.MaxValue}");
Console.WriteLine($"uint   : {uint.MinValue} to {uint.MaxValue}");
Console.WriteLine($"ulong  : {ulong.MinValue} to {ulong.MaxValue}");

// floating types
Console.WriteLine("");
Console.WriteLine("Floating point types:");
Console.WriteLine($"float  : {float.MinValue} to {float.MaxValue} (with ~6-9 digits of precision)");
Console.WriteLine($"double : {double.MinValue} to {double.MaxValue} (with ~15-17 digits of precision)");
Console.WriteLine($"decimal: {decimal.MinValue} to {decimal.MaxValue} (with 28-29 digits of precision)");

// any data type to string conversion
int first = 5;
string msg = first.ToString();
Console.WriteLine(msg.GetType());

// string to int conversion
int second = int.Parse(msg);
Console.WriteLine(second.GetType());

int third = Convert.ToInt32(msg);
Console.WriteLine(third.GetType());

// Compare casting and converting a decimal into an int
int value = (int)1.5m;
Console.WriteLine(value);

int value2 = Convert.ToInt32(1.5m);
Console.WriteLine(value2);

// TryParse
string val = "102QA";
int result = 0;
if(int.TryParse(val, out result))
{
    Console.WriteLine($"Measurement: {result}");
}
else
{
    Console.WriteLine("Unable to report the measurement.");
}

// --------------------array operations Non string focused-------------------

string[] pallets = [ "B14", "A11", "B12", "A13" ];
foreach (var pallet in pallets)
{
    Console.WriteLine($"-- {pallet}");
}

// sort
Array.Sort(pallets);
Console.WriteLine("---Sorted---");
foreach (var pallet in pallets)
{
    Console.WriteLine($"-- {pallet}");
}

// reverse
Array.Reverse(pallets);
Console.WriteLine("---Reverse Sorted---");
foreach (var pallet in pallets)
{
    Console.WriteLine($"-- {pallet}");
}

// clear
Array.Clear(pallets, 0, 3);
Console.WriteLine("---Clear---");
foreach (var pallet in pallets)
{
    Console.WriteLine($"-- {pallet}");
}

// resize
Array.Resize(ref pallets, 6);
pallets[4] = "C01"; 
pallets[5] = "C02";
Console.WriteLine("---Resized and added---");
foreach (var pallet in pallets)
{
    Console.WriteLine($"-- {pallet}");
}

Array.Resize(ref pallets, 3);
Console.WriteLine("---Resized and Removed---");
foreach (var pallet in pallets)
{
    Console.WriteLine($"-- {pallet}");
}

// ----------Array operations string focused-----------

// reverse a string
string temp = "abcd123";
char[] valueArray = temp.ToCharArray();
Array.Reverse(valueArray);

string res = new string(valueArray);
Console.WriteLine($"Reversed string: {res}");

// join
res = string.Join("-", valueArray);
Console.WriteLine($"Joined string: {res}");

// split
string[] items = res.Split("-");
foreach(string item in items)
{
    Console.WriteLine(item);
}