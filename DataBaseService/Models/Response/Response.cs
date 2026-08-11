namespace DataBaseService.Models.Response;

public class Response<T>
{
    public string Message { get; set; } = string.Empty;
    public T Data { get; set; }
}