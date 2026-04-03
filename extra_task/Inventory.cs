namespace extra_task;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class Inventory<T> : IEnumerable<T> where T : Item
{
    private List<T> items = new List<T>();
    public double MaxWeight { get; set; }
    public double WeightLeft;
    

    public Inventory(double maxWeight)
    {
        MaxWeight = maxWeight ;
        WeightLeft = maxWeight;
    }
    
    public IEnumerator <T> GetEnumerator() => items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => items.GetEnumerator();

    public void Add(T item)
    {
        if (WeightLeft - item.Mass >= 0)
        {
            items.Add(item);
            WeightLeft -= item.Mass;
            Console.WriteLine($"{item.Name} was added to the inventory. Weight left: {WeightLeft}kg");
        }
        else
        {
            Console.WriteLine($"Not enough space to add an item. Weight left: {WeightLeft}kg");
        }
    }

    public void Remove(T item)
    {
        items.Remove(item);
        Console.WriteLine($"{item.Name} was removed from the inventory.");
        WeightLeft += item.Mass;
        Console.WriteLine($" Vacant weight: {WeightLeft}kg");
    }

    public Item GetByName(string name)
    {
        bool isFound = false;
        Item item = null;
        
        foreach (var i in items)
        {
            if (i.Name.ToLower().Contains(name.ToLower()))
            {
                Console.WriteLine($"{i.Name} was found in the inventory.");
                Console.WriteLine($"Item info: {i.Name} | {i.Mass} kg | {i.Rarity}");
                isFound = true;
                item = i;
                break;
            }
        }
        if (!isFound)
        {
            Console.WriteLine($"{name} was not found in the inventory.");
        }

        return item;
    }
    public void SortByRarity()
    {
        items.Sort();
        Console.WriteLine("The inventory was sorted by the rarity.");
        foreach (var i in items)
        {
            Console.WriteLine($"{i.Name}: {i.Mass} kg | {i.Rarity}");
        }
    }
}