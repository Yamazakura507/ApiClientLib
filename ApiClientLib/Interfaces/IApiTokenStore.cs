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
    }
}
