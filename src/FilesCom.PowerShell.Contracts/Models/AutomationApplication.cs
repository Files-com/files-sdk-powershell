using System;
using System.Collections.Generic;

namespace FilesCom.PowerShell.Models
{
    /// <summary>
    /// A Files.com automation application.
    /// </summary>
    public sealed class AutomationApplication : FilesObject
    {
        internal AutomationApplication()
        {
        }

        /// <summary>
        /// Stable application key.
        /// </summary>
        public string Key { get; internal set; }

        /// <summary>
        /// Application display name.
        /// </summary>
        public string Name { get; internal set; }

        /// <summary>
        /// Application branding key.
        /// </summary>
        public string Brand { get; internal set; }

        /// <summary>
        /// URL of the application's square logo image.
        /// </summary>
        public string LogoUrl { get; internal set; }
    }
}
