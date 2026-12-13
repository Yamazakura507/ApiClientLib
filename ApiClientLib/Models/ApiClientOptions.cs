namespace IKP.Client.Api.Models;

/// <summary>
/// Configures the connection to the server of the application.
/// </summary>
public sealed class ApiClientOptions
{
    /// <summary>
    /// Gets or sets the base address of the server, for example <c>https://server/</c>.
    /// </summary>
    public string BaseAddress { get; set; } = "https://localhost:5204/";

    /// <summary>
    /// Gets or sets the timeout of one request in seconds.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 100;

    /// <summary>
    /// Gets or sets the name of the client that is sent in the header of the user agent.
    /// </summary>
    public string ClientName { get; set; } = "IKP.Client";

    /// <summary>
    /// Gets or sets the version of the client that is sent in the header of the user agent.
    /// </summary>
    public string ClientVersion { get; set; } = "1.0.0";
}
