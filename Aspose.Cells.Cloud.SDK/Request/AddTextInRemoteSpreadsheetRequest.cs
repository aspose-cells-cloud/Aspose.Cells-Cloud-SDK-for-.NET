// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="AddTextInRemoteSpreadsheetRequest.cs">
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
    /// Request for the AddTextInRemoteSpreadsheet operation: PUT
    /// /v4.0/cells/{name}/worksheets/{worksheet}/range/{range}/content/add/text.
    /// </summary>
    public class AddTextInRemoteSpreadsheetRequest : IRequestOption
    {
        /// <summary>
        /// (Required) The name of the workbook file to be retrieved.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Indicates the specific location for adding text content.None, AtTheBeginning, AtTheEnd, BeforeText,
        /// AfterText.
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// Specify the worksheet range of spreadsheet.
        /// </summary>
        public string Range { get; set; }

        /// <summary>
        /// Specify the added text content.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Specify the worksheet of spreadsheet.
        /// </summary>
        public string Worksheet { get; set; }

        /// <summary>
        /// (Optional) The folder path where the workbook is stored. The default is null.
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// The password for opening spreadsheet file.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// Spreadsheet region/language setting (e.g., `en-US`, `fr-FR`). Influences number formatting, date
        /// parsing, and locale‑specific behavior.
        /// </summary>
        public string? Region { get; set; }

        /// <summary>
        /// Indicates selecting the specific position to add text based on the content of the text.
        /// </summary>
        public string? SelectText { get; set; }

        /// <summary>
        /// Indicates skip empty cells.
        /// </summary>
        public bool? SkipEmptyCells { get; set; }

        /// <summary>
        /// (Optional) The name of the storage if using custom cloud storage. Use default storage if omitted.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>Creates a new <see cref="AddTextInRemoteSpreadsheetRequest" /> with its required parameters.</summary>
        public AddTextInRemoteSpreadsheetRequest(string name, string position, string range, string text, string worksheet)
        {
            this.Name = name;
            this.Position = position;
            this.Range = range;
            this.Text = text;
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
            var path = "/v4.0/cells/{name}/worksheets/{worksheet}/range/{range}/content/add/text";
            path = path.Replace("{name}", RequestFormatter.ToPathSegment(this.Name));
            path = path.Replace("{worksheet}", RequestFormatter.ToPathSegment(this.Worksheet));
            path = path.Replace("{range}", RequestFormatter.ToPathSegment(this.Range));
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("text", RequestFormatter.ToStringInvariant(this.Text));
            query.Add("position", RequestFormatter.ToStringInvariant(this.Position));
            if (this.SelectText != null)
            {
                query.Add("selectText", RequestFormatter.ToStringInvariant(this.SelectText));
            }
            if (this.SkipEmptyCells.HasValue)
            {
                query.Add("skipEmptyCells", RequestFormatter.ToStringInvariant(this.SkipEmptyCells));
            }
            if (this.Folder != null)
            {
                query.Add("folder", RequestFormatter.ToStringInvariant(this.Folder));
            }
            if (this.StorageName != null)
            {
                query.Add("storageName", RequestFormatter.ToStringInvariant(this.StorageName));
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
                ["Content-Type"] = "application/json",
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
            return null;
        }
    }
}
