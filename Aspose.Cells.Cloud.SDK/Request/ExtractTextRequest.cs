// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ExtractTextRequest.cs">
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
    /// Request for the ExtractText operation: PUT /v4.0/cells/content/extract/text.
    /// </summary>
    public class ExtractTextRequest : IRequestOption
    {
        /// <summary>
        /// Indicates extract text type.
        /// </summary>
        public string ExtractTextType { get; set; }

        /// <summary>
        /// Indicates the output location for the extracted text.
        /// </summary>
        public string OutPositionRange { get; set; }

        /// <summary>
        /// Upload spreadsheet file.
        /// </summary>
        public FileParameter Spreadsheet { get; set; }

        /// <summary>
        /// Indicates retrieving the first character or a specified number of characters from the right side of
        /// the selected cell.
        /// </summary>
        public int? AfterPosition { get; set; }

        /// <summary>
        /// Indicates extracting the text after the specified characters or substrings.
        /// </summary>
        public string? AfterText { get; set; }

        /// <summary>
        /// Indicates retrieving the first character or a specified number of characters from the left side of
        /// the selected cell.
        /// </summary>
        public int? BeforePosition { get; set; }

        /// <summary>
        /// Indicates extracting the text before the specified characters or substrings.
        /// </summary>
        public string? BeforeText { get; set; }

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
        /// Specify the worksheet range of spreadsheet.
        /// </summary>
        public string? Range { get; set; }

        /// <summary>
        /// Spreadsheet region/language setting (e.g., `en-US`, `fr-FR`). Influences number formatting, date
        /// parsing, and locale‑specific behavior.
        /// </summary>
        public string? Region { get; set; }

        /// <summary>
        /// Specify the worksheet of spreadsheet.
        /// </summary>
        public string? Worksheet { get; set; }

        /// <summary>Creates a new <see cref="ExtractTextRequest" /> with its required parameters.</summary>
        public ExtractTextRequest(string extractTextType, string outPositionRange, FileParameter spreadsheet)
        {
            this.ExtractTextType = extractTextType;
            this.OutPositionRange = outPositionRange;
            this.Spreadsheet = spreadsheet;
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
            var path = "/v4.0/cells/content/extract/text";
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("extractTextType", RequestFormatter.ToStringInvariant(this.ExtractTextType));
            query.Add("outPositionRange", RequestFormatter.ToStringInvariant(this.OutPositionRange));
            if (this.BeforeText != null)
            {
                query.Add("beforeText", RequestFormatter.ToStringInvariant(this.BeforeText));
            }
            if (this.AfterText != null)
            {
                query.Add("afterText", RequestFormatter.ToStringInvariant(this.AfterText));
            }
            if (this.BeforePosition.HasValue)
            {
                query.Add("beforePosition", RequestFormatter.ToStringInvariant(this.BeforePosition));
            }
            if (this.AfterPosition.HasValue)
            {
                query.Add("afterPosition", RequestFormatter.ToStringInvariant(this.AfterPosition));
            }
            if (this.Worksheet != null)
            {
                query.Add("worksheet", RequestFormatter.ToStringInvariant(this.Worksheet));
            }
            if (this.Range != null)
            {
                query.Add("range", RequestFormatter.ToStringInvariant(this.Range));
            }
            if (this.OutPath != null)
            {
                query.Add("outPath", RequestFormatter.ToStringInvariant(this.OutPath));
            }
            if (this.OutStorageName != null)
            {
                query.Add("outStorageName", RequestFormatter.ToStringInvariant(this.OutStorageName));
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
