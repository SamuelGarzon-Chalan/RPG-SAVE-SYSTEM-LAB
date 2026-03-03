using System;
using System.IO;
using System.Text.Json;

namespace RPG_SAVE_SYSTEM_LAB;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("RPG Save System");
        Console.WriteLine("1 - New Player");
        Console.WriteLine("2 - Load Player");
        Console.Write("Choice: ");
        var choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.Write("Enter player name: ");
            var name = Console.ReadLine() ?? string.Empty;
            var player = new Player(name);
            player.AddItem(new Item("Sword", 1));
            player.AddItem(new Item("Potion", 3));
            SaveManager.Save(player);
            Console.WriteLine($"Player '{name}' saved.");
        }
        else if (choice == "2")
        {
            Console.Write("Enter save file name (e.g. PlayerName.json): ");
            var file = Console.ReadLine() ?? string.Empty;
            var loaded = SaveManager.Load<Player>(file);
            if (loaded == null)
            {
                Console.WriteLine("Save file not found or could not be loaded.");
                return;
            }

            DisplayPlayer(loaded);

            Console.WriteLine("Demonstrating actions: TakeDamage(20) and LevelUp()");
            loaded.TakeDamage(20);
            loaded.LevelUp();
            SaveManager.Save(loaded);
            Console.WriteLine("Player updated and saved.");
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }

    private static void DisplayPlayer(Player player)
    {
        Console.WriteLine($"Name: {player.Name}");
        Console.WriteLine($"Level: {player.Level}");
        Console.WriteLine($"Health: {player.Health}");
        Console.WriteLine("Inventory:");
        foreach (var item in player.Inventory)
        {
            Console.WriteLine($" - {item}");
        }
    }
}
