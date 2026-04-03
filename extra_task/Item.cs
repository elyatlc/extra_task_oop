namespace extra_task;


public enum Rarity
{
    Common, 
    Rare, 
    Epic, 
    Legendary 
}
public abstract class Item: IComparable<Item>
{
    public string Name  { get; set; }
    public double Mass  { get; set; }
    public Rarity Rarity  { get; set; }
    public Item(string name, double mass, Rarity rarity)
    { 
        Name = name;
        Mass = mass;
        Rarity = rarity;
    }
    public abstract void Use(Hero hero);

    public int CompareTo(Item other)
    {
        if (other == null)
        {
            return 1;
        }

        return this.Rarity.CompareTo(other.Rarity);
    }
    
}