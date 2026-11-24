// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PageSection.cs">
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
    /// Class summary: Includes interactive discussions, group projects, guest speakers, and practical
    /// applications of course material.
    /// </summary>
    public class PageSection
    {
        /// <summary>
        /// 0,1,2  left , middle ,right
        /// </summary>
        [JsonPropertyName("Section")]
        public int? Section { get; set; }

        /// <summary>
        /// page context script
        /// </summary>
        [JsonPropertyName("Context")]
        public string? Context { get; set; }

        /// <summary>
        /// A property named "Picture" with both getter and setter methods of type string is defined.
        /// </summary>
        [JsonPropertyName("Picture")]
        public string? Picture { get; set; }

        /// <summary>
        /// fisrt page context script
        /// </summary>
        [JsonPropertyName("FisrtPageContext")]
        public string? FisrtPageContext { get; set; }

        /// <summary>
        /// Even page context script
        /// </summary>
        [JsonPropertyName("EvenPageContext")]
        public string? EvenPageContext { get; set; }

    }
}
