using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using WebApplication1.Models;
namespace WebApplication1.Services
{
    public class PokemonServices
    {
        private readonly HttpClient _httpClient;
        public PokemonServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<PokemonResponse> GetProductsAsync(int offset = 0, int limit = 20)
        {
            var response = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon?offset={offset}&limit={limit}");
            var pokemonResponse = JsonConvert.DeserializeObject<PokemonResponse>(response);
            return pokemonResponse ?? new PokemonResponse();
        }

        public async Task<Product> GetPokemonDetailAsync(int id)
        {
            var response = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon/{id}");
            var pokemonDetail = JsonConvert.DeserializeObject<Product>(response);
            return pokemonDetail ?? new Product();
        }
    }
}