using System.Net.Http;
using dRofusClient.Systems;
using SystemModel = dRofusClient.Systems.SystemInstance;
using SC = dRofusClient.SystemComponents;
using dRofusClient.Tests.Occurrences;
using dRofusClient.Extensions;
using dRofusClient.ApiLogs;
using Files = dRofusClient.Files;

namespace dRofusClient.Tests.Systems;

public class dRofusClientSystemExtensionsTests
{
    [Fact]
    public async Task GetSystemLogsAsync_CallsSendListAsync()
    {
        var fake = new FakeRofusClient();
        fake.ListAsyncResult = new List<ApiLogs.SystemLog>();
        var query = Query.List();
        await fake.GetSystemLogsAsync(query);
        Assert.Equal("systems/logs", fake.LastRequest);
    }

    [Fact]
    public async Task GetSystemsAsync_CallsSendListAsync()
    {
        var fake = new FakeRofusClient();
        fake.ListAsyncResult = new List<SystemModel>();
        var query = Query.List();
        await fake.GetSystemsAsync(query);
        Assert.Equal("systems", fake.LastRequest);
    }

    [Fact]
    public async Task GetSystemComponentsAsync_CallsSendListAsyncWithCorrectRoute()
    {
        var fake = new FakeRofusClient();
        fake.ListAsyncResult = new List<SC.Component>();
        var query = Query.List();
        await fake.GetSystemComponentsAsync(3, query);
        Assert.Equal("systems/3/components", fake.LastRequest);
    }

    [Fact]
    public async Task GetSystemFilesAsync_UsesCorrectRoute()
    {
        var fake = new FakeRofusClient();
        fake.ListAsyncResult = new List<Files.FileDetails>();
        var query = Query.List();
        await fake.GetSystemFilesAsync(7, query);
        Assert.Equal("systems/7/files", fake.LastRequest);
    }

    [Fact]
    public async Task AddSystemComponentsAsync_SendsPostWithBody()
    {
        var fake = new FakeRofusClient();
        await fake.AddSystemComponentsAsync(5, new[] { 10, 11, 10 }, isLocked: true);
        var request = fake.LastHttpRequest!;
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("http://localhost/api/db/pr/systems/5/components", request.RequestUri!.ToString());
        var body = await request.Content!.ReadAsStringAsync();
        Assert.Equal("{\"occurrence_ids\":[10,11],\"is_locked\":true}", body);
    }

    [Fact]
    public async Task AddSystemComponentsAsync_OmitsIsLockedWhenNull()
    {
        var fake = new FakeRofusClient();
        await fake.AddSystemComponentAsync(5, 42);
        var body = await fake.LastHttpRequest!.Content!.ReadAsStringAsync();
        Assert.Equal("{\"occurrence_ids\":[42]}", body);
    }

    [Fact]
    public async Task AddSystemComponentsAsync_SplitsLargeRequests()
    {
        var fake = new FakeRofusClient();
        await fake.AddSystemComponentsAsync(5, Enumerable.Range(1, 1500));
        var body = await fake.LastHttpRequest!.Content!.ReadAsStringAsync();
        var ids = System.Text.Json.JsonDocument.Parse(body).RootElement.GetProperty("occurrence_ids");
        Assert.Equal(500, ids.GetArrayLength());
        Assert.Equal(1001, ids[0].GetInt32());
    }

    [Fact]
    public async Task AddSystemComponentsAsync_DoesNothingForEmptyList()
    {
        var fake = new FakeRofusClient();
        await fake.AddSystemComponentsAsync(5, Array.Empty<int>());
        Assert.Null(fake.LastHttpRequest);
    }

    [Fact]
    public async Task RemoveSystemComponentAsync_SendsDeleteRequest()
    {
        var fake = new FakeRofusClient();
        await fake.RemoveSystemComponentAsync(5, 42);
        Assert.Equal(HttpMethod.Delete, fake.LastHttpRequest!.Method);
        Assert.Equal("http://localhost/api/db/pr/systems/5/components/42", fake.LastHttpRequest!.RequestUri!.ToString());
    }
}
