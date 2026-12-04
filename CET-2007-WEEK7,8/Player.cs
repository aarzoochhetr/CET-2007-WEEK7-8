
using System;

public class Player : IComparable<Player>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Score { get; set; }
    public int Level { get; set; }

    public Player()
    {
    }

    public Player(int id, string name, int score, int level)
    {
        Id = id;
        Name = name;
        Score = score;
        Level = level;
    }

    // Highest score comes first
    public int CompareTo(Player other)
    {
        if (other == null)
            return -1;

        return other.Score.CompareTo(this.Score);
    }

    public override string ToString()
    {
        return $"{Id,-6}{Name,-10}{Score,7}{Level,7}";
    }
}
