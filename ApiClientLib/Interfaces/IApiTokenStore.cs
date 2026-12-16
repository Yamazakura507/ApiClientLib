namespace IKP.Client.Api.Interfaces
{
    /// <summary>
    /// Keeps the tokens of the signed-in user between the runs of the client.
    /// </summary>
    public interface IApiTokenStore
    {
        /// <summary>
        /// Gets the current access token, or <c>null</c> when the user is not signed in.
        /// </summary>
        /// <returns>The access token.</returns>
        string? GetAccessToken();

        /// <summary>
        /// Gets the current refresh token, or <c>null</c> when the user is not signed in.
        /// </summary>
        /// <returns>The refresh token.</returns>
        string? GetRefreshToken();

        /// <summary>
        /// Stores the tokens of the signed-in user.
        /// </summary>
        /// <param name="accessToken">The access token.</param>
        /// <param name="refreshToken">The refresh token.</param>
        void Save(string accessToken, string refreshToken);

        /// <summary>
        /// Removes the tokens of the signed-in user.
        /// </summary>
        void Clear();

        /// <summary>
        /// Gets the current access token asynchronously.
        /// Implementations backed by asynchronous platform storage should override this method.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The access token.</returns>
        Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(GetAccessToken());
        }

        /// <summary>
        /// Gets the current refresh token asynchronously.
        /// Implementations backed by asynchronous platform storage should override this method.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The refresh token.</returns>
        Task<string?> GetRefreshTokenAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(GetRefreshToken());
        }

        /// <summary>
        /// Stores the session tokens asynchronously.
        /// </summary>
        /// <param name="accessToken">The access token.</param>
        /// <param name="refreshToken">The refresh token.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task SaveAsync(string accessToken, string refreshToken, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Save(accessToken, refreshToken);

            return Task.CompletedTask;
        }

        /// <summary>
        /// Clears the session tokens asynchronously.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task ClearAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Clear();

            return Task.CompletedTask;
        }
    }
}
