using System;
using System.IO;
using System.Threading.Tasks;

namespace Exercise08
{
    class Program
    {
        static async Task Main()
        {
            Task mondayWrite = File.WriteAllTextAsync("monday.txt", "Math, Programming");
            Task tuesdayWrite = File.WriteAllTextAsync("tuesday.txt", "English, History");
            Task wednesdayWrite = File.WriteAllTextAsync("wednesday.txt", "PE, Physics");

            await Task.WhenAll(mondayWrite, tuesdayWrite, wednesdayWrite);
            Console.WriteLine("3 files saved.");

            Task<string> mondayRead = File.ReadAllTextAsync("monday.txt");
            Task<string> tuesdayRead = File.ReadAllTextAsync("tuesday.txt");
            Task<string> wednesdayRead = File.ReadAllTextAsync("wednesday.txt");

            string[] days = await Task.WhenAll(mondayRead, tuesdayRead, wednesdayRead);

            Console.WriteLine($"Monday: {days[0]}");
            Console.WriteLine($"Tuesday: {days[1]}");
            Console.WriteLine($"Wednesday: {days[2]}");
        }
    }
}
