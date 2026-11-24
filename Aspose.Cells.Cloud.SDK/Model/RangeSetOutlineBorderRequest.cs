// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="RangeSetOutlineBorderRequest.cs">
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
    /// Indicates range set outline border request.
    /// </summary>
    public class RangeSetOutlineBorderRequest
    {
        /// <summary>
        /// Encapsulates the object that represents a range of cells within a spreadsheet.
        /// </summary>
        [JsonPropertyName("Range")]
        public Range? Range { get; set; }

        /// <summary>
        /// LeftBorder, RightBorder, TopBorder, BottomBorder, DiagonalDown, DiagonalUp, Vertical and Horizontal.
        /// </summary>
        [JsonPropertyName("borderEdge")]
        public string? BorderEdge { get; set; }

        /// <summary>
        /// None, Thin, Medium, Dashed, Dotted, Thick, Double, Hair, MediumDashed, DashDot, MediumDashDot,
        /// DashDotDot, MediumDashDotDot and SlantedDashDot.
        /// </summary>
        [JsonPropertyName("borderStyle")]
        public string? BorderStyle { get; set; }

        /// <summary>
        /// Border color.
        /// </summary>
        [JsonPropertyName("borderColor")]
        public Color? BorderColor { get; set; }

    }
}
