// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Range.cs">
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
    /// Encapsulates the object that represents a range of cells within a spreadsheet.
    /// </summary>
    public class Range
    {
        /// <summary>
        /// Gets or sets ColumnCount.
        /// </summary>
        [JsonPropertyName("ColumnCount")]
        public int? ColumnCount { get; set; }

        /// <summary>
        /// Gets or sets ColumnWidth.
        /// </summary>
        [JsonPropertyName("ColumnWidth")]
        public double? ColumnWidth { get; set; }

        /// <summary>
        /// Gets or sets FirstColumn.
        /// </summary>
        [JsonPropertyName("FirstColumn")]
        public int? FirstColumn { get; set; }

        /// <summary>
        /// Gets or sets FirstRow.
        /// </summary>
        [JsonPropertyName("FirstRow")]
        public int? FirstRow { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets RefersTo.
        /// </summary>
        [JsonPropertyName("RefersTo")]
        public string? RefersTo { get; set; }

        /// <summary>
        /// Gets or sets RowCount.
        /// </summary>
        [JsonPropertyName("RowCount")]
        public int? RowCount { get; set; }

        /// <summary>
        /// Gets or sets RowHeight.
        /// </summary>
        [JsonPropertyName("RowHeight")]
        public double? RowHeight { get; set; }

        /// <summary>
        /// Gets or sets Worksheet.
        /// </summary>
        [JsonPropertyName("Worksheet")]
        public string? Worksheet { get; set; }

    }
}
