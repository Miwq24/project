int x;
x = 5;
switch (x)
{
    case 1:
        Console.WriteLine("one");
        break;
    case 2:
        Console.WriteLine("two");
        break;
    case 3:
        Console.WriteLine("three");
        break;
    case 4:
        Console.WriteLine("four");
        break;
    case 5:
        Console.WriteLine("five");
        break;
}

string operation = "+";
double num1 = 8.78, num2 = 5.2, result;

result = operation switch
{
    "+" => num1 + num2,
    "-" => num1 - num2,
    _ => throw new InvalidOperationException("Invalid operator")
};

Console.WriteLine("The result is {0}", result);

string role = "Admin";
bool isActive = true;

var result1 = (role, isActive) switch
{
    ("Admin", true) => "Active admin",
    ("Admin", false) => "Inactive admin",
    ("User", true) => "Active user",
    _ => throw new ArgumentException("Invalid role or status")
};

Console.WriteLine(result);

object item = "Welcome!";
if (item is string text)
{
    Console.WriteLine(text.ToUpper()); // Вывод: WELCOME!
}

int guests = 2;
string table = guests switch
{
    1 => "Single Table",
    2 => "Couple Booth",
    4 => "Family Table",
    _ => "Group Table"
};
double temperature = 35.2;

string category = temperature switch
{
    < 0 => "Freezing",
    >= 0 and < 20 => "Cold",
    >= 20 and <= 30 => "Warm",
    > 30 => "Hot",
    _ => "Unknown"
};