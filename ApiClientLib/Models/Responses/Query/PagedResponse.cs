namespace IKP.Client.Api.Models.Responses.Query
{
    /// <summary>
    /// Contains one page of the results of a query.
    /// </summary>
    /// <typeparam name="TItem">Type of the items of the page.</typeparam>
    public sealed class PagedResponse<TItem>
    {
        /// <summary>
        /// Gets or sets the items of the page.
        /// </summary>
        public IReadOnlyList<TItem> Items { get; set; } = [];

        /// <summary>
        /// Gets or sets the one-based number of the page.
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Gets or sets the total number of the matching records.
        /// </summary>
        public long TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the total number of the pages.
        /// </summary>
        public int TotalPages { get; set; }
    }
}
