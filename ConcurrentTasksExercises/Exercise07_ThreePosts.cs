using System;
using System.Diagnostics; // Stopwatch
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Exercise07
{
    class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }

    class Program
    {
        static readonly HttpClient client = new HttpClient();

        static readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            Task<Post> first = GetPostAsync(1);
            Task<Post> second = GetPostAsync(2);
            Task<Post> third = GetPostAsync(3);

            Post[] posts = await Task.WhenAll(first, second, third);

            stopwatch.Stop();

            foreach (Post post in posts)
            {
                Console.WriteLine($"Post {post.Id}: {post.Title}");
            }

            Console.WriteLine($"Downloaded 3 posts in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }

        static async Task<Post> GetPostAsync(int id)
        {
            string json = await client.GetStringAsync($"https://jsonplaceholder.typicode.com/posts/{id}");
            return JsonSerializer.Deserialize<Post>(json, options);
        }
    }
}
