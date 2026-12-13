namespace IKP.Client.Api.Models.Requests
{
    /// <summary>
    /// Contains a request of a new access token.
    /// </summary>
    public sealed class AuthRefreshRequest
    {
        /// <summary>
        /// Gets or sets the refresh token.
        /// </summary>
        public string RefreshToken { get; set; } = string.Empty;
    }
}
