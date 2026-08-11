using DataBaseService.Models;
using DataBaseService.Repositories;
using DataBaseService.HandlersExceptions;

namespace DataBaseService.Services;

public class GameService
{
    private readonly GameRepository _gameRepository;

    public GameService(GameRepository gameRepository)
    {
        _gameRepository = gameRepository;
    }

    /// <summary>
    /// Вернуть все игры
    /// </summary>
    /// <returns></returns>
    public async Task<List<Game>> GetAllGames()
    {
        return await _gameRepository.GetAllGames();
    }

    /// <summary>
    /// Вернуть игру по Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Game> GetGameById(int id)
    {
        var game = await _gameRepository.GetGameById(id);

        if (game == null)
        {
            throw new GameNotFoundException(
                $"Game with id: {id} was not found"
            );
        }

        return game;
    }

    /// <summary>
    /// Создать игру по получаемому json от клиента
    /// </summary>
    /// <param name="game"></param>
    /// <returns></returns>
    public async Task<Game> CreateGame(Game game)
    {
        if (game.Price < 0)
        {
            throw new InvalidGameException(
                "Price cannot be less than zero."
            );
        }

        return await _gameRepository.CreateGame(game);
    }

    /// <summary>
    /// Удалить игру по Id от клиента
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task DeleteGame(int id)
    {
        var deleted = await _gameRepository.DeleteGame(id);

        if (deleted == 0)
        {
            throw new GameNotFoundException(
                $"Game with id: {id} was not found"
            );
        }
    }

    /// <summary>
    /// Обновить игру по Id от клиента + все новые значения
    /// </summary>
    /// <param name="game"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Game> UpdateGame(Game game, int id)
    {
        if (game.Price < 0)
        {
            throw new InvalidGameException(
                "Price cannot be less than zero."
            );
        }

        var updatedGame = await _gameRepository.UpdateGame(game, id);

        if (updatedGame == null)
        {
            throw new GameNotFoundException(
                $"Game with id: {id} was not found"
            );
        }

        return updatedGame;
    }
}