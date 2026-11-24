// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ShadowEffect.cs">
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
    ///            This class specifies the shadow effect of the chart element or shape.
    /// </summary>
    public class ShadowEffect
    {
        /// <summary>
        /// Gets and sets the lighting angle. Range from 0 to 359.9 degrees.
        /// </summary>
        [JsonPropertyName("Angle")]
        public double? Angle { get; set; }

        /// <summary>
        /// Gets and sets the blur of the shadow. Range from 0 to 100 points.
        /// </summary>
        [JsonPropertyName("Blur")]
        public double? Blur { get; set; }

        /// <summary>
        /// Gets and sets the color of the shadow.
        /// </summary>
        [JsonPropertyName("Color")]
        public CellsColor? Color { get; set; }

        /// <summary>
        /// Gets and sets the distance of the shadow. Range from 0 to 200 points.
        /// </summary>
        [JsonPropertyName("Distance")]
        public double? Distance { get; set; }

        /// <summary>
        /// Gets and sets the preset shadow type of the shadow.
        /// </summary>
        [JsonPropertyName("PresetType")]
        public string? PresetType { get; set; }

        /// <summary>
        /// Gets and sets the size of the shadow. Range from 0 to 2.0.              Meaningless in inner shadow.
        /// </summary>
        [JsonPropertyName("Size")]
        public double? Size { get; set; }

        /// <summary>
        /// Gets and sets the degree of transparency of the shadow. Range from 0.0 (opaque) to 1.0 (clear).
        /// </summary>
        [JsonPropertyName("Transparency")]
        public double? Transparency { get; set; }

    }
}
