namespace IKP.Client.Api.Models.Requests.Query
{
    /// <summary>
    /// Contains the request of a paged query of the universal API.
    /// </summary>
    public sealed class UniversalQueryRequest
    {
        /// <summary>
        /// Gets or sets the one-based number of the page.
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        public int PageSize { get; set; } = 50;

        /// <summary>
        /// Gets or sets the free-text search request.
        /// </summary>
        public UniversalSearchRequest? Search { get; set; }

        /// <summary>
        /// Gets or sets the filter of the query.
        /// </summary>
        public UniversalFilterGroupRequest? Filter { get; set; }

        /// <summary>
        /// Gets or sets the sorting of the query.
        /// </summary>
        public List<UniversalSortRequest> Sorts { get; set; } = [];
    }
}
