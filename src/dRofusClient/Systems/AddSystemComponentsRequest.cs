namespace dRofusClient.Systems;

/// <summary>
/// Request body for adding occurrences as components of a system
/// (<c>POST systems/{id}/components</c>).
/// </summary>
public record AddSystemComponentsRequest
{
    /// <summary>
    /// The maximum number of occurrence ids the API accepts in one request.
    /// </summary>
    public const int MaxOccurrencesPerRequest = 1000;

    /// <summary>
    /// Ids of the occurrences to add. Occurrences that already are components are left as they are.
    /// </summary>
    [JsonPropertyName("occurrence_ids")]
    public List<int> OccurrenceIds { get; init; } = new();

    /// <summary>
    /// Sync lock for the memberships (locked memberships are not changed by external sync).
    /// If <c>null</c>, new memberships are unlocked and existing locks are left unchanged.
    /// </summary>
    [JsonPropertyName("is_locked")]
    public bool? IsLocked { get; init; }
}
