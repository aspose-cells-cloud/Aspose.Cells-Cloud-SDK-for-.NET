// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PdfSecurityOptions.cs">
//   Copyright (c) 2026 Aspose.Cells Cloud
// </copyright>
// <summary>
//   Permission is hereby granted, free of charge, to any person obtaining a copy
//  of this software and associated documentation files (the "Software"), to deal
//  in the Software without restriction, including without limitation the rights
//  to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//  copies of the Software, and to permit persons to whom the Software is
//  furnished to do so, subject to the following conditions:
// 
//  The above copyright notice and this permission notice shall be included in all
//  copies or substantial portions of the Software.
// 
//  THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//  IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
//  FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
//  AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
//  LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
//  OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
//  SOFTWARE.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Aspose.Cells.Cloud.SDK.Model
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Options for encrypting and access permissions for a PDF document.            PDF/A does not allow
    /// security setting.
    /// </summary>
    public class PdfSecurityOptions
    {
        /// <summary>
        /// Gets or sets AnnotationsPermission.
        /// </summary>
        [JsonPropertyName("AnnotationsPermission")]
        public bool? AnnotationsPermission { get; set; }

        /// <summary>
        /// Gets or sets AssembleDocumentPermission.
        /// </summary>
        [JsonPropertyName("AssembleDocumentPermission")]
        public bool? AssembleDocumentPermission { get; set; }

        /// <summary>
        /// Gets or sets ExtractContentPermission.
        /// </summary>
        [JsonPropertyName("ExtractContentPermission")]
        public bool? ExtractContentPermission { get; set; }

        /// <summary>
        /// Gets or sets FillFormsPermission.
        /// </summary>
        [JsonPropertyName("FillFormsPermission")]
        public bool? FillFormsPermission { get; set; }

        /// <summary>
        /// Gets or sets FullQualityPrintPermission.
        /// </summary>
        [JsonPropertyName("FullQualityPrintPermission")]
        public bool? FullQualityPrintPermission { get; set; }

        /// <summary>
        /// Gets or sets ModifyDocumentPermission.
        /// </summary>
        [JsonPropertyName("ModifyDocumentPermission")]
        public bool? ModifyDocumentPermission { get; set; }

        /// <summary>
        /// Gets or sets OwnerPassword.
        /// </summary>
        [JsonPropertyName("OwnerPassword")]
        public string? OwnerPassword { get; set; }

        /// <summary>
        /// Gets or sets PrintPermission.
        /// </summary>
        [JsonPropertyName("PrintPermission")]
        public bool? PrintPermission { get; set; }

        /// <summary>
        /// Gets or sets UserPassword.
        /// </summary>
        [JsonPropertyName("UserPassword")]
        public string? UserPassword { get; set; }

    }
}
