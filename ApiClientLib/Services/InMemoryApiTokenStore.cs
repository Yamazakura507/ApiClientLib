using IKP.Client.Api.Interfaces;

namespace IKP.Client.Api.Services
{
    /// <summary>
    /// Keeps the tokens of the signed-in user in memory. The application stores them in the secure storage.
    /// </summary>
    public sealed class InMemoryApiTokenStore : IApiTokenStore
    {
        private string? accessToken;
        private string? refreshToken;

        /// <inheritdoc/>
        public string? GetAccessToken() => accessToken;

        /// <inheritdoc/>
        public string? GetRefreshToken() => refreshToken;

        /// <inheritdoc/>
        public void Save(string accessToken, string refreshToken)
        {
            this.accessToken = accessToken;
            this.refreshToken = refreshToken;
        }

        /// <inheritdoc/>
        public void Clear()
        {
            accessToken = null;
            refreshToken = null;
        }
    }
}
