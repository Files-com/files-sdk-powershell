using System;
using System.Collections.Generic;

namespace FilesCom.PowerShell.Models
{
    /// <summary>
    /// A Files.com automation form filler preview.
    /// </summary>
    public sealed class AutomationFormFillerPreview : FilesObject
    {
        internal AutomationFormFillerPreview()
        {
        }

        /// <summary>
        /// Form Filler inspection or preview ID.
        /// </summary>
        public long? Id { get; internal set; }

        /// <summary>
        /// Workspace ID. `0` means the default workspace.
        /// </summary>
        public long? WorkspaceId { get; internal set; }

        /// <summary>
        /// Operation: inspect or preview.
        /// </summary>
        public string Mode { get; internal set; }

        /// <summary>
        /// Status: pending, processing, completed, or failed.
        /// </summary>
        public string Status { get; internal set; }

        /// <summary>
        /// Template format: docx, xlsx, or pdf.
        /// </summary>
        public string Format { get; internal set; }

        /// <summary>
        /// Placeholders and block tags with their document locations, or named PDF fields with their types, options, and maximum text lengths.
        /// </summary>
        public object[] Fields { get; internal set; }

        /// <summary>
        /// Failure type and message.
        /// </summary>
        public object Error { get; internal set; }

        /// <summary>
        /// Signed PDF preview URL valid for ten minutes.
        /// </summary>
        public string PreviewUrl { get; internal set; }

        /// <summary>
        /// Creation time. Records and generated files expire after 24 hours.
        /// </summary>
        public DateTime? CreatedAt { get; internal set; }
    }
}
