// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="SplitWorkbookTaskParameter.cs">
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
    /// Represents split workbook task parameter.
    /// </summary>
    public class SplitWorkbookTaskParameter : TaskParameter
    {
        /// <summary>
        /// Represents data source of task object.
        /// </summary>
        [JsonPropertyName("Workbook")]
        public FileSource? Workbook { get; set; }

        /// <summary>
        /// Represents data source of task object.
        /// </summary>
        [JsonPropertyName("DestinationFilePosition")]
        public FileSource? DestinationFilePosition { get; set; }

        /// <summary>
        /// Represents destination data source.
        /// </summary>
        [JsonPropertyName("DataSource")]
        public DataSource? DataSource { get; set; }

        /// <summary>
        /// Represents destination data source.
        /// </summary>
        [JsonPropertyName("TargetDataSource")]
        public DataSource? TargetDataSource { get; set; }

        /// <summary>
        /// Represents destination data file format.
        /// </summary>
        [JsonPropertyName("DestinationFileFormat")]
        public string? DestinationFileFormat { get; set; }

        /// <summary>
        /// SheetName /NewGuid
        /// </summary>
        [JsonPropertyName("SplitNameRule")]
        public string? SplitNameRule { get; set; }

        /// <summary>
        /// When destination file format is image , vertical resolution can not be null.
        /// </summary>
        [JsonPropertyName("VerticalResolution")]
        public int? VerticalResolution { get; set; }

        /// <summary>
        /// When destination file format is image , horizontal resolution can not be null.
        /// </summary>
        [JsonPropertyName("HorizontalResolution")]
        public int? HorizontalResolution { get; set; }

    }
}
