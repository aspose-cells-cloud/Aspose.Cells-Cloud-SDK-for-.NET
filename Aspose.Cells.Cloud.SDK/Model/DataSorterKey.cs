// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DataSorterKey.cs">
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
    /// Represents the key of the data sorter.
    /// </summary>
    public class DataSorterKey
    {
        /// <summary>
        /// Indicates the order of sorting.
        /// </summary>
        [JsonPropertyName("Order")]
        public string? Order { get; set; }

        /// <summary>
        /// Gets the sorted column index(absolute position, column A is 0, B is 1, ...).
        /// </summary>
        [JsonPropertyName("Index")]
        public int? Index { get; set; }

        /// <summary>
        /// Represents the type of sorting.
        /// </summary>
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

        /// <summary>
        /// Represents the icon set type.
        /// </summary>
        [JsonPropertyName("IconSetType")]
        public string? IconSetType { get; set; }

        /// <summary>
        /// Represents the id of the icon set type.
        /// </summary>
        [JsonPropertyName("IconId")]
        public int? IconId { get; set; }

        /// <summary>
        /// Gets the sorted color.
        /// </summary>
        [JsonPropertyName("Color")]
        public Color? Color { get; set; }

    }
}
