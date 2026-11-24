// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Import2DimensionStringArrayOption.cs">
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
    /// I'm eager to assist you! Please provide me with the features you would like me to summarize into one
    /// sentence for your class summary.
    /// </summary>
    public class Import2DimensionStringArrayOption : ImportOption
    {
        /// <summary>
        /// This class has a property called FirstRow of type integer with a public getter and setter.
        /// </summary>
        [JsonPropertyName("FirstRow")]
        public int? FirstRow { get; set; }

        /// <summary>
        /// Gets or sets FirstColumn.
        /// </summary>
        [JsonPropertyName("FirstColumn")]
        public int? FirstColumn { get; set; }

        /// <summary>
        /// Gets or sets Data.
        /// </summary>
        [JsonPropertyName("Data")]
        public List<string>? Data { get; set; }

    }
}
