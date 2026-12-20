// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ImageOrPrintOptions.cs">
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
    /// Allows to specify options when rendering worksheet to images, printing worksheet or rendering chart
    /// to image.
    /// </summary>
    public class ImageOrPrintOptions
    {
        /// <summary>
        /// Gets or sets TextCrossType.
        /// </summary>
        [JsonPropertyName("TextCrossType")]
        public string? TextCrossType { get; set; }

        /// <summary>
        /// Gets or sets GridlineType.
        /// </summary>
        [JsonPropertyName("GridlineType")]
        public string? GridlineType { get; set; }

        /// <summary>
        /// Gets or sets OutputBlankPageWhenNothingToPrint.
        /// </summary>
        [JsonPropertyName("OutputBlankPageWhenNothingToPrint")]
        public bool? OutputBlankPageWhenNothingToPrint { get; set; }

        /// <summary>
        /// Gets or sets CheckWorkbookDefaultFont.
        /// </summary>
        [JsonPropertyName("CheckWorkbookDefaultFont")]
        public bool? CheckWorkbookDefaultFont { get; set; }

        /// <summary>
        /// Gets or sets DefaultFont.
        /// </summary>
        [JsonPropertyName("DefaultFont")]
        public string? DefaultFont { get; set; }

        /// <summary>
        /// Gets or sets IsOptimized.
        /// </summary>
        [JsonPropertyName("IsOptimized")]
        public bool? IsOptimized { get; set; }

        /// <summary>
        /// Gets or sets PageCount.
        /// </summary>
        [JsonPropertyName("PageCount")]
        public int? PageCount { get; set; }

        /// <summary>
        /// Gets or sets PageIndex.
        /// </summary>
        [JsonPropertyName("PageIndex")]
        public int? PageIndex { get; set; }

        /// <summary>
        /// Gets or sets IsFontSubstitutionCharGranularity.
        /// </summary>
        [JsonPropertyName("IsFontSubstitutionCharGranularity")]
        public bool? IsFontSubstitutionCharGranularity { get; set; }

        /// <summary>
        /// Gets or sets Transparent.
        /// </summary>
        [JsonPropertyName("Transparent")]
        public bool? Transparent { get; set; }

        /// <summary>
        /// Gets or sets OnlyArea.
        /// </summary>
        [JsonPropertyName("OnlyArea")]
        public bool? OnlyArea { get; set; }

        /// <summary>
        /// Gets or sets SVGFitToViewPort.
        /// </summary>
        [JsonPropertyName("SVGFitToViewPort")]
        public bool? SVGFitToViewPort { get; set; }

        /// <summary>
        /// Gets or sets EmbededImageNameInSvg.
        /// </summary>
        [JsonPropertyName("EmbededImageNameInSvg")]
        public string? EmbededImageNameInSvg { get; set; }

        /// <summary>
        /// Gets or sets AllColumnsInOnePagePerSheet.
        /// </summary>
        [JsonPropertyName("AllColumnsInOnePagePerSheet")]
        public bool? AllColumnsInOnePagePerSheet { get; set; }

        /// <summary>
        /// Gets or sets PrintWithStatusDialog.
        /// </summary>
        [JsonPropertyName("PrintWithStatusDialog")]
        public bool? PrintWithStatusDialog { get; set; }

        /// <summary>
        /// Gets or sets HorizontalResolution.
        /// </summary>
        [JsonPropertyName("HorizontalResolution")]
        public int? HorizontalResolution { get; set; }

        /// <summary>
        /// Gets or sets VerticalResolution.
        /// </summary>
        [JsonPropertyName("VerticalResolution")]
        public int? VerticalResolution { get; set; }

        /// <summary>
        /// Gets or sets DefaultEditLanguage.
        /// </summary>
        [JsonPropertyName("DefaultEditLanguage")]
        public string? DefaultEditLanguage { get; set; }

        /// <summary>
        /// Gets or sets TiffColorDepth.
        /// </summary>
        [JsonPropertyName("TiffColorDepth")]
        public string? TiffColorDepth { get; set; }

        /// <summary>
        /// Gets or sets TiffCompression.
        /// </summary>
        [JsonPropertyName("TiffCompression")]
        public string? TiffCompression { get; set; }

        /// <summary>
        /// Gets or sets PrintingPage.
        /// </summary>
        [JsonPropertyName("PrintingPage")]
        public string? PrintingPage { get; set; }

        /// <summary>
        /// Gets or sets Quality.
        /// </summary>
        [JsonPropertyName("Quality")]
        public int? Quality { get; set; }

        /// <summary>
        /// Gets or sets ImageType.
        /// </summary>
        [JsonPropertyName("ImageType")]
        public string? ImageType { get; set; }

        /// <summary>
        /// Gets or sets OnePagePerSheet.
        /// </summary>
        [JsonPropertyName("OnePagePerSheet")]
        public bool? OnePagePerSheet { get; set; }

        /// <summary>
        /// Gets or sets TiffBinarizationMethod.
        /// </summary>
        [JsonPropertyName("TiffBinarizationMethod")]
        public string? TiffBinarizationMethod { get; set; }

    }
}
