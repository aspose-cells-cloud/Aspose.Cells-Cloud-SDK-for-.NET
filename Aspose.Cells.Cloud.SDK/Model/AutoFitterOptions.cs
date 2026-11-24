// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="AutoFitterOptions.cs">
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
    /// Represents all auto fitter options.
    /// </summary>
    public class AutoFitterOptions
    {
        /// <summary>
        /// Gets and set the type of auto fitting row height of merged cells.
        /// </summary>
        [JsonPropertyName("AutoFitMergedCellsType")]
        public string? AutoFitMergedCellsType { get; set; }

        /// <summary>
        /// Ignores the hidden rows/columns.
        /// </summary>
        [JsonPropertyName("IgnoreHidden")]
        public bool? IgnoreHidden { get; set; }

        /// <summary>
        /// Indicates whether only fit the rows which height are not customed.
        /// </summary>
        [JsonPropertyName("OnlyAuto")]
        public bool? OnlyAuto { get; set; }

        /// <summary>
        /// Gets or sets default edit language.
        /// </summary>
        [JsonPropertyName("DefaultEditLanguage")]
        public string? DefaultEditLanguage { get; set; }

        /// <summary>
        /// Gets and sets the max row height(in unit of Point) when autofitting rows.
        /// </summary>
        [JsonPropertyName("MaxRowHeight")]
        public double? MaxRowHeight { get; set; }

        /// <summary>
        /// Gets and sets the type of auto fitting wrapped text.
        /// </summary>
        [JsonPropertyName("AutoFitWrappedTextType")]
        public string? AutoFitWrappedTextType { get; set; }

        /// <summary>
        /// Gets and sets the formatted strategy.
        /// </summary>
        [JsonPropertyName("FormatStrategy")]
        public string? FormatStrategy { get; set; }

        /// <summary>
        /// Indicates whether fit for rendering purpose.
        /// </summary>
        [JsonPropertyName("ForRendering")]
        public bool? ForRendering { get; set; }

    }
}
