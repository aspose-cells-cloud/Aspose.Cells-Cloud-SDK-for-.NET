// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DiscoverPivotTable.cs">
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
    /// Represents a pivot table, which is a pivot table created based on data analysis of a table.
    /// </summary>
    public class DiscoverPivotTable
    {
        /// <summary>
        /// Represents pivot table name.
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Represents pivot table title.
        /// </summary>
        [JsonPropertyName("Title")]
        public string? Title { get; set; }

        /// <summary>
        /// Represents pivot table data range.
        /// </summary>
        [JsonPropertyName("DataRange")]
        public string? DataRange { get; set; }

        /// <summary>
        /// Represents row fields in a PivotTable report.
        /// </summary>
        [JsonPropertyName("PivotFieldRows")]
        public List<int>? PivotFieldRows { get; set; }

        /// <summary>
        /// Represents column fields in a PivotTable report.
        /// </summary>
        [JsonPropertyName("PivotFieldColumns")]
        public List<int>? PivotFieldColumns { get; set; }

        /// <summary>
        /// Represents data fields in a PivotTable report.
        /// </summary>
        [JsonPropertyName("PivotFieldData")]
        public List<int>? PivotFieldData { get; set; }

        /// <summary>
        /// Represents pivot table thumbnail. Base64String
        /// </summary>
        [JsonPropertyName("Thumbnail")]
        public string? Thumbnail { get; set; }

    }
}
