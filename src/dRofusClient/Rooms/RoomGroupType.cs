namespace dRofusClient.Rooms;

/// <summary>
/// Represents a Room Group Type (a classification of room groups) in dRofus.
/// </summary>
public record RoomGroupType : dRofusIdDto
{
    /// <summary>General: Name</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }
    public const string NameField = "name";

    /// <summary>General: Description</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }
    public const string DescriptionField = "description";

    /// <summary>General: Type</summary>
    [JsonPropertyName("classification_type")]
    public string? ClassificationType { get; init; }
    public const string ClassificationTypeField = "classification_type";

    /// <summary>General: Url</summary>
    [JsonPropertyName("classification_url")]
    public string? ClassificationUrl { get; init; }
    public const string ClassificationUrlField = "classification_url";

    /// <summary>General: Enable areas</summary>
    [JsonPropertyName("enable_areas")]
    public bool? EnableAreas { get; init; }
    public const string EnableAreasField = "enable_areas";

    /// <summary>General: Created</summary>
    [JsonPropertyName("created")]
    public DateTime? Created { get; init; }
    public const string CreatedField = "created";
}
