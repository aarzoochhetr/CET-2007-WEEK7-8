
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class PlayerStore
{
    private string filePath;

    public PlayerStore(string filePath)
    {
        this.filePath = filePath;
    }

    public void Save(List<Player> players)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(players, options);

        File.WriteAllText(filePath, json);

        Logger.GetInstance().Log(
            "Saved " + players.Count +
            " players to " + filePath
        );
    }

    public List<Player> Load()
    {
        try
        {
            string json = File.ReadAllText(filePath);

            List<Player> players =
                JsonSerializer.Deserialize<List<Player>>(json);

            if (players == null)
            {
                players = new List<Player>();
            }

            Logger.GetInstance().Log(
                "Loaded " + players.Count +
                " players from " + filePath
            );

            return players;
        }
        catch (FileNotFoundException)
        {
            Logger.GetInstance().Log(
                "players.json not found. Creating an empty file."
            );

            File.WriteAllText(filePath, "[]");

            return new List<Player>();
        }
        catch (JsonException ex)
        {
            Logger.GetInstance().Log(
                "Malformed JSON: " + ex.Message
            );

            return new List<Player>();
        }
    }
}
