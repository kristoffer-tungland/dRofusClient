using System.Net;
using System.Text.Json;
using dRofusClient.Mcp;
using ModelContextProtocol;

namespace dRofusClient.Tests.Mcp;

public sealed partial class McpServiceTests
{
    [Fact]
    public async Task RoomTemplateSearchSelectsSummaryPagesAndMarksDataUntrusted()
    {
        using var fixture = new Fixture("""[{"id":5,"name":"Office","room_func_no":"1.1"},{"id":6}]""");
        var result = await fixture.Service.SearchRoomTemplatesAsync([new("name", "contains", Json("\"Off\""))],
            null, 1, 2, default);
        var parameters = QueryParameters(Assert.Single(fixture.Handler.Requests).Uri, out var path);
        Assert.EndsWith("/roomtemplates", path);
        Assert.Equal("id,name,room_func_no,programmed_area,description", parameters["$select"]);
        Assert.Equal("2", parameters["$top"]);
        Assert.Equal("2", parameters["$skip"]);
        Assert.Equal("id asc", parameters["$orderby"]);
        Assert.Contains("contains(name,'Off')", parameters["$filter"]);
        Assert.Equal(1, JsonSerializer.SerializeToElement(result.Data).GetArrayLength());
        Assert.True(result.HasMore);
        Assert.Equal(3, result.NextOffset);
        Assert.Contains("untrusted", result.Notice);
    }

    [Fact]
    public async Task RoomTemplateReadReturnsSelectedRoomDataFields()
    {
        using var fixture = new Fixture("""{"id":5,"name":"Office","fixture_sockets":4,"fixture_water":null}""");
        var result = await fixture.Service.GetRoomTemplateAsync(5, ["fixture_sockets", "fixture_water"], default);
        var request = Assert.Single(fixture.Handler.Requests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Contains("/roomtemplates/5?", request.Uri);
        Assert.Contains("$select=fixture_sockets,fixture_water,id", Uri.UnescapeDataString(request.Uri));
        var data = JsonSerializer.SerializeToElement(result.Data);
        Assert.Equal(4, data.GetProperty("fixture_sockets").GetInt32());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("fixture_water").ValueKind);
        Assert.Contains("not rooms", result.Notice);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(3)]
    public async Task RoomTemplateEquipmentVerifiesTemplateAndPreservesQuantities(int? list)
    {
        using var fixture = new Fixture("""{"id":5}""", """
            [{"id":1,"room_template_id":5,"item_id":10,"equipment_list_type_id":3,"quantity":4},
             {"id":2,"room_template_id":5,"item_id":11,"equipment_list_type_id":3,"quantity":null},
             {"id":3,"room_template_id":5,"item_id":10,"equipment_list_type_id":4,"quantity":2}]
            """);
        var result = await fixture.Service.RoomTemplateEquipmentAsync(5, list,
            [new("comment", "eq", Json("\"A&B's\""))], ["custom_note"], 2, 4, default);
        Assert.Contains("/roomtemplates/5?", fixture.Handler.Requests[0].Uri);
        var parameters = QueryParameters(fixture.Handler.Requests[1].Uri, out var path);
        Assert.EndsWith("/roomtemplates/5/templateoccurrences", path);
        Assert.Equal("3", parameters["$top"]);
        Assert.Equal("4", parameters["$skip"]);
        Assert.Contains("comment eq 'A&B''s'", parameters["$filter"]);
        Assert.Equal(list.HasValue, parameters["$filter"].Contains("equipment_list_type_id eq 3"));
        foreach (var field in new[] { "id", "room_template_id", "item_id", "equipment_list_type_id", "quantity", "parent_id", "comment", "custom_note" })
            Assert.Contains(field, parameters["$select"].Split(','));
        var rows = JsonSerializer.SerializeToElement(result.Data);
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal(4, rows[0].GetProperty("quantity").GetInt32());
        Assert.Equal(JsonValueKind.Null, rows[1].GetProperty("quantity").ValueKind);
        Assert.True(result.HasMore);
        Assert.Equal(6, result.NextOffset);
        Assert.Contains("not room assignments", result.Notice);
    }

    [Fact]
    public async Task MissingRoomTemplateIsNotReportedAsEmptyEquipmentList()
    {
        using var fixture = new Fixture();
        fixture.Handler.Responses.Enqueue(new(HttpStatusCode.NotFound) { Content = new StringContent("private detail") });
        var exception = await Assert.ThrowsAsync<McpException>(() =>
            fixture.Service.RoomTemplateEquipmentAsync(99, null, null, null, 25, 0, default));
        Assert.DoesNotContain("private", exception.Message);
        Assert.Single(fixture.Handler.Requests);
    }

