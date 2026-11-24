// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ConvertWorksheetTaskParameter.cs">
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
    /// Represents convert worksheet task parameter.
    /// </summary>
    public class ConvertWorksheetTaskParameter : TaskParameter
    {
        /// <summary>
        /// Represents data source of task object.
        /// </summary>
        [JsonPropertyName("DataSource")]
        public DataSource? DataSource { get; set; }

        /// <summary>
        /// Represents data source of task object.
        /// </summary>
        [JsonPropertyName("Workbook")]
        public FileSource? Workbook { get; set; }

        /// <summary>
        /// Represents worksheet.
        /// </summary>
        [JsonPropertyName("Sheet")]
        public string? Sheet { get; set; }

        /// <summary>
        /// Represents destination data source.
        /// </summary>
        [JsonPropertyName("TargetDataSource")]
        public DataSource? TargetDataSource { get; set; }

        /// <summary>
        /// Represents destination data source.
        /// </summary>
        [JsonPropertyName("Target")]
        public FileSource? Target { get; set; }

        /// <summary>
        /// Represents destination data format.
        /// </summary>
        [JsonPropertyName("Format")]
        public string? Format { get; set; }

        /// <summary>
        /// Represents converted data area.
        /// </summary>
        [JsonPropertyName("Area")]
        public string? Area { get; set; }

        /// <summary>
        /// Represents converted page index.
        /// </summary>
        [JsonPropertyName("PageIndex")]
        public int? PageIndex { get; set; }

        /// <summary>
        /// Represents vertical resolution.
        /// </summary>
        [JsonPropertyName("VerticalResolution")]
        public int? VerticalResolution { get; set; }

        /// <summary>
        /// Represents horizontal resolution.
        /// </summary>
        [JsonPropertyName("HorizontalResolution")]
        public int? HorizontalResolution { get; set; }

    }
}
