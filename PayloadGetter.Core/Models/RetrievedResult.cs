namespace PayloadGetter.Core.Models;

public class RetrievedResult<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? ErrorMessage { get; init; }
    public DateTime RetrievedAt { get; init; }
    public string TestMetadata {get; init;} ="";
}