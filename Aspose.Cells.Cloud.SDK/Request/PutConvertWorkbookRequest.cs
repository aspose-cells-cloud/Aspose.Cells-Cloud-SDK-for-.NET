// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PutConvertWorkbookRequest.cs">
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
    /// Request for the PutConvertWorkbook operation: PUT /v3.0/cells/convert.
    /// </summary>
    public class PutConvertWorkbookRequest : IRequestOption
    {
        /// <summary>
        /// File to upload
        /// </summary>
        public FileParameter File { get; set; }

        /// <summary>
        /// The format to
        /// convert(CSV/XLS/HTML/MHTML/ODS/PDF/XML/TXT/TIFF/XLSB/XLSM/XLSX/XLTM/XLTX/XPS/PNG/JPG/JPEG/GIF/EMF/BMP/MD[Markdown]/Numbers).
        /// </summary>
        public string Format { get; set; }

        /// <summary>
        /// Auto-fits the columns width in this workbook.
        /// </summary>
        public bool? AutoColumnsFit { get; set; }

        /// <summary>
        /// Auto-fits all rows in this workbook.
        /// </summary>
        public bool? AutoRowsFit { get; set; }

        /// <summary>
        /// Whether check restriction of excel file when user modify cells related objects.
        /// </summary>
        public bool? CheckExcelRestriction { get; set; }

        /// <summary>
        /// Use Custom fonts.
        /// </summary>
        public string? FontsLocation { get; set; }

        /// <summary>
        /// When converting to PDF format, one page per sheet.
        /// </summary>
        public bool? OnePagePerSheet { get; set; }

        /// <summary>
        /// Path to save the result. If it's a single file, the `outPath` should encompass both the filename and
        /// extension. In the case of multiple files, the `outPath` should only include the folder.
        /// </summary>
        public string? OutPath { get; set; }

        /// <summary>
        /// Convert the specified page  of worksheet, sheetName is required.
        /// </summary>
        public int? PageIndex { get; set; }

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
        /// Convert the specified worksheet.
        /// </summary>
        public string? SheetName { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>
        /// The format of the input file stream.
        /// </summary>
        public string? StreamFormat { get; set; }

        /// <summary>Creates a new <see cref="PutConvertWorkbookRequest" /> with its required parameters.</summary>
        public PutConvertWorkbookRequest(FileParameter file, string format)
        {
            this.File = file;
            this.Format = format;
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
            var path = "/v3.0/cells/convert";
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("format", RequestFormatter.ToStringInvariant(this.Format));
            if (this.Password != null)
            {
                query.Add("password", RequestFormatter.ToStringInvariant(this.Password));
            }
            if (this.OutPath != null)
            {
                query.Add("outPath", RequestFormatter.ToStringInvariant(this.OutPath));
            }
            if (this.StorageName != null)
            {
                query.Add("storageName", RequestFormatter.ToStringInvariant(this.StorageName));
            }
            if (this.CheckExcelRestriction.HasValue)
            {
                query.Add("checkExcelRestriction", RequestFormatter.ToStringInvariant(this.CheckExcelRestriction));
            }
            if (this.StreamFormat != null)
            {
                query.Add("streamFormat", RequestFormatter.ToStringInvariant(this.StreamFormat));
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
            if (this.SheetName != null)
            {
                query.Add("sheetName", RequestFormatter.ToStringInvariant(this.SheetName));
            }
            if (this.PageIndex.HasValue)
            {
                query.Add("pageIndex", RequestFormatter.ToStringInvariant(this.PageIndex));
            }
            if (this.OnePagePerSheet.HasValue)
            {
                query.Add("onePagePerSheet", RequestFormatter.ToStringInvariant(this.OnePagePerSheet));
            }
            if (this.AutoRowsFit.HasValue)
            {
                query.Add("AutoRowsFit", RequestFormatter.ToStringInvariant(this.AutoRowsFit));
            }
            if (this.AutoColumnsFit.HasValue)
            {
                query.Add("AutoColumnsFit", RequestFormatter.ToStringInvariant(this.AutoColumnsFit));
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
            if (this.File != null)
            {
                form.Add("@File", this.File);
            }
            return form;
        }
    }
}
