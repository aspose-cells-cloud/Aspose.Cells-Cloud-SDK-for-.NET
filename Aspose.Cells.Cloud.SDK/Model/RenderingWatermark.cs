// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="RenderingWatermark.cs">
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
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Model RenderingWatermark.
    /// </summary>
    public class RenderingWatermark
    {
        /// <summary>
        /// Gets or sets Rotation.
        /// </summary>
        [JsonPropertyName("Rotation")]
        public double? Rotation { get; set; }

        /// <summary>
        /// Gets or sets ScaleToPagePercent.
        /// </summary>
        [JsonPropertyName("ScaleToPagePercent")]
        public int? ScaleToPagePercent { get; set; }

        /// <summary>
        /// Gets or sets Opacity.
        /// </summary>
        [JsonPropertyName("Opacity")]
        public double? Opacity { get; set; }

        /// <summary>
        /// Gets or sets IsBackground.
        /// </summary>
        [JsonPropertyName("IsBackground")]
        public bool? IsBackground { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [JsonPropertyName("Text")]
        public string? Text { get; set; }

        /// <summary>
        /// Gets or sets Font.
        /// </summary>
        [JsonPropertyName("Font")]
        public RenderingFont? Font { get; set; }

        /// <summary>
        /// Gets or sets Image.
        /// </summary>
        [JsonPropertyName("Image")]
        public List<int>? Image { get; set; }

        /// <summary>
        /// Gets or sets HAlignment.
        /// </summary>
        [JsonPropertyName("HAlignment")]
        public string? HAlignment { get; set; }

        /// <summary>
        /// Gets or sets VAlignment.
        /// </summary>
        [JsonPropertyName("VAlignment")]
        public string? VAlignment { get; set; }

        /// <summary>
        /// Gets or sets OffsetX.
        /// </summary>
        [JsonPropertyName("OffsetX")]
        public double? OffsetX { get; set; }

        /// <summary>
        /// Gets or sets OffsetY.
        /// </summary>
        [JsonPropertyName("OffsetY")]
        public double? OffsetY { get; set; }

    }
}
