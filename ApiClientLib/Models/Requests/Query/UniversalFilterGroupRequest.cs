namespace IKP.Client.Api.Models.Requests.Query
{
    /// <summary>
    /// Contains a group of conditions of a filter.
    /// </summary>
    public sealed class UniversalFilterGroupRequest
    {
        /// <summary>
        /// Gets or sets the conditions of the group.
        /// </summary>
        public List<UniversalFilterConditionRequest> Conditions { get; set; } = [];

        /// <summary>
        /// Gets or sets the groups that are nested into this group.
        /// </summary>
        public List<UniversalFilterGroupRequest> Groups { get; set; } = [];

        /// <summary>
        /// Gets or sets the logic that joins the conditions of the group.
        /// </summary>
        public string Logic { get; set; } = "AND";
    }
}
