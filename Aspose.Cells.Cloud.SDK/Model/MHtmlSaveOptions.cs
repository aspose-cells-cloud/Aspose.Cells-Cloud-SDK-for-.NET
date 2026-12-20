// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="MHtmlSaveOptions.cs">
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
    /// Represents options of saving .mhtml file.
    /// </summary>
    public class MHtmlSaveOptions : SaveOptions
    {
        /// <summary>
        /// Gets or sets ExportPageHeaders.
        /// </summary>
        [JsonPropertyName("ExportPageHeaders")]
        public bool? ExportPageHeaders { get; set; }

        /// <summary>
        /// Gets or sets ExportPageFooters.
        /// </summary>
        [JsonPropertyName("ExportPageFooters")]
        public bool? ExportPageFooters { get; set; }

        /// <summary>
        /// Gets or sets ExportRowColumnHeadings.
        /// </summary>
        [JsonPropertyName("ExportRowColumnHeadings")]
        public bool? ExportRowColumnHeadings { get; set; }

        /// <summary>
        /// Gets or sets ShowAllSheets.
        /// </summary>
        [JsonPropertyName("ShowAllSheets")]
        public bool? ShowAllSheets { get; set; }

        /// <summary>
        /// Gets or sets ImageOptions.
        /// </summary>
        [JsonPropertyName("ImageOptions")]
        public ImageOrPrintOptions? ImageOptions { get; set; }

        /// <summary>
        /// Gets or sets SaveAsSingleFile.
        /// </summary>
        [JsonPropertyName("SaveAsSingleFile")]
        public bool? SaveAsSingleFile { get; set; }

        /// <summary>
        /// Gets or sets ExportHiddenWorksheet.
        /// </summary>
        [JsonPropertyName("ExportHiddenWorksheet")]
        public bool? ExportHiddenWorksheet { get; set; }

        /// <summary>
        /// Gets or sets ExportGridLines.
        /// </summary>
        [JsonPropertyName("ExportGridLines")]
        public bool? ExportGridLines { get; set; }

        /// <summary>
        /// Gets or sets PresentationPreference.
        /// </summary>
        [JsonPropertyName("PresentationPreference")]
        public bool? PresentationPreference { get; set; }

        /// <summary>
        /// Gets or sets CellCssPrefix.
        /// </summary>
        [JsonPropertyName("CellCssPrefix")]
        public string? CellCssPrefix { get; set; }

        /// <summary>
        /// Gets or sets TableCssId.
        /// </summary>
        [JsonPropertyName("TableCssId")]
        public string? TableCssId { get; set; }

        /// <summary>
        /// Gets or sets IsFullPathLink.
        /// </summary>
        [JsonPropertyName("IsFullPathLink")]
        public bool? IsFullPathLink { get; set; }

        /// <summary>
        /// Gets or sets ExportWorksheetCSSSeparately.
        /// </summary>
        [JsonPropertyName("ExportWorksheetCSSSeparately")]
        public bool? ExportWorksheetCSSSeparately { get; set; }

        /// <summary>
        /// Gets or sets ExportSimilarBorderStyle.
        /// </summary>
        [JsonPropertyName("ExportSimilarBorderStyle")]
        public bool? ExportSimilarBorderStyle { get; set; }

        /// <summary>
        /// Gets or sets MergeEmptyTdForcely.
        /// </summary>
        [JsonPropertyName("MergeEmptyTdForcely")]
        public bool? MergeEmptyTdForcely { get; set; }

        /// <summary>
        /// Gets or sets ExportCellCoordinate.
        /// </summary>
        [JsonPropertyName("ExportCellCoordinate")]
        public bool? ExportCellCoordinate { get; set; }

        /// <summary>
        /// Gets or sets ExportExtraHeadings.
        /// </summary>
        [JsonPropertyName("ExportExtraHeadings")]
        public bool? ExportExtraHeadings { get; set; }

        /// <summary>
        /// Gets or sets ExportHeadings.
        /// </summary>
        [JsonPropertyName("ExportHeadings")]
        public bool? ExportHeadings { get; set; }

        /// <summary>
        /// Gets or sets ExportFormula.
        /// </summary>
        [JsonPropertyName("ExportFormula")]
        public bool? ExportFormula { get; set; }

        /// <summary>
        /// Gets or sets AddTooltipText.
        /// </summary>
        [JsonPropertyName("AddTooltipText")]
        public bool? AddTooltipText { get; set; }

        /// <summary>
        /// Gets or sets ExportBogusRowData.
        /// </summary>
        [JsonPropertyName("ExportBogusRowData")]
        public bool? ExportBogusRowData { get; set; }

        /// <summary>
        /// Gets or sets ExcludeUnusedStyles.
        /// </summary>
        [JsonPropertyName("ExcludeUnusedStyles")]
        public bool? ExcludeUnusedStyles { get; set; }

        /// <summary>
        /// Gets or sets ExportDocumentProperties.
        /// </summary>
        [JsonPropertyName("ExportDocumentProperties")]
        public bool? ExportDocumentProperties { get; set; }

        /// <summary>
        /// Gets or sets ExportWorksheetProperties.
        /// </summary>
        [JsonPropertyName("ExportWorksheetProperties")]
        public bool? ExportWorksheetProperties { get; set; }

        /// <summary>
        /// Gets or sets ExportWorkbookProperties.
        /// </summary>
        [JsonPropertyName("ExportWorkbookProperties")]
        public bool? ExportWorkbookProperties { get; set; }

        /// <summary>
        /// Gets or sets ExportFrameScriptsAndProperties.
        /// </summary>
        [JsonPropertyName("ExportFrameScriptsAndProperties")]
        public bool? ExportFrameScriptsAndProperties { get; set; }

        /// <summary>
        /// Gets or sets AttachedFilesDirectory.
        /// </summary>
        [JsonPropertyName("AttachedFilesDirectory")]
        public string? AttachedFilesDirectory { get; set; }

        /// <summary>
        /// Gets or sets AttachedFilesUrlPrefix.
        /// </summary>
        [JsonPropertyName("AttachedFilesUrlPrefix")]
        public string? AttachedFilesUrlPrefix { get; set; }

        /// <summary>
        /// Gets or sets Encoding.
        /// </summary>
        [JsonPropertyName("Encoding")]
        public string? Encoding { get; set; }

        /// <summary>
        /// Gets or sets ExportActiveWorksheetOnly.
        /// </summary>
        [JsonPropertyName("ExportActiveWorksheetOnly")]
        public bool? ExportActiveWorksheetOnly { get; set; }

        /// <summary>
        /// Gets or sets ExportChartImageFormat.
        /// </summary>
        [JsonPropertyName("ExportChartImageFormat")]
        public string? ExportChartImageFormat { get; set; }

        /// <summary>
        /// Gets or sets ExportImagesAsBase64.
        /// </summary>
        [JsonPropertyName("ExportImagesAsBase64")]
        public bool? ExportImagesAsBase64 { get; set; }

        /// <summary>
        /// Gets or sets HiddenColDisplayType.
        /// </summary>
        [JsonPropertyName("HiddenColDisplayType")]
        public string? HiddenColDisplayType { get; set; }

        /// <summary>
        /// Gets or sets HiddenRowDisplayType.
        /// </summary>
        [JsonPropertyName("HiddenRowDisplayType")]
        public string? HiddenRowDisplayType { get; set; }

        /// <summary>
        /// Gets or sets HtmlCrossStringType.
        /// </summary>
        [JsonPropertyName("HtmlCrossStringType")]
        public string? HtmlCrossStringType { get; set; }

        /// <summary>
        /// Gets or sets IsExpImageToTempDir.
        /// </summary>
        [JsonPropertyName("IsExpImageToTempDir")]
        public bool? IsExpImageToTempDir { get; set; }

        /// <summary>
        /// Gets or sets PageTitle.
        /// </summary>
        [JsonPropertyName("PageTitle")]
        public string? PageTitle { get; set; }

        /// <summary>
        /// Gets or sets ParseHtmlTagInCell.
        /// </summary>
        [JsonPropertyName("ParseHtmlTagInCell")]
        public bool? ParseHtmlTagInCell { get; set; }

        /// <summary>
        /// Gets or sets CellNameAttribute.
        /// </summary>
        [JsonPropertyName("CellNameAttribute")]
        public string? CellNameAttribute { get; set; }

    }
}
