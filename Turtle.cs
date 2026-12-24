namespace Lab2;

public class Turtle : Animal
{
    public Turtle(string name, int age) : base(name, age) { }

    public override int GetAgeInHumanYears() =>
        Age <= 0 ? 0 : 15 + (Age - 1) * 2;

    public override void Express()
    {
        Console.WriteLine("""
              _____     ____
             /      \  |  o |
            |        |/ ___\|
            |_________/
            |_|_| |_|_|
            """);
    }
}