using System;

namespace LoggerExample
{
    // Static Logger class
    public static class Logger
    {
        // Static method for logging messages
        public static void LogMessage(string message)
        {
            Console.WriteLine($"[{DateTime.Now}] {message}");
        }
    }

    // Simple console application to demonstrate Logger usage
    class Program
    {
        static void Main(string[] args)
        {
            Logger.LogMessage("Application started.");
            Logger.LogMessage("Performing some task...");
            Logger.LogMessage("Task completed successfully.");
            Logger.LogMessage("Application ended.");
        }
    }
}
