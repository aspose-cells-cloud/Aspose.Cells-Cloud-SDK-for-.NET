// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="AggregateResultByColor.cs">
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
    /// Represents the result of an aggregate operation grouped by cell background or font color.
    /// </summary>
    public class AggregateResultByColor
    {
        /// <summary>
        /// Gets or sets AggregateOperation.
        /// </summary>
        [JsonPropertyName("AggregateOperation")]
        public string? AggregateOperation { get; set; }

        /// <summary>
        /// Gets or sets ColorName.
        /// </summary>
        [JsonPropertyName("ColorName")]
        public string? ColorName { get; set; }

        /// <summary>
        /// Gets or sets Count.
        /// </summary>
        [JsonPropertyName("Count")]
        public int? Count { get; set; }

        /// <summary>
        /// Gets or sets Sum.
        /// </summary>
        [JsonPropertyName("Sum")]
        public double? Sum { get; set; }

        /// <summary>
        /// Gets or sets MaxValue.
        /// </summary>
        [JsonPropertyName("MaxValue")]
        public double? MaxValue { get; set; }

        /// <summary>
        /// Gets or sets MinValue.
        /// </summary>
        [JsonPropertyName("MinValue")]
        public double? MinValue { get; set; }

        /// <summary>
        /// Gets or sets AverageValue.
        /// </summary>
        [JsonPropertyName("AverageValue")]
        public double? AverageValue { get; set; }

    }
}
