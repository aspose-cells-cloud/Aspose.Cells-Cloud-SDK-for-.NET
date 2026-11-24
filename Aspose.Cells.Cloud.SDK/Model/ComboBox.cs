// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ComboBox.cs">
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
    /// Represents the control form ComboBox.
    /// </summary>
    public class ComboBox : Shape
    {
        /// <summary>
        /// Gets or sets the number of list lines displayed in the drop-down portion of a combo box.
        /// </summary>
        [JsonPropertyName("DropDownLines")]
        public int? DropDownLines { get; set; }

        /// <summary>
        /// Property Summary: Contains a public string property named "InputRange" with both get and set
        /// accessors.
        /// </summary>
        [JsonPropertyName("InputRange")]
        public string? InputRange { get; set; }

        /// <summary>
        /// Gets the selected cell in the input range of the combo box.
        /// </summary>
        [JsonPropertyName("SelectedCell")]
        public LinkElement? SelectedCell { get; set; }

        /// <summary>
        /// Gets or sets the index number of the currently selected item in a list box or combo box.
        /// Zero-based.
        /// </summary>
        [JsonPropertyName("SelectedIndex")]
        public int? SelectedIndex { get; set; }

        /// <summary>
        /// Gets the selected value of the combox box.
        /// </summary>
        [JsonPropertyName("SelectedValue")]
        public string? SelectedValue { get; set; }

        /// <summary>
        /// Indicates whether the combobox has 3-D shading.
        /// </summary>
        [JsonPropertyName("Shadow")]
        public bool? Shadow { get; set; }

    }
}
