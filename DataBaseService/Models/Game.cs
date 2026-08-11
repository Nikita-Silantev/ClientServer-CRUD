namespace DataBaseService.Models;

public class Game
{
    public int GameId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public bool IsInstalled { get; set; }
}