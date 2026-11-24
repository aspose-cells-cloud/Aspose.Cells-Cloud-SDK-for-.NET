// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Cells.cs">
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
    /// Encapsulates a collection of cell relevant objects, such as Aspose.Cells.Cell, Aspose.Cells.Row,
    /// ...etc.
    /// </summary>
    public class Cells : LinkElement
    {
        /// <summary>
        /// Maximum row index of cell which contains data or style.
        /// </summary>
        [JsonPropertyName("MaxRow")]
        public int? MaxRow { get; set; }

        /// <summary>
        /// Maximum column index of those cells that have been instantiated in the collection(does not include
        /// the column                         where style is defined for the whole column but no cell has been
        /// instantiated in it).
        /// </summary>
        [JsonPropertyName("MaxColumn")]
        public int? MaxColumn { get; set; }

        /// <summary>
        /// The class has a public property "CellCount" of type integer that can be read and modified.
        /// </summary>
        [JsonPropertyName("CellCount")]
        public int? CellCount { get; set; }

        /// <summary>
        /// Gets the collection of  objects that represents the individual rows in this worksheet.
        /// </summary>
        [JsonPropertyName("Rows")]
        public LinkElement? Rows { get; set; }

        /// <summary>
        /// Gets the collection of  objects that represents the individual columns in this worksheet.
        /// </summary>
        [JsonPropertyName("Columns")]
        public LinkElement? Columns { get; set; }

        /// <summary>
        /// Gets or sets CellList.
        /// </summary>
        [JsonPropertyName("CellList")]
        public List<LinkElement>? CellList { get; set; }

    }
}
