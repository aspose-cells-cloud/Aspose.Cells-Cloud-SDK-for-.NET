// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DataTransformationRequest.cs">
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
    /// Data Transformation Request
    /// </summary>
    public class DataTransformationRequest
    {
        /// <summary>
        /// Indicates the source of the mount data.
        /// </summary>
        [JsonPropertyName("FileInfo")]
        public FileInfo? FileInfo { get; set; }

        /// <summary>
        /// Indicates the source of the mount data.
        /// </summary>
        [JsonPropertyName("DataSource")]
        public DataSource? DataSource { get; set; }

        /// <summary>
        /// Indicates load data.
        /// </summary>
        [JsonPropertyName("LoadData")]
        public LoadData? LoadData { get; set; }

        /// <summary>
        /// Indicates applied step list.
        /// </summary>
        [JsonPropertyName("AppliedSteps")]
        public List<AppliedStep>? AppliedSteps { get; set; }

        /// <summary>
        /// This class has a property named "Region" of type string with both a getter and a setter.
        /// </summary>
        [JsonPropertyName("Region")]
        public string? Region { get; set; }

        /// <summary>
        /// Indicates output format
        /// </summary>
        [JsonPropertyName("OutFormat")]
        public string? OutFormat { get; set; }

    }
}
