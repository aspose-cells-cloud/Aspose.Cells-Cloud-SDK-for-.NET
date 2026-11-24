// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ChartPoint.cs">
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
    /// Represents a single point in a series in a chart.
    /// </summary>
    public class ChartPoint : LinkElement
    {
        /// <summary>
        /// Gets the area.
        /// </summary>
        [JsonPropertyName("Area")]
        public Area? Area { get; set; }

        /// <summary>
        /// Gets the border.
        /// </summary>
        [JsonPropertyName("Border")]
        public Line? Border { get; set; }

        /// <summary>
        /// Returns a DataLabels object that represents the data label associated with the point.
        /// </summary>
        [JsonPropertyName("DataLabels")]
        public DataLabels? DataLabels { get; set; }

        /// <summary>
        /// The distance of an open pie slice from the center of the pie chart is expressed as a percentage of
        /// the pie diameter.
        /// </summary>
        [JsonPropertyName("Explosion")]
        public int? Explosion { get; set; }

        /// <summary>
        /// Gets the marker.
        /// </summary>
        [JsonPropertyName("Marker")]
        public Marker? Marker { get; set; }

        /// <summary>
        /// True if the chartpoint has a shadow.
        /// </summary>
        [JsonPropertyName("Shadow")]
        public bool? Shadow { get; set; }

        /// <summary>
        /// Gets or sets the X value of the chart point.
        /// </summary>
        [JsonPropertyName("XValue")]
        public object? XValue { get; set; }

        /// <summary>
        /// Gets or sets the Y value of the chart point.
        /// </summary>
        [JsonPropertyName("YValue")]
        public object? YValue { get; set; }

        /// <summary>
        /// Gets or sets a value indicates whether this data points is in the second pie or bar on a pie of pie
        /// or bar of pie chart.
        /// </summary>
        [JsonPropertyName("IsInSecondaryPlot")]
        public bool? IsInSecondaryPlot { get; set; }

    }
}
