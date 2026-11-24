// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="CombinationSourceData.cs">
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
    /// Model CombinationSourceData.
    /// </summary>
    public class CombinationSourceData
    {
        /// <summary>
        /// Gets or sets Tag.
        /// </summary>
        [JsonPropertyName("Tag")]
        public string? Tag { get; set; }

        /// <summary>
        /// Gets or sets DataSource.
        /// </summary>
        [JsonPropertyName("DataSource")]
        public DataSource? DataSource { get; set; }

        /// <summary>
        /// Gets or sets FileInfo.
        /// </summary>
        [JsonPropertyName("FileInfo")]
        public FileInfo? FileInfo { get; set; }

        /// <summary>
        /// Gets or sets Worksheet.
        /// </summary>
        [JsonPropertyName("Worksheet")]
        public string? Worksheet { get; set; }

        /// <summary>
        /// Gets or sets TableName.
        /// </summary>
        [JsonPropertyName("TableName")]
        public string? TableName { get; set; }

        /// <summary>
        /// Gets or sets CellArea.
        /// </summary>
        [JsonPropertyName("CellArea")]
        public string? CellArea { get; set; }

        /// <summary>
        /// Gets or sets HasHeader.
        /// </summary>
        [JsonPropertyName("HasHeader")]
        public bool? HasHeader { get; set; }

    }
}
