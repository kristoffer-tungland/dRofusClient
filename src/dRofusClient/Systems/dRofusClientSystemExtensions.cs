namespace dRofusClient.Systems;

/// <summary>
/// Extension methods for system related endpoints.
/// </summary>
public static class dRofusClientSystemExtensions
{
    /// <summary>
    /// Retrieves logs for all systems.
    /// </summary>
    public static Task<List<ApiLogs.SystemLog>> GetSystemLogsAsync(this IdRofusClient client, ListQuery query, CancellationToken cancellationToken = default)
    {
        var request = dRofusType.Systems.CombineToRequest("logs");
        return client.GetListAsync<ApiLogs.SystemLog>(request, query, cancellationToken);
    }

    /// <summary>
    /// Retrieves logs for a specific system.
    /// </summary>
    public static Task<List<ApiLogs.SystemLog>> GetSystemLogsAsync(this IdRofusClient client, int id, ListQuery query, CancellationToken cancellationToken = default)
    {
        var request = dRofusType.Systems.CombineToRequest(id, "logs");
        return client.GetListAsync<ApiLogs.SystemLog>(request, query, cancellationToken);
    }

    /// <summary>
    /// Retrieves a list of systems.
    /// </summary>
    public static Task<List<SystemInstance>> GetSystemsAsync(this IdRofusClient client, ListQuery query, CancellationToken cancellationToken = default)
    {
        return client.GetListAsync<SystemInstance>(dRofusType.Systems.ToRequest(), query, cancellationToken);
    }

    /// <summary>
    /// Retrieves the specified system by id.
    /// </summary>
    public static Task<SystemInstance> GetSystemAsync(this IdRofusClient client, int id, ItemQuery? query = default, CancellationToken cancellationToken = default)
    {
        return client.GetAsync<SystemInstance>(dRofusType.Systems.CombineToRequest(id), query, cancellationToken);
    }

    /// <summary>
    /// Updates an existing system.
    /// </summary>
    public static async Task<SystemInstance> UpdateSystemAsync(this IdRofusClient client, SystemInstance system, CancellationToken cancellationToken = default)
    {
        system = system.ClearReadOnlyFields();
        var patchOptions = system.ToPatchRequest();
        SystemInstance? result = null;
        if (patchOptions.Body is not null && patchOptions.Body != "{}")
            result = await client.PatchAsync<SystemInstance>(dRofusType.Systems.CombineToRequest(system.Id), patchOptions, cancellationToken);
        result ??= system with { Id = system.Id };
        return result;
    }

    /// <summary>
    /// Deletes the specified system.
    /// </summary>
    public static Task DeleteSystemAsync(this IdRofusClient client, int id, CancellationToken cancellationToken = default)
    {
        return client.DeleteAsync<SystemInstance>(dRofusType.Systems.CombineToRequest(id), null, cancellationToken);
    }

    /// <summary>
    /// Retrieves components that belong to a system.
    /// </summary>
    public static Task<List<SystemComponents.Component>> GetSystemComponentsAsync(this IdRofusClient client, int id, ListQuery query, CancellationToken cancellationToken = default)
    {
        var request = dRofusType.Systems.CombineToRequest(id, "components");
        return client.GetListAsync<SystemComponents.Component>(request, query, cancellationToken);
    }

    /// <summary>
    /// Adds occurrences as components of the specified system.
    /// Occurrences that already are components are left as they are, unless <paramref name="isLocked"/> is given.
    /// Requests with more than <see cref="AddSystemComponentsRequest.MaxOccurrencesPerRequest"/> ids are split into several calls.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="systemId">The id of the system.</param>
    /// <param name="occurrenceIds">The ids of the occurrences to add.</param>
    /// <param name="isLocked">Optional sync lock for the memberships. If <c>null</c>, new memberships are unlocked and existing locks are left unchanged.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    public static async Task AddSystemComponentsAsync(this IdRofusClient client, int systemId, IEnumerable<int> occurrenceIds, bool? isLocked = null, CancellationToken cancellationToken = default)
    {
        if (occurrenceIds is null)
            throw new ArgumentNullException(nameof(occurrenceIds));

        var ids = occurrenceIds.Distinct().ToList();
        if (ids.Count == 0)
            return;

        var (db, pr) = client.GetDatabaseAndProjectId();
        var url = $"/api/{db}/{pr}/" + dRofusType.Systems.CombineToRequest(systemId, "components");

        for (var i = 0; i < ids.Count; i += AddSystemComponentsRequest.MaxOccurrencesPerRequest)
        {
            var body = new AddSystemComponentsRequest
            {
                OccurrenceIds = ids.Skip(i).Take(AddSystemComponentsRequest.MaxOccurrencesPerRequest).ToList(),
                IsLocked = isLocked
            };

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(Json.Serialize(body), System.Text.Encoding.UTF8, "application/json")
            };
            var response = await client.HttpClient.SendAsync(request, cancellationToken);
            await response.EnsureSuccessWithBodyAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Adds a single occurrence as a component of the specified system.
    /// </summary>
    public static Task AddSystemComponentAsync(this IdRofusClient client, int systemId, int occurrenceId, bool? isLocked = null, CancellationToken cancellationToken = default)
    {
        return client.AddSystemComponentsAsync(systemId, new[] { occurrenceId }, isLocked, cancellationToken);
    }

    /// <summary>
    /// Removes an occurrence from the components of the specified system.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="systemId">The id of the system.</param>
    /// <param name="occurrenceId">The id of the occurrence to remove.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    public static async Task RemoveSystemComponentAsync(this IdRofusClient client, int systemId, int occurrenceId, CancellationToken cancellationToken = default)
    {
        var (db, pr) = client.GetDatabaseAndProjectId();
        var url = $"/api/{db}/{pr}/" + dRofusType.Systems.CombineToRequest(systemId, "components", occurrenceId.ToString());
        var request = new HttpRequestMessage(HttpMethod.Delete, url);
        var response = await client.HttpClient.SendAsync(request, cancellationToken);
        await response.EnsureSuccessWithBodyAsync(cancellationToken);
    }

    /// <summary>
    /// Retrieves files associated with a system.
    /// </summary>
    public static Task<List<Files.FileDetails>> GetSystemFilesAsync(this IdRofusClient client, int id, ListQuery query, CancellationToken cancellationToken = default)
    {
        var request = dRofusType.Systems.CombineToRequest(id, "files");
        return client.GetListAsync<Files.FileDetails>(request, query, cancellationToken);
    }
}
