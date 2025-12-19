using static System.Console;
using static System.Convert;
int a = 10;
double b = a;
WriteLine(b);
double c = 9.8;
int d = (int)c;
WriteLine(d);

long e = 10;
int f = (int)e;
WriteLine($"e is {e:N0} and f is {f:N0}");
e = 5000000000;
f = (int)e;
WriteLine($"e is {e:N0} and f is {f:N0}");

double g = 9.8;
int h = ToInt32(g);
WriteLine($"g is {g} and h is {h}");

double[] doubles = new[]
{9.49, 9.5, 9.51, 10.49, 10.5, 10.51 };
foreach (double n in doubles)
{ 
    WriteLine($"ToInt32({n}) is {ToInt32(n)}");
}

byte m = 128;
WriteLine(m);

Write("How many eggs are there? ");
string? input = ReadLine(); // или используйте "12" в блокноте
if (int.TryParse(input, out int count))
{
    WriteLine($"There are {count} eggs.");
}

WriteLine("Before parsing");
Write("What is your age? ");
string? input2 = ReadLine(); // или используйте значение "49" в блокноте
try
{
    int age = int.Parse(input2);
    WriteLine($"You are {age} years old.");
}
catch (OverflowException)
{
    WriteLine("Your age is a valid number format but it is either too big or small.");
}
catch (FormatException)
{
    WriteLine("The age you entered is not a valid number format.");
}
catch (Exception ex)
{
    WriteLine($"{ex.GetType()} says {ex.Message}");
}