// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ListColumn.cs">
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
    ///            Represents a column in a Table.
    /// </summary>
    public class ListColumn
    {
        /// <summary>
        /// Gets and sets the name of the column.
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Gets the range of this list column.
        /// </summary>
        [JsonPropertyName("Range")]
        public Range? Range { get; set; }

        /// <summary>
        /// Gets and sets the type of calculation in the Totals row of the list column.
        /// </summary>
        [JsonPropertyName("TotalsCalculation")]
        public string? TotalsCalculation { get; set; }

        /// <summary>
        /// Gets and sets the formula of the list column.
        /// </summary>
        [JsonPropertyName("Formula")]
        public string? Formula { get; set; }

        /// <summary>
        /// Gets and sets the display labels of total row.
        /// </summary>
        [JsonPropertyName("TotalsRowLabel")]
        public string? TotalsRowLabel { get; set; }

    }
}
