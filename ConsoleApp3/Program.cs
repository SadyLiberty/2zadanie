using System;

class Program
{

    static int coffee = 10;
    static int milk = 5;
    static int sugar = 15;


    static void ShowResources()
    {
        Console.WriteLine("\n=== Current Resources ===");
        Console.WriteLine("Coffee: " + coffee + " portions");
        Console.WriteLine("Milk:   " + milk + " portions");
        Console.WriteLine("Sugar:  " + sugar + " portions");
        Console.WriteLine("=========================");
    }


    static bool HasEnough(int needCoffee, int needMilk, int needSugar)
    {
        if (coffee < needCoffee)
        {
            Console.WriteLine("Not enough coffee!");
            return false;
        }
        if (milk < needMilk)
        {
            Console.WriteLine("Not enough milk!");
            return false;
        }
        if (sugar < needSugar)
        {
            Console.WriteLine("Not enough sugar!");
            return false;
        }
        return true;
    }


    static void UseResources(int useCoffee, int useMilk, int useSugar)
    {
        coffee = coffee - useCoffee;
        milk = milk - useMilk;
        sugar = sugar - useSugar;
    }


    static void Refill()
    {
        coffee = 10;
        milk = 5;
        sugar = 15;
        Console.WriteLine("Machine refilled successfully!");
        ShowResources();
    }

    static void AddSugar()
    {
        if (HasEnough(0, 0, 1))
        {
            UseResources(0, 0, 1);
            Console.WriteLine("Sugar added to your drink!");
        }
    }



    static void MakeEspresso()
    {
        Console.WriteLine("\nMaking Espresso...");
        if (HasEnough(1, 0, 0))
        {
            UseResources(1, 0, 0);
            Console.WriteLine("Espresso is ready! Enjoy!");

            Console.Write("Add sugar? (yes/no): ");
            string answer = Console.ReadLine();
            if (answer == "yes")
            {
                AddSugar();
            }
        }
    }

    static void MakeLatte()
    {
        Console.WriteLine("\nMaking Latte...");
        if (HasEnough(1, 2, 0))
        {
            UseResources(1, 2, 0);
            Console.WriteLine("Latte is ready! Enjoy!");

            Console.Write("Add sugar? (yes/no): ");
            string answer = Console.ReadLine();
            if (answer == "yes")
            {
                AddSugar();
            }
        }
    }

    static void MakeCapuccino()
    {
        Console.WriteLine("\nMaking Cappuccino...");
        if (HasEnough(1, 1, 0))
        {
            UseResources(1, 1, 0);
            Console.WriteLine("Cappuccino is ready! Enjoy!");

            Console.Write("Add sugar? (yes/no): ");
            string answer = Console.ReadLine();
            if (answer == "yes")
            {
                AddSugar();
            }
        }
    }

    static void Main()
    {
        Console.WriteLine("Welcome to the Coffee Machine!");

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1. Espresso");
            Console.WriteLine("2. Latte");
            Console.WriteLine("3. Cappuccino");
            Console.WriteLine("4. Add sugar");
            Console.WriteLine("5. Show resources");
            Console.WriteLine("6. Refill machine");
            Console.WriteLine("7. Exit");
            Console.Write("Your choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                MakeEspresso();
            }
            else if (choice == "2")
            {
                MakeLatte();
            }
            else if (choice == "3")
            {
                MakeCapuccino();
            }
            else if (choice == "4")
            {
                Console.WriteLine("\nAdding sugar...");
                AddSugar();
            }
            else if (choice == "5")
            {
                ShowResources();
            }
            else if (choice == "6")
            {
                Refill();
            }
            else if (choice == "7")
            {
                Console.WriteLine("Goodbye!");
                running = false;
            }
            else
            {
                Console.WriteLine("Unknown choice. Please enter a number from 1 to 7.");
            }
        }
    }
}
