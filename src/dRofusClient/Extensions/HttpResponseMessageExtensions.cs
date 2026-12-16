namespace dRofusClient.Extensions;

internal static class HttpResponseMessageExtensions
{
    /// <summary>
    /// Throws a <see cref="dRofusClientHttpException"/> that includes the response body
    /// when the response status code does not indicate success.
    /// </summary>
    internal static async Task EnsureSuccessWithBodyAsync(this HttpResponseMessage response, CancellationToken cancellationToken = default)
    {
        if (response.IsSuccessStatusCode)
            return;

        string? body = null;

        try
        {
            if (response.Content is not null)
                body = await response.Content.ReadAsStringAsync();
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            // The body is only extra detail; still report the status code
        }

        throw new dRofusClientHttpException(response.StatusCode, response.ReasonPhrase, body);
    }
}
