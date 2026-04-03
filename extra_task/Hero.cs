namespace extra_task;

public class Hero
{
    public string Name { get; set; }
    public double HP  { get; set; }
    public int ATK  { get; set; }
    public int DEF  { get; set; }
    public double MaxHP  { get; set; }
    public Inventory<Item> Inventory { get; set; }

    public Hero(string name, double hp,double maxHp, int atk, int def, double maxWeight)
    {
        Name = name;
        HP = hp;
        MaxHP = maxHp;
        ATK = atk;
        DEF = def;
        Inventory = new Inventory<Item>(maxWeight);
    }
    public void GetInventory()
    {
        foreach (var i in Inventory)
        {
            Console.WriteLine($"{i.Name}: {i.Mass} kg | {i.Rarity}");
        }
        Console.WriteLine($"Vacant weight: {Inventory.WeightLeft} kg out of {Inventory.MaxWeight}kg");
    }
}