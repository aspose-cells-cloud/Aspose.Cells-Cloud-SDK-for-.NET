// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ChartOperateParameter.cs">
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
    /// Represents chart operate parameter.
    /// </summary>
    public class ChartOperateParameter : OperateParameter
    {
        /// <summary>
        /// Represents chart index.
        /// </summary>
        [JsonPropertyName("ChartIndex")]
        public int? ChartIndex { get; set; }

        /// <summary>
        /// Represents chart type.
        /// </summary>
        [JsonPropertyName("ChartType")]
        public string? ChartType { get; set; }

        /// <summary>
        /// Represents upper left row index of chart.
        /// </summary>
        [JsonPropertyName("UpperLeftRow")]
        public int? UpperLeftRow { get; set; }

        /// <summary>
        /// Represents upper left column index of chart.
        /// </summary>
        [JsonPropertyName("UpperLeftColumn")]
        public int? UpperLeftColumn { get; set; }

        /// <summary>
        /// Represents lower right row index of chart.
        /// </summary>
        [JsonPropertyName("LowerRightRow")]
        public int? LowerRightRow { get; set; }

        /// <summary>
        /// Represents lower right column index of chart.
        /// </summary>
        [JsonPropertyName("LowerRightColumn")]
        public int? LowerRightColumn { get; set; }

        /// <summary>
        /// Represents chart area.
        /// </summary>
        [JsonPropertyName("Area")]
        public string? Area { get; set; }

        /// <summary>
        /// Represents whether to plot the series from a range of cell values by row or by column.
        /// </summary>
        [JsonPropertyName("IsVertical")]
        public bool? IsVertical { get; set; }

        /// <summary>
        /// Represents chart category data.
        /// </summary>
        [JsonPropertyName("CategoryData")]
        public string? CategoryData { get; set; }

        /// <summary>
        /// Represents whether auto get serial name.
        /// </summary>
        [JsonPropertyName("IsAutoGetSerialName")]
        public bool? IsAutoGetSerialName { get; set; }

        /// <summary>
        /// Represents chart title.
        /// </summary>
        [JsonPropertyName("Title")]
        public string? Title { get; set; }

    }
}
