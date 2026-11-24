// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="GradientFill.cs">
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
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    /// <summary>
    ///            Represents the gradient fill.
    /// </summary>
    public class GradientFill
    {
        /// <summary>
        /// Gets the gradient fill type.
        /// </summary>
        [JsonPropertyName("FillType")]
        public string? FillType { get; set; }

        /// <summary>
        /// Gets the gradient direction type.
        /// </summary>
        [JsonPropertyName("DirectionType")]
        public string? DirectionType { get; set; }

        /// <summary>
        /// The angle of linear fill.
        /// </summary>
        [JsonPropertyName("Angle")]
        public double? Angle { get; set; }

        /// <summary>
        /// Represents the gradient stop collection.
        /// </summary>
        [JsonPropertyName("GradientStops")]
        public List<GradientFillStop>? GradientStops { get; set; }

    }
}
