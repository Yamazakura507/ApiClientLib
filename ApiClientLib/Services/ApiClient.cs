using IKP.Client.Api.Exceptions;
using IKP.Client.Api.Interfaces;
using IKP.Client.Api.Models;
using IKP.Client.Api.Models.Requests;
using IKP.Client.Api.Models.Responses;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace IKP.Client.Api.Services;

/// <summary>
/// The single entry point to the server of the application.
/// </summary>
/// <remarks>
/// The client adds the access token, refreshes it once when the server reports that it expired and
/// turns the errors of the server into <see cref="ApiException"/>.
/// </remarks>
public sealed class ApiClient(HttpClient httpClient, IApiTokenStore tokenStore, ApiClientOptions options)
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly SemaphoreSlim refreshLock = new(1, 1);

    /// <summary>
    /// Gets the options of the client.
    /// </summary>
    public ApiClientOptions Options { get; } = options;

    /// <summary>
    /// Stores the tokens of the signed-in user.
    /// </summary>
    /// <param name="accessToken">The access token.</param>
    /// <param name="refreshToken">The refresh token.</param>
    [Obsolete("Use SaveTokensAsync to avoid blocking asynchronous token stores.")]
    public void SaveTokens(string accessToken, string refreshToken) => tokenStore.Save(accessToken, refreshToken);

    /// <summary>
    /// Stores the tokens of the signed-in user asynchronously.
    /// </summary>
    public Task SaveTokensAsync(string accessToken, string refreshToken, CancellationToken cancellationToken = default) =>
        tokenStore.SaveAsync(accessToken, refreshToken, cancellationToken);

    /// <summary>
    /// Removes the tokens of the signed-in user.
    /// </summary>
    [Obsolete("Use ClearTokensAsync to avoid blocking asynchronous token stores.")]
    public void ClearTokens() => tokenStore.Clear();

    /// <summary>
    /// Removes the tokens of the signed-in user asynchronously.
    /// </summary>
    public Task ClearTokensAsync(CancellationToken cancellationToken = default) =>
        tokenStore.ClearAsync(cancellationToken);

    /// <summary>
    /// Sends a GET request and reads the answer.
    /// </summary>
    /// <typeparam name="TResponse">Type of the answer.</typeparam>
    /// <param name="path">The path of the resource, for example <c>api/auth/me</c>.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deserialized answer.</returns>
    public async Task<TResponse> GetAsync<TResponse>(string path, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = 
            await SendAsync(() => new HttpRequestMessage(HttpMethod.Get, BuildUri(path)), cancellationToken).ConfigureAwait(false);

        return await ReadAsync<TResponse>(response, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a POST request with a JSON body and reads the answer.
    /// </summary>
    /// <typeparam name="TRequest">Type of the request.</typeparam>
    /// <typeparam name="TResponse">Type of the answer.</typeparam>
    /// <param name="path">The path of the resource.</param>
    /// <param name="body">The body of the request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deserialized answer.</returns>
    public async Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(
            () => new HttpRequestMessage(HttpMethod.Post, BuildUri(path)) { Content = JsonContent.Create(body, options: SerializerOptions) },
            cancellationToken).ConfigureAwait(false);

        return await ReadAsync<TResponse>(response, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a POST request without a body.
    /// </summary>
    /// <param name="path">The path of the resource.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task PostAsync(string path, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = 
            await SendAsync(() => new HttpRequestMessage(HttpMethod.Post, BuildUri(path)), cancellationToken).ConfigureAwait(false);

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a PUT request with a JSON body and reads the answer.
    /// </summary>
    /// <typeparam name="TRequest">Type of the request.</typeparam>
    /// <typeparam name="TResponse">Type of the answer.</typeparam>
    /// <param name="path">The path of the resource.</param>
    /// <param name="body">The body of the request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deserialized answer.</returns>
    public async Task<TResponse> PutAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(
            () => new HttpRequestMessage(HttpMethod.Put, BuildUri(path)) { Content = JsonContent.Create(body, options: SerializerOptions) },
            cancellationToken).ConfigureAwait(false);

        return await ReadAsync<TResponse>(response, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a PUT request with a JSON body and waits only for the successful status of the server.
    /// </summary>
    /// <typeparam name="TRequest">Type of the request.</typeparam>
    /// <param name="path">The path of the resource.</param>
    /// <param name="body">The body of the request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task PutAsync<TRequest>(string path, TRequest body, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(
            () => new HttpRequestMessage(HttpMethod.Put, BuildUri(path)) { Content = JsonContent.Create(body, options: SerializerOptions) },
            cancellationToken).ConfigureAwait(false);

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a POST request with a JSON body and waits only for the successful status of the server.
    /// </summary>
    /// <typeparam name="TRequest">Type of the request.</typeparam>
    /// <param name="path">The path of the resource.</param>
    /// <param name="body">The body of the request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task PostAsync<TRequest>(string path, TRequest body, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(
            () => new HttpRequestMessage(HttpMethod.Post, BuildUri(path)) { Content = JsonContent.Create(body, options: SerializerOptions) },
            cancellationToken).ConfigureAwait(false);

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a DELETE request.
    /// </summary>
    /// <param name="path">The path of the resource.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = 
            await SendAsync(() => new HttpRequestMessage(HttpMethod.Delete, BuildUri(path)), cancellationToken).ConfigureAwait(false);

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Downloads the content of a resource.
    /// </summary>
    /// <param name="path">The path of the resource.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The content of the resource and its media type.</returns>
    public async Task<(byte[] Content, string ContentType)> DownloadAsync(string path, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = 
            await SendAsync(() => new HttpRequestMessage(HttpMethod.Get, BuildUri(path)), cancellationToken).ConfigureAwait(false);

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        byte[] content = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);

        return (content, response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream");
    }

    /// <summary>
    /// Downloads the content of a resource into the file without keeping it in memory.
    /// </summary>
    /// <param name="path">The path of the resource, for example <c>api/clients/HR_BASE/download</c>.</param>
    /// <param name="filePath">The path of the downloaded file.</param>
    /// <param name="progress">The progress of the download in the range from 0 to 1.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The task of the download.</returns>
    public async Task DownloadToFileAsync(string path, string filePath, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response =
            await SendAsync(() => new HttpRequestMessage(HttpMethod.Get, BuildUri(path)), cancellationToken).ConfigureAwait(false);

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        long? length = response.Content.Headers.ContentLength;

        await using Stream input = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using FileStream output = new(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);

        byte[] buffer = new byte[81920];

        long total = 0;
        int read;

        while ((read = await input.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false)) > 0)
        {
            await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);

            total += read;

            progress?.Report(length is > 0 ? (double)total / length.Value : 0);
        }
    }

    /// <summary>
    /// Uploads the content of a file with the headers that the server expects.
    /// </summary>
    /// <typeparam name="TResponse">Type of the answer.</typeparam>
    /// <param name="path">The path of the resource.</param>
    /// <param name="content">The content of the request.</param>
    /// <param name="headers">The headers of the request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deserialized answer.</returns>
    public async Task<TResponse> UploadWithHeadersAsync<TResponse>(
        string path,
        HttpContent content,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await SendAsync(
            () =>
            {
                HttpRequestMessage request = new(HttpMethod.Post, path) { Content = content };

                foreach ((string name, string value) in headers)
                {
                    request.Headers.TryAddWithoutValidation(name, value);
                }

                return request;
            },
            cancellationToken).ConfigureAwait(false);

        return await ReadAsync<TResponse>(response, cancellationToken).ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> SendAsync(Func<HttpRequestMessage> factory, CancellationToken cancellationToken)
    {
        HttpResponseMessage response = await SendCoreAsync(factory, cancellationToken).ConfigureAwait(false);

        if (response.StatusCode != HttpStatusCode.Unauthorized) return response;

        response.Dispose();

        if (!await TryRefreshAsync(cancellationToken).ConfigureAwait(false))
        {
            await tokenStore.ClearAsync(cancellationToken).ConfigureAwait(false);

            throw new ApiException((int)HttpStatusCode.Unauthorized, "TOKEN_EXPIRED", "The session of the user has expired.");
        }

        return await SendCoreAsync(factory, cancellationToken).ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> SendCoreAsync(Func<HttpRequestMessage> factory, CancellationToken cancellationToken)
    {
        using HttpRequestMessage request = factory();

        string? accessToken = await tokenStore.GetAccessTokenAsync(cancellationToken).ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        request.Headers.UserAgent.ParseAdd($"{Options.ClientName}/{Options.ClientVersion}");

        return await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
    }

    private async Task<bool> TryRefreshAsync(CancellationToken cancellationToken)
    {
        string? refreshToken = await tokenStore.GetRefreshTokenAsync(cancellationToken).ConfigureAwait(false);

        if (string.IsNullOrWhiteSpace(refreshToken)) return false;

        await refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            using HttpRequestMessage request = new(HttpMethod.Post, BuildUri("api/auth/refresh"))
            {
                Content = JsonContent.Create(new AuthRefreshRequest { RefreshToken = refreshToken }, options: SerializerOptions)
            };

            using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            AuthTokenResponse? tokens = await response.Content
                .ReadFromJsonAsync<AuthTokenResponse>(SerializerOptions, cancellationToken)
                .ConfigureAwait(false);

            if (tokens is null || string.IsNullOrWhiteSpace(tokens.AccessToken)) return false;

            await tokenStore.SaveAsync(tokens.AccessToken, tokens.RefreshToken, cancellationToken).ConfigureAwait(false);

            return true;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        finally
        {
            refreshLock.Release();
        }
    }

    private static async Task<TResponse> ReadAsync<TResponse>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        try
        {
            TResponse? result = await response.Content
                .ReadFromJsonAsync<TResponse>(SerializerOptions, cancellationToken)
                .ConfigureAwait(false);

            return result ?? throw new ApiException(
                (int)response.StatusCode,
                "EMPTY_RESPONSE",
                "The server returned an empty answer.");
        }
        catch (JsonException exception)
        {
            string path = exception.Path ?? "the response";
            string message = $"The server returned data that does not match the client contract at '{path}'.";

            throw new ApiException(
                (int)response.StatusCode,
                "INVALID_RESPONSE",
                message,
                exception);
        }
    }

    /// <summary>
    /// Builds the address of the resource from the address of the server and the path of the resource.
    /// </summary>
    /// <param name="path">The path of the resource.</param>
    /// <returns>The absolute address of the resource.</returns>
    /// <remarks>
    /// The address of the server is read at every request, so the user can change the server
    /// of the client without the restart of the application.
    /// </remarks>
    private Uri BuildUri(string path)
    {
        string baseAddress = Options.BaseAddress?.Trim() ?? string.Empty;

        if (baseAddress.Length == 0) throw new InvalidOperationException("The address of the server is not configured.");

        if (!baseAddress.EndsWith('/')) baseAddress += "/";

        return new Uri(new Uri(baseAddress, UriKind.Absolute), path.TrimStart('/'));
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode) return;

        string code = "REQUEST_FAILED";
        string message = $"The server answered with the status {(int)response.StatusCode}.";

        try
        {
            string body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(body))
            {
                using JsonDocument document = JsonDocument.Parse(body);

                if (document.RootElement.TryGetProperty("code", out JsonElement codeElement))
                {
                    code = codeElement.GetString() ?? code;
                }
                if (document.RootElement.TryGetProperty("title", out JsonElement titleElement))
                {
                    message = titleElement.GetString() ?? message;
                }
            }
        }
        catch (JsonException)
        {
            // The answer of the server is not a JSON document of the API: the status code is enough.
        }

        throw new ApiException((int)response.StatusCode, code, message);
    }
}
