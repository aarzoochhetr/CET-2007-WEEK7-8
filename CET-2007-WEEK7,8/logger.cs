
using System;
using System.IO;

public class Logger
{
    private static Logger instance;
    private static string logFile = "log.txt";

    private Logger()
    {
    }

    public static Logger GetInstance()
    {
        if (instance == null)
        {
            instance = new Logger();
        }

        return instance;
    }

    public void Log(string message)
    {
        string entry = "[LOG - " +
            DateTime.Now.ToString("HH:mm:ss") +
            "] " + message;

        Console.WriteLine(entry);

        File.AppendAllText(
            logFile,
            entry + Environment.NewLine
        );
    }
}
