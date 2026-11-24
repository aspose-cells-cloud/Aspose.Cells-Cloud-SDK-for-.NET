// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DataLabels.cs">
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
    /// Encapsulates a collection of all the DataLabel objects for the specified Series.
    /// </summary>
    public class DataLabels : ChartFrame
    {
        /// <summary>
        /// Indicates the text is auto generated.
        /// </summary>
        [JsonPropertyName("IsAutoText")]
        public bool? IsAutoText { get; set; }

        /// <summary>
        /// A nullable boolean property "IsDeleted" indicating whether an object has been deleted.
        /// </summary>
        [JsonPropertyName("IsDeleted")]
        public bool? IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets LinkedSource.
        /// </summary>
        [JsonPropertyName("LinkedSource")]
        public string? LinkedSource { get; set; }

        /// <summary>
        /// Gets and sets the built-in number format.
        /// </summary>
        [JsonPropertyName("Number")]
        public int? Number { get; set; }

        /// <summary>
        /// Represents the format string for the DataLabels object.
        /// </summary>
        [JsonPropertyName("NumberFormat")]
        public string? NumberFormat { get; set; }

        /// <summary>
        /// True if the number format is linked to the cells                          (so that the number format
        /// changes in the labels when it changes in the cells).
        /// </summary>
        [JsonPropertyName("NumberFormatLinked")]
        public bool? NumberFormatLinked { get; set; }

        /// <summary>
        /// Represents the position of the data label.
        /// </summary>
        [JsonPropertyName("Position")]
        public string? Position { get; set; }

        /// <summary>
        /// Gets or sets RotationAngle.
        /// </summary>
        [JsonPropertyName("RotationAngle")]
        public int? RotationAngle { get; set; }

        /// <summary>
        /// Gets or sets the separator type used for the data labels on a chart.
        /// </summary>
        [JsonPropertyName("Separator")]
        public string? Separator { get; set; }

        /// <summary>
        /// Represents a specified chart's data label percentage value display behavior. True displays the
        /// percentage value. False to hide.
        /// </summary>
        [JsonPropertyName("ShowBubbleSize")]
        public bool? ShowBubbleSize { get; set; }

        /// <summary>
        /// Represents a specified chart's data label category name display behavior.True to display the
        /// category name for the data labels on a chart. False to hide.
        /// </summary>
        [JsonPropertyName("ShowCategoryName")]
        public bool? ShowCategoryName { get; set; }

        /// <summary>
        /// Represents a specified chart's data label legend key display behavior.                         True
        /// if the data label legend key is visible.
        /// </summary>
        [JsonPropertyName("ShowLegendKey")]
        public bool? ShowLegendKey { get; set; }

        /// <summary>
        /// Represents a specified chart's data label percentage value display behavior. True displays the
        /// percentage value. False to hide.
        /// </summary>
        [JsonPropertyName("ShowPercentage")]
        public bool? ShowPercentage { get; set; }

        /// <summary>
        /// Returns or sets a Boolean to indicate the series name display behavior for the data labels on a
        /// chart.                         True to show the series name. False to hide.
        /// </summary>
        [JsonPropertyName("ShowSeriesName")]
        public bool? ShowSeriesName { get; set; }

        /// <summary>
        /// Represents a specified chart's data label values display behavior. True displays the values. False
        /// to hide.
        /// </summary>
        [JsonPropertyName("ShowValue")]
        public bool? ShowValue { get; set; }

        /// <summary>
        /// Gets or sets the text of data label.
        /// </summary>
        [JsonPropertyName("Text")]
        public string? Text { get; set; }

        /// <summary>
        /// Gets or sets TextDirection.
        /// </summary>
        [JsonPropertyName("TextDirection")]
        public string? TextDirection { get; set; }

        /// <summary>
        /// Gets or sets TextHorizontalAlignment.
        /// </summary>
        [JsonPropertyName("TextHorizontalAlignment")]
        public string? TextHorizontalAlignment { get; set; }

        /// <summary>
        /// Gets or sets TextVerticalAlignment.
        /// </summary>
        [JsonPropertyName("TextVerticalAlignment")]
        public string? TextVerticalAlignment { get; set; }

    }
}
