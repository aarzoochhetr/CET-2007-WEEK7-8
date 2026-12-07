
using System;
using System.Collections.Generic;
using System.IO;

public class PlayerManager
{
    private List<Player> players;
    private PlayerRepository repository;

    public PlayerManager(PlayerRepository repository)
    {
        this.repository = repository;
        players = repository.Load();

        if (players.Count == 0)
        {
            Logger.GetInstance().Log(
                "No players found. Adding 6 starter players."
            );

            players.Add(new Player(101, "Sita"));
            players.Add(new Player(102, "Maya"));
            players.Add(new Player(103, "Priya"));
            players.Add(new Player(104, "Aarav"));
            players.Add(new Player(105, "Anisha"));
            players.Add(new Player(106, "Kiran"));

            players[0].HighScore = 3100;
            players[0].HoursPlayed = 20.5;
            players[0].GamesPlayed = 45;

            players[1].HighScore = 2875;
            players[1].HoursPlayed = 31.0;
            players[1].GamesPlayed = 60;

            players[2].HighScore = 1540;
            players[2].HoursPlayed = 8.5;
            players[2].GamesPlayed = 15;

            players[3].HighScore = 2450;
            players[3].HoursPlayed = 12.0;
            players[3].GamesPlayed = 30;

            players[4].HighScore = 3005;
            players[4].HoursPlayed = 26.5;
            players[4].GamesPlayed = 52;

            players[5].HighScore = 2690;
            players[5].HoursPlayed = 40.0;
            players[5].GamesPlayed = 70;

            SortById();
            repository.Save(players);
        }

        SortById();
    }

    public List<Player> GetAllPlayers()
    {
        return players;
    }

    private void SortById()
    {
        players.Sort((a, b) => a.Id.CompareTo(b.Id));
    }

    public Player FindById(int id)
    {
        int left = 0;
        int right = players.Count - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (players[mid].Id == id)
                return players[mid];

            if (players[mid].Id < id)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return null;
    }

    public void AddPlayer(int id, string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.");

        if (FindById(id) != null)
            throw new DuplicatePlayerException(id);

        players.Add(new Player(id, username.Trim()));

        SortById();

        Logger.GetInstance().Log(
            "Added player " + username.Trim() + " (Id " + id + ")."
        );
    }

    public bool RecordSession(int id, int score, double hours)
    {
        if (score < 0 || hours <= 0)
        {
            throw new ArgumentException(
                "Score must be 0 or more and hours must be more than 0."
            );
        }

        Player player = FindById(id);

        if (player == null)
            return false;

        player.HoursPlayed += hours;
        player.GamesPlayed++;

        if (score > player.HighScore)
        {
            player.HighScore = score;

            Logger.GetInstance().Log(
                "New high score for " + player.Username + ": " + score
            );
        }

        Logger.GetInstance().Log(
            "Recorded session for " + player.Username +
            ": score " + score + ", " + hours + " hours."
        );

        return true;
    }

    public Player FindByUsername(string username)
    {
        for (int i = 0; i < players.Count; i++)
        {
            if (players[i].Username.Equals(
                username,
                StringComparison.OrdinalIgnoreCase))
            {
                return players[i];
            }
        }

        return null;
    }

    public List<Player> GetTopScores()
    {
        List<Player> copy = new List<Player>(players);

        copy.Sort();

        int count = Math.Min(3, copy.Count);

        return copy.GetRange(0, count);
    }

    public List<Player> GetMostActive()
    {
        List<Player> copy = new List<Player>(players);

        for (int i = 0; i < copy.Count - 1; i++)
        {
            for (int j = 0; j < copy.Count - i - 1; j++)
            {
                if (copy[j].HoursPlayed < copy[j + 1].HoursPlayed)
                {
                    Player temp = copy[j];
                    copy[j] = copy[j + 1];
                    copy[j + 1] = temp;
                }
            }
        }

        int count = Math.Min(3, copy.Count);

        return copy.GetRange(0, count);
    }

    public void ExportReport()
    {
        try
        {
            List<string> lines = new List<string>();

            lines.Add("Phewa Games - Player Report");
            lines.Add("Created: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            lines.Add("Total players: " + players.Count);
            lines.Add("");
            lines.Add("Top 3 high scores:");

            foreach (Player p in GetTopScores())
            {
                lines.Add(p.Username + " - " + p.HighScore);
            }

            lines.Add("");
            lines.Add("Top 3 most active players:");

            foreach (Player p in GetMostActive())
            {
                lines.Add(
                    p.Username + " - " +
                    p.HoursPlayed.ToString("F1") + " hours"
                );
            }

            File.WriteAllLines("report.txt", lines);

            Logger.GetInstance().Log(
                "Report exported to report.txt"
            );
        }
        catch (IOException ex)
        {
            Console.WriteLine("Could not export report: " + ex.Message);
        }
    }

    public void Save()
    {
        repository.Save(players);
    }
}
