// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="FilterColumn.cs">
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
    ///            Represents a filter for a single column. The Filter object is a member of the Filters
    /// collection
    /// </summary>
    public class FilterColumn
    {
        /// <summary>
        /// Gets and sets the column offset in the range.
        /// </summary>
        [JsonPropertyName("FieldIndex")]
        public int? FieldIndex { get; set; }

        /// <summary>
        /// Gets and sets the type fo filtering data.
        /// </summary>
        [JsonPropertyName("FilterType")]
        public string? FilterType { get; set; }

        /// <summary>
        /// This class contains a property named "MultipleFilters" of type "MultipleFilters" that can be both
        /// read and written.
        /// </summary>
        [JsonPropertyName("MultipleFilters")]
        public MultipleFilters? MultipleFilters { get; set; }

        /// <summary>
        /// Gets or sets ColorFilter.
        /// </summary>
        [JsonPropertyName("ColorFilter")]
        public ColorFilter? ColorFilter { get; set; }

        /// <summary>
        /// Gets or sets CustomFilters.
        /// </summary>
        [JsonPropertyName("CustomFilters")]
        public List<CustomFilter>? CustomFilters { get; set; }

        /// <summary>
        /// Gets or sets DynamicFilter.
        /// </summary>
        [JsonPropertyName("DynamicFilter")]
        public DynamicFilter? DynamicFilter { get; set; }

        /// <summary>
        /// Gets or sets IconFilter.
        /// </summary>
        [JsonPropertyName("IconFilter")]
        public IconFilter? IconFilter { get; set; }

        /// <summary>
        /// Gets or sets Top10Filter.
        /// </summary>
        [JsonPropertyName("Top10Filter")]
        public Top10Filter? Top10Filter { get; set; }

        /// <summary>
        /// Indicates whether the AutoFilter button for this column is visible.
        /// </summary>
        [JsonPropertyName("Visibledropdown")]
        public string? Visibledropdown { get; set; }

    }
}
