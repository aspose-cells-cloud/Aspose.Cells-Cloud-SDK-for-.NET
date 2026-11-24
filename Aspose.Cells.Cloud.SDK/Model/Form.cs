// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Form.cs">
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
    /// I'm happy to help! Please provide the features you would like me to summarize into one sentence for
    /// the class.
    /// </summary>
    public class Form : Shape
    {
        /// <summary>
        /// A property named "FormType" of type string which can be both accessed and modified.
        /// </summary>
        [JsonPropertyName("FormType")]
        public string? FormType { get; set; }

        /// <summary>
        /// Gets or sets CheckedValue.
        /// </summary>
        [JsonPropertyName("CheckedValue")]
        public string? CheckedValue { get; set; }

        /// <summary>
        /// Gets or sets Shadow.
        /// </summary>
        [JsonPropertyName("Shadow")]
        public bool? Shadow { get; set; }

        /// <summary>
        /// Gets or sets InputRange.
        /// </summary>
        [JsonPropertyName("InputRange")]
        public string? InputRange { get; set; }

        /// <summary>
        /// Gets or sets SelectedIndex.
        /// </summary>
        [JsonPropertyName("SelectedIndex")]
        public int? SelectedIndex { get; set; }

        /// <summary>
        /// Gets or sets SelectedValue.
        /// </summary>
        [JsonPropertyName("SelectedValue")]
        public string? SelectedValue { get; set; }

        /// <summary>
        /// Gets or sets SelectedCell.
        /// </summary>
        [JsonPropertyName("SelectedCell")]
        public LinkElement? SelectedCell { get; set; }

        /// <summary>
        /// Gets or sets DropDownLines.
        /// </summary>
        [JsonPropertyName("DropDownLines")]
        public int? DropDownLines { get; set; }

        /// <summary>
        /// Gets or sets ItemCount.
        /// </summary>
        [JsonPropertyName("ItemCount")]
        public int? ItemCount { get; set; }

        /// <summary>
        /// Gets or sets SelectedCells.
        /// </summary>
        [JsonPropertyName("SelectedCells")]
        public List<LinkElement>? SelectedCells { get; set; }

        /// <summary>
        /// Gets or sets SelectionType.
        /// </summary>
        [JsonPropertyName("SelectionType")]
        public string? SelectionType { get; set; }

        /// <summary>
        /// Gets or sets IsChecked.
        /// </summary>
        [JsonPropertyName("IsChecked")]
        public bool? IsChecked { get; set; }

        /// <summary>
        /// Gets or sets CurrentValue.
        /// </summary>
        [JsonPropertyName("CurrentValue")]
        public int? CurrentValue { get; set; }

        /// <summary>
        /// Gets or sets Min.
        /// </summary>
        [JsonPropertyName("Min")]
        public int? Min { get; set; }

        /// <summary>
        /// Gets or sets Max.
        /// </summary>
        [JsonPropertyName("Max")]
        public int? Max { get; set; }

        /// <summary>
        /// Gets or sets IncrementalChange.
        /// </summary>
        [JsonPropertyName("IncrementalChange")]
        public int? IncrementalChange { get; set; }

        /// <summary>
        /// Gets or sets PageChange.
        /// </summary>
        [JsonPropertyName("PageChange")]
        public int? PageChange { get; set; }

        /// <summary>
        /// Gets or sets IsHorizontal.
        /// </summary>
        [JsonPropertyName("IsHorizontal")]
        public bool? IsHorizontal { get; set; }

    }
}
