// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PutWorksheetListObjectRequest.cs">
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
    /// Request for the PutWorksheetListObject operation: PUT
    /// /v3.0/cells/{name}/worksheets/{sheetName}/listobjects.
    /// </summary>
    public class PutWorksheetListObjectRequest : IRequestOption
    {
        /// <summary>
        /// The file name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The worksheet name.
        /// </summary>
        public string SheetName { get; set; }

        /// <summary>
        /// Indicate whether display name.
        /// </summary>
        public string? DisplayName { get; set; }

        /// <summary>
        /// The start column of the list range.
        /// </summary>
        public int? EndColumn { get; set; }

        /// <summary>
        /// The start row of the list range.
        /// </summary>
        public int? EndRow { get; set; }

        /// <summary>
        /// The folder where the file is situated.
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// Indicate whether the range has headers.
        /// </summary>
        public bool? HasHeaders { get; set; }

        /// <summary>
        /// Indicate whether show totals.
        /// </summary>
        public bool? ShowTotals { get; set; }

        /// <summary>
        /// The start column of the list range.
        /// </summary>
        public int? StartColumn { get; set; }

        /// <summary>
        /// The start row of the list range.
        /// </summary>
        public int? StartRow { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>Creates a new <see cref="PutWorksheetListObjectRequest" /> with its required parameters.</summary>
        public PutWorksheetListObjectRequest(string name, string sheetName)
        {
            this.Name = name;
            this.SheetName = sheetName;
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
            var path = "/v3.0/cells/{name}/worksheets/{sheetName}/listobjects";
            path = path.Replace("{name}", RequestFormatter.ToPathSegment(this.Name));
            path = path.Replace("{sheetName}", RequestFormatter.ToPathSegment(this.SheetName));
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            if (this.StartRow.HasValue)
            {
                query.Add("startRow", RequestFormatter.ToStringInvariant(this.StartRow));
            }
            if (this.StartColumn.HasValue)
            {
                query.Add("startColumn", RequestFormatter.ToStringInvariant(this.StartColumn));
            }
            if (this.EndRow.HasValue)
            {
                query.Add("endRow", RequestFormatter.ToStringInvariant(this.EndRow));
            }
            if (this.EndColumn.HasValue)
            {
                query.Add("endColumn", RequestFormatter.ToStringInvariant(this.EndColumn));
            }
            if (this.Folder != null)
            {
                query.Add("folder", RequestFormatter.ToStringInvariant(this.Folder));
            }
            if (this.HasHeaders.HasValue)
            {
                query.Add("hasHeaders", RequestFormatter.ToStringInvariant(this.HasHeaders));
            }
            if (this.DisplayName != null)
            {
                query.Add("displayName", RequestFormatter.ToStringInvariant(this.DisplayName));
            }
            if (this.ShowTotals.HasValue)
            {
                query.Add("showTotals", RequestFormatter.ToStringInvariant(this.ShowTotals));
            }
            if (this.StorageName != null)
            {
                query.Add("storageName", RequestFormatter.ToStringInvariant(this.StorageName));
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
