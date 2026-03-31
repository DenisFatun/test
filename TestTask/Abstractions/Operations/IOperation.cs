namespace TestTask.Abstractions.Operations
{
    public interface IOperation <TResponse, TRequest>
    {
        Task<TResponse> ExecuteAsync(TRequest request);
    }
}
