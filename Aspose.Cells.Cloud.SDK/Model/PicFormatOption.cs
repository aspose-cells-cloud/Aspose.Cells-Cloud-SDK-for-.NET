// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PicFormatOption.cs">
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
    ///            Represents picture format option
    /// </summary>
    public class PicFormatOption
    {
        /// <summary>
        /// Gets or sets the picture fill type.
        /// </summary>
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

        /// <summary>
        /// Gets or sets how many the picture stack and scale with.
        /// </summary>
        [JsonPropertyName("Scale")]
        public double? Scale { get; set; }

        /// <summary>
        /// Gets or sets the left offset for stretching picture.
        /// </summary>
        [JsonPropertyName("Left")]
        public double? Left { get; set; }

        /// <summary>
        /// Gets or sets the right offset for stretching picture.
        /// </summary>
        [JsonPropertyName("Right")]
        public double? Right { get; set; }

        /// <summary>
        /// Gets or sets the top offset for stretching picture.
        /// </summary>
        [JsonPropertyName("Top")]
        public double? Top { get; set; }

        /// <summary>
        /// Gets or sets the bottom offset for stretching picture.
        /// </summary>
        [JsonPropertyName("Bottom")]
        public double? Bottom { get; set; }

    }
}
