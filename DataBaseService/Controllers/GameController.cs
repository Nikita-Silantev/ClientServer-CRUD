using DataBaseService.Models;
using DataBaseService.Models.Response;
using Microsoft.AspNetCore.Mvc;
using DataBaseService.Services;

namespace DataBaseService.Controllers;

[ApiController]
[Route("[controller]")]
public class GameController : ControllerBase
{
    private readonly GameService _gameService;

    public GameController(GameService gameService)
    {
        _gameService = gameService;
    }

    /// <summary>
    /// Вернуть все игры
    /// </summary>
    /// <returns></returns>
    [HttpGet(Name = "GetAllGames")]
    public async Task<ActionResult<Response<List<Game>>>> Get()
    {
        var games = await _gameService.GetAllGames();

        return Ok(new Response<List<Game>>
        {
            Message = "Successfully search games in database",
            Data = games
        });
    }

    /// <summary>
    /// Вернуть игру по ID
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<Response<Game>>> Get(int id)
    {
        var game = await _gameService.GetGameById(id);

        return Ok(new Response<Game>
        {
            Message = "Successfully search game by id",
            Data = game
        });
    }

    /// <summary>
    /// Создать игру на основе json от клиента
    /// </summary>
    /// <param name="game"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<Response<Game>>> Post(Game game)
    {
        var createdGame = await _gameService.CreateGame(game);

        return Ok(new Response<Game>
        {
            Message = "Successfully created game",
            Data = createdGame
        });
    }

    /// <summary>
    /// Удалить игру по Id от клиента
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<Game>>> Delete(int id)
    {
        await _gameService.DeleteGame(id);

        return Ok(new Response<Game>
        {
            Message = "Successfully deleted game",
            Data = null
        });
    }

    /// <summary>
    /// Обновление игры по id + новый набор значений от клиента
    /// </summary>
    /// <param name="id"></param>
    /// <param name="game"></param>
    /// <returns></returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<Response<Game>>> Put(int id, [FromBody] Game game)
    {
        var newGame = await _gameService.UpdateGame(game, id);

        return Ok(new Response<Game>
        {
            Message = "Successfully updated game",
            Data = newGame
        });
    }
}
