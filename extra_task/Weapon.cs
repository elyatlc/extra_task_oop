namespace extra_task;

public class Weapon: Item
{
    public Weapon(string name, double mass, Rarity rarity) : base(name, mass, rarity)
    {}

    public override void Use(Hero hero)
    {
        hero.ATK += 25;
        Console.WriteLine($"{hero.Name} used {Name} : attack power {hero.ATK}");
    }
}