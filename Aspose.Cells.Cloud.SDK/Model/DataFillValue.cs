// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DataFillValue.cs">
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
    /// Represents that the data is populated with the specified value.
    /// </summary>
    public class DataFillValue
    {
        /// <summary>
        /// Represents default bool value.
        /// </summary>
        [JsonPropertyName("DefaultBoolean")]
        public bool? DefaultBoolean { get; set; }

        /// <summary>
        /// Represents default string value.
        /// </summary>
        [JsonPropertyName("DefaultString")]
        public string? DefaultString { get; set; }

        /// <summary>
        /// Represents default number value.
        /// </summary>
        [JsonPropertyName("DefaultNumber")]
        public int? DefaultNumber { get; set; }

        /// <summary>
        /// Represents default double value.
        /// </summary>
        [JsonPropertyName("DefaultDouble")]
        public double? DefaultDouble { get; set; }

        /// <summary>
        /// Represents default date value.
        /// </summary>
        [JsonPropertyName("DefaultDate")]
        public string? DefaultDate { get; set; }

    }
}
