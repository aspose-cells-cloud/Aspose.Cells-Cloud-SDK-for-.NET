// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="CellsColor.cs">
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
    ///            Represents all types of color.
    /// </summary>
    public class CellsColor
    {
        /// <summary>
        /// Gets and sets the RGB color.
        /// </summary>
        [JsonPropertyName("Color")]
        public Color? Color { get; set; }

        /// <summary>
        /// Gets and sets the color index in the color palette. Only applies of indexed color.
        /// </summary>
        [JsonPropertyName("ColorIndex")]
        public int? ColorIndex { get; set; }

        /// <summary>
        /// Gets and set the color which should apply to cell or shape.
        /// </summary>
        [JsonPropertyName("IsShapeColor")]
        public bool? IsShapeColor { get; set; }

        /// <summary>
        /// Set the tint of the shape color
        /// </summary>
        [JsonPropertyName("tint")]
        public double? Tint { get; set; }

        /// <summary>
        /// Gets and sets the color from a 32-bit ARGB value.
        /// </summary>
        [JsonPropertyName("Argb")]
        public int? Argb { get; set; }

        /// <summary>
        /// Gets the theme color. Only applies for theme color type.
        /// </summary>
        [JsonPropertyName("ThemeColor")]
        public ThemeColor? ThemeColor { get; set; }

        /// <summary>
        /// The color type.
        /// </summary>
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

        /// <summary>
        /// Gets and sets transparency as a value from 0.0 (opaque) through 1.0 (clear).
        /// </summary>
        [JsonPropertyName("Transparency")]
        public double? Transparency { get; set; }

    }
}
