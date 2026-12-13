namespace IKP.Client.Api.Models.Requests.Query
{
    /// <summary>
    /// Contains a free-text search request.
    /// </summary>
    public sealed class UniversalSearchRequest
    {
        /// <summary>
        /// Gets or sets the searched text.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the fields that are searched.
        /// </summary>
        public List<string> Fields { get; set; } = [];

        /// <summary>
        /// Gets or sets a value indicating whether the whitespace is ignored.
        /// </summary>
        public bool IgnoreWhitespace { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the search is case sensitive.
        /// </summary>
        public bool CaseSensitive { get; set; }
    }
}
