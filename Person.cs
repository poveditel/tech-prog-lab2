namespace Lab2;

public class Person
{
    private readonly string _name;
    private IPet? _pet;

    public Person(string name, IPet? pet = null)
    {
        _name = name;
        _pet = pet;
    }

    public void SetPet(IPet pet) => _pet = pet;

    public void GetPetInfo()
    {
        Console.WriteLine("--------------------");
        if (_pet == null)
        {
            Console.WriteLine($"{_name} has no pet yet");
            Console.WriteLine("--------------------");
            return;
        }

        Console.WriteLine($"Pet for {_name} is named {_pet.Name}");
        Console.WriteLine($"Age: {_pet.Age} year(s), about {_pet.GetAgeInHumanYears()} human years");
        Console.WriteLine("And it expresses itself like this:");
        _pet.Express();
        Console.WriteLine("--------------------");
    }
}