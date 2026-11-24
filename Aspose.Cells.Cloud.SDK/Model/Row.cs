// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Row.cs">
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
    /// Represents a single row in a worksheet.
    /// </summary>
    public class Row : LinkElement
    {
        /// <summary>
        /// Gets the group level of the row.
        /// </summary>
        [JsonPropertyName("GroupLevel")]
        public int? GroupLevel { get; set; }

        /// <summary>
        /// Gets and sets the row height in unit of Points.
        /// </summary>
        [JsonPropertyName("Height")]
        public double? Height { get; set; }

        /// <summary>
        /// Gets the index of this row.
        /// </summary>
        [JsonPropertyName("Index")]
        public int? Index { get; set; }

        /// <summary>
        /// Indicates whether the row contains any data
        /// </summary>
        [JsonPropertyName("IsBlank")]
        public bool? IsBlank { get; set; }

        /// <summary>
        /// Indicates that row height and default font height matches.
        /// </summary>
        [JsonPropertyName("IsHeightMatched")]
        public bool? IsHeightMatched { get; set; }

        /// <summary>
        /// Indicates whether the row is hidden.
        /// </summary>
        [JsonPropertyName("IsHidden")]
        public bool? IsHidden { get; set; }

        /// <summary>
        /// Represents the style of this row.
        /// </summary>
        [JsonPropertyName("Style")]
        public LinkElement? Style { get; set; }

    }
}
