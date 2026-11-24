// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PutWorkbookCreateRequest.cs">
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
    /// Request for the PutWorkbookCreate operation: PUT /v3.0/cells/{name}.
    /// </summary>
    public class PutWorkbookCreateRequest : IRequestOption
    {
        /// <summary>
        /// The new document name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Parameter checkExcelRestriction.
        /// </summary>
        public bool? CheckExcelRestriction { get; set; }

        /// <summary>
        /// Smart marker data file, if the data not provided the request content is checked for the data.
        /// </summary>
        public string? DataFile { get; set; }

        /// <summary>
        /// The folder where the file is situated.
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// Specifies whether to write over targer file.
        /// </summary>
        public bool? IsWriteOver { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>
        /// The template file, if the data not provided default workbook is created.
        /// </summary>
        public string? TemplateFile { get; set; }

        /// <summary>Creates a new <see cref="PutWorkbookCreateRequest" /> with its required parameters.</summary>
        public PutWorkbookCreateRequest(string name)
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
            return "PUT";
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
            if (this.TemplateFile != null)
            {
                query.Add("templateFile", RequestFormatter.ToStringInvariant(this.TemplateFile));
            }
            if (this.DataFile != null)
            {
                query.Add("dataFile", RequestFormatter.ToStringInvariant(this.DataFile));
            }
            if (this.IsWriteOver.HasValue)
            {
                query.Add("isWriteOver", RequestFormatter.ToStringInvariant(this.IsWriteOver));
            }
            if (this.Folder != null)
            {
                query.Add("folder", RequestFormatter.ToStringInvariant(this.Folder));
            }
            if (this.StorageName != null)
            {
                query.Add("storageName", RequestFormatter.ToStringInvariant(this.StorageName));
            }
            if (this.CheckExcelRestriction.HasValue)
            {
                query.Add("checkExcelRestriction", RequestFormatter.ToStringInvariant(this.CheckExcelRestriction));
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
