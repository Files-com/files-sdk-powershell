using System;
using System.Collections.Generic;

namespace FilesCom.PowerShell.Models
{
    /// <summary>
    /// A Files.com automation application action.
    /// </summary>
    public sealed class AutomationApplicationAction : FilesObject
    {
        internal AutomationApplicationAction()
        {
        }

        /// <summary>
        /// Application that provides the action.
        /// </summary>
        public Models.AutomationApplication Application { get; internal set; }

        /// <summary>
        /// Stable action key within the application.
        /// </summary>
        public string Key { get; internal set; }

        /// <summary>
        /// Action display name.
        /// </summary>
        public string Name { get; internal set; }

        /// <summary>
        /// What the action does.
        /// </summary>
        public string Description { get; internal set; }

        /// <summary>
        /// Fingerprint of the action contract shown to the author.
        /// </summary>
        public string Fingerprint { get; internal set; }

        /// <summary>
        /// Normalized input fields.
        /// </summary>
        public object[] Fields { get; internal set; }

        /// <summary>
        /// Normalized output schema.
        /// </summary>
        public object Output { get; internal set; }

        /// <summary>
        /// HTTPS origins supported by this action.
        /// </summary>
        public string[] Origins { get; internal set; }

        /// <summary>
        /// Authentication types accepted by this action.
        /// </summary>
        public object[] Authentication { get; internal set; }
    }
}
