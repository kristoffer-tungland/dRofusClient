using dRofusClient.Options;
using dRofusClient.Revit.Utils;
using dRofusClient.ApiLogs;

namespace dRofusClient.Systems
{
    /// <summary>
    /// Synchronous extension methods for working with System resources using the IdRofusClient.
    /// </summary>
    public static class dRofusClientRevitSystemExtensions
    {
        /// <summary>
        /// Retrieves logs for all systems.
        /// </summary>
        public static List<ApiLogs.SystemLog> GetSystemLogs(this IdRofusClient client, ListQuery query, CancellationToken cancellationToken = default)
        {
            return AsyncUtil.RunSync(() => client.GetSystemLogsAsync(query, cancellationToken));
        }

        /// <summary>
        /// Retrieves logs for a specific system.
        /// </summary>
        public static List<ApiLogs.SystemLog> GetSystemLogs(this IdRofusClient client, int id, ListQuery query, CancellationToken cancellationToken = default)
        {
            return AsyncUtil.RunSync(() => client.GetSystemLogsAsync(id, query, cancellationToken));
        }
        
        /// <summary>
        /// Retrieves a list of systems.
        /// </summary>
        public static List<SystemInstance> GetSystems(this IdRofusClient client, ListQuery query, CancellationToken cancellationToken = default)
        {
            return AsyncUtil.RunSync(() => client.GetSystemsAsync(query, cancellationToken));
        }
        
        /// <summary>
        /// Retrieves a specific system.
        /// </summary>
        public static SystemInstance GetSystem(this IdRofusClient client, int id, ItemQuery? query = default, CancellationToken cancellationToken = default)
        {
            return AsyncUtil.RunSync(() => client.GetSystemAsync(id, query, cancellationToken));
        }
        
        /// <summary>
        /// Updates a system.
        /// </summary>
        public static SystemInstance UpdateSystem(this IdRofusClient client, SystemInstance system, CancellationToken cancellationToken = default)
        {
            return AsyncUtil.RunSync(() => client.UpdateSystemAsync(system, cancellationToken));
        }
        
        /// <summary>
        /// Deletes a system by id.
        /// </summary>
        public static void DeleteSystem(this IdRofusClient client, int id, CancellationToken cancellationToken = default)
        {
            AsyncUtil.RunSync(() => client.DeleteSystemAsync(id, cancellationToken));
        }
        
        /// <summary>
        /// Retrieves components for a specific system.
        /// </summary>
        public static List<SystemComponents.Component> GetSystemComponents(this IdRofusClient client, int id, ListQuery query, CancellationToken cancellationToken = default)
        {
            return AsyncUtil.RunSync(() => client.GetSystemComponentsAsync(id, query, cancellationToken));
        }
        
        /// <summary>
        /// Adds occurrences as components of the specified system synchronously.
        /// Occurrences that already are components are left as they are, unless <paramref name="isLocked"/> is given.
        /// Requests with more than <see cref="AddSystemComponentsRequest.MaxOccurrencesPerRequest"/> ids are split into several calls.
        /// </summary>
        /// <param name="client">The client.</param>
        /// <param name="systemId">The id of the system.</param>
        /// <param name="occurrenceIds">The ids of the occurrences to add.</param>
        /// <param name="isLocked">Optional sync lock for the memberships. If <c>null</c>, new memberships are unlocked and existing locks are left unchanged.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        public static void AddSystemComponents(this IdRofusClient client, int systemId, IEnumerable<int> occurrenceIds, bool? isLocked = null, CancellationToken cancellationToken = default)
        {
            AsyncUtil.RunSync(() => client.AddSystemComponentsAsync(systemId, occurrenceIds, isLocked, cancellationToken));
        }

        /// <summary>
        /// Adds a single occurrence as a component of the specified system synchronously.
        /// </summary>
        public static void AddSystemComponent(this IdRofusClient client, int systemId, int occurrenceId, bool? isLocked = null, CancellationToken cancellationToken = default)
        {
            AsyncUtil.RunSync(() => client.AddSystemComponentAsync(systemId, occurrenceId, isLocked, cancellationToken));
        }

        /// <summary>
        /// Removes an occurrence from the components of the specified system synchronously.
        /// </summary>
        /// <param name="client">The client.</param>
        /// <param name="systemId">The id of the system.</param>
        /// <param name="occurrenceId">The id of the occurrence to remove.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        public static void RemoveSystemComponent(this IdRofusClient client, int systemId, int occurrenceId, CancellationToken cancellationToken = default)
        {
            AsyncUtil.RunSync(() => client.RemoveSystemComponentAsync(systemId, occurrenceId, cancellationToken));
        }

        /// <summary>
        /// Retrieves files for a system.
        /// </summary>
        public static List<Files.FileDetails> GetSystemFiles(this IdRofusClient client, int id, ListQuery query, CancellationToken cancellationToken = default)
        {
            return AsyncUtil.RunSync(() => client.GetSystemFilesAsync(id, query, cancellationToken));
        }
    }
}

