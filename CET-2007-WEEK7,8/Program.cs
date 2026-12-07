
using System;
using System.Collections.Generic;

/*
Reflection Questions:

1. GetTopScores() and GetMostActive() sort a copy so the original
   player list remains sorted by Id for binary search.

2. FindById() uses binary search because the list is sorted by Id.
   FindByUsername() uses linear search because the list is not sorted by username.

3. DuplicatePlayerException provides a specific error for duplicate
   player IDs instead of using a general exception.

4. Logger uses the Singleton design pattern. It ensures that all
   parts of the program share one logger instance.

5. If the program crashes before saving, recent changes may be lost.
   Auto-saving after important operations would prevent this problem.
*/

public class Program
{
    static void Main(string[] args)
    {
        Logger.GetInstance().Log("Program started.");

        PlayerRepository repository =
            new PlayerRepository("players.json");

        PlayerManager manager =
            new PlayerManager(repository);

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("===== Phewa Games Player Stats Manager =====");
            Console.WriteLine("1. View all players");
            Console.WriteLine("2. Add a player");
            Console.WriteLine("3. Record a game session");
            Console.WriteLine("4. Find a player by username");
            Console.WriteLine("5. Find a player by Id");
            Console.WriteLine("6. Top 3 high scores");
            Console.WriteLine("7. Top 3 most active players");
            Console.WriteLine("8. Export report to report.txt");
            Console.WriteLine("0. Save and exit");

            int choice = ConsoleInput.ReadInt("Choose an option: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        ShowPlayers(
                            "All players (sorted by Id)",
                            manager.GetAllPlayers()
                        );
                        break;

                    case 2:
                        int newId =
                            ConsoleInput.ReadInt("New player Id: ");

                        string username =
                            ConsoleInput.ReadText("Username: ");

                        manager.AddPlayer(newId, username);

                        Console.WriteLine("Player added.");
                        break;

                    case 3:
                        int playerId =
                            ConsoleInput.ReadInt("Player Id: ");

                        int score =
                            ConsoleInput.ReadInt("Score this game: ");

                        double hours =
                            ConsoleInput.ReadDouble("Hours played: ");

                        if (manager.RecordSession(playerId, score, hours))
                        {
                            Console.WriteLine("Session recorded.");
                        }
                        else
                        {
                            Console.WriteLine(
                                "No player with Id " + playerId + "."
                            );
                        }
                        break;

                    case 4:
                        string searchName =
                            ConsoleInput.ReadText("Username to find: ");

                        Player foundByName =
                            manager.FindByUsername(searchName);

                        if (foundByName != null)
                        {
                            ShowSinglePlayer("Search result", foundByName);
                        }
                        else
                        {
                            Console.WriteLine("Player not found.");
                        }
                        break;

                    case 5:
                        int searchId =
                            ConsoleInput.ReadInt("Player Id to find: ");

                        Player foundById =
                            manager.FindById(searchId);

                        if (foundById != null)
                        {
                            ShowSinglePlayer("Search result", foundById);
                        }
                        else
                        {
                            Console.WriteLine("Player not found.");
                        }
                        break;

                    case 6:
                        ShowPlayers(
                            "Top 3 high scores",
                            manager.GetTopScores()
                        );
                        break;

                    case 7:
                        ShowPlayers(
                            "Top 3 most active players",
                            manager.GetMostActive()
                        );
                        break;

                    case 8:
                        manager.ExportReport();
                        break;

                    case 0:
                        manager.Save();

                        Console.WriteLine("Data saved. Goodbye.");

                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid menu option.");
                        break;
                }
            }
            catch (DuplicatePlayerException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    static void ShowPlayers(
        string title,
        List<Player> players)
    {
        Console.WriteLine();
        Console.WriteLine("=== " + title + " ===");

        Console.WriteLine(
            $"{"Id",-6}{"Username",-12}{"HighScore",10}{"Hours",10}{"Games",8}"
        );

        foreach (Player p in players)
        {
            Console.WriteLine(p);
        }
    }

    static void ShowSinglePlayer(
        string title,
        Player player)
    {
        Console.WriteLine();
        Console.WriteLine("=== " + title + " ===");

        Console.WriteLine(
            $"{"Id",-6}{"Username",-12}{"HighScore",10}{"Hours",10}{"Games",8}"
        );

        Console.WriteLine(player);
    }
}
