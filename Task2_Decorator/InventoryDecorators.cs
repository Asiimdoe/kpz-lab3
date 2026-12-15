namespace Lab3.Task2_Decorator;

public class ArmorDecorator : HeroDecorator
{
    private readonly string _armorName;
    private readonly int _defenseBonus;

    public ArmorDecorator(IHero hero, string armorName, int defenseBonus) : base(hero)
    {
        _armorName = armorName;
        _defenseBonus = defenseBonus;
    }

    public override int Defense => _hero.Defense + _defenseBonus;
    public override string GetDescription() => $"{_hero.GetDescription()} + Armor({_armorName})";
}

public class WeaponDecorator : HeroDecorator
{
    private readonly string _weaponName;
    private readonly int _attackBonus;

    public WeaponDecorator(IHero hero, string weaponName, int attackBonus) : base(hero)
    {
        _weaponName = weaponName;
        _attackBonus = attackBonus;
    }

    public override int Attack => _hero.Attack + _attackBonus;
    public override string GetDescription() => $"{_hero.GetDescription()} + Weapon({_weaponName})";
}

public class ArtifactDecorator : HeroDecorator
{
    private readonly string _artifactName;
    private readonly int _magicBonus;
    private readonly int _extraDefense;

    public ArtifactDecorator(IHero hero, string artifactName, int magicBonus, int extraDefense = 0) : base(hero)
    {
        _artifactName = artifactName;
        _magicBonus = magicBonus;
        _extraDefense = extraDefense;
    }

    public override int Magic => _hero.Magic + _magicBonus;
    public override int Defense => _hero.Defense + _extraDefense;
    public override string GetDescription() => $"{_hero.GetDescription()} + Artifact({_artifactName})";
}
