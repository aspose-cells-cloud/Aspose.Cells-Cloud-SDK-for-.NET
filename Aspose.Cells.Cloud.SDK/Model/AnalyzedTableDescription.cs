// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="AnalyzedTableDescription.cs">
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
    /// Represents analyzed table description.
    /// </summary>
    public class AnalyzedTableDescription
    {
        /// <summary>
        /// Represents table name.
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Represents worksheet name which is where the table is located.
        /// </summary>
        [JsonPropertyName("SheetName")]
        public string? SheetName { get; set; }

        /// <summary>
        /// Represents analyzed description about table columns.
        /// </summary>
        [JsonPropertyName("Columns")]
        public List<AnalyzedColumnDescription>? Columns { get; set; }

        /// <summary>
        /// Represents date columns list.
        /// </summary>
        [JsonPropertyName("DateColumns")]
        public List<int>? DateColumns { get; set; }

        /// <summary>
        /// Represents number columns list.
        /// </summary>
        [JsonPropertyName("NumberColumns")]
        public List<int>? NumberColumns { get; set; }

        /// <summary>
        /// Represents string columns list.
        /// </summary>
        [JsonPropertyName("TextColumns")]
        public List<int>? TextColumns { get; set; }

        /// <summary>
        /// Represents exception columns list.
        /// </summary>
        [JsonPropertyName("ExceptionColumns")]
        public List<int>? ExceptionColumns { get; set; }

        /// <summary>
        /// Represents there is a table header in the table.
        /// </summary>
        [JsonPropertyName("HasTableHeaderRow")]
        public bool? HasTableHeaderRow { get; set; }

        /// <summary>
        /// Represents there is a total row in the table.
        /// </summary>
        [JsonPropertyName("HasTableTotalRow")]
        public bool? HasTableTotalRow { get; set; }

        /// <summary>
        /// Represents the column index as the start data column.
        /// </summary>
        [JsonPropertyName("StartDataColumnIndex")]
        public int? StartDataColumnIndex { get; set; }

        /// <summary>
        /// Represents the column index as the end data column.
        /// </summary>
        [JsonPropertyName("EndDataColumnIndex")]
        public int? EndDataColumnIndex { get; set; }

        /// <summary>
        /// Represents the row index as the start data row.
        /// </summary>
        [JsonPropertyName("StartDataRowIndex")]
        public int? StartDataRowIndex { get; set; }

        /// <summary>
        /// Represents the row index as the end data row.
        /// </summary>
        [JsonPropertyName("EndDataRowIndex")]
        public int? EndDataRowIndex { get; set; }

        /// <summary>
        /// Represents table thumbnail. Base64String
        /// </summary>
        [JsonPropertyName("Thumbnail")]
        public string? Thumbnail { get; set; }

        /// <summary>
        /// Represents a collection of charts, which is a collection of charts created based on data analysis of
        /// a table.
        /// </summary>
        [JsonPropertyName("DiscoverCharts")]
        public List<DiscoverChart>? DiscoverCharts { get; set; }

        /// <summary>
        /// Represents a collection of pivot tables, which is a collection of pivot tables created based on data
        /// analysis of a table.
        /// </summary>
        [JsonPropertyName("DiscoverPivotTables")]
        public List<DiscoverPivotTable>? DiscoverPivotTables { get; set; }

    }
}
