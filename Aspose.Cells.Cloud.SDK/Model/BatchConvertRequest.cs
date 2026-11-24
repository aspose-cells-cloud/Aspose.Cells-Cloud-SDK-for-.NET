// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="BatchConvertRequest.cs">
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
    /// Indicates batch convert file request
    /// </summary>
    public class BatchConvertRequest
    {
        /// <summary>
        /// The directory stores files that need to format conversion.
        /// </summary>
        [JsonPropertyName("SourceFolder")]
        public string? SourceFolder { get; set; }

        /// <summary>
        /// Aspose Cloud storage name.
        /// </summary>
        [JsonPropertyName("SourceStorage")]
        public string? SourceStorage { get; set; }

        /// <summary>
        /// Indicates the match condition that needs to be processed for the file name.
        /// </summary>
        [JsonPropertyName("MatchCondition")]
        public MatchConditionRequest? MatchCondition { get; set; }

        /// <summary>
        /// Conversion format.
        /// </summary>
        [JsonPropertyName("Format")]
        public string? Format { get; set; }

        /// <summary>
        /// The directory that stores files whose format conversion was successful.
        /// </summary>
        [JsonPropertyName("OutFolder")]
        public string? OutFolder { get; set; }

        /// <summary>
        /// Aspose Cloud storage name.
        /// </summary>
        [JsonPropertyName("OutStorage")]
        public string? OutStorage { get; set; }

        /// <summary>
        /// The regional settings for workbook.
        /// </summary>
        [JsonPropertyName("Region")]
        public string? Region { get; set; }

        /// <summary>
        /// A nullable Boolean property that determines whether the content should be fit to the entire page
        /// width on each sheet.
        /// </summary>
        [JsonPropertyName("PageWideFitOnPerSheet")]
        public bool? PageWideFitOnPerSheet { get; set; }

        /// <summary>
        /// Gets or sets PageTallFitOnPerSheet.
        /// </summary>
        [JsonPropertyName("PageTallFitOnPerSheet")]
        public bool? PageTallFitOnPerSheet { get; set; }

        /// <summary>
        /// Indicates save options.
        /// </summary>
        [JsonPropertyName("SaveOptions")]
        public SaveOptions? SaveOptions { get; set; }

    }
}
