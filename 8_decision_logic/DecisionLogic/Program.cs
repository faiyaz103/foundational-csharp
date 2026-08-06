Random random = new Random();
int daysUntilExpiration = random.Next(12);
int discountPercentage = 0;
string result="";

if(daysUntilExpiration == 0)
{
    result = "Your subscription has expired.";
}
else if(daysUntilExpiration == 1)
{
    discountPercentage = 20;
    result = $"Your subscription expires within a day!\nRenew now and save {discountPercentage}%!";
}
else if(daysUntilExpiration <= 5)
{
    discountPercentage = 10;
    result = $"Your subscription expires in {daysUntilExpiration} days.\nRenew now and save {discountPercentage}%!";
}
else if(discountPercentage <= 10)
{
    result = "Your subscription will expire soon. Renew now!";
}
else
{
    result = $"Renew now and save {discountPercentage}%.";
}

Console.WriteLine(result);
