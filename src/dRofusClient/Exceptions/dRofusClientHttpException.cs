using System.Net;

namespace dRofusClient.Exceptions;

/// <summary>
/// Thrown when dRofus answers with a status code that does not indicate success.
/// The message keeps the standard <see cref="HttpRequestException"/> wording and adds the response body,
/// which is where dRofus explains why a request was rejected (for example an occurrence locked by its status).
/// </summary>
public class dRofusClientHttpException : HttpRequestException
{
    public dRofusClientHttpException(HttpStatusCode statusCode, string? reasonPhrase, string? responseBody)
        : base(CreateMessage(statusCode, reasonPhrase, responseBody))
    {
        StatusCode = statusCode;
        ReasonPhrase = reasonPhrase;
        ResponseBody = responseBody;
    }

    /// <summary>The HTTP status code returned by dRofus.</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>The reason phrase returned by dRofus, if any.</summary>
    public string? ReasonPhrase { get; }

    /// <summary>The raw response body returned by dRofus, if any.</summary>
    public string? ResponseBody { get; }

    internal const int MaxBodyLengthInMessage = 1000;

    private static string CreateMessage(HttpStatusCode statusCode, string? reasonPhrase, string? responseBody)
    {
        var message = $"Response status code does not indicate success: {(int)statusCode} ({reasonPhrase ?? statusCode.ToString()}).";

        var detail = GetDetail(responseBody);

        return string.IsNullOrEmpty(detail)
            ? message
            : $"{message} dRofus: {detail}";
    }

    private static string? GetDetail(string? responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
            return null;

        var detail = responseBody!.Trim();

        // dRofus often answers with a bare JSON string, such as "Låst av gjeldende status..."
        if (detail.Length >= 2 && detail[0] == '"' && detail[detail.Length - 1] == '"')
        {
            try
            {
                detail = System.Text.Json.JsonSerializer.Deserialize<string>(detail) ?? detail;
            }
            catch (System.Text.Json.JsonException)
            {
                // Keep the raw body when it is not valid JSON
            }
        }

        if (detail.Length > MaxBodyLengthInMessage)
            detail = detail.Substring(0, MaxBodyLengthInMessage) + "…";

        return detail;
    }
}
