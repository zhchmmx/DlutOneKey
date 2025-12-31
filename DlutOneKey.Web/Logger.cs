using System;
using System.IO;

namespace DlutOneKey
{
    public static class Logger
    {
        private static readonly string FilePath;

        static Logger()
        {
            string logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            Directory.CreateDirectory(logDir);
            FilePath = Path.Combine(logDir, $"log_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        }

        public static void Log(string message)
        {
            Console.WriteLine(message);
            try
            {
                File.AppendAllText(FilePath, message + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write to log file: {ex.Message}");
            }
        }

        public static void Log(Exception ex)
        {
            string message = ex.ToString();
            Console.WriteLine(message);
            try
            {
                File.AppendAllText(FilePath, message + Environment.NewLine);
            }
            catch (Exception logEx)
            {
                Console.WriteLine($"Failed to write to log file: {logEx.Message}");
            }
        }
    }
}