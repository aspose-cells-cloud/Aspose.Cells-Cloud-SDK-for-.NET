// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="LineFormat.cs">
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
    /// Represents all setting of the line.
    /// </summary>
    public class LineFormat : FillFormat
    {
        /// <summary>
        /// Gets and sets the begin arrow length type of the line.
        /// </summary>
        [JsonPropertyName("BeginArrowheadLength")]
        public string? BeginArrowheadLength { get; set; }

        /// <summary>
        /// Gets and sets the begin arrow type of the line.
        /// </summary>
        [JsonPropertyName("BeginArrowheadStyle")]
        public string? BeginArrowheadStyle { get; set; }

        /// <summary>
        /// Gets and sets the begin arrow width type of the line.
        /// </summary>
        [JsonPropertyName("BeginArrowheadWidth")]
        public string? BeginArrowheadWidth { get; set; }

        /// <summary>
        /// Specifies the ending caps.
        /// </summary>
        [JsonPropertyName("CapType")]
        public string? CapType { get; set; }

        /// <summary>
        /// Specifies the line compound type.
        /// </summary>
        [JsonPropertyName("CompoundType")]
        public string? CompoundType { get; set; }

        /// <summary>
        /// Specifies the line dash type.
        /// </summary>
        [JsonPropertyName("DashStyle")]
        public string? DashStyle { get; set; }

        /// <summary>
        /// Gets and sets the end arrow length type of the line.
        /// </summary>
        [JsonPropertyName("EndArrowheadLength")]
        public string? EndArrowheadLength { get; set; }

        /// <summary>
        /// Gets and sets the end arrow type of the line.
        /// </summary>
        [JsonPropertyName("EndArrowheadStyle")]
        public string? EndArrowheadStyle { get; set; }

        /// <summary>
        /// Gets and sets the end arrow width type of the line.
        /// </summary>
        [JsonPropertyName("EndArrowheadWidth")]
        public string? EndArrowheadWidth { get; set; }

        /// <summary>
        /// Specifies the line join type.
        /// </summary>
        [JsonPropertyName("JoinType")]
        public string? JoinType { get; set; }

        /// <summary>
        /// Gets or sets the weight of the line in unit of points.
        /// </summary>
        [JsonPropertyName("Weight")]
        public double? Weight { get; set; }

    }
}
