namespace extra_task;

class Program
{
    static void Main(string[] args)
    {
        Hero hero = new Hero("Gwen", 87, 100, 8, 6, 20);
        List<Item> availableItems = new List<Item>
        {
            new Armor("The Golden fleece", 4, Rarity.Legendary),
            new Weapon("Riptide", 6, Rarity.Epic),
            new Potion("Healing Potion", 2, Rarity.Rare),
        };
        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("===== THE GAME MENU =====");
            Console.WriteLine("Chose from options:");
            Console.WriteLine("1. Show the inventory");
            Console.WriteLine("2. Add an object to the inventory");
            Console.WriteLine("3. Use an object from the inventory");
            Console.WriteLine("4. Sort the inventory by rarity");
            Console.WriteLine("5. Show hero's characteristics");
            Console.WriteLine("6. Quit the game");
            Console.WriteLine("Write your option (1-6):");
            string input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    hero.GetInventory();
                    Console.ReadKey();
                    break;
                case "2":
                    Console.WriteLine("Choose an item to add:");
                    int i = 1;
                    foreach (Item item in availableItems)
                    {
                        Console.WriteLine($"{i}. {item.Name} | {item.Mass} kg | {item.Rarity}");
                        i++;
                    }
                    Console.WriteLine();
                    string input2 = Console.ReadLine();
                    Item objectToAdd = null;
                    switch (input2)
                    {
                        case "1":
                            objectToAdd = availableItems[0];
                            break;
                        case "2":
                            objectToAdd = availableItems[1];
                            break;
                        case "3":
                            objectToAdd = availableItems[2];
                            break;
                        default:
                            Console.WriteLine("Invalid input");
                            break;
                            
                    }

                    if (objectToAdd != null)
                    {
                        hero.Inventory.Add(objectToAdd);
                    }
                    else
                    {
                        Console.WriteLine($"Invalid input");
                    }
                    Console.ReadKey();
                    break;
                case "3":
                    Console.WriteLine("Write an object you want to use:");
                    string input3 = Console.ReadLine();
                    Item usingObj = hero.Inventory.GetByName(input3);
                    if (usingObj != null)
                    {
                        usingObj.Use(hero);
                    }
                    else
                    {
                        Console.WriteLine($"Invalid input");
                    }
                    Console.ReadKey();
                    break;
                case "4":
                    hero.Inventory.SortByRarity();
                    Console.ReadKey();
                    break;
                case "5":
                    Console.WriteLine($"Hero's characteristics:{hero.Name} | ATK: {hero.ATK} | DEF: {hero.DEF} | {hero.HP} HP");
                    Console.ReadKey();
                    break;
                case "6":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Invalid input");
                    Console.ReadKey();
                    break;

                    
            }
        }
    }
}