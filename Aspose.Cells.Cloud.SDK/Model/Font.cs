// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Font.cs">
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
    ///            Encapsulates the font object used in a spreadsheet.
    /// </summary>
    public class Font
    {
        /// <summary>
        /// Gets or sets the  of the font.
        /// </summary>
        [JsonPropertyName("Color")]
        public Color? Color { get; set; }

        /// <summary>
        /// Gets and sets the double size of the font.
        /// </summary>
        [JsonPropertyName("DoubleSize")]
        public double? DoubleSize { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the font is bold.
        /// </summary>
        [JsonPropertyName("IsBold")]
        public bool? IsBold { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the font is italic.
        /// </summary>
        [JsonPropertyName("IsItalic")]
        public bool? IsItalic { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the font is single strikeout.
        /// </summary>
        [JsonPropertyName("IsStrikeout")]
        public bool? IsStrikeout { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the font is subscript.
        /// </summary>
        [JsonPropertyName("IsSubscript")]
        public bool? IsSubscript { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the font is super script.
        /// </summary>
        [JsonPropertyName("IsSuperscript")]
        public bool? IsSuperscript { get; set; }

        /// <summary>
        /// Gets  or sets the name of the .
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the size of the font.
        /// </summary>
        [JsonPropertyName("Size")]
        public int? Size { get; set; }

        /// <summary>
        /// Gets or sets the font underline type.
        /// </summary>
        [JsonPropertyName("Underline")]
        public string? Underline { get; set; }

    }
}
