namespace dRofusClient.RoomTemplates;

/// <summary>
/// Represents a Room Template in dRofus. Template room data fields that are not modelled here
/// are available through <see cref="dRofusDto.AdditionalProperties"/> when selected.
/// </summary>
public record RoomTemplate : dRofusIdDto
{
    /// <summary>General: Template Name</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }
    public const string NameField = "name";

    /// <summary>General: Code</summary>
    [JsonPropertyName("room_func_no")]
    public string? RoomFunctionNumber { get; init; }
    public const string RoomFunctionNumberField = "room_func_no";

    /// <summary>General: Description</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }
    public const string DescriptionField = "description";

    /// <summary>General: Note</summary>
    [JsonPropertyName("note")]
    public string? Note { get; init; }
    public const string NoteField = "note";

    /// <summary>General: Standard Area</summary>
    [JsonPropertyName("programmed_area")]
    public double? ProgrammedArea { get; init; }
    public const string ProgrammedAreaField = "programmed_area";

    /// <summary>Log History: Created</summary>
    [JsonPropertyName("created")]
    public DateTime? Created { get; init; }
    public const string CreatedField = "created";
}
