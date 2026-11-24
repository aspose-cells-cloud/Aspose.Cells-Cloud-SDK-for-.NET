// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Legend.cs">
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
    /// Encapsulates the object that represents the chart legend.
    /// </summary>
    public class Legend : ChartFrame
    {
        /// <summary>
        /// Gets or sets the legend position type.
        /// </summary>
        [JsonPropertyName("Position")]
        public string? Position { get; set; }

        /// <summary>
        /// Gets a collection of all the LegendEntry objects in the specified chart legend.
        /// Setting the legend entries of the surface chart is not supported.                         So it will
        /// return null if the chart type is surface chart type.
        /// </summary>
        [JsonPropertyName("LegendEntries")]
        public LinkElement? LegendEntries { get; set; }

    }
}
