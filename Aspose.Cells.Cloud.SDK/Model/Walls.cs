// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Walls.cs">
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
    /// Encapsulates the object that represents the walls of a 3-D chart.
    /// </summary>
    public class Walls : Floor
    {
        /// <summary>
        /// Gets the x coordinate of the left-bottom corner of Wall center in units of 1/4000 of chart's width
        /// after calls Chart.Calculate() method.
        /// </summary>
        [JsonPropertyName("CenterX")]
        public int? CenterX { get; set; }

        /// <summary>
        /// Gets the y coordinate of the left-bottom corner of Wall center in units of 1/4000 of chart's height
        /// after calls Chart.Calculate() method.
        /// </summary>
        [JsonPropertyName("CenterY")]
        public int? CenterY { get; set; }

        /// <summary>
        /// Gets the depth front to back in units of 1/4000 of chart's width after calls Chart.Calculate()
        /// method.
        /// </summary>
        [JsonPropertyName("Depth")]
        public int? Depth { get; set; }

        /// <summary>
        /// Gets the height of top to bottom in units of 1/4000 of chart's height after calls Chart.Calculate()
        /// method.
        /// </summary>
        [JsonPropertyName("Height")]
        public int? Height { get; set; }

        /// <summary>
        /// Gets the width of left to right in units of 1/4000 of chart's width after calls Chart.Calculate()
        /// method.
        /// </summary>
        [JsonPropertyName("Width")]
        public int? Width { get; set; }

    }
}
