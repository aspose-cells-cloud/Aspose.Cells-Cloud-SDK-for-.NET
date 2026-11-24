// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ImportDoubleArrayOption.cs">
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
    /// Class summary: The features include grammar and spell check, word count, readability analysis, and
    /// style suggestions for improving writing.
    /// </summary>
    public class ImportDoubleArrayOption : ImportOption
    {
        /// <summary>
        /// This class has a public property named FirstRow of type integer with both get and set accessors.
        /// </summary>
        [JsonPropertyName("FirstRow")]
        public int? FirstRow { get; set; }

        /// <summary>
        /// Gets or sets FirstColumn.
        /// </summary>
        [JsonPropertyName("FirstColumn")]
        public int? FirstColumn { get; set; }

        /// <summary>
        /// Gets or sets IsVertical.
        /// </summary>
        [JsonPropertyName("IsVertical")]
        public bool? IsVertical { get; set; }

        /// <summary>
        /// Gets or sets Data.
        /// </summary>
        [JsonPropertyName("Data")]
        public List<double>? Data { get; set; }

    }
}
