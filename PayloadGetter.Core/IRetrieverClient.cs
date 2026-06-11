using PayloadGetter.Core.Models;

namespace PayloadGetter.Core;

public interface IRetrieverClient<T>
{
    Task<RetrievedResult<T>> FetchAsync(
        CancellationToken cancellationToken = default);
}