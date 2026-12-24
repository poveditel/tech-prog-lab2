namespace Lab2;

public class Parrot : Animal
{
    public Parrot(string name, int age) : base(name, age) { }

    public override int GetAgeInHumanYears() => Age * 5;

        public override void Express()
    {
        Console.WriteLine($"{Name}: \"Hello!\"");
        Console.WriteLine("""
                    \
                    (o>
                 \\_//)
                  \_/_)
                   _|_
                 """);
    }
}