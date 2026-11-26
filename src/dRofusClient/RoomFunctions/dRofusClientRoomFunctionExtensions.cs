namespace dRofusClient.RoomFunctions;

/// <summary>
/// Extension methods for room function endpoints.
/// </summary>
public static class dRofusClientRoomFunctionExtensions
{
    public static Task<List<RoomFunction>> GetRoomFunctionsAsync(this IdRofusClient client, ListQuery query, CancellationToken cancellationToken = default)
        => client.GetListAsync<RoomFunction>(dRofusType.RoomFunctions.ToRequest(), query, cancellationToken);

    public static Task<RoomFunction> GetRoomFunctionAsync(this IdRofusClient client, int id, ItemQuery? query = default, CancellationToken cancellationToken = default)
        => client.GetAsync<RoomFunction>(dRofusType.RoomFunctions.CombineToRequest(id), query, cancellationToken);
}
