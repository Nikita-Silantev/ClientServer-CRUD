namespace DataBaseService.HandlersExceptions;

public class InvalidGameException : Exception
{
    public InvalidGameException(string message) : base(message)
    {
    }
}