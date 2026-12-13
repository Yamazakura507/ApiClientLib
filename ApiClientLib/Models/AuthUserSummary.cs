namespace IKP.Client.Api.Models
{
    /// <summary>
    /// Contains the public profile of a user.
    /// </summary>
    public sealed class AuthUserSummary
    {
        /// <summary>
        /// Gets or sets the identifier of the user.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the sign-in name.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Gets or sets the display name.
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;
    }
}
