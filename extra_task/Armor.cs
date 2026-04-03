namespace extra_task;

public class Armor: Item
{
    public Armor(string name, double mass, Rarity rarity) : base(name, mass, rarity)
    {}

    public override void Use(Hero hero)
    {
        hero.DEF += 15;
        Console.WriteLine($"{hero.Name} used {Name} : defense power {hero.DEF}");
    }
}