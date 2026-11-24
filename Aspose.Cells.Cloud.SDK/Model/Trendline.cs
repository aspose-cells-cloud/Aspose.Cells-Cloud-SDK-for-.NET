// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Trendline.cs">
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
    /// Represents a trendline in a chart.
    /// </summary>
    public class Trendline : Line
    {
        /// <summary>
        /// The class has a property named "link" of type "Link" that can be accessed and modified.
        /// </summary>
        [JsonPropertyName("link")]
        public Link? Link { get; set; }

        /// <summary>
        /// Returns or sets the number of periods (or units on a scatter chart) that the trendline extends
        /// backward.                          The number of periods must be greater than or equal to zero.
        /// If the chart type is column ,the number of periods must be between 0 and 0.5
        /// </summary>
        [JsonPropertyName("Backward")]
        public double? Backward { get; set; }

        /// <summary>
        /// Represents the DataLabels object for the specified series.
        /// </summary>
        [JsonPropertyName("DataLabels")]
        public DataLabels? DataLabels { get; set; }

        /// <summary>
        /// Represents if the equation for the trendline is displayed on the chart (in the same data label as
        /// the R-squared value). Setting this property to True automatically turns on data labels.
        /// </summary>
        [JsonPropertyName("DisplayEquation")]
        public bool? DisplayEquation { get; set; }

        /// <summary>
        /// Represents if the R-squared value of the trendline is displayed on the chart (in the same data label
        /// as the equation). Setting this property to True automatically turns on data labels.
        /// </summary>
        [JsonPropertyName("DisplayRSquared")]
        public bool? DisplayRSquared { get; set; }

        /// <summary>
        /// Returns or sets the number of periods (or units on a scatter chart) that the trendline extends
        /// forward.                         The number of periods must be greater than or equal to zero.
        /// </summary>
        [JsonPropertyName("Forward")]
        public double? Forward { get; set; }

        /// <summary>
        /// Returns or sets the point where the trendline crosses the value axis.
        /// </summary>
        [JsonPropertyName("Intercept")]
        public double? Intercept { get; set; }

        /// <summary>
        /// Returns if Microsoft Excel automatically determines the name of the trendline.
        /// </summary>
        [JsonPropertyName("IsNameAuto")]
        public bool? IsNameAuto { get; set; }

        /// <summary>
        /// Gets the legend entry according to this trendline
        /// </summary>
        [JsonPropertyName("LegendEntry")]
        public LegendEntry? LegendEntry { get; set; }

        /// <summary>
        /// Returns the name of the trendline.
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Returns or sets the trendline order (an integer greater than 1) when the trendline type is
        /// Polynomial.                          The order must be between 2 and 6.
        /// </summary>
        [JsonPropertyName("Order")]
        public int? Order { get; set; }

        /// <summary>
        /// Returns or sets the period for the moving-average trendline.
        /// </summary>
        [JsonPropertyName("Period")]
        public int? Period { get; set; }

        /// <summary>
        /// Returns the trendline type.
        /// </summary>
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

    }
}
