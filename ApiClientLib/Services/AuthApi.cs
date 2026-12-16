using IKP.Client.Api.Models;
using IKP.Client.Api.Models.Requests;
using IKP.Client.Api.Models.Responses;

namespace IKP.Client.Api.Services;

/// <summary>
/// The authentication operations of the server.
/// </summary>
public sealed class AuthApi(ApiClient client)
{
    /// <summary>
    /// Authenticates a user without persisting the returned tokens.
    /// The caller decides when and where to store the session tokens.
    /// </summary>
    /// <param name="request">The sign-in request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The issued tokens and public user profile.</returns>
    public Task<AuthTokenResponse> AuthenticateAsync(AuthLoginRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return client.PostAsync<AuthLoginRequest, AuthTokenResponse>("api/auth/login", request, cancellationToken);
    }

    /// <summary>
    /// Signs the user in and stores the tokens of the session for clients using the managed-session flow.
    /// </summary>
    /// <param name="request">The sign-in request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tokens and the profile of the user.</returns>
    public async Task<AuthTokenResponse> LoginAsync(AuthLoginRequest request, CancellationToken cancellationToken = default)
    {
        AuthTokenResponse tokens = await AuthenticateAsync(request, cancellationToken).ConfigureAwait(false);

        await client.SaveTokensAsync(tokens.AccessToken, tokens.RefreshToken, cancellationToken).ConfigureAwait(false);

        return tokens;
    }

    /// <summary>
    /// Reads the profile of the signed-in user.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The profile of the user.</returns>
    public Task<AuthUserSummary> GetCurrentUserAsync(CancellationToken cancellationToken = default)
        => client.GetAsync<AuthUserSummary>("api/auth/me", cancellationToken);

    /// <summary>
    /// Signs the user out and removes the tokens of the session.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await client.PostAsync("api/auth/logout", cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            await client.ClearTokensAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
