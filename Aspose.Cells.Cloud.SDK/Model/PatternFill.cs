// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PatternFill.cs">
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
    ///            Encapsulates the object that represents pattern fill format
    /// </summary>
    public class PatternFill
    {
        /// <summary>
        /// Gets or sets the fill pattern type
        /// </summary>
        [JsonPropertyName("Pattern")]
        public string? Pattern { get; set; }

        /// <summary>
        /// Gets and sets the foreground  object.
        /// </summary>
        [JsonPropertyName("BackgroundCellsColor")]
        public CellsColor? BackgroundCellsColor { get; set; }

        /// <summary>
        /// Gets and sets the foreground  object.
        /// </summary>
        [JsonPropertyName("ForegroundCellsColor")]
        public CellsColor? ForegroundCellsColor { get; set; }

        /// <summary>
        /// Gets or sets the foreground .
        /// </summary>
        [JsonPropertyName("ForegroundColor")]
        public Color? ForegroundColor { get; set; }

        /// <summary>
        /// Gets or sets the background  of the .
        /// </summary>
        [JsonPropertyName("BackgroundColor")]
        public Color? BackgroundColor { get; set; }

        /// <summary>
        /// Gets or sets the transparency of background color.
        /// </summary>
        [JsonPropertyName("BackTransparency")]
        public double? BackTransparency { get; set; }

        /// <summary>
        /// Gets or sets the transparency of foreground color.
        /// </summary>
        [JsonPropertyName("ForeTransparency")]
        public double? ForeTransparency { get; set; }

    }
}
