// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PivotTableOperateParameter.cs">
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
    /// Represents pivot table operate parameter.
    /// </summary>
    public class PivotTableOperateParameter : OperateParameter
    {
        /// <summary>
        /// Represents source data of pivot table.
        /// </summary>
        [JsonPropertyName("SourceData")]
        public string? SourceData { get; set; }

        /// <summary>
        /// Represents start cell name of the pivot table.
        /// </summary>
        [JsonPropertyName("DestCellName")]
        public string? DestCellName { get; set; }

        /// <summary>
        /// Represents table name of pivot table.
        /// </summary>
        [JsonPropertyName("TableName")]
        public string? TableName { get; set; }

        /// <summary>
        /// Represents whether the same source is used.
        /// </summary>
        [JsonPropertyName("UseSameSource")]
        public bool? UseSameSource { get; set; }

        /// <summary>
        /// Represents pivot table index.
        /// </summary>
        [JsonPropertyName("PivotTableIndex")]
        public int? PivotTableIndex { get; set; }

        /// <summary>
        /// Represents pivot row fields.
        /// </summary>
        [JsonPropertyName("PivotFieldRows")]
        public List<int>? PivotFieldRows { get; set; }

        /// <summary>
        /// Represents pivot column fields.
        /// </summary>
        [JsonPropertyName("PivotFieldColumns")]
        public List<int>? PivotFieldColumns { get; set; }

        /// <summary>
        /// Represents pivot data field.
        /// </summary>
        [JsonPropertyName("PivotFieldData")]
        public List<int>? PivotFieldData { get; set; }

    }
}
