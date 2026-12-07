
using System;

public class Player : IComparable<Player>
{
    public int Id { get; set; }
    public string Username { get; set; }
    public int HighScore { get; set; }
    public double HoursPlayed { get; set; }
    public int GamesPlayed { get; set; }

    public Player()
    {
    }

    public Player(int id, string username)
    {
        Id = id;
        Username = username;
        HighScore = 0;
        HoursPlayed = 0;
        GamesPlayed = 0;
    }

    // Highest score comes first
    public int CompareTo(Player other)
    {
        if (other == null)
            return -1;

        return other.HighScore.CompareTo(this.HighScore);
    }

    public override string ToString()
    {
        return $"{Id,-6}{Username,-12}{HighScore,10}{HoursPlayed,10:F1}{GamesPlayed,8}";
    }
}
