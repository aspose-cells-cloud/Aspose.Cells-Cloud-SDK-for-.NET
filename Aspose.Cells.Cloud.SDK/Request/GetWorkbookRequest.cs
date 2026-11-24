// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="GetWorkbookRequest.cs">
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
    /// Request for the GetWorkbook operation: GET /v3.0/cells/{name}.
    /// </summary>
    public class GetWorkbookRequest : IRequestOption
    {
        /// <summary>
        /// The file name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Whether check restriction of excel file when user modify cells related objects.
        /// </summary>
        public bool? CheckExcelRestriction { get; set; }

        /// <summary>
        /// The folder where the file is situated.
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// Use Custom fonts.
        /// </summary>
        public string? FontsLocation { get; set; }

        /// <summary>
        /// The conversion
        /// format(CSV/XLS/HTML/MHTML/ODS/PDF/XML/TXT/TIFF/XLSB/XLSM/XLSX/XLTM/XLTX/XPS/PNG/JPG/JPEG/GIF/EMF/BMP/MD[Markdown]/Numbers).
        /// </summary>
        public string? Format { get; set; }

        /// <summary>
        /// Specifies whether set workbook rows to be autofit.
        /// </summary>
        public bool? IsAutoFit { get; set; }

        /// <summary>
        /// When converting to PDF format, one page per sheet.
        /// </summary>
        public bool? OnePagePerSheet { get; set; }

        /// <summary>
        /// Parameter onlyAutofitTable.
        /// </summary>
        public bool? OnlyAutofitTable { get; set; }

        /// <summary>
        /// Specifies whether only save table data.Only use pdf to excel.
        /// </summary>
        public bool? OnlySaveTable { get; set; }

        /// <summary>
        /// Path to save the result. If it's a single file, the `outPath` should encompass both the filename and
        /// extension. In the case of multiple files, the `outPath` should only include the folder.
        /// </summary>
        public string? OutPath { get; set; }

        /// <summary>
        /// The storage name where the output file is situated.
        /// </summary>
        public string? OutStorageName { get; set; }

        /// <summary>
        /// The page tall fit on worksheet.
        /// </summary>
        public bool? PageTallFitOnPerSheet { get; set; }

        /// <summary>
        /// The page wide fit on worksheet.
        /// </summary>
        public bool? PageWideFitOnPerSheet { get; set; }

        /// <summary>
        /// The password needed to open an Excel file.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// The regional settings for workbook.
        /// </summary>
        public string? Region { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>Creates a new <see cref="GetWorkbookRequest" /> with its required parameters.</summary>
        public GetWorkbookRequest(string name)
        {
            this.Name = name;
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
            var path = "/v3.0/cells/{name}";
            path = path.Replace("{name}", RequestFormatter.ToPathSegment(this.Name));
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
            if (this.Password != null)
            {
                query.Add("password", RequestFormatter.ToStringInvariant(this.Password));
            }
            if (this.IsAutoFit.HasValue)
            {
                query.Add("isAutoFit", RequestFormatter.ToStringInvariant(this.IsAutoFit));
            }
            if (this.OnlySaveTable.HasValue)
            {
                query.Add("onlySaveTable", RequestFormatter.ToStringInvariant(this.OnlySaveTable));
            }
            if (this.Folder != null)
            {
                query.Add("folder", RequestFormatter.ToStringInvariant(this.Folder));
            }
            if (this.OutPath != null)
            {
                query.Add("outPath", RequestFormatter.ToStringInvariant(this.OutPath));
            }
            if (this.StorageName != null)
            {
                query.Add("storageName", RequestFormatter.ToStringInvariant(this.StorageName));
            }
            if (this.OutStorageName != null)
            {
                query.Add("outStorageName", RequestFormatter.ToStringInvariant(this.OutStorageName));
            }
            if (this.CheckExcelRestriction.HasValue)
            {
                query.Add("checkExcelRestriction", RequestFormatter.ToStringInvariant(this.CheckExcelRestriction));
            }
            if (this.Region != null)
            {
                query.Add("region", RequestFormatter.ToStringInvariant(this.Region));
            }
            if (this.PageWideFitOnPerSheet.HasValue)
            {
                query.Add("pageWideFitOnPerSheet", RequestFormatter.ToStringInvariant(this.PageWideFitOnPerSheet));
            }
            if (this.PageTallFitOnPerSheet.HasValue)
            {
                query.Add("pageTallFitOnPerSheet", RequestFormatter.ToStringInvariant(this.PageTallFitOnPerSheet));
            }
            if (this.OnePagePerSheet.HasValue)
            {
                query.Add("onePagePerSheet", RequestFormatter.ToStringInvariant(this.OnePagePerSheet));
            }
            if (this.OnlyAutofitTable.HasValue)
            {
                query.Add("onlyAutofitTable", RequestFormatter.ToStringInvariant(this.OnlyAutofitTable));
            }
            if (this.FontsLocation != null)
            {
                query.Add("FontsLocation", RequestFormatter.ToStringInvariant(this.FontsLocation));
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
