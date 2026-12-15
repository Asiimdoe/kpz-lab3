namespace Lab3.Task2_Decorator;

public interface IHero
{
    string Name { get; }
    int Attack { get; }
    int Defense { get; }
    int Magic { get; }
    string GetDescription();
}
