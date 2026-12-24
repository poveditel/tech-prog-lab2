namespace Lab2;

public interface IPet
{
    string Name { get; }
    int Age { get; }
    int GetAgeInHumanYears();
    void Express();
}