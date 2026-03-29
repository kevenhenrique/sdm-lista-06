using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("Digite o nome do Pokémon: ");
        string nome = Console.ReadLine()?.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome inválido.");
            return;
        }

        string url = $"https://pokeapi.co/api/v2/pokemon/{nome}";

        using HttpClient client = new HttpClient();

        try
        {
            HttpResponseMessage response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Pokémon não encontrado.");
                return;
            }

            string json = await response.Content.ReadAsStringAsync();

            // Configuração correta do JSON
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            Pokemon pokemon = JsonSerializer.Deserialize<Pokemon>(json, options);

            if (pokemon == null)
            {
                Console.WriteLine("Erro ao processar os dados.");
                return;
            }

            Console.WriteLine("\n=== Dados do Pokémon ===");
            Console.WriteLine($"Id: {pokemon.Id}");
            Console.WriteLine($"Nome: {pokemon.Name}");
            Console.WriteLine($"Altura: {pokemon.Height}");
            Console.WriteLine($"Peso: {pokemon.Weight}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
    }
}

// Classe mapeada corretamente
public class Pokemon
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("weight")]
    public int Weight { get; set; }
}