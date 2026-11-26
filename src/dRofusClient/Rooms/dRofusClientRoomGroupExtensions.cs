namespace dRofusClient.Rooms;

/// <summary>
/// Extension methods for room group type and room group endpoints.
/// </summary>
public static class dRofusClientRoomGroupExtensions
{
    public static Task<List<RoomGroupType>> GetRoomGroupTypesAsync(this IdRofusClient client, ListQuery query, CancellationToken cancellationToken = default)
        => client.GetListAsync<RoomGroupType>(dRofusType.RoomGroups.ToRequest(), query, cancellationToken);

    public static Task<RoomGroupType> GetRoomGroupTypeAsync(this IdRofusClient client, int id, ItemQuery? query = default, CancellationToken cancellationToken = default)
        => client.GetAsync<RoomGroupType>(dRofusType.RoomGroups.CombineToRequest(id), query, cancellationToken);

    /// <summary>Gets the room groups that belong to a room group type.</summary>
    public static Task<List<RoomGroup>> GetRoomGroupsAsync(this IdRofusClient client, int groupTypeId, ListQuery query, CancellationToken cancellationToken = default)
        => client.GetListAsync<RoomGroup>(dRofusType.RoomGroups.CombineToRequest(groupTypeId, "members"), query, cancellationToken);
}
