namespace IKP.Client.Api.Models.Responses
{
    /// <summary>
    /// Contains the tokens that the server issues after a successful sign-in.
    /// </summary>
    public sealed class AuthTokenResponse
    {
        /// <summary>
        /// Gets or sets the short-lived bearer access token.
        /// </summary>
        public string AccessToken { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the opaque refresh token.
        /// </summary>
        public string RefreshToken { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the lifetime of the access token in seconds.
        /// </summary>
        public int ExpiresIn { get; set; }

        /// <summary>
        /// Gets or sets the profile of the signed-in user.
        /// </summary>
        public AuthUserSummary User { get; set; } = new();
    }
}
