using System;
using System.Collections.Generic;

namespace FilesCom.PowerShell.Models
{
    /// <summary>
    /// A Files.com application connection.
    /// </summary>
    public sealed class ApplicationConnection : FilesObject
    {
        internal ApplicationConnection()
        {
        }

        /// <summary>
        /// Connection ID.
        /// </summary>
        public long? Id { get; internal set; }

        /// <summary>
        /// Workspace that owns this connection.
        /// </summary>
        public long? WorkspaceId { get; internal set; }

        /// <summary>
        /// Connection display name.
        /// </summary>
        public string Name { get; internal set; }

        /// <summary>
        /// Application key from the Automation applications list.
        /// </summary>
        public string ApplicationKey { get; internal set; }

        /// <summary>
        /// HTTPS origin for this connection.
        /// </summary>
        public string Origin { get; internal set; }

        /// <summary>
        /// ID of the credential in the Secret Store, if the connection uses a credential.
        /// </summary>
        public long? SecretId { get; internal set; }

        /// <summary>
        /// Current credential type and placement, without the secret value.
        /// </summary>
        public object Authentication { get; internal set; }

        /// <summary>
        /// Time the connection was created.
        /// </summary>
        public DateTime? CreatedAt { get; internal set; }

        /// <summary>
        /// Time the connection was updated.
        /// </summary>
        public DateTime? UpdatedAt { get; internal set; }

        // Takes the values Files.com returned for this same resource after a change, so an -InputObject shows its
        // resource as it now is. The object keeps its connection.
        internal void CopyFrom(ApplicationConnection source)
        {
            Id = source.Id;
            WorkspaceId = source.WorkspaceId;
            Name = source.Name;
            ApplicationKey = source.ApplicationKey;
            Origin = source.Origin;
            SecretId = source.SecretId;
            Authentication = source.Authentication;
            CreatedAt = source.CreatedAt;
            UpdatedAt = source.UpdatedAt;
        }
    }
}
