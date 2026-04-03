namespace extra_task;

public class Potion: Item
{
    public Potion(string name, double mass, Rarity rarity) : base(name, mass, rarity)
    {}

    public override void Use(Hero hero)
    {
        double previousHP = hero.HP;
        hero.HP = hero.MaxHP;
        Console.WriteLine($"{hero.Name} used {Name} : HP {previousHP} -> {hero.HP}");
        hero.Inventory.Remove(this);
    }
}