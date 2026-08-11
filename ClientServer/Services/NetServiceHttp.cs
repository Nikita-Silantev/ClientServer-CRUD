using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ClientServer.Models;
using ClientServer.Models.Response;

namespace ClientServer.Services;

public class NetServiceHttp
{
    public async Task<List<Game>> GetAllGames()
    {
        var client = new HttpClient();
        var response = await client.GetFromJsonAsync<Response<List<Game>>>("http://localhost:5184/Game");
        return response.Data;

    }

    public async Task<Game> CreateGame(Game game)
    {
        var client = new HttpClient();
        var response = await client.PostAsJsonAsync("http://localhost:5184/Game", game);
        response.EnsureSuccessStatusCode();
        
        var result = await response.Content.ReadFromJsonAsync<Response<Game>>();
        return result.Data;
    }

    public async Task DeleteGame(int id)
    {
        var client = new HttpClient();
        var response = await client.DeleteAsync($"http://localhost:5184/Game/{id}");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Response<Game>>();
    }

    public async Task UpdateGame(int id, Game game)
    {
        var client = new HttpClient();
        var response = await client.PutAsJsonAsync("http://localhost:5184/Game/" + game.GameId,  game);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Response<Game>>();
        
    }
    
}