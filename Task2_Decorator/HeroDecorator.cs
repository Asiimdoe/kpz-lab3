namespace Lab3.Task2_Decorator;

public abstract class HeroDecorator : IHero
{
    protected readonly IHero _hero;

    protected HeroDecorator(IHero hero)
    {
        _hero = hero;
    }

    public virtual string Name => _hero.Name;
    public virtual int Attack => _hero.Attack;
    public virtual int Defense => _hero.Defense;
    public virtual int Magic => _hero.Magic;
    public virtual string GetDescription() => _hero.GetDescription();
}
