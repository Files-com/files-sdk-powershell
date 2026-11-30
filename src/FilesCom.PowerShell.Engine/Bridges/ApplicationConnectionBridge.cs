using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Sdk = FilesCom.Models;

namespace FilesCom.PowerShell.Engine
{
    // Runs ApplicationConnection operations with the SDK and projects the SDK's ApplicationConnection into the module's.
    internal static class ApplicationConnectionBridge
    {
        // The projected object keeps the connection and workspace options it was read with, for commands given it later.
        internal static Models.ApplicationConnection Project(Sdk.ApplicationConnection source, FilesConnection connection, FilesCallOptions options)
        {
            if (source == null)
            {
                return null;
            }
            return new Models.ApplicationConnection
            {
                BoundConnection = connection,
                BoundCallOptions = options,
                EngineModel = source,
                Id = source.Id,
                WorkspaceId = source.WorkspaceId,
                Name = source.Name,
                ApplicationKey = source.ApplicationKey,
                Origin = source.Origin,
                SecretId = source.SecretId,
                Authentication = Values.Json(source.Authentication),
                CreatedAt = Values.Utc(source.CreatedAt),
                UpdatedAt = Values.Utc(source.UpdatedAt),
            };
        }

        internal static FilesPageSource<Models.ApplicationConnection> List(FilesConnection connection, Dictionary<string, object> parameters, FilesCallOptions options)
        {
            return EngineCall.Pages(connection, options, (client, requestOptions) => client.ApplicationConnections.List(parameters, requestOptions), source => ApplicationConnectionBridge.Project(source, connection, options));
        }

        internal static Task<Models.ApplicationConnection> FindAsync(FilesConnection connection, long id, Dictionary<string, object> parameters, FilesCallOptions options, CancellationToken cancellationToken)
        {
            return EngineCall.RunAsync(connection, options, cancellationToken, (client, requestOptions, token) => client.ApplicationConnections.FindAsync(id, parameters, requestOptions, token), source => ApplicationConnectionBridge.Project(source, connection, options));
        }

        internal static Task<Models.ApplicationConnection> CreateAsync(FilesConnection connection, Dictionary<string, object> parameters, FilesCallOptions options, CancellationToken cancellationToken)
        {
            return EngineCall.RunAsync(connection, options, cancellationToken, (client, requestOptions, token) => client.ApplicationConnections.CreateAsync(parameters, requestOptions, token), source => ApplicationConnectionBridge.Project(source, connection, options));
        }

        internal static Task<Models.ApplicationConnection> UpdateAsync(FilesConnection connection, long id, Dictionary<string, object> parameters, FilesCallOptions options, object retained, CancellationToken cancellationToken)
        {
            return EngineCall.RunAsync(connection, options, cancellationToken, (client, requestOptions, token) => retained is Sdk.ApplicationConnection model ? model.UpdateAsync(parameters, token) : client.ApplicationConnections.UpdateAsync(id, parameters, requestOptions, token), source => ApplicationConnectionBridge.Project(source, connection, options));
        }

        internal static Task DeleteAsync(FilesConnection connection, long id, Dictionary<string, object> parameters, FilesCallOptions options, object retained, CancellationToken cancellationToken)
        {
            return EngineCall.RunAsync(connection, options, cancellationToken, (client, requestOptions, token) => retained is Sdk.ApplicationConnection model ? model.DeleteAsync(parameters, token) : client.ApplicationConnections.DeleteAsync(id, parameters, requestOptions, token));
        }
    }
}
