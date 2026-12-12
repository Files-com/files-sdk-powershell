using System;
using System.Collections.Generic;
using System.Management.Automation;
using FilesCom.PowerShell.Binding;
using FilesCom.PowerShell.Engine;
using FilesCom.PowerShell.Runtime;

namespace FilesCom.PowerShell.Commands
{
    /// <summary>
    /// Show Automation Form Filler Preview.
    /// </summary>
    [Cmdlet("Get", "FilesAutomationFormFillerPreview")]
    [OutputType(typeof(Models.AutomationFormFillerPreview))]
    public sealed class GetFilesAutomationFormFillerPreviewCommand : FilesApiCmdlet
    {
        /// <summary>
        /// Automation Form Filler Preview ID.
        /// </summary>
        [Parameter(Mandatory = true, Position = 0)]
        [FilesInteger]
        [ValidateNotNull]
        public long Id { get; set; }

        /// <summary>Show Automation Form Filler Preview.</summary>
        protected override void Execute()
        {
            FilesConnection connection = ResolveConnection();
            long id = Id;
            ErrorTarget = id;
            Dictionary<string, object> parameters = FindParameters();
            Models.AutomationFormFillerPreview result = Run(connection, token => AutomationFormFillerPreviewBridge.FindAsync(connection, id, parameters, CallOptions, token));
            WriteObject(result);
        }

        private Dictionary<string, object> FindParameters()
        {
            var parameters = new Dictionary<string, object>();
            return parameters;
        }
    }

    /// <summary>
    /// Create Automation Form Filler Preview.
    /// </summary>
    [Cmdlet("New", "FilesAutomationFormFillerPreview", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Models.AutomationFormFillerPreview))]
    public sealed class NewFilesAutomationFormFillerPreviewCommand : FilesApiCmdlet
    {
        /// <summary>
        /// Operation: inspect or preview.
        /// </summary>
        [Parameter(Mandatory = true)]
        [AllowEmptyString]
        [ValidateNotNull]
        public string Mode { get; set; }

        /// <summary>
        /// DOCX, XLSX, or PDF template file path.
        /// </summary>
        [Parameter(Mandatory = true)]
        [AllowEmptyString]
        [ValidateNotNull]
        public string TemplateFile { get; set; }

        /// <summary>
        /// TransformScript mapping script. Required for PDF templates.
        /// </summary>
        [Parameter()]
        [ValidateNotNull]
        public string MappingScript { get; set; }

        /// <summary>
        /// Flatten filled PDF fields.
        /// </summary>
        [Parameter()]
        [ValidateNotNull]
        public bool? FlattenPdf { get; set; }

        /// <summary>
        /// Automatically size PDF text fields to fit their values.
        /// </summary>
        [Parameter()]
        [ValidateNotNull]
        public bool? ShrinkPdfText { get; set; }

        /// <summary>Create Automation Form Filler Preview.</summary>
        protected override void Execute()
        {
            FilesConnection connection = ResolveConnection();
            Dictionary<string, object> parameters = CreateParameters();
            if (!ShouldProcessOn(connection, "Automation form filler preview"))
            {
                return;
            }
            Models.AutomationFormFillerPreview result = Run(connection, token => AutomationFormFillerPreviewBridge.CreateAsync(connection, parameters, CallOptions, token));
            WriteObject(result);
        }

        private Dictionary<string, object> CreateParameters()
        {
            var parameters = new Dictionary<string, object>();
            if (IsBound(nameof(Mode)))
            {
                parameters["mode"] = Mode;
            }
            if (IsBound(nameof(TemplateFile)))
            {
                parameters["template_file"] = TemplateFile;
            }
            if (IsBound(nameof(MappingScript)))
            {
                parameters["mapping_script"] = MappingScript;
            }
            if (IsBound(nameof(FlattenPdf)))
            {
                parameters["flatten_pdf"] = FlattenPdf.Value;
            }
            if (IsBound(nameof(ShrinkPdfText)))
            {
                parameters["shrink_pdf_text"] = ShrinkPdfText.Value;
            }
            return parameters;
        }
    }
}
