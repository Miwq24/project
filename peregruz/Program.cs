Pereg f1 = new();
Console.WriteLine($"{f1.Func1(1, 2)}   {f1.Func1(1.5F,1.6F)}");


class Pereg
{
    public int Func1(int x, int y)
        { return x + y; }
    public float Func1(float x, float y)
        { return x + y; }
}