using Npgsql;
using DataBaseService.Models;

namespace DataBaseService.Repositories;

public class GameRepository
{
    private readonly IConfiguration _configuration;

    public GameRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private NpgsqlConnection CreateConnection()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");

        return new NpgsqlConnection(connectionString);
    }

    /// <summary>
    /// вернуть все игры
    /// </summary>
    /// <returns></returns>
    public async Task<List<Game>> GetAllGames()
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
                           SELECT id, name, price, isinstalled
                           FROM game
                           """;

        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var games = new List<Game>();

        while (await reader.ReadAsync())
        {
            var game = new Game
            {
                GameId = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Price = reader.GetDecimal(reader.GetOrdinal("price")),
                IsInstalled = reader.GetBoolean(reader.GetOrdinal("isinstalled"))
            };

            games.Add(game);
        }

        return games;
    }

    /// <summary>
    /// вернут игру по Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Game?> GetGameById(int id)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
                           SELECT id, name, price, isinstalled
                           FROM game
                           WHERE id = @id
                           """;

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new Game
        {
            GameId = reader.GetInt32(reader.GetOrdinal("id")),
            Name = reader.GetString(reader.GetOrdinal("name")),
            Price = reader.GetDecimal(reader.GetOrdinal("price")),
            IsInstalled = reader.GetBoolean(reader.GetOrdinal("isinstalled"))
        };
    }

    /// <summary>
    /// создание игры, не принимает id а делает свой в БД
    /// </summary>
    /// <param name="game"></param>
    /// <returns></returns>
    public async Task<Game> CreateGame(Game game)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
                           INSERT INTO game (name, price, isinstalled)
                           VALUES (@name, @price, @isinstalled)
                           RETURNING id, name, price, isinstalled
                           """;

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("name", game.Name);
        command.Parameters.AddWithValue("price", game.Price);
        command.Parameters.AddWithValue("isinstalled", game.IsInstalled);

        await using var reader = await command.ExecuteReaderAsync();

        await reader.ReadAsync();

        return new Game
        {
            GameId = reader.GetInt32(reader.GetOrdinal("id")),
            Name = reader.GetString(reader.GetOrdinal("name")),
            Price = reader.GetDecimal(reader.GetOrdinal("price")),
            IsInstalled = reader.GetBoolean(reader.GetOrdinal("isinstalled"))
        };
    }

    /// <summary>
    /// Удалить игру по Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<int> DeleteGame(int id)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
                           DELETE FROM game
                           WHERE id = @id
                           """;

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        return await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Обновление записи в БД по Id от клиента + новый полный стек параметров ( все новые значения должны быть, меняем все)
    /// </summary>
    /// <param name="game"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Game?> UpdateGame(Game game, int id)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
                           UPDATE game
                           SET name = @name,
                               price = @price,
                               isinstalled = @isinstalled
                           WHERE id = @id
                           """;

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);
        command.Parameters.AddWithValue("name", game.Name);
        command.Parameters.AddWithValue("price", game.Price);
        command.Parameters.AddWithValue("isinstalled", game.IsInstalled);

        var affectedRows = await command.ExecuteNonQueryAsync();

        if (affectedRows == 0)
        {
            return null;
        }

        return new Game
        {
            GameId = id,
            Name = game.Name,
            Price = game.Price,
            IsInstalled = game.IsInstalled
        };
    }
}