using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Sdk = FilesCom.Models;

namespace FilesCom.PowerShell.Engine
{
    // Runs AutomationFormFillerPreview operations with the SDK and projects the SDK's AutomationFormFillerPreview into the module's.
    internal static class AutomationFormFillerPreviewBridge
    {
        // The projected object keeps the connection and workspace options it was read with, for commands given it later.
        internal static Models.AutomationFormFillerPreview Project(Sdk.AutomationFormFillerPreview source, FilesConnection connection, FilesCallOptions options)
        {
            if (source == null)
            {
                return null;
            }
            return new Models.AutomationFormFillerPreview
            {
                BoundConnection = connection,
                BoundCallOptions = options,
                EngineModel = source,
                Id = source.Id,
                WorkspaceId = source.WorkspaceId,
                Mode = source.Mode,
                Status = source.Status,
                Format = source.Format,
                Fields = Values.JsonArray(source.Fields),
                Error = Values.Json(source.Error),
                PreviewUrl = source.PreviewUrl,
                CreatedAt = Values.Utc(source.CreatedAt),
            };
        }

        internal static Task<Models.AutomationFormFillerPreview> FindAsync(FilesConnection connection, long id, Dictionary<string, object> parameters, FilesCallOptions options, CancellationToken cancellationToken)
        {
            return EngineCall.RunAsync(connection, options, cancellationToken, (client, requestOptions, token) => client.AutomationFormFillerPreviews.FindAsync(id, parameters, requestOptions, token), source => AutomationFormFillerPreviewBridge.Project(source, connection, options));
        }

        internal static Task<Models.AutomationFormFillerPreview> CreateAsync(FilesConnection connection, Dictionary<string, object> parameters, FilesCallOptions options, CancellationToken cancellationToken)
        {
            return EngineCall.RunAsync(connection, options, cancellationToken, (client, requestOptions, token) => client.AutomationFormFillerPreviews.CreateAsync(parameters, requestOptions, token), source => AutomationFormFillerPreviewBridge.Project(source, connection, options));
        }
    }
}
