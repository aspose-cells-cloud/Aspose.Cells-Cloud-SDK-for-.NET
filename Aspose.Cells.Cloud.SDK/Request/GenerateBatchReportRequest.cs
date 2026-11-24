// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="GenerateBatchReportRequest.cs">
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
    /// Request for the GenerateBatchReport operation: PUT /v4.0/cells/report/generate/batch.
    /// </summary>
    public class GenerateBatchReportRequest : IRequestOption
    {
        /// <summary>
        /// Report data: a JSON string or a JSON file containing a single object, an array of objects, or the {
        /// ReportObjectName, ReportDatas } envelope.
        /// </summary>
        public FileParameter Data { get; set; }

        /// <summary>
        /// Upload report template file: an Excel workbook containing smart markers (e.g.,
        /// &amp;=Data.FieldName).
        /// </summary>
        public FileParameter Template { get; set; }

        /// <summary>
        /// (Optional) Autofits all columns in worksheets.
        /// </summary>
        public bool? AutoColumnsFit { get; set; }

        /// <summary>
        /// (Optional) Autofits all rows in worksheets.
        /// </summary>
        public bool? AutoRowsFit { get; set; }

        /// <summary>
        /// File name template with ${Field} / {Field} placeholders.
        /// </summary>
        public string? Filename { get; set; }

        /// <summary>
        /// The output format of every generated report (default: xlsx).
        /// </summary>
        public string? Format { get; set; }

        /// <summary>
        /// Output mode: files (one file per record), sheets (one worksheet per record) or single (all records
        /// in one worksheet).
        /// </summary>
        public string? Mode { get; set; }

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
        /// The Smart Marker data source name; inferred from the template when omitted.
        /// </summary>
        public string? ReportObjectName { get; set; }

        /// <summary>
        /// Worksheet name template with ${Field} / {Field} placeholders (sheets/single modes).
        /// </summary>
        public string? SheetName { get; set; }

        /// <summary>
        /// Pack per-record files into a single ZIP archive (files mode only).
        /// </summary>
        public bool? ZipOutput { get; set; }

        /// <summary>Creates a new <see cref="GenerateBatchReportRequest" /> with its required parameters.</summary>
        public GenerateBatchReportRequest(FileParameter data, FileParameter template)
        {
            this.Data = data;
            this.Template = template;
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
            var path = "/v4.0/cells/report/generate/batch";
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            if (this.Format != null)
            {
                query.Add("format", RequestFormatter.ToStringInvariant(this.Format));
            }
            if (this.Mode != null)
            {
                query.Add("mode", RequestFormatter.ToStringInvariant(this.Mode));
            }
            if (this.ZipOutput.HasValue)
            {
                query.Add("zipOutput", RequestFormatter.ToStringInvariant(this.ZipOutput));
            }
            if (this.ReportObjectName != null)
            {
                query.Add("reportObjectName", RequestFormatter.ToStringInvariant(this.ReportObjectName));
            }
            if (this.Filename != null)
            {
                query.Add("filename", RequestFormatter.ToStringInvariant(this.Filename));
            }
            if (this.SheetName != null)
            {
                query.Add("sheetName", RequestFormatter.ToStringInvariant(this.SheetName));
            }
            if (this.OutPath != null)
            {
                query.Add("outPath", RequestFormatter.ToStringInvariant(this.OutPath));
            }
            if (this.OutStorageName != null)
            {
                query.Add("outStorageName", RequestFormatter.ToStringInvariant(this.OutStorageName));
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
            if (this.Data != null)
            {
                form.Add("@data", this.Data);
            }
            if (this.Template != null)
            {
                form.Add("@template", this.Template);
            }
            return form;
        }
    }
}
