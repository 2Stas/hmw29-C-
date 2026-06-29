using System.Text.Json;

namespace DuckDuckGoSearchApp
{
    public class RelatedTopic
    {
        public string Text { get; set; }
        public string FirstURL { get; set; }
    }

    public class Response
    {
        public RelatedTopic[] RelatedTopics { get; set; }
    }

    class Program
    {
        private static HttpClient client = new HttpClient();

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Searching App DuckDuckGo ===");

            while (true)
            {
                Console.Write("\nEnter text for searching(or 'exit' to stop): ");
                string searchQuery = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(searchQuery))
                {
                    Console.WriteLine("Searching input can't be empty.");
                    continue;
                }

                if (searchQuery.Trim().ToLower() == "exit")
                {
                    break;
                }

                await PerformSearchAsync(searchQuery);
            }
        }

        private static async Task PerformSearchAsync(string query)
        {
            string url = $"https://api.duckduckgo.com/?q={Uri.EscapeDataString(query)}&format=json";

            try
            {
                Console.WriteLine("Loading results...");

                client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

                string jsonResponse = await client.GetStringAsync(url);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                Response responseObj = JsonSerializer.Deserialize<Response>(jsonResponse, options);

                if (responseObj != null && responseObj.RelatedTopics != null && responseObj.RelatedTopics.Length > 0)
                {
                    Console.WriteLine($"\nResult found: {responseObj.RelatedTopics.Length}");
                    Console.WriteLine(new string('-', 50));

                    int counter = 1;
                    foreach (var topic in responseObj.RelatedTopics)
                    {
                        if (!string.IsNullOrEmpty(topic.Text) && !string.IsNullOrEmpty(topic.FirstURL))
                        {
                            Console.WriteLine($"{counter}. {topic.Text}");
                            Console.WriteLine($"   URL: {topic.FirstURL}");
                            Console.WriteLine();
                            counter++;
                        }
                    }

                    if (counter == 1)
                    {
                        Console.WriteLine("Missing main topics in RelatedTopics for this search (try another word like 'cats' or 'C#').");
                    }
                }
                else
                {
                    Console.WriteLine("We didn't found anything.");
                }
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"Network error while executing the request: {httpEx.Message}");
            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"Data processing error (JSON): {jsonEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}