namespace dRofusClient.RoomTemplates;

/// <summary>
/// Extension methods for room template endpoints.
/// </summary>
public static class dRofusClientRoomTemplateExtensions
{
    public static Task<List<RoomTemplate>> GetRoomTemplatesAsync(this IdRofusClient client, ListQuery query, CancellationToken cancellationToken = default)
        => client.GetListAsync<RoomTemplate>(dRofusType.RoomTemplates.ToRequest(), query, cancellationToken);

    public static Task<RoomTemplate> GetRoomTemplateAsync(this IdRofusClient client, int id, ItemQuery? query = default, CancellationToken cancellationToken = default)
        => client.GetAsync<RoomTemplate>(dRofusType.RoomTemplates.CombineToRequest(id), query, cancellationToken);

    /// <summary>Gets the equipment list (template occurrences) of a room template.</summary>
    public static Task<List<TemplateOccurrence>> GetRoomTemplateOccurrencesAsync(this IdRofusClient client, int id, ListQuery query, CancellationToken cancellationToken = default)
        => client.GetListAsync<TemplateOccurrence>(dRofusType.RoomTemplates.CombineToRequest(id, "templateoccurrences"), query, cancellationToken);
}
