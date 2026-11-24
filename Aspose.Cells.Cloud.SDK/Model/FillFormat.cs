// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="FillFormat.cs">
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
    ///            Encapsulates the object that represents fill formatting for a shape.
    /// </summary>
    public class FillFormat
    {
        /// <summary>
        /// Gets and sets the fill type.
        /// </summary>
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

        /// <summary>
        /// Gets  object.
        /// </summary>
        [JsonPropertyName("SolidFill")]
        public SolidFill? SolidFill { get; set; }

        /// <summary>
        /// Gets  object.
        /// </summary>
        [JsonPropertyName("PatternFill")]
        public PatternFill? PatternFill { get; set; }

        /// <summary>
        /// Gets  object.
        /// </summary>
        [JsonPropertyName("TextureFill")]
        public TextureFill? TextureFill { get; set; }

        /// <summary>
        /// Gets  object.
        /// </summary>
        [JsonPropertyName("GradientFill")]
        public GradientFill? GradientFill { get; set; }

        /// <summary>
        /// Gets and sets the picture image data.
        /// </summary>
        [JsonPropertyName("ImageData")]
        public string? ImageData { get; set; }

    }
}
