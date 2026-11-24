// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="TextureFill.cs">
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
    ///            Encapsulates the object that represents texture fill format
    /// </summary>
    public class TextureFill
    {
        /// <summary>
        /// Gets and sets the texture type
        /// </summary>
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

        /// <summary>
        /// Returns or sets the degree of transparency of the area as a value from 0.0 (opaque) through 1.0
        /// (clear).
        /// </summary>
        [JsonPropertyName("Transparency")]
        public double? Transparency { get; set; }

        /// <summary>
        /// Gets and sets the picture format scale.
        /// </summary>
        [JsonPropertyName("Scale")]
        public double? Scale { get; set; }

        /// <summary>
        /// Gets or sets tile picture option.
        /// </summary>
        [JsonPropertyName("TilePicOption")]
        public TilePicOption? TilePicOption { get; set; }

        /// <summary>
        /// Gets or sets picture format option.
        /// </summary>
        [JsonPropertyName("PicFormatOption")]
        public PicFormatOption? PicFormatOption { get; set; }

        /// <summary>
        /// The class has a public property named "Image" of type LinkElement that can be accessed and set.
        /// </summary>
        [JsonPropertyName("Image")]
        public LinkElement? Image { get; set; }

    }
}
