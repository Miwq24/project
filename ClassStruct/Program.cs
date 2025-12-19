Car car1 = new Car ( 1, 2 );
Car car2 = car1;
car1.X = 100;
Console.WriteLine($"car1.X = {car1.X}");
Console.WriteLine($"car2.X = {car2.X}");

Home home1 = new Home( 1, 2 );
Home home2 = home1;
home1.X = 100;
Console.WriteLine($"home1.X = {home1.X}");
Console.WriteLine($"home2.X = {home2.X}");
Console.WriteLine($"{home1 == home2}\n");

string s = "abc𐍈efg";
for (int i = 0; i < s.Length+1; i++)
    if (i<s.Length)
        Console.WriteLine(s[i]);
    else
        Console.WriteLine();
//char c = '𐍈';

char c1 = 'A';
char c2 = 'A';
Console.WriteLine(c1 == c2);

string s1 = "A";
string s2 = "A";
Console.WriteLine(s1 == s2);

string str1 = "Hello ";
string str2 = str1;
str1 += "World";

Console.WriteLine($"{str2}\n");
//Output: Hello

Pereg f1 = new Pereg();
Console.WriteLine(f1.Func1(1, 2)+"   "+ f1.Func1(1.1F, 1.5F));


IEnumerable<int> GetSingleDigitNumbers()
{
    int index = 0;
    while (index < 10)
        yield return index++;
}
foreach (int b in GetSingleDigitNumbers())
{ 
    Console.WriteLine("-"+b); 
}

async IAsyncEnumerable<int> GetSetsOfNumbersAsync()
{
    int index = 0;
    while (index < 10)
        yield return index++;

    await Task.Delay(500);

    yield return 50;

    await Task.Delay(500);

    index = 100;
    while (index < 110)
        yield return index++;
}
await foreach (int b in GetSetsOfNumbersAsync())
{
    Console.WriteLine("--" + b);
}

Numbers numbers = new Numbers();
foreach (int n in numbers)
{
    Console.WriteLine(n);
}

class Numbers
{
    public IEnumerator<int> GetEnumerator()
    {
        for (int i = 0; i < 6; i++)
        {
            yield return i * i;
        }
    }
}

struct Car {
    public int X;
    public int Y;
    public Car(int x, int y) {
        X = x;
        Y = y;
    }
}

class Home
{
    public int X;
    public int Y;
    public Home(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Pereg
{
    public int Func1(int x, int y)
    { return x + y; }
    public float Func1(float x, float y)
    { return x + y; }
}
