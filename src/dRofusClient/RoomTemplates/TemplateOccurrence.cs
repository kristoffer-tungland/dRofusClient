namespace dRofusClient.RoomTemplates;

/// <summary>
/// Represents an equipment list entry (template occurrence) on a Room Template.
/// </summary>
public record TemplateOccurrence : dRofusIdDto
{
    /// <summary>General: Template ID</summary>
    [JsonPropertyName("room_template_id")]
    public int? RoomTemplateId { get; init; }
    public const string RoomTemplateIdField = "room_template_id";

    /// <summary>General: Item ID</summary>
    [JsonPropertyName("item_id")]
    public int? ItemId { get; init; }
    public const string ItemIdField = "item_id";

    /// <summary>General: Item List Type ID</summary>
    [JsonPropertyName("equipment_list_type_id")]
    public int? EquipmentListTypeId { get; init; }
    public const string EquipmentListTypeIdField = "equipment_list_type_id";

    /// <summary>General: Quantity</summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; init; }
    public const string QuantityField = "quantity";

    /// <summary>General: Parent ID</summary>
    [JsonPropertyName("parent_id")]
    public int? ParentId { get; init; }
    public const string ParentIdField = "parent_id";

    /// <summary>General: Comment</summary>
    [JsonPropertyName("comment")]
    public string? Comment { get; init; }
    public const string CommentField = "comment";
}
