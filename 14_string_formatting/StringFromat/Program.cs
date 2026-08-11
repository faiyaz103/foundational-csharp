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

// composite formatting
string first = "hello";
string second = "world";
res = string.Format("{0} {1}!", first, second);
Console.WriteLine(res);

// formatting currency
decimal price = 123.45m;
int discount = 50;
Console.WriteLine($"Price: {price:C} (Save {discount:C})");

// formatting numbers
decimal measurement = 123456.78912m;
Console.WriteLine($"Measurement: {measurement:N} units");
Console.WriteLine($"Measurement: {measurement:N4} units");

// formatting percentages
decimal tax = .36785m;
Console.WriteLine($"Tax rate: {tax:P}");
Console.WriteLine($"Tax rate: {tax:P3}");

// padding
string input = "Pad This";
Console.WriteLine(input);
Console.WriteLine(input.PadLeft(9));
Console.WriteLine(input.PadRight(12,'-'));

// indexof
string message = "Find what is (inside the brackets)";
int openingPos = message.IndexOf('(');
int closingPos = message.IndexOf(')');
Console.WriteLine($"Open: {openingPos}, Close: {closingPos}");

// substring
int length = closingPos - openingPos;
Console.WriteLine(message.Substring(openingPos, length));

// lastindexOf
int firstS = message.IndexOf('s'); 
int lastS = message.LastIndexOf('s');
Console.WriteLine($"First S: {firstS}, Last S: {lastS}"); 

// indexofany
char[] charsToFind = ['q', 'z', 'i'];
int indx = message.IndexOfAny(charsToFind);
Console.WriteLine($"Found {message[indx]} in {indx} position");

// remove 
string data = "12345FA9023";
string nums = data.Remove(5,2);
Console.WriteLine(nums);

// replace
data = "Fuck--You--John";
message = data.Replace("--", " ");
Console.WriteLine(message);