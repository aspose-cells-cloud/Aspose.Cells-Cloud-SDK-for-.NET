// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PostClearObjectsRequest.cs">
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
    /// Request for the PostClearObjects operation: POST /v3.0/cells/clearobjects.
    /// </summary>
    public class PostClearObjectsRequest : IRequestOption
    {
        /// <summary>
        /// File to upload
        /// </summary>
        public FileParameter File { get; set; }

        /// <summary>
        /// chart/comment/picture/shape/listobject/hyperlink/oleobject/pivottable/validation/Background
        /// </summary>
        public string Objecttype { get; set; }

        /// <summary>
        /// Whether check restriction of excel file when user modify cells related objects.
        /// </summary>
        public bool? CheckExcelRestriction { get; set; }

        /// <summary>
        /// The output data file
        /// format.(CSV/XLS/HTML/MHTML/ODS/PDF/XML/TXT/TIFF/XLSB/XLSM/XLSX/XLTM/XLTX/XPS/PNG/JPG/JPEG/GIF/EMF/BMP/MD[Markdown]/Numbers)
        /// </summary>
        public string? OutFormat { get; set; }

        /// <summary>
        /// The password needed to open an Excel file.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// The regional settings for workbook.
        /// </summary>
        public string? Region { get; set; }

        /// <summary>
        /// The worksheet name, specify the scope of the deletion.
        /// </summary>
        public string? Sheetname { get; set; }

        /// <summary>Creates a new <see cref="PostClearObjectsRequest" /> with its required parameters.</summary>
        public PostClearObjectsRequest(FileParameter file, string objecttype)
        {
            this.File = file;
            this.Objecttype = objecttype;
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
            return "POST";
        }

        /// <summary>The request path with every {param} placeholder substituted.</summary>
        public string GetPath()
        {
            var path = "/v3.0/cells/clearobjects";
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("objecttype", RequestFormatter.ToStringInvariant(this.Objecttype));
            if (this.Sheetname != null)
            {
                query.Add("sheetname", RequestFormatter.ToStringInvariant(this.Sheetname));
            }
            if (this.OutFormat != null)
            {
                query.Add("outFormat", RequestFormatter.ToStringInvariant(this.OutFormat));
            }
            if (this.Password != null)
            {
                query.Add("password", RequestFormatter.ToStringInvariant(this.Password));
            }
            if (this.CheckExcelRestriction.HasValue)
            {
                query.Add("checkExcelRestriction", RequestFormatter.ToStringInvariant(this.CheckExcelRestriction));
            }
            if (this.Region != null)
            {
                query.Add("region", RequestFormatter.ToStringInvariant(this.Region));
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
