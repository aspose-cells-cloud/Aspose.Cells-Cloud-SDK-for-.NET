// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DataBar.cs">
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
    /// Describe the DataBar conditional formatting rule. This conditional formatting    rule displays a
    /// gradated data bar in the range of cells.
    /// </summary>
    public class DataBar
    {
        /// <summary>
        /// Gets the color of the axis for cells with conditional formatting as data bars.
        /// </summary>
        [JsonPropertyName("AxisColor")]
        public Color? AxisColor { get; set; }

        /// <summary>
        /// Gets or sets the position of the axis of the data bars specified by a conditional formatting rule.
        /// </summary>
        [JsonPropertyName("AxisPosition")]
        public string? AxisPosition { get; set; }

        /// <summary>
        /// Gets an object that specifies the border of a data bar.
        /// </summary>
        [JsonPropertyName("BarBorder")]
        public DataBarBorder? BarBorder { get; set; }

        /// <summary>
        /// Gets or sets how a data bar is filled with color.
        /// </summary>
        [JsonPropertyName("BarFillType")]
        public string? BarFillType { get; set; }

        /// <summary>
        /// Get or set this DataBar's Color.
        /// </summary>
        [JsonPropertyName("Color")]
        public Color? Color { get; set; }

        /// <summary>
        /// Gets or sets the direction the databar is displayed.
        /// </summary>
        [JsonPropertyName("Direction")]
        public string? Direction { get; set; }

        /// <summary>
        /// Get or set this DataBar's max value object.             Cannot set null or CFValueObject with type
        /// FormatConditionValueType.Min to it.
        /// </summary>
        [JsonPropertyName("MaxCfvo")]
        public ConditionalFormattingValue? MaxCfvo { get; set; }

        /// <summary>
        /// Represents the max length of data bar .
        /// </summary>
        [JsonPropertyName("MaxLength")]
        public int? MaxLength { get; set; }

        /// <summary>
        /// Get or set this DataBar's min value object.             Cannot set null or CFValueObject with type
        /// FormatConditionValueType.Max to it.
        /// </summary>
        [JsonPropertyName("MinCfvo")]
        public ConditionalFormattingValue? MinCfvo { get; set; }

        /// <summary>
        /// Represents the min length of data bar .
        /// </summary>
        [JsonPropertyName("MinLength")]
        public int? MinLength { get; set; }

        /// <summary>
        /// Gets the NegativeBarFormat object associated with a data bar conditional formatting rule.
        /// </summary>
        [JsonPropertyName("NegativeBarFormat")]
        public NegativeBarFormat? NegativeBarFormat { get; set; }

        /// <summary>
        /// Get or set the flag indicating whether to show the values of the cells on which this data bar is
        /// applied.             Default value is true.
        /// </summary>
        [JsonPropertyName("ShowValue")]
        public bool? ShowValue { get; set; }

    }
}
