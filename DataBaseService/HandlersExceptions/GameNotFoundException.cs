namespace DataBaseService.HandlersExceptions;

public class GameNotFoundException : Exception
{
    public GameNotFoundException(string message) : base(message)
    {
    }
}