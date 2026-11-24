// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ExportTableAsFormatRequest.cs">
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
    /// Request for the ExportTableAsFormat operation: GET
    /// /v4.0/cells/{name}/worksheets/{worksheet}/tables/{tableName}.
    /// </summary>
    public class ExportTableAsFormatRequest : IRequestOption
    {
        /// <summary>
        /// (Required) The desired format  (e.g., "png", "Pdf", "svg").
        /// </summary>
        public string Format { get; set; }

        /// <summary>
        /// (Required) The name of the workbook file to be retrieved.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// table name
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// worksheet name
        /// </summary>
        public string Worksheet { get; set; }

        /// <summary>
        /// (Optional) Autofits all columns in worksheets.
        /// </summary>
        public bool? AutoColumnsFit { get; set; }

        /// <summary>
        /// (Optional) Autofits all rows in worksheets.
        /// </summary>
        public bool? AutoRowsFit { get; set; }

        /// <summary>
        /// (Optional) The folder path where the workbook is stored. The default is null.
        /// </summary>
        public string? Folder { get; set; }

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

        /// <summary>
        /// (Optional) The name of the storage if using custom cloud storage. Use default storage if omitted.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>Creates a new <see cref="ExportTableAsFormatRequest" /> with its required parameters.</summary>
        public ExportTableAsFormatRequest(string format, string name, string tableName, string worksheet)
        {
            this.Format = format;
            this.Name = name;
            this.TableName = tableName;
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
            return "GET";
        }

        /// <summary>The request path with every {param} placeholder substituted.</summary>
        public string GetPath()
        {
            var path = "/v4.0/cells/{name}/worksheets/{worksheet}/tables/{tableName}";
            path = path.Replace("{name}", RequestFormatter.ToPathSegment(this.Name));
            path = path.Replace("{worksheet}", RequestFormatter.ToPathSegment(this.Worksheet));
            path = path.Replace("{tableName}", RequestFormatter.ToPathSegment(this.TableName));
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("format", RequestFormatter.ToStringInvariant(this.Format));
            if (this.Folder != null)
            {
                query.Add("folder", RequestFormatter.ToStringInvariant(this.Folder));
            }
            if (this.StorageName != null)
            {
                query.Add("storageName", RequestFormatter.ToStringInvariant(this.StorageName));
            }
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
            if (this.AutoRowsFit.HasValue)
            {
                query.Add("AutoRowsFit", RequestFormatter.ToStringInvariant(this.AutoRowsFit));
            }
            if (this.AutoColumnsFit.HasValue)
            {
                query.Add("AutoColumnsFit", RequestFormatter.ToStringInvariant(this.AutoColumnsFit));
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
