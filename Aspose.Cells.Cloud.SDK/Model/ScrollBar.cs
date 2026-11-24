// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ScrollBar.cs">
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
    /// Represents a scroll bar object.
    /// </summary>
    public class ScrollBar : Shape
    {
        /// <summary>
        /// Gets or sets the current value.
        /// </summary>
        [JsonPropertyName("CurrentValue")]
        public int? CurrentValue { get; set; }

        /// <summary>
        /// Gets or sets the amount that the scroll bar or spinner is incremented a line scroll.
        /// </summary>
        [JsonPropertyName("IncrementalChange")]
        public int? IncrementalChange { get; set; }

        /// <summary>
        /// Indicates whether this is a horizontal scroll bar.
        /// </summary>
        [JsonPropertyName("IsHorizontal")]
        public bool? IsHorizontal { get; set; }

        /// <summary>
        /// Gets or sets the maximum value of a scroll bar or spinner range.
        /// </summary>
        [JsonPropertyName("Max")]
        public int? Max { get; set; }

        /// <summary>
        /// Gets or sets the minimum value of a scroll bar or spinner range.
        /// </summary>
        [JsonPropertyName("Min")]
        public int? Min { get; set; }

        /// <summary>
        /// Gets or sets page change
        /// </summary>
        [JsonPropertyName("PageChange")]
        public int? PageChange { get; set; }

        /// <summary>
        /// Indicates whether the shape has 3-D shading.
        /// </summary>
        [JsonPropertyName("Shadow")]
        public bool? Shadow { get; set; }

    }
}
