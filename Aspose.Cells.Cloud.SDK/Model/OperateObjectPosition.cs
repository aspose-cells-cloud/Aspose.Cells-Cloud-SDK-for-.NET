// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="OperateObjectPosition.cs">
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
    /// Represents operate object position.
    /// </summary>
    public class OperateObjectPosition
    {
        /// <summary>
        /// Represents data source of operate object.
        /// </summary>
        [JsonPropertyName("DataSource")]
        public DataSource? DataSource { get; set; }

        /// <summary>
        /// Represents data source of operate object.
        /// </summary>
        [JsonPropertyName("Workbook")]
        public FileSource? Workbook { get; set; }

        /// <summary>
        /// Represents worksheet name of operate object.
        /// </summary>
        [JsonPropertyName("SheetName")]
        public string? SheetName { get; set; }

        /// <summary>
        /// Represents chart index of operate object.
        /// </summary>
        [JsonPropertyName("ChartIndex")]
        public int? ChartIndex { get; set; }

        /// <summary>
        /// Represents shape index of operate object.
        /// </summary>
        [JsonPropertyName("ShapeIndex")]
        public int? ShapeIndex { get; set; }

        /// <summary>
        /// Represents cell name of operate object.
        /// </summary>
        [JsonPropertyName("CellName")]
        public string? CellName { get; set; }

        /// <summary>
        /// Represents list object index of operate object.
        /// </summary>
        [JsonPropertyName("ListObjectIndex")]
        public int? ListObjectIndex { get; set; }

    }
}
