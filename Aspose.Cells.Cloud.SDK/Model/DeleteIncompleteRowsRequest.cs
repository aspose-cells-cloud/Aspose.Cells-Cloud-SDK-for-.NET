// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DeleteIncompleteRowsRequest.cs">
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
    /// I'm here to help! Could you please provide the features you would like me to summarize?
    /// </summary>
    public class DeleteIncompleteRowsRequest
    {
        /// <summary>
        /// Spreadsheet files that require data fulling.
        /// </summary>
        [JsonPropertyName("File")]
        public FileInfo? File { get; set; }

        /// <summary>
        /// finish to data cleansing, outfile`s file format.
        /// </summary>
        [JsonPropertyName("OutFileFormat")]
        public string? OutFileFormat { get; set; }

        /// <summary>
        /// Whether check restriction of Spreadsheet file when user modify cells related objects.
        /// </summary>
        [JsonPropertyName("CheckExcelRestriction")]
        public bool? CheckExcelRestriction { get; set; }

        /// <summary>
        /// The regional settings for workbook.
        /// </summary>
        [JsonPropertyName("Region")]
        public string? Region { get; set; }

        /// <summary>
        /// A property named "Ranges" of type IList of Range, with a default value of an empty List of Range.
        /// </summary>
        [JsonPropertyName("Ranges")]
        public List<Range>? Ranges { get; set; }

    }
}
