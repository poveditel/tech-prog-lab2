namespace Lab2;

public abstract class Animal : IPet
{
    public string Name { get; }
    public int Age { get; private set; }

    protected Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public void HappyBirthday() => Age++;

    public abstract int GetAgeInHumanYears();
    public abstract void Express();
}