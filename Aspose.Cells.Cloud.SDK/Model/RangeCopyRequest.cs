// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="RangeCopyRequest.cs">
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
    /// Indicates range copy request
    /// </summary>
    public class RangeCopyRequest
    {
        /// <summary>
        /// copydata, copystyle, copyto, copyvalue.
        /// </summary>
        [JsonPropertyName("Operate")]
        public string? Operate { get; set; }

        /// <summary>
        /// Source range.
        /// </summary>
        [JsonPropertyName("Source")]
        public Range? Source { get; set; }

        /// <summary>
        /// Target range.
        /// </summary>
        [JsonPropertyName("Target")]
        public Range? Target { get; set; }

        /// <summary>
        /// Gets or sets TargetWorkbook.
        /// </summary>
        [JsonPropertyName("TargetWorkbook")]
        public string? TargetWorkbook { get; set; }

        /// <summary>
        /// Represents the paste special options.
        /// </summary>
        [JsonPropertyName("PasteOptions")]
        public PasteOptions? PasteOptions { get; set; }

    }
}
