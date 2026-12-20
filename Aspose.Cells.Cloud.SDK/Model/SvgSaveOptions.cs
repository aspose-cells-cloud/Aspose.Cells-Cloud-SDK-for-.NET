// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="SvgSaveOptions.cs">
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
    /// Represents the options of saving .svg file.
    /// </summary>
    public class SvgSaveOptions : SaveOptions
    {
        /// <summary>
        /// Gets or sets SheetIndex.
        /// </summary>
        [JsonPropertyName("SheetIndex")]
        public int? SheetIndex { get; set; }

        /// <summary>
        /// Gets or sets ChartImageType.
        /// </summary>
        [JsonPropertyName("ChartImageType")]
        public string? ChartImageType { get; set; }

        /// <summary>
        /// Gets or sets EmbededImageNameInSvg.
        /// </summary>
        [JsonPropertyName("EmbededImageNameInSvg")]
        public string? EmbededImageNameInSvg { get; set; }

        /// <summary>
        /// Gets or sets HorizontalResolution.
        /// </summary>
        [JsonPropertyName("HorizontalResolution")]
        public int? HorizontalResolution { get; set; }

        /// <summary>
        /// Gets or sets ImageFormat.
        /// </summary>
        [JsonPropertyName("ImageFormat")]
        public string? ImageFormat { get; set; }

        /// <summary>
        /// Gets or sets IsCellAutoFit.
        /// </summary>
        [JsonPropertyName("IsCellAutoFit")]
        public bool? IsCellAutoFit { get; set; }

        /// <summary>
        /// Gets or sets OnePagePerSheet.
        /// </summary>
        [JsonPropertyName("OnePagePerSheet")]
        public bool? OnePagePerSheet { get; set; }

        /// <summary>
        /// Gets or sets OnlyArea.
        /// </summary>
        [JsonPropertyName("OnlyArea")]
        public bool? OnlyArea { get; set; }

        /// <summary>
        /// Gets or sets PrintingPage.
        /// </summary>
        [JsonPropertyName("PrintingPage")]
        public string? PrintingPage { get; set; }

        /// <summary>
        /// Gets or sets PrintWithStatusDialog.
        /// </summary>
        [JsonPropertyName("PrintWithStatusDialog")]
        public bool? PrintWithStatusDialog { get; set; }

        /// <summary>
        /// Gets or sets Quality.
        /// </summary>
        [JsonPropertyName("Quality")]
        public int? Quality { get; set; }

        /// <summary>
        /// Gets or sets TiffCompression.
        /// </summary>
        [JsonPropertyName("TiffCompression")]
        public string? TiffCompression { get; set; }

        /// <summary>
        /// Gets or sets VerticalResolution.
        /// </summary>
        [JsonPropertyName("VerticalResolution")]
        public int? VerticalResolution { get; set; }

    }
}
