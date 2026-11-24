// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PivotFilter.cs">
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
    /// Represents a PivotFilter in PivotFilter Collection.
    /// </summary>
    public class PivotFilter
    {
        /// <summary>
        /// Gets the autofilter of the pivot filter.
        /// </summary>
        [JsonPropertyName("AutoFilter")]
        public AutoFilter? AutoFilter { get; set; }

        /// <summary>
        /// Gets the Evaluation Order of the pivot filter.
        /// </summary>
        [JsonPropertyName("EvaluationOrder")]
        public int? EvaluationOrder { get; set; }

        /// <summary>
        /// Gets the field index of the pivot filter.
        /// </summary>
        [JsonPropertyName("FieldIndex")]
        public int? FieldIndex { get; set; }

        /// <summary>
        /// Gets the autofilter type of the pivot filter.
        /// </summary>
        [JsonPropertyName("FilterType")]
        public string? FilterType { get; set; }

        /// <summary>
        /// Gets the measure field index of the pivot filter.
        /// </summary>
        [JsonPropertyName("ValueFieldIndex")]
        public int? ValueFieldIndex { get; set; }

        /// <summary>
        /// Gets the member property field index of the pivot filter.
        /// </summary>
        [JsonPropertyName("MemberPropertyFieldIndex")]
        public int? MemberPropertyFieldIndex { get; set; }

        /// <summary>
        /// Gets the name of the pivot filter.
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Gets the string value1 of the label pivot filter.
        /// </summary>
        [JsonPropertyName("Value1")]
        public string? Value1 { get; set; }

        /// <summary>
        /// Gets the string value2 of the label pivot filter.
        /// </summary>
        [JsonPropertyName("Value2")]
        public string? Value2 { get; set; }

        /// <summary>
        /// A property that allows for setting and getting a Top10Filter object for filtering data.
        /// </summary>
        [JsonPropertyName("Top10Filter")]
        public Top10Filter? Top10Filter { get; set; }

    }
}
