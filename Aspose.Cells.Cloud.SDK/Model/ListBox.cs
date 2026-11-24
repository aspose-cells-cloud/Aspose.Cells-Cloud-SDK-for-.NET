// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ListBox.cs">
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
    /// Represents a list box object.
    /// </summary>
    public class ListBox : Shape
    {
        /// <summary>
        /// This property stores the input range for the class.
        /// </summary>
        [JsonPropertyName("InputRange")]
        public string? InputRange { get; set; }

        /// <summary>
        /// Gets the number of items in the list box.
        /// </summary>
        [JsonPropertyName("ItemCount")]
        public int? ItemCount { get; set; }

        /// <summary>
        /// Specifies the amount by which the control's value is changed                          when the user
        /// clicks on the scrollbar's page up or page down region.
        /// </summary>
        [JsonPropertyName("PageChange")]
        public int? PageChange { get; set; }

        /// <summary>
        /// Gets the selected cells.                         Returns null if the input range is not set or no
        /// item is selected
        /// </summary>
        [JsonPropertyName("SelectedCells")]
        public List<LinkElement>? SelectedCells { get; set; }

        /// <summary>
        /// Gets or sets the index number of the currently selected item in a list box or combo box.
        /// Zero-based.
        /// </summary>
        [JsonPropertyName("SelectedIndex")]
        public int? SelectedIndex { get; set; }

        /// <summary>
        /// Gets or sets the selection mode of the specified list box.
        /// </summary>
        [JsonPropertyName("SelectionType")]
        public string? SelectionType { get; set; }

        /// <summary>
        /// Indicates whether the combobox has 3-D shading.
        /// </summary>
        [JsonPropertyName("Shadow")]
        public bool? Shadow { get; set; }

    }
}
