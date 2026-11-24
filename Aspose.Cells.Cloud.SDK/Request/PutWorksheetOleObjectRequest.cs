// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PutWorksheetOleObjectRequest.cs">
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
    /// Request for the PutWorksheetOleObject operation: PUT
    /// /v3.0/cells/{name}/worksheets/{sheetName}/oleobjects.
    /// </summary>
    public class PutWorksheetOleObjectRequest : IRequestOption
    {
        /// <summary>
        /// The file name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The worsheet name.
        /// </summary>
        public string SheetName { get; set; }

        /// <summary>
        /// The folder where the file is situated.
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// Height of oleObject, in unit of pixel
        /// </summary>
        public int? Height { get; set; }

        /// <summary>
        /// Image filename path(full file name).
        /// </summary>
        public string? ImageFile { get; set; }

        /// <summary>
        /// OLE filename path(full file name).
        /// </summary>
        public string? OleFile { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>
        /// Upper left column index
        /// </summary>
        public int? UpperLeftColumn { get; set; }

        /// <summary>
        /// Upper left row index
        /// </summary>
        public int? UpperLeftRow { get; set; }

        /// <summary>
        /// Width of oleObject, in unit of pixel
        /// </summary>
        public int? Width { get; set; }

        /// <summary>Creates a new <see cref="PutWorksheetOleObjectRequest" /> with its required parameters.</summary>
        public PutWorksheetOleObjectRequest(string name, string sheetName)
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
            var path = "/v3.0/cells/{name}/worksheets/{sheetName}/oleobjects";
            path = path.Replace("{name}", RequestFormatter.ToPathSegment(this.Name));
            path = path.Replace("{sheetName}", RequestFormatter.ToPathSegment(this.SheetName));
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            if (this.UpperLeftRow.HasValue)
            {
                query.Add("upperLeftRow", RequestFormatter.ToStringInvariant(this.UpperLeftRow));
            }
            if (this.UpperLeftColumn.HasValue)
            {
                query.Add("upperLeftColumn", RequestFormatter.ToStringInvariant(this.UpperLeftColumn));
            }
            if (this.Height.HasValue)
            {
                query.Add("height", RequestFormatter.ToStringInvariant(this.Height));
            }
            if (this.Width.HasValue)
            {
                query.Add("width", RequestFormatter.ToStringInvariant(this.Width));
            }
            if (this.OleFile != null)
            {
                query.Add("oleFile", RequestFormatter.ToStringInvariant(this.OleFile));
            }
            if (this.ImageFile != null)
            {
                query.Add("imageFile", RequestFormatter.ToStringInvariant(this.ImageFile));
            }
            if (this.Folder != null)
            {
                query.Add("folder", RequestFormatter.ToStringInvariant(this.Folder));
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
