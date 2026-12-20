// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="SqlScriptSaveOptions.cs">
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
    /// Represents the options of saving .sql file.
    /// </summary>
    public class SqlScriptSaveOptions : SaveOptions
    {
        /// <summary>
        /// Gets or sets CheckIfTableExists.
        /// </summary>
        [JsonPropertyName("CheckIfTableExists")]
        public bool? CheckIfTableExists { get; set; }

        /// <summary>
        /// Gets or sets ColumnTypeMap.
        /// </summary>
        [JsonPropertyName("ColumnTypeMap")]
        public string? ColumnTypeMap { get; set; }

        /// <summary>
        /// Gets or sets CheckAllDataForColumnType.
        /// </summary>
        [JsonPropertyName("CheckAllDataForColumnType")]
        public bool? CheckAllDataForColumnType { get; set; }

        /// <summary>
        /// Gets or sets AddBlankLineBetweenRows.
        /// </summary>
        [JsonPropertyName("AddBlankLineBetweenRows")]
        public bool? AddBlankLineBetweenRows { get; set; }

        /// <summary>
        /// Gets or sets Separator.
        /// </summary>
        [JsonPropertyName("Separator")]
        public string? Separator { get; set; }

        /// <summary>
        /// Gets or sets OperatorType.
        /// </summary>
        [JsonPropertyName("OperatorType")]
        public string? OperatorType { get; set; }

        /// <summary>
        /// Gets or sets PrimaryKey.
        /// </summary>
        [JsonPropertyName("PrimaryKey")]
        public int? PrimaryKey { get; set; }

        /// <summary>
        /// Gets or sets CreateTable.
        /// </summary>
        [JsonPropertyName("CreateTable")]
        public bool? CreateTable { get; set; }

        /// <summary>
        /// Gets or sets IdName.
        /// </summary>
        [JsonPropertyName("IdName")]
        public string? IdName { get; set; }

        /// <summary>
        /// Gets or sets StartId.
        /// </summary>
        [JsonPropertyName("StartId")]
        public int? StartId { get; set; }

        /// <summary>
        /// Gets or sets TableName.
        /// </summary>
        [JsonPropertyName("TableName")]
        public string? TableName { get; set; }

        /// <summary>
        /// Gets or sets ExportAsString.
        /// </summary>
        [JsonPropertyName("ExportAsString")]
        public bool? ExportAsString { get; set; }

        /// <summary>
        /// Gets or sets ExportArea.
        /// </summary>
        [JsonPropertyName("ExportArea")]
        public CellArea? ExportArea { get; set; }

        /// <summary>
        /// Gets or sets HasHeaderRow.
        /// </summary>
        [JsonPropertyName("HasHeaderRow")]
        public bool? HasHeaderRow { get; set; }

    }
}
