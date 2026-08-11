using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reactive;
using Avalonia.ReactiveUI;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using System.Diagnostics;
using System.Threading.Tasks;
using ClientServer.Models;
using ClientServer.Services;

namespace ClientServer.ViewModels;

public class MainWindowVM : ViewModelBase
{
    public ReactiveCommand<Unit, Unit> CreateGameCommand { get; }
    public ReactiveCommand<Game, Unit> DeleteGameCommand { get; }
    public ReactiveCommand<Game, Unit> UpdateGameCommand { get; }
    private NetServiceHttp _netHttp = new NetServiceHttp();
    public ObservableCollection<Game> Games { get; set; } = new();
    [Reactive] public string Name { get; set; }
    [Reactive] public decimal Price { get; set; }
    [Reactive] public bool IsInstalled {get; set; }

    public MainWindowVM()
    {
        CreateGameCommand = ReactiveCommand.CreateFromTask(CreateGame);
        DeleteGameCommand = ReactiveCommand.CreateFromTask<Game>(DeleteGame);
        UpdateGameCommand = ReactiveCommand.CreateFromTask<Game>(UpdateGame);
        GetAllGames();
    }

    private async Task<List<Game>> GetAllGames()
    {
        List<Game> games = await  _netHttp.GetAllGames();
        Games.Clear();
        foreach (var game in games)
        {
            Games.Add(game);
        }
        return games;
    }

    private async Task CreateGame()
    {
        Game game = new();
        game.Name = Name;
        game.Price = Price;
        game.IsInstalled = IsInstalled;
        await  _netHttp.CreateGame(game);
        await GetAllGames();
        Name = "";
        Price = 0;
        IsInstalled = false;
    }
    
    private async Task DeleteGame(Game game)
    {
        await  _netHttp.DeleteGame(game.GameId);
        await GetAllGames();
    }

    private async Task UpdateGame(Game game)
    {
        await  _netHttp.UpdateGame(game.GameId, game);
        await GetAllGames();
    }
}