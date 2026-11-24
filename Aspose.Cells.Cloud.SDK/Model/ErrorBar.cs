// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ErrorBar.cs">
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
    /// Represents error bar of data series.
    /// </summary>
    public class ErrorBar : Line
    {
        /// <summary>
        /// A property named "Link" of type "Link" that can be accessed and modified.
        /// </summary>
        [JsonPropertyName("Link")]
        public Link? Link { get; set; }

        /// <summary>
        /// Represents amount of error bar.                          The amount must be greater than or equal to
        /// zero.
        /// </summary>
        [JsonPropertyName("Amount")]
        public double? Amount { get; set; }

        /// <summary>
        /// Represents error bar display type.
        /// </summary>
        [JsonPropertyName("DisplayType")]
        public string? DisplayType { get; set; }

        /// <summary>
        /// Represents negative error amount when error bar type is Custom.
        /// </summary>
        [JsonPropertyName("MinusValue")]
        public string? MinusValue { get; set; }

        /// <summary>
        /// Represents positive error amount when error bar type is Custom.
        /// </summary>
        [JsonPropertyName("PlusValue")]
        public string? PlusValue { get; set; }

        /// <summary>
        /// Indicates if formatting error bars with a T-top.
        /// </summary>
        [JsonPropertyName("ShowMarkerTTop")]
        public bool? ShowMarkerTTop { get; set; }

        /// <summary>
        /// Represents error bar amount type.
        /// </summary>
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

    }
}
