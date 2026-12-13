namespace IKP.Client.Api.Models.Requests.Query
{
    /// <summary>
    /// Contains one condition of a filter.
    /// </summary>
    public sealed class UniversalFilterConditionRequest
    {
        /// <summary>
        /// Gets or sets the field that is compared.
        /// </summary>
        public string Field { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the operator of the comparison.
        /// </summary>
        public string Operator { get; set; } = "Equals";

        /// <summary>
        /// Gets or sets the compared value.
        /// </summary>
        public string? Value { get; set; }

        /// <summary>
        /// Gets or sets the second value of the operators of a range.
        /// </summary>
        public string? ValueTo { get; set; }

        /// <summary>
        /// Gets or sets the values of the operators of a set.
        /// </summary>
        public List<string> Values { get; set; } = [];
    }
}
