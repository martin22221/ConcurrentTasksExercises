using System;
using System.IO;
using System.Threading; // SemaphoreSlim
using System.Threading.Tasks;

namespace Exercise20
{
    class Program
    {
        static readonly SemaphoreSlim fileLock = new SemaphoreSlim(1, 1);
        const string LogFile = "log.txt";

        static async Task Main()
        {
            await File.WriteAllTextAsync(LogFile, "");

            await Task.WhenAll(
                WorkAsync(1),
                WorkAsync(2),
                WorkAsync(3),
                WorkAsync(4),
                WorkAsync(5));

            string[] lines = await File.ReadAllLinesAsync(LogFile);
            Console.WriteLine($"Lines in log: {lines.Length}");
        }

        static async Task WorkAsync(int id)
        {
            await Task.Delay(500); // the work itself - outside the lock

            await fileLock.WaitAsync();
            try
            {
                await File.AppendAllTextAsync(LogFile, $"Task {id} finished" + Environment.NewLine);
            }
            finally
            {
                fileLock.Release();
            }
        }
    }
}
