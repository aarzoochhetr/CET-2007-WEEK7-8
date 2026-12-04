
using System;
using System.Collections.Generic;

public class Program
{
    static void Main(string[] args)
    {
        // Exercise 1: Singleton Logger
        Logger.GetInstance().Log("Program started.");

        // Exercise 2: Load players from JSON
        PlayerStore store = new PlayerStore("players.json");

        List<Player> players = store.Load();

        if (players.Count == 0)
        {
            Logger.GetInstance().Log(
                "No players found. Adding 8 starter players."
            );

            players = SeedPlayers();

            store.Save(players);
        }

        ShowPlayers("All players (file order)", players);

        // Exercise 3: Linear search by name
        Console.Write("\nEnter a player name to find: ");

        string name = Console.ReadLine();

        int checks;

        int index = LinearSearchByName(
            players,
            name,
            out checks
        );

        if (index != -1)
        {
            Console.WriteLine(
                "Found " + players[index].Name +
                " at index " + index +
                " after " + checks + " checks."
            );
        }
        else
        {
            Console.WriteLine(
                name + " not found after " +
                checks + " checks."
            );
        }

        Logger.GetInstance().Log(
            "Linear search for '" + name +
            "': " + checks + " checks."
        );

        // Exercise 4: Bubble sort by Id
        BubbleSortById(players);

        ShowPlayers("Players sorted by Id", players);

        // Binary search by Id
        int id = ReadInt("\nEnter a player Id to find: ");

        index = BinarySearchById(
            players,
            id,
            out checks
        );

        if (index != -1)
        {
            Console.WriteLine(
                "Found " + players[index].Name +
                " (Id " + id + ") at index " +
                index + " after " + checks + " checks."
            );
        }
        else
        {
            Console.WriteLine(
                "Id " + id + " not found after " +
                checks + " checks."
            );
        }

        Logger.GetInstance().Log(
            "Binary search for Id " + id +
            ": " + checks + " checks."
        );

        // Exercise 5: Leaderboard
        players.Sort();

        ShowPlayers(
            "Leaderboard (highest score first)",
            players
        );

        List<Player> top3 = players.GetRange(
            0,
            Math.Min(3, players.Count)
        );

        PlayerStore leaderboardStore =
            new PlayerStore("leaderboard.json");

        leaderboardStore.Save(top3);

        Logger.GetInstance().Log("Program finished.");
    }

    // Exercise 2: Starter players
    static List<Player> SeedPlayers()
    {
        List<Player> players = new List<Player>();

        players.Add(new Player(104, "Aarav", 2450, 12));
        players.Add(new Player(101, "Sita", 3100, 15));
        players.Add(new Player(108, "Bikash", 1980, 9));
        players.Add(new Player(102, "Maya", 2875, 14));
        players.Add(new Player(107, "Rohan", 3320, 16));
        players.Add(new Player(103, "Priya", 1540, 7));
        players.Add(new Player(106, "Kiran", 2690, 13));
        players.Add(new Player(105, "Anisha", 3005, 15));

        return players;
    }

    // Display players
    static void ShowPlayers(
        string title,
        List<Player> players)
    {
        Console.WriteLine();

        Console.WriteLine("=== " + title + " ===");

        Console.WriteLine(
            $"{"Id",-6}{"Name",-10}{"Score",7}{"Level",7}"
        );

        foreach (Player p in players)
        {
            Console.WriteLine(p);
        }
    }

    // Exercise 3: Linear search by name
    static int LinearSearchByName(
        List<Player> players,
        string name,
        out int checks)
    {
        checks = 0;

        for (int i = 0; i < players.Count; i++)
        {
            checks++;

            if (players[i].Name.Equals(
                name,
                StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    // Exercise 4: Bubble sort by Id
    static void BubbleSortById(List<Player> players)
    {
        for (int i = 0; i < players.Count - 1; i++)
        {
            for (int j = 0; j < players.Count - i - 1; j++)
            {
                if (players[j].Id > players[j + 1].Id)
                {
                    Player temp = players[j];

                    players[j] = players[j + 1];

                    players[j + 1] = temp;
                }
            }
        }
    }

    // Exercise 4: Binary search by Id
    static int BinarySearchById(
        List<Player> players,
        int id,
        out int checks)
    {
        checks = 0;

        int left = 0;

        int right = players.Count - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            checks++;

            if (players[mid].Id == id)
            {
                return mid;
            }
            else if (players[mid].Id < id)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return -1;
    }

    // Read a valid integer
    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            try
            {
                return Convert.ToInt32(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine(
                    "Please enter a whole number, for example 106."
                );
            }
        }
    }
}
