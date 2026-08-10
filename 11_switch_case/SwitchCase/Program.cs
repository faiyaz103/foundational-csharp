string sku = "01-MN-L";
string[] product = sku.Split('-');

string type = "";

switch (product[0])
{
    case "01":
    type = "Sweat Shirt";
    break;

    case "02":
    type = "T-Shirt";
    break;

    case "03":
    type = "Sweat pants";
    break;

    default:
    type = "others";
    break;
}

Console.WriteLine($"Product: {type}");