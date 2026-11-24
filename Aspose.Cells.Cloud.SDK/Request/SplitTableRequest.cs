// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="SplitTableRequest.cs">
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

namespace Aspose.Cells.Cloud.SDK.Request
{
    using System.Collections.Generic;

    /// <summary>
    /// Request for the SplitTable operation: PUT /v4.0/cells/split/table.
    /// </summary>
    public class SplitTableRequest : IRequestOption
    {
        /// <summary>
        /// Whether to keep the data in the split column.
        /// </summary>
        public bool SaveSplitColumn { get; set; }

        /// <summary>
        /// Column name to split by.
        /// </summary>
        public string SplitColumnName { get; set; }

        /// <summary>
        /// Parameter splitRowNumber.
        /// </summary>
        public int SplitRowNumber { get; set; }

        /// <summary>
        /// Upload spreadsheet file.
        /// </summary>
        public FileParameter Spreadsheet { get; set; }

        /// <summary>
        /// Data table that needs to be split.
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// true - Exports table data as **multiple separate files** (returned as ZIP archive);false - Stores
        /// all data in a **single file** with multiple sheets. Default: false.
        /// </summary>
        public bool ToMultipleFiles { get; set; }

        /// <summary>
        /// Export destination control: true - Creates new workbook files containing the split data; false -
        /// Adds a new worksheet to the current workbook.
        /// </summary>
        public bool ToNewWorkbook { get; set; }

        /// <summary>
        /// Worksheet containing the table.
        /// </summary>
        public string Worksheet { get; set; }

        /// <summary>
        /// Use Custom fonts.
        /// </summary>
        public string? FontsLocation { get; set; }

        /// <summary>
        /// (Optional) The folder path where the workbook is stored. The default is null.
        /// </summary>
        public string? OutPath { get; set; }

        /// <summary>
        /// Output file Storage Name.
        /// </summary>
        public string? OutStorageName { get; set; }

        /// <summary>
        /// The password for opening spreadsheet file.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// Spreadsheet region/language setting (e.g., `en-US`, `fr-FR`). Influences number formatting, date
        /// parsing, and locale‑specific behavior.
        /// </summary>
        public string? Region { get; set; }

        /// <summary>Creates a new <see cref="SplitTableRequest" /> with its required parameters.</summary>
        public SplitTableRequest(bool saveSplitColumn, string splitColumnName, int splitRowNumber, FileParameter spreadsheet, string tableName, bool toMultipleFiles, bool toNewWorkbook, string worksheet)
        {
            this.SaveSplitColumn = saveSplitColumn;
            this.SplitColumnName = splitColumnName;
            this.SplitRowNumber = splitRowNumber;
            this.Spreadsheet = spreadsheet;
            this.TableName = tableName;
            this.ToMultipleFiles = toMultipleFiles;
            this.ToNewWorkbook = toNewWorkbook;
            this.Worksheet = worksheet;
        }

        private readonly Dictionary<string, string> extendQueryParameterMap = new Dictionary<string, string>();

        /// <summary>Adds an extra query parameter that is appended to the operation's own query.</summary>
        public void AddExtendQueryParameter(string name, string value)
        {
            this.extendQueryParameterMap[name] = value;
        }

        /// <summary>The HTTP verb of the operation.</summary>
        public string GetMethod()
        {
            return "PUT";
        }

        /// <summary>The request path with every {param} placeholder substituted.</summary>
        public string GetPath()
        {
            var path = "/v4.0/cells/split/table";
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("worksheet", RequestFormatter.ToStringInvariant(this.Worksheet));
            query.Add("tableName", RequestFormatter.ToStringInvariant(this.TableName));
            query.Add("splitColumnName", RequestFormatter.ToStringInvariant(this.SplitColumnName));
            query.Add("saveSplitColumn", RequestFormatter.ToStringInvariant(this.SaveSplitColumn));
            query.Add("splitRowNumber", RequestFormatter.ToStringInvariant(this.SplitRowNumber));
            query.Add("toNewWorkbook", RequestFormatter.ToStringInvariant(this.ToNewWorkbook));
            query.Add("toMultipleFiles", RequestFormatter.ToStringInvariant(this.ToMultipleFiles));
            if (this.OutPath != null)
            {
                query.Add("outPath", RequestFormatter.ToStringInvariant(this.OutPath));
            }
            if (this.OutStorageName != null)
            {
                query.Add("outStorageName", RequestFormatter.ToStringInvariant(this.OutStorageName));
            }
            if (this.FontsLocation != null)
            {
                query.Add("fontsLocation", RequestFormatter.ToStringInvariant(this.FontsLocation));
            }
            if (this.Region != null)
            {
                query.Add("region", RequestFormatter.ToStringInvariant(this.Region));
            }
            if (this.Password != null)
            {
                query.Add("password", RequestFormatter.ToStringInvariant(this.Password));
            }
            foreach (var kvp in this.extendQueryParameterMap)
            {
                query[kvp.Key] = kvp.Value;
            }
            return query;
        }

        /// <summary>The header parameters. The client sets the real Content-Type from the payload.</summary>
        public Dictionary<string, string> GetHeaderParameters()
        {
            return new Dictionary<string, string>
            {
                ["Content-Type"] = "multipart/form-data",
            };
        }

        /// <summary>The JSON body payload, or null when the operation has no body.</summary>
        public object? GetJsonBody()
        {
            return null;
        }

        /// <summary>The multipart form fields ('@'-prefixed keys are file parts), or null when the operation has no form data.</summary>
        public Dictionary<string, object>? GetMultipartForm()
        {
            var form = new Dictionary<string, object>();
            if (this.Spreadsheet != null)
            {
                form.Add("@Spreadsheet", this.Spreadsheet);
            }
            return form;
        }
    }
}
