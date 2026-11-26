namespace dRofusClient.RoomFunctions;

/// <summary>
/// Represents a Room Function (functional hierarchy node) in dRofus.
/// </summary>
public record RoomFunction : dRofusIdDto
{
    /// <summary>General: Number</summary>
    [JsonPropertyName("no")]
    public string? Number { get; init; }
    public const string NumberField = "no";

    /// <summary>General: Name</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }
    public const string NameField = "name";

    /// <summary>General: Belongs to</summary>
    [JsonPropertyName("parent")]
    public int? Parent { get; init; }
    public const string ParentField = "parent";

    /// <summary>General: Depth</summary>
    [JsonPropertyName("room_level_depth")]
    public int? RoomLevelDepth { get; init; }
    public const string RoomLevelDepthField = "room_level_depth";

    /// <summary>General: Full number</summary>
    [JsonPropertyName("full_room_level_no")]
    public string? FullRoomLevelNumber { get; init; }
    public const string FullRoomLevelNumberField = "full_room_level_no";

    /// <summary>General: Full number and name</summary>
    [JsonPropertyName("full_room_level_no_and_name")]
    public string? FullRoomLevelNumberAndName { get; init; }
    public const string FullRoomLevelNumberAndNameField = "full_room_level_no_and_name";

    /// <summary>Planned Areas: Net</summary>
    [JsonPropertyName("net_area")]
    public double? NetArea { get; init; }
    public const string NetAreaField = "net_area";

    /// <summary>Planned Areas: Gross</summary>
    [JsonPropertyName("gross_area")]
    public double? GrossArea { get; init; }
    public const string GrossAreaField = "gross_area";

    /// <summary>Planned Areas: Gross/Net factor</summary>
    [JsonPropertyName("gross_net_factor")]
    public double? GrossNetFactor { get; init; }
    public const string GrossNetFactorField = "gross_net_factor";

    /// <summary>Designed Areas: Gross</summary>
    [JsonPropertyName("designed_gross_area")]
    public double? DesignedGrossArea { get; init; }
    public const string DesignedGrossAreaField = "designed_gross_area";

    /// <summary>General: Color</summary>
    [JsonPropertyName("color")]
    public string? Color { get; init; }
    public const string ColorField = "color";

    /// <summary>General: Project ID</summary>
    [JsonPropertyName("project_id")]
    public string? ProjectId { get; init; }
    public const string ProjectIdField = "project_id";
}
