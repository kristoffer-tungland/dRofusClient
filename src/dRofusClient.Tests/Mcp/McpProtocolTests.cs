using System.Text.Json;
using dRofusClient.Mcp;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace dRofusClient.Tests.Mcp;

public sealed class McpProtocolTests
{
    // xUnit timeouts report a hang as a failure instead of blocking the run indefinitely.
    private const int TestTimeout = 120_000;
    // A hard bound that does not rely on the SDK observing cancellation. With a broken dependency graph the client's
    // own MCP session handler fails too, and McpClient.CreateAsync ignores its cancellation token.
    private static readonly TimeSpan HandshakeTimeout = TimeSpan.FromSeconds(30);

    private static readonly string[] WriteToolNames = ["create_item", "update_item", "update_occurrence", "create_room", "update_room"];

    [Fact]
    public void McpSdkLoadsTheDiagnosticSourceMajorItWasBuiltAgainst()
    {
        // A floating Microsoft.Extensions.* reference once pulled DiagnosticSource 11 into this net8.0 app. The SDK
        // (built against 10) then failed in a type initializer and the server silently never answered initialize.
        var referenced = typeof(ModelContextProtocol.McpException).Assembly.GetReferencedAssemblies()
            .Single(a => a.Name == "System.Diagnostics.DiagnosticSource").Version!;
        var loaded = typeof(System.Diagnostics.Metrics.Meter).Assembly.GetName().Version!;
        Assert.Equal(referenced.Major, loaded.Major);
    }

