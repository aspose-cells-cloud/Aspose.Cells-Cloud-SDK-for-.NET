// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Workbook.cs">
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
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    /// <summary>
    ///            Represents a root object to create an Excel spreadsheet.
    /// </summary>
    public class Workbook
    {
        /// <summary>
        /// Gets and sets the current file name.
        /// </summary>
        [JsonPropertyName("FileName")]
        public string? FileName { get; set; }

        /// <summary>
        /// A property of type List Link  named Links is specified to be serialized as an XmlElement with the
        /// tag "link".
        /// </summary>
        [JsonPropertyName("Links")]
        public List<Link>? Links { get; set; }

        /// <summary>
        /// Gets the  collection in the spreadsheet.
        /// </summary>
        [JsonPropertyName("Worksheets")]
        public LinkElement? Worksheets { get; set; }

        /// <summary>
        /// Gets or sets the default  object of the workbook.
        /// </summary>
        [JsonPropertyName("DefaultStyle")]
        public LinkElement? DefaultStyle { get; set; }

        /// <summary>
        /// Gets or sets DocumentProperties.
        /// </summary>
        [JsonPropertyName("DocumentProperties")]
        public LinkElement? DocumentProperties { get; set; }

        /// <summary>
        /// Gets or sets Names.
        /// </summary>
        [JsonPropertyName("Names")]
        public LinkElement? Names { get; set; }

        /// <summary>
        /// Represents the workbook settings.
        /// </summary>
        [JsonPropertyName("Settings")]
        public LinkElement? Settings { get; set; }

        /// <summary>
        /// Gets or sets IsWriteProtected.
        /// </summary>
        [JsonPropertyName("IsWriteProtected")]
        public string? IsWriteProtected { get; set; }

        /// <summary>
        /// Gets or sets IsProtected.
        /// </summary>
        [JsonPropertyName("IsProtected")]
        public string? IsProtected { get; set; }

        /// <summary>
        /// Gets or sets IsEncryption.
        /// </summary>
        [JsonPropertyName("IsEncryption")]
        public string? IsEncryption { get; set; }

        /// <summary>
        /// Gets or sets Password.
        /// </summary>
        [JsonPropertyName("Password")]
        public string? Password { get; set; }

    }
}
