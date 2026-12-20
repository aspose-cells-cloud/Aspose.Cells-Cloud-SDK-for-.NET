// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="SpreadsheetML2003SaveOptions.cs">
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
    /// Represents the options of saving .xml file.
    /// </summary>
    public class SpreadsheetML2003SaveOptions : SaveOptions
    {
        /// <summary>
        /// Gets or sets ExportColumnIndexOfCell.
        /// </summary>
        [JsonPropertyName("ExportColumnIndexOfCell")]
        public bool? ExportColumnIndexOfCell { get; set; }

        /// <summary>
        /// Gets or sets IsIndentedFormatting.
        /// </summary>
        [JsonPropertyName("IsIndentedFormatting")]
        public bool? IsIndentedFormatting { get; set; }

        /// <summary>
        /// Gets or sets LimitAsXls.
        /// </summary>
        [JsonPropertyName("LimitAsXls")]
        public bool? LimitAsXls { get; set; }

    }
}
