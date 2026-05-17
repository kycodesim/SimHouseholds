using System.IO;
using System.Collections.Generic;
using System.Text.Json;

class HouseHold
{
    public string FamilyName {get; set; }
    public List<Sim> Members {get; set; } = new();
}
class Sim
{
    public string Name {get; set; }
    public int Age {get; set; }
    public char Sex {get; set; }
    public string HairColor {get; set; }
    public int Hunger {get; set; }
    public double Money{get; set; }
    
    public void BuyItem(double price)
    {
        Money -= price;
        Console.WriteLine($"Item purchased for ${price:F2}, net income for {Name} is now ${Money:F2}.");
    }
    public void SellItem(double price)
    {
        Money += price;
        Console.WriteLine($"Item sold for ${price:F2}, net income for {Name} is now ${Money:F2}.");
    }
    
    public void Eat()
    {
        Hunger = Math.Min(Hunger + 10, 100);
        Console.WriteLine($"{Name} eats and is {Hunger}% full.");
    }
}

class Program
{
    static void Main()
    {
        string jsonString = File.ReadAllText("Households.json");
        List<HouseHold> households = JsonSerializer.Deserialize<List<HouseHold>>(jsonString);

        foreach(HouseHold house in households)
        {
            Console.WriteLine($"Family: {house.FamilyName}");

            foreach(Sim sim in house.Members)
            {
                Console.WriteLine($"Name: \t\t{sim.Name}");
                Console.WriteLine($"Age: \t\t{sim.Age} yrs");
                Console.WriteLine($"Gender: \t{sim.Sex}");
                Console.WriteLine($"Hair Color: \t{sim.HairColor}");
                Console.WriteLine($"Hunger Level: \t{sim.Hunger} %");
                Console.WriteLine($"Money: \t\t${sim.Money:F2}\n");
            }
        }
    }
}

