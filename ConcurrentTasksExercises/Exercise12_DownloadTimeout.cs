using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Exercise12
{
    class Program
    {
        static async Task Main()
        {
            Console.Write("Timeout (ms): ");
            int ms = int.Parse(Console.ReadLine());

            HttpClient client = new HttpClient();
            string url = "https://jsonplaceholder.typicode.com/photos";

            Task<string> download = client.GetStringAsync(url); // starts now, not awaited yet
            Task timeout = Task.Delay(ms);

            Task finished = await Task.WhenAny(download, timeout);

            if (finished == timeout)
            {
                Console.WriteLine($"Timeout! No answer in {ms} ms.");
            }
            else
            {
                await download;
                Console.WriteLine("Download finished in time.");
            }
        }
    }
}
