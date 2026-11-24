// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Border.cs">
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
    ///            Encapsulates the object that represents the cell border.
    /// </summary>
    public class Border
    {
        /// <summary>
        /// Gets or sets the cell border type.
        /// </summary>
        [JsonPropertyName("LineStyle")]
        public string? LineStyle { get; set; }

        /// <summary>
        /// Gets or sets the  of the border.
        /// </summary>
        [JsonPropertyName("Color")]
        public Color? Color { get; set; }

        /// <summary>
        /// This class has a property called "BorderType" of type string that can be both get and set.
        /// </summary>
        [JsonPropertyName("BorderType")]
        public string? BorderType { get; set; }

        /// <summary>
        /// Gets and sets the theme color of the border.
        /// </summary>
        [JsonPropertyName("ThemeColor")]
        public ThemeColor? ThemeColor { get; set; }

        /// <summary>
        /// Gets and sets the color with a 32-bit ARGB value.
        /// </summary>
        [JsonPropertyName("ArgbColor")]
        public int? ArgbColor { get; set; }

    }
}
