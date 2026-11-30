using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Sdk = FilesCom.Models;

namespace FilesCom.PowerShell.Engine
{
    // Projects the SDK's AutomationApplication into the module's.
    internal static class AutomationApplicationBridge
    {
        // The projected object keeps the connection and workspace options it was read with, for commands given it later.
        internal static Models.AutomationApplication Project(Sdk.AutomationApplication source, FilesConnection connection, FilesCallOptions options)
        {
            if (source == null)
            {
                return null;
            }
            return new Models.AutomationApplication
            {
                BoundConnection = connection,
                BoundCallOptions = options,
                EngineModel = source,
                Key = source.Key,
                Name = source.Name,
                Brand = source.Brand,
                LogoUrl = source.LogoUrl,
            };
        }
    }
}
