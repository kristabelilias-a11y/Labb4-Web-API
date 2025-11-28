
// Kommentarerna är mestadels för min egen skull att notera och minnas vad allt innebär
using System.Text.Json;
using Web_API;

class Program
{
    static async Task Main(string[] args)
    {
        using var client = new HttpClient();

        client.DefaultRequestHeaders.UserAgent.ParseAdd("dotnet-console-app");     // Github kräver att vi skickar med en User-Agent-header
            
        var url = "https://api.github.com/orgs/dotnet/repos";

        try
        {
            HttpResponseMessage response = await client.GetAsync(url);   //Skickar en HTTP GET-förfrågan, await väntar resultat utan att blockera tråden

            response.EnsureSuccessStatusCode();     // Säkerställ att statuskoden är 200-299

            string json = await response.Content.ReadAsStringAsync();   //Läs innehållet som en som en sträng

            var options = new JsonSerializerOptions     // Skapa inställning för deserialisering 
            {
                PropertyNameCaseInsensitive = true,
            };

            List<GitHubRepo> repos = JsonSerializer.Deserialize<List<GitHubRepo>>(json, options);   // 7. Deserialisera JSON-strängen till en lista av GitHubRepo-objekt

            if (repos != null)
            {
                foreach (var repo in repos)
                {
                    Console.WriteLine($"Name: {repo.Name}");
                    Console.WriteLine($"Description:{repo.Description}");
                    Console.WriteLine($"HTML URL: {repo.HtmlUrl}");
                    Console.WriteLine($"Homepage: {repo.Homepage}");
                    Console.WriteLine($"Watchers: {repo.Watchers}");
                    Console.WriteLine($"Pushed at: {repo.PushedAt:yyyy-MM-dd HH:mm}");
                    Console.WriteLine();
                }
            }

            else
            {
                Console.WriteLine("Inga repo kunde deserialiseras");
            }

        }
        
        catch ( Exception ex ) 
        { 
            Console.WriteLine("Ett fel inträffade"); 
            Console.WriteLine(ex.Message); 
        }
    }
}