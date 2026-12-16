using System.Net;
using System.Text;
using dRofusClient.Exceptions;
using dRofusClient.Occurrences;

namespace dRofusClient.Tests;

public class dRofusClientHttpExceptionTests
{
    private sealed class StubHandler(HttpStatusCode statusCode, string body) : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
                RequestMessage = request
            });
        }
    }

    private static (dRofusClient client, StubHandler handler) CreateClient(HttpStatusCode statusCode, string body)
    {
        var handler = new StubHandler(statusCode, body);
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api-test.drofus.com") };
        return (new dRofusClient(httpClient, new NonePromptHandler()), handler);
    }

    [Fact]
    public async Task SendAsync_BadRequest_IncludesUnquotedResponseBodyInMessage()
    {
        var (client, _) = CreateClient(HttpStatusCode.BadRequest,
            "\"Låst av gjeldende status. Endre statusen for å tillate endringer, og prøv igjen.\"");

        var ex = await Assert.ThrowsAsync<dRofusClientHttpException>(() =>
            client.SendAsync<Occurence>(HttpMethod.Patch, "/api/db/01/occurrences/711950"));

        Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
        Assert.Equal(
            "Response status code does not indicate success: 400 (Bad Request). dRofus: Låst av gjeldende status. Endre statusen for å tillate endringer, og prøv igjen.",
            ex.Message);
        Assert.Equal("\"Låst av gjeldende status. Endre statusen for å tillate endringer, og prøv igjen.\"", ex.ResponseBody);
    }

    [Fact]
    public async Task SendAsync_Error_IsStillAnHttpRequestException()
    {
        var (client, _) = CreateClient(HttpStatusCode.NotFound, "{\"message\":\"Not found\"}");

        var ex = await Assert.ThrowsAnyAsync<HttpRequestException>(() =>
            client.SendAsync<Occurence>(HttpMethod.Get, "/api/db/01/occurrences/1"));

        Assert.Contains("404 (Not Found)", ex.Message);
        Assert.Contains("{\"message\":\"Not found\"}", ex.Message);
    }

    [Fact]
    public async Task SendAsync_EmptyBody_KeepsStandardMessage()
    {
        var (client, _) = CreateClient(HttpStatusCode.InternalServerError, "");

        var ex = await Assert.ThrowsAsync<dRofusClientHttpException>(() =>
            client.SendAsync<Occurence>(HttpMethod.Get, "/api/db/01/occurrences/1"));

        Assert.Equal("Response status code does not indicate success: 500 (Internal Server Error).", ex.Message);
    }

    [Fact]
    public async Task SendAsync_BadRequestMentioning401_DoesNotRetryLogin()
    {
        var (client, handler) = CreateClient(HttpStatusCode.BadRequest, "\"Field 401 is locked\"");

        await Assert.ThrowsAsync<dRofusClientHttpException>(() =>
            client.SendAsync<Occurence>(HttpMethod.Patch, "/api/db/01/occurrences/1"));

        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public void Message_LongBody_IsTruncated()
    {
        var ex = new dRofusClientHttpException(HttpStatusCode.BadRequest, "Bad Request", new string('x', 5000));

        Assert.EndsWith("…", ex.Message);
        Assert.True(ex.Message.Length < 1200);
        Assert.Equal(5000, ex.ResponseBody!.Length);
    }
}
