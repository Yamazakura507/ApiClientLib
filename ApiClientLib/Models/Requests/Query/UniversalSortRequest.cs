namespace IKP.Client.Api.Models.Requests.Query
{
    /// <summary>
    /// Contains the sorting of a query.
    /// </summary>
    public sealed class UniversalSortRequest
    {
        /// <summary>
        /// Gets or sets the field that is sorted.
        /// </summary>
        public string Field { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the sorting is descending.
        /// </summary>
        public bool Descending { get; set; }
    }
}
