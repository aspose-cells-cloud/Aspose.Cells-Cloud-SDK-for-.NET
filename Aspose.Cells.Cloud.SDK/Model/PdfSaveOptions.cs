// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PdfSaveOptions.cs">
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
    /// Represents options of saving pdf file.
    /// </summary>
    public class PdfSaveOptions : SaveOptions
    {
        /// <summary>
        /// Gets or sets DisplayDocTitle.
        /// </summary>
        [JsonPropertyName("DisplayDocTitle")]
        public bool? DisplayDocTitle { get; set; }

        /// <summary>
        /// Gets or sets ExportDocumentStructure.
        /// </summary>
        [JsonPropertyName("ExportDocumentStructure")]
        public bool? ExportDocumentStructure { get; set; }

        /// <summary>
        /// Gets or sets EmfRenderSetting.
        /// </summary>
        [JsonPropertyName("EmfRenderSetting")]
        public string? EmfRenderSetting { get; set; }

        /// <summary>
        /// Gets or sets CustomPropertiesExport.
        /// </summary>
        [JsonPropertyName("CustomPropertiesExport")]
        public string? CustomPropertiesExport { get; set; }

        /// <summary>
        /// Gets or sets OptimizationType.
        /// </summary>
        [JsonPropertyName("OptimizationType")]
        public string? OptimizationType { get; set; }

        /// <summary>
        /// Gets or sets Producer.
        /// </summary>
        [JsonPropertyName("Producer")]
        public string? Producer { get; set; }

        /// <summary>
        /// Gets or sets PdfCompression.
        /// </summary>
        [JsonPropertyName("PdfCompression")]
        public string? PdfCompression { get; set; }

        /// <summary>
        /// Gets or sets FontEncoding.
        /// </summary>
        [JsonPropertyName("FontEncoding")]
        public string? FontEncoding { get; set; }

        /// <summary>
        /// Gets or sets Watermark.
        /// </summary>
        [JsonPropertyName("Watermark")]
        public RenderingWatermark? Watermark { get; set; }

        /// <summary>
        /// Gets or sets CalculateFormula.
        /// </summary>
        [JsonPropertyName("CalculateFormula")]
        public bool? CalculateFormula { get; set; }

        /// <summary>
        /// Gets or sets CheckFontCompatibility.
        /// </summary>
        [JsonPropertyName("CheckFontCompatibility")]
        public bool? CheckFontCompatibility { get; set; }

        /// <summary>
        /// Gets or sets Compliance.
        /// </summary>
        [JsonPropertyName("Compliance")]
        public string? Compliance { get; set; }

        /// <summary>
        /// Gets or sets DefaultFont.
        /// </summary>
        [JsonPropertyName("DefaultFont")]
        public string? DefaultFont { get; set; }

        /// <summary>
        /// Gets or sets OnePagePerSheet.
        /// </summary>
        [JsonPropertyName("OnePagePerSheet")]
        public bool? OnePagePerSheet { get; set; }

        /// <summary>
        /// Gets or sets PrintingPageType.
        /// </summary>
        [JsonPropertyName("PrintingPageType")]
        public string? PrintingPageType { get; set; }

        /// <summary>
        /// Gets or sets SecurityOptions.
        /// </summary>
        [JsonPropertyName("SecurityOptions")]
        public PdfSecurityOptions? SecurityOptions { get; set; }

        /// <summary>
        /// Gets or sets desiredPPI.
        /// </summary>
        [JsonPropertyName("desiredPPI")]
        public int? DesiredPPI { get; set; }

        /// <summary>
        /// Gets or sets jpegQuality.
        /// </summary>
        [JsonPropertyName("jpegQuality")]
        public int? JpegQuality { get; set; }

        /// <summary>
        /// Gets or sets ImageType.
        /// </summary>
        [JsonPropertyName("ImageType")]
        public string? ImageType { get; set; }

    }
}
