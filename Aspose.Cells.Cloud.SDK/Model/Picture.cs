// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Picture.cs">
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
    /// Encapsulates the object that represents a single picture in a spreadsheet.
    /// </summary>
    public class Picture : Shape
    {
        /// <summary>
        /// Represents the  of the border line of a picture.
        /// </summary>
        [JsonPropertyName("BorderLineColor")]
        public Color? BorderLineColor { get; set; }

        /// <summary>
        /// Gets or sets the weight of the border line of a picture in units of pt.
        /// </summary>
        [JsonPropertyName("BorderWeight")]
        public double? BorderWeight { get; set; }

        /// <summary>
        /// Gets the original height of the picture.
        /// </summary>
        [JsonPropertyName("OriginalHeight")]
        public int? OriginalHeight { get; set; }

        /// <summary>
        /// Gets the original width of the picture.
        /// </summary>
        [JsonPropertyName("OriginalWidth")]
        public int? OriginalWidth { get; set; }

        /// <summary>
        /// This class has a property called "ImageFormat" that allows getting and setting a string value.
        /// </summary>
        [JsonPropertyName("ImageFormat")]
        public string? ImageFormat { get; set; }

        /// <summary>
        /// Gets or sets the path and name of the source file for the linked image.
        /// </summary>
        [JsonPropertyName("SourceFullName")]
        public string? SourceFullName { get; set; }

    }
}
