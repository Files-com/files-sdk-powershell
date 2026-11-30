using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Sdk = FilesCom.Models;

namespace FilesCom.PowerShell.Engine
{
    // Projects the SDK's AutomationApplicationAction into the module's.
    internal static class AutomationApplicationActionBridge
    {
        // The projected object keeps the connection and workspace options it was read with, for commands given it later.
        internal static Models.AutomationApplicationAction Project(Sdk.AutomationApplicationAction source, FilesConnection connection, FilesCallOptions options)
        {
            if (source == null)
            {
                return null;
            }
            return new Models.AutomationApplicationAction
            {
                BoundConnection = connection,
                BoundCallOptions = options,
                EngineModel = source,
                Application = AutomationApplicationBridge.Project(source.Application, connection, options),
                Key = source.Key,
                Name = source.Name,
                Description = source.Description,
                Fingerprint = source.Fingerprint,
                Fields = Values.JsonArray(source.Fields),
                Output = Values.Json(source.Output),
                Origins = Values.Copy(source.Origins),
                Authentication = Values.JsonArray(source.Authentication),
            };
        }
    }
}