    [Fact(Timeout = TestTimeout)]
    public async Task ReadOnlyServerInitializesAndRegistersNoWriteTools()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var client = await ConnectAsync(false, null, timeout.Token);
        var expectedVersion = Environment.GetEnvironmentVariable("MCP_TEST_VERSION") ??
            typeof(ReadTools).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
                .Cast<System.Reflection.AssemblyInformationalVersionAttribute>().Single().InformationalVersion.Split('+')[0];
        Assert.Equal(expectedVersion, client.ServerInfo.Version);
        var tools = await client.ListToolsAsync(cancellationToken: timeout.Token);
        Assert.Equal(24, tools.Count);
        Assert.All(tools, tool => Assert.True(tool.ProtocolTool.Annotations!.ReadOnlyHint));
        Assert.DoesNotContain(tools, t => WriteToolNames.Contains(t.Name));
        Assert.Contains("read-only", client.ServerInstructions!);
        Assert.DoesNotContain("update_room for", client.ServerInstructions!);
        foreach (var name in new[] { "list_attribute_configurations", "get_attribute_configuration", "find_attribute_mappings" })
        {
            var tool = tools.Single(t => t.Name == name);
            Assert.False(tool.JsonSchema.GetProperty("properties").TryGetProperty("server", out _));
            Assert.Contains("ToExternalApplication", tool.Description!);
            Assert.Contains("ToDrofus", tool.Description!);
            Assert.Contains("Key identifies", tool.Description!);
            Assert.Contains("write safeguards", tool.Description!);
            var invalid = await client.CallToolAsync(name, new Dictionary<string, object?>
            {
                ["id"] = 0, ["configurationId"] = 0, ["property"] = "Name", ["limit"] = 0
            }, cancellationToken: timeout.Token);
            Assert.True(invalid.IsError);
        }
        Assert.Contains("get_attribute_configuration", client.ServerInstructions!);
        Assert.Contains("find_attribute_mappings", client.ServerInstructions!);
        Assert.Contains("not proof values are synchronized", client.ServerInstructions!);
        var resolver = tools.Single(t => t.Name == "resolve_property");
        Assert.Contains("rooms", resolver.Description!);
        Assert.Contains("systems", resolver.Description!);
        Assert.Contains("entity", resolver.JsonSchema.GetRawText());
        var invalidResolution = await client.CallToolAsync("resolve_property",
            new Dictionary<string, object?> { ["entity"] = "unsupported", ["property"] = "Name" },
            cancellationToken: timeout.Token);
        Assert.True(invalidResolution.IsError);
        foreach (var name in new[] { "search_custom_properties", "resolve_custom_property" })
        {
            var tool = tools.Single(t => t.Name == name);
            Assert.Contains("entity", tool.JsonSchema.GetRawText());
            Assert.Contains("propertyGroup", tool.JsonSchema.GetRawText());
            var invalid = await client.CallToolAsync(name, new Dictionary<string, object?>
            {
                ["entity"] = "unsupported", ["property"] = "Power"
            }, cancellationToken: timeout.Token);
            Assert.True(invalid.IsError);
        }
        AssertDiscoveryGuidance(tools, ["search_items", "get_item", "search_occurrences", "get_occurrence",
            "get_item_history", "get_occurrence_history", "search_rooms", "get_room", "get_room_history", "get_room_occurrences"]);
        Assert.Contains("in fields", tools.Single(t => t.Name == "get_item").Description!);
        Assert.Contains("in fields", tools.Single(t => t.Name == "get_occurrence").Description!);
        foreach (var name in new[] { "get_item_history", "get_occurrence_history" })
            Assert.Contains("History filters target log fields, not entity property IDs", tools.Single(t => t.Name == name).Description!);
        Assert.Contains("get_field_metadata", client.ServerInstructions!);
        Assert.Contains("search_custom_properties", client.ServerInstructions!);
        Assert.Contains("resolve_custom_property", client.ServerInstructions!);
        Assert.Contains("first use resolve_property", client.ServerInstructions!);
        Assert.Contains("get_room_occurrences", client.ServerInstructions!);
        Assert.Contains("not proof of physical/BIM placement", client.ServerInstructions!);
        Assert.Contains("missing/null requirements are unknown", client.ServerInstructions!);
        Assert.Contains("not row count", client.ServerInstructions!);
        foreach (var name in new[] { "search_room_templates", "get_room_template", "get_room_template_equipment",
            "search_room_functions", "get_room_function", "list_room_group_types", "list_room_groups" })
            Assert.False(tools.Single(t => t.Name == name).JsonSchema.GetProperty("properties").TryGetProperty("server", out _));
        foreach (var name in new[] { "search_room_templates", "get_room_template", "get_room_template_equipment" })
            Assert.Contains("entity='roomtemplates'", tools.Single(t => t.Name == name).Description!);
        Assert.Contains("get_room_template_equipment", client.ServerInstructions!);
        foreach (var (name, arguments) in new (string, Dictionary<string, object?>)[]
        {
            ("get_room_template", new() { ["id"] = 0 }),
            ("get_room_template_equipment", new() { ["roomTemplateId"] = 0 }),
            ("get_room_function", new() { ["id"] = 0 }),
            ("list_room_groups", new() { ["groupTypeId"] = 0 }),
            ("search_room_templates", new() { ["limit"] = 0 })
        })
            Assert.True((await client.CallToolAsync(name, arguments, cancellationToken: timeout.Token)).IsError);
        var invalidRoom = await client.CallToolAsync("get_room_occurrences",
            new Dictionary<string, object?> { ["roomId"] = 0 }, cancellationToken: timeout.Token);
        Assert.True(invalidRoom.IsError);
    }

    [Fact(Timeout = TestTimeout)]
    public async Task WriteEnabledServerRegistersGuardedWriteToolsThatPreviewByDefault()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var client = await ConnectAsync(true, null, timeout.Token);
        var tools = await client.ListToolsAsync(cancellationToken: timeout.Token);
        Assert.Equal(29, tools.Count);
        AssertDiscoveryGuidance(tools, WriteToolNames);
        foreach (var name in new[] { "update_item", "update_occurrence", "update_room" })
        {
            var description = tools.Single(t => t.Name == name).Description!;
            Assert.Contains("changes keys", description);
            Assert.Contains("readOnly=false", description);
            Assert.Contains("true or null must not be written", description);
        }
        Assert.Contains("statuses, not changes", tools.Single(t => t.Name == "update_occurrence").Description!);
        Assert.Contains("accepts only the creation fields", tools.Single(t => t.Name == "create_item").Description!);
        Assert.Contains("update_item", tools.Single(t => t.Name == "create_item").Description!);
        Assert.Contains("separate preview/approval", tools.Single(t => t.Name == "create_item").Description!);
        foreach (var name in new[] { "create_room", "update_room" })
        {
            var tool = tools.Single(t => t.Name == name);
            Assert.False(tool.ProtocolTool.Annotations!.ReadOnlyHint);
            Assert.True(tool.ProtocolTool.Annotations.DestructiveHint);
            Assert.False(tool.ProtocolTool.Annotations.IdempotentHint);
            Assert.Contains("DROFUS_ENABLE_WRITES=true", tool.Description!);
            Assert.True(tool.JsonSchema.GetProperty("properties").GetProperty("preview").GetProperty("default").GetBoolean());
        }
        Assert.DoesNotContain(tools, t => t.Name == "delete_room");
        Assert.Contains("update_room", client.ServerInstructions!);
        Assert.DoesNotContain("server", tools.Single(t => t.Name == "create_item").JsonSchema.GetRawText());
        var roomPreview = await client.CallToolAsync("create_room", RoomCreationArguments(), cancellationToken: timeout.Token);
        Assert.NotEqual(true, roomPreview.IsError);
        Assert.Equal("preview", roomPreview.StructuredContent!.Value.GetProperty("outcome").GetString());
        var preview = await client.CallToolAsync("create_item", CreationArguments(), cancellationToken: timeout.Token);
        Assert.NotEqual(true, preview.IsError);
        Assert.Equal("preview", preview.StructuredContent!.Value.GetProperty("outcome").GetString());
    }

    private static void AssertDiscoveryGuidance(IList<McpClientTool> tools, IEnumerable<string> names)
    {
        foreach (var name in names)
        {
            var description = tools.Single(t => t.Name == name).Description!;
            Assert.Contains("get_field_metadata", description);
            Assert.Contains("search_custom_properties", description);
            Assert.Contains("resolve_custom_property", description);
            Assert.Contains("resolve_property", description);
            Assert.Contains(name.Contains("occurrence") ? "entity='occurrences'" :
                name.Contains("room") ? "entity='rooms'" : "entity='items'", description);
            Assert.Contains("proactively", description, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("ambiguous", description);
            Assert.Contains("list_attribute_configurations", description);
            Assert.Contains("find_attribute_mappings", description);
        }
    }

    [Theory(Timeout = TestTimeout)]
    [InlineData("create_item")]
    [InlineData("create_room")]
    public async Task EnabledWritesWithoutElicitationFailClosed(string tool)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var client = await ConnectAsync(true, null, timeout.Token);
        var result = await client.CallToolAsync(tool, tool == "create_item" ? CreationArguments(false) : RoomCreationArguments(false), cancellationToken: timeout.Token);
        Assert.True(result.IsError);
        Assert.Contains(result.Content.OfType<TextContentBlock>(), block => block.Text.Contains("interactive form elicitation"));
    }

    [Theory(Timeout = TestTimeout)]
    [InlineData("create_item", "decline", false)]
    [InlineData("create_item", "cancel", false)]
    [InlineData("create_item", "accept", false)]
    [InlineData("create_room", "decline", false)]
    [InlineData("create_room", "cancel", false)]
    [InlineData("create_room", "accept", false)]
    public async Task HostMustExplicitlyApproveExactProposal(string tool, string action, bool approve)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        ElicitRequestParams? received = null;
        var options = new McpClientOptions
        {
            Capabilities = new() { Elicitation = new() { Form = new() } },
            Handlers = new()
            {
                ElicitationHandler = (request, token) =>
                {
                    received = request;
                    return ValueTask.FromResult(new ElicitResult
                    {
                        Action = action,
                        Content = new Dictionary<string, JsonElement> { ["approve"] = JsonSerializer.SerializeToElement(approve) }
                    });
                }
            }
        };
        await using var client = await ConnectAsync(true, options, timeout.Token);
        var result = await client.CallToolAsync(tool, tool == "create_item" ? CreationArguments(false) : RoomCreationArguments(false), cancellationToken: timeout.Token);
        Assert.NotNull(received);
        Assert.Contains(tool == "create_item" ? "Chair" : "Lab", received.Message);
        Assert.Contains("test_db", received.Message);
        Assert.DoesNotContain("test-password", received.Message);
        Assert.Equal("declined", result.StructuredContent!.Value.GetProperty("outcome").GetString());
    }

    private static Dictionary<string, object?> RoomCreationArguments(bool preview = true) => new()
    {
        ["fields"] = new Dictionary<string, object> { ["name"] = "Lab" },
        ["preview"] = preview
    };

    private static Dictionary<string, object?> CreationArguments(bool preview = true) => new()
    {
        ["fields"] = new Dictionary<string, object> { ["name"] = "Chair", ["level_id"] = 7 },
        ["preview"] = preview
    };

    private static async Task<McpClient> ConnectAsync(bool writes, McpClientOptions? options, CancellationToken cancellationToken)
    {
        var testAssembly = typeof(McpProtocolTests).Assembly.Location;
        var executable = Environment.GetEnvironmentVariable("MCP_TEST_EXECUTABLE");
        var transport = new StdioClientTransport(new()
        {
            Name = "dRofus MCP protocol test",
            Command = executable ?? "dotnet",
            Arguments = executable is not null ? [] : ["exec", "--runtimeconfig", Path.ChangeExtension(testAssembly, ".runtimeconfig.json"),
                "--depsfile", Path.ChangeExtension(testAssembly, ".deps.json"), typeof(ReadTools).Assembly.Location],
            EnvironmentVariables = new Dictionary<string, string?>
            {
                ["DROFUS_BASE_URL"] = "https://api-no.drofus.com",
                ["DROFUS_DATABASE"] = "test_db",
                ["DROFUS_PROJECT_ID"] = "01",
                ["DROFUS_USERNAME"] = "test-user",
                ["DROFUS_PASSWORD"] = "test-password",
                ["DROFUS_ENABLE_WRITES"] = writes.ToString()
            }
        });
        try
        {
            return await McpClient.CreateAsync(transport, options, cancellationToken: cancellationToken).WaitAsync(HandshakeTimeout);
        }
        catch (TimeoutException)
        {
            throw new TimeoutException($"The MCP server did not complete the initialize handshake within {HandshakeTimeout.TotalSeconds:0} s. " +
                "Check for mismatched Microsoft.Extensions or System.Diagnostics.DiagnosticSource versions and rerun with DROFUS_LOG_LEVEL=Trace.");
        }
    }
}
