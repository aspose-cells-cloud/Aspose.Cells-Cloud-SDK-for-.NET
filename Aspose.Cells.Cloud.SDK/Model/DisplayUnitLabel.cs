// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DisplayUnitLabel.cs">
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
    /// Represents the display unit label.
    /// </summary>
    public class DisplayUnitLabel : ChartFrame
    {
        /// <summary>
        /// A public property named "LinkedSource" with a string data type can be set and accessed.
        /// </summary>
        [JsonPropertyName("LinkedSource")]
        public string? LinkedSource { get; set; }

        /// <summary>
        /// Gets or sets RotationAngle.
        /// </summary>
        [JsonPropertyName("RotationAngle")]
        public int? RotationAngle { get; set; }

        /// <summary>
        /// Gets or sets the text of display unit label.
        /// </summary>
        [JsonPropertyName("Text")]
        public string? Text { get; set; }

        /// <summary>
        /// Gets or sets TextHorizontalAlignment.
        /// </summary>
        [JsonPropertyName("TextHorizontalAlignment")]
        public string? TextHorizontalAlignment { get; set; }

        /// <summary>
        /// Gets or sets TextVerticalAlignment.
        /// </summary>
        [JsonPropertyName("TextVerticalAlignment")]
        public string? TextVerticalAlignment { get; set; }

    }
}