    [Fact]
    public async Task RoomTemplateAndClassificationReadsRejectInvalidInputWithoutRequests()
    {
        using var fixture = new Fixture();
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.GetRoomTemplateAsync(0, null, default));
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.GetRoomTemplateAsync(1, ["bad&field"], default));
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.SearchRoomTemplatesAsync(null, null, 101, 0, default));
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.SearchRoomTemplatesAsync(
            [new("name", "like", Json("\"x\""))], null, 25, 0, default));
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.RoomTemplateEquipmentAsync(0, null, null, null, 25, 0, default));
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.RoomTemplateEquipmentAsync(1, 0, null, null, 25, 0, default));
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.RoomTemplateEquipmentAsync(1, null, null, ["x&$top=9"], 25, 0, default));
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.GetRoomFunctionAsync(-1, null, default));
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.SearchRoomFunctionsAsync(null, null, 25, -1, default));
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.ListRoomGroupTypesAsync(null, 0, 0, default));
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.ListRoomGroupsAsync(0, null, null, 25, 0, default));
        Assert.Empty(fixture.Handler.Requests);
    }

    [Fact]
    public async Task RoomFunctionsUseRoomFunctionEndpoints()
    {
        using var fixture = new Fixture("""[{"id":2,"no":"1.1","name":"Offices","parent":1}]""",
            """{"id":2,"no":"1.1","net_area":12.5}""");
        var search = await fixture.Service.SearchRoomFunctionsAsync([new("no", "startswith", Json("\"1.\""))], null, 25, 0, default);
        var parameters = QueryParameters(fixture.Handler.Requests[0].Uri, out var path);
        Assert.EndsWith("/roomfunctions", path);
        Assert.Equal("id,no,name,parent,room_level_depth,full_room_level_no_and_name", parameters["$select"]);
        Assert.Contains("startswith(no,'1.')", parameters["$filter"]);
        Assert.False(search.HasMore);
        var function = await fixture.Service.GetRoomFunctionAsync(2, ["no", "net_area"], default);
        Assert.Contains("/roomfunctions/2?", fixture.Handler.Requests[1].Uri);
        Assert.Contains("$select=no,net_area,id", Uri.UnescapeDataString(fixture.Handler.Requests[1].Uri));
        Assert.Equal(12.5, JsonSerializer.SerializeToElement(function.Data).GetProperty("net_area").GetDouble());
    }

    [Fact]
    public async Task RoomGroupsVerifyGroupTypeAndUseMembersEndpoint()
    {
        using var fixture = new Fixture("""[{"id":3,"name":"Departments","enable_areas":true}]""",
            """{"id":3}""", """[{"id":7,"name":"Radiology","classification_reference":"R"}]""");
        var types = await fixture.Service.ListRoomGroupTypesAsync(null, 25, 0, default);
        var typeParameters = QueryParameters(fixture.Handler.Requests[0].Uri, out var typePath);
        Assert.EndsWith("/roomgroups", typePath);
        Assert.Equal("id,name,description,classification_type,classification_url,enable_areas", typeParameters["$select"]);
        Assert.True(JsonSerializer.SerializeToElement(types.Data)[0].GetProperty("enable_areas").GetBoolean());
        var groups = await fixture.Service.ListRoomGroupsAsync(3, null, null, 25, 0, default);
        Assert.Contains("/roomgroups/3?", fixture.Handler.Requests[1].Uri);
        var parameters = QueryParameters(fixture.Handler.Requests[2].Uri, out var path);
        Assert.EndsWith("/roomgroups/3/members", path);
        Assert.Contains("classification_reference", parameters["$select"].Split(','));
        Assert.Equal("Radiology", JsonSerializer.SerializeToElement(groups.Data)[0].GetProperty("name").GetString());
    }

    [Theory]
    [InlineData("roomtemplates", "room_func_no")]
    [InlineData("roomfunctions", "no")]
    public async Task TemplateAndFunctionMetadataUseLiveProjectFields(string entity, string standardId)
    {
        var metadata = $$"""
            [{"id":"{{standardId}}","name":"Code","dataType":"string"},
             {"id":"fixture_sockets","name":"Socket count","propertyGroup":"Electrical","dataType":"integer","readOnly":false}]
            """;
        using var fixture = new Fixture(metadata, metadata);
        var fields = Assert.IsType<FieldDefinition[]>((await fixture.Service.MetadataAsync(entity, 100, 0, default)).Data);
        Assert.Contains(fields, f => f.Id == "fixture_sockets" && f.Type == "integer");
        Assert.True(fields.Single(f => f.Id == standardId).ReadOnly);
        var custom = Assert.IsType<CustomPropertyDefinition[]>(
            (await fixture.Service.SearchCustomPropertiesAsync(entity, "socket", null, 25, 0, default)).Data);
        Assert.Equal("fixture_sockets", Assert.Single(custom).Id);
        Assert.All(fixture.Handler.Requests, r =>
        {
            Assert.Equal(HttpMethod.Options, r.Method);
            Assert.EndsWith("/" + entity, r.Uri);
        });
    }

    [Fact]
    public async Task TemplateMetadataDoesNotEnableTemplateWrites()
    {
        using var fixture = new Fixture(writes: true);
        await Assert.ThrowsAsync<McpException>(() => fixture.Service.UpdateAsync("roomtemplates", 1,
            Fields("""{"name":"Changed"}"""), null, true, Approve, default));
        Assert.Empty(fixture.Handler.Requests);
    }

    private static Dictionary<string, string> QueryParameters(string value, out string path)
    {
        var uri = new Uri(value);
        path = uri.AbsolutePath;
        return uri.Query.TrimStart('?').Split('&').Select(p => p.Split('=', 2))
            .ToDictionary(p => p[0], p => Uri.UnescapeDataString(p[1]));
    }
}
