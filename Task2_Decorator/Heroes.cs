namespace Lab3.Task2_Decorator;

public class Warrior : IHero
{
    public string Name { get; }
    public int Attack => 15;
    public int Defense => 10;
    public int Magic => 2;

    public Warrior(string name)
    {
        Name = name;
    }

    public string GetDescription() => $"Warrior {Name}";
}

public class Mage : IHero
{
    public string Name { get; }
    public int Attack => 5;
    public int Defense => 5;
    public int Magic => 20;

    public Mage(string name)
    {
        Name = name;
    }

    public string GetDescription() => $"Mage {Name}";
}

public class Palladin : IHero
{
    public string Name { get; }
    public int Attack => 12;
    public int Defense => 14;
    public int Magic => 10;

    public Palladin(string name)
    {
        Name = name;
    }

    public string GetDescription() => $"Palladin {Name}";
}
