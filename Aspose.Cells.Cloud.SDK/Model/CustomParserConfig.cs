// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="CustomParserConfig.cs">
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
    /// I'm happy to help! Please provide me with the features you would like me to summarize for the class.
    /// </summary>
    public class CustomParserConfig
    {
        /// <summary>
        /// Point Column
        /// </summary>
        [JsonPropertyName("ColumnIndex")]
        public int? ColumnIndex { get; set; }

        /// <summary>
        /// data parser method.              ToDateTime             ToString
        /// </summary>
        [JsonPropertyName("ParseMethod")]
        public string? ParseMethod { get; set; }

        /// <summary>
        /// A property that allows storing and retrieving custom styling information for an object.
        /// </summary>
        [JsonPropertyName("CustomStyle")]
        public string? CustomStyle { get; set; }

    }
}
