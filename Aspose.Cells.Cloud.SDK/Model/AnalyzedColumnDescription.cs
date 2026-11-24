// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="AnalyzedColumnDescription.cs">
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
    /// Represents description of analyzed column.
    /// </summary>
    public class AnalyzedColumnDescription
    {
        /// <summary>
        /// Column index.
        /// </summary>
        [JsonPropertyName("Index")]
        public int? Index { get; set; }

        /// <summary>
        /// The true position index value of the column.
        /// </summary>
        [JsonPropertyName("ColumnIndex")]
        public int? ColumnIndex { get; set; }

        /// <summary>
        /// This class has a public property "Title" of type string with a default value of an empty string.
        /// </summary>
        [JsonPropertyName("Title")]
        public string? Title { get; set; }

        /// <summary>
        /// When the repetition rate is high, can it be viewed as a group display?
        /// </summary>
        [JsonPropertyName("RepetitionRate")]
        public double? RepetitionRate { get; set; }

        /// <summary>
        /// The column type is identified, and the attributes of the column are determined after data analysis.
        /// </summary>
        [JsonPropertyName("ColumnDataDataType")]
        public string? ColumnDataDataType { get; set; }

        /// <summary>
        /// Gets or sets NumberCategoryType.
        /// </summary>
        [JsonPropertyName("NumberCategoryType")]
        public string? NumberCategoryType { get; set; }

        /// <summary>
        /// Gets or sets TextCategoryType.
        /// </summary>
        [JsonPropertyName("TextCategoryType")]
        public string? TextCategoryType { get; set; }

        /// <summary>
        /// Gets or sets StyleNumber.
        /// </summary>
        [JsonPropertyName("StyleNumber")]
        public int? StyleNumber { get; set; }

        /// <summary>
        /// Column data exception description.
        /// </summary>
        [JsonPropertyName("columnDataExceptionDescription")]
        public string? ColumnDataExceptionDescription { get; set; }

    }
}
