// See https://aka.ms/new-console-template for more information

using Numba_1_beginning;

Console.WriteLine("Hello, World!");

Me personality_1 = new Me();

Class1 gg = new Class1();

Console.WriteLine($"gg = {gg.name}");

personality_1.age = 15;
personality_1.Print_Me();

class Me
{
    public int age;
    public string special;
    public Me(int age = 15, string special = "basketball")
    {
        this.age = age;
        this.special = special;
    }

    public void Print_Me()
    {
        Console.WriteLine($" age - {age}, and special = {special}");
    }
}
