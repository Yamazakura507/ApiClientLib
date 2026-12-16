namespace IKP.Client.Api.Exceptions;

/// <summary>
/// Reports an error of the server or of the transport.
/// </summary>
public sealed class ApiException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class.
    /// </summary>
    /// <param name="statusCode">The HTTP status code of the answer.</param>
    /// <param name="code">The machine-readable code of the error.</param>
    /// <param name="message">The message of the error.</param>
    public ApiException(int statusCode, string code, string message) : base(message)
    {
        StatusCode = statusCode;
        Code = code;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class with an underlying exception.
    /// </summary>
    /// <param name="statusCode">The HTTP status code of the answer.</param>
    /// <param name="code">The machine-readable code of the error.</param>
    /// <param name="message">The message of the error.</param>
    /// <param name="innerException">The exception that caused the API error.</param>
    public ApiException(int statusCode, string code, string message, Exception innerException)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        Code = code;
    }

    /// <summary>
    /// Gets the HTTP status code of the answer.
    /// </summary>
    public int StatusCode { get; }

    /// <summary>
    /// Gets the machine-readable code of the error.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets a value indicating whether the caller has to sign in again.
    /// </summary>
    public bool RequiresAuthorization => StatusCode is 401 or 403;
}
