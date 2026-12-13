using IKP.Client.Api.Models.Requests.Query;
using IKP.Client.Api.Models.Responses.Query;

namespace IKP.Client.Api.Services;

/// <summary>
/// The universal query and mutation operations of the server.
/// </summary>
public sealed class UniversalQueryApi(ApiClient client)
{
    /// <summary>
    /// Reads one page of a resource.
    /// </summary>
    /// <typeparam name="TItem">Type of the items of the page.</typeparam>
    /// <param name="path">The path of the query, for example <c>api/hr/employees/query</c>.</param>
    /// <param name="request">The request of the query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page of the results.</returns>
    public Task<PagedResponse<TItem>> QueryAsync<TItem>(string path, UniversalQueryRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<UniversalQueryRequest, PagedResponse<TItem>>(path, request, cancellationToken);
}
