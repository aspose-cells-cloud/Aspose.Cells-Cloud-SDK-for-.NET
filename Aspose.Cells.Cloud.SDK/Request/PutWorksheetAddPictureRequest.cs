// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PutWorksheetAddPictureRequest.cs">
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
    using Aspose.Cells.Cloud.SDK.Model;

    /// <summary>
    /// Request for the PutWorksheetAddPicture operation: PUT
    /// /v3.0/cells/{name}/worksheets/{sheetName}/pictures.
    /// </summary>
    public class PutWorksheetAddPictureRequest : IRequestOption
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
        /// The image low right column.
        /// </summary>
        public int? LowerRightColumn { get; set; }

        /// <summary>
        /// The image low right row.
        /// </summary>
        public int? LowerRightRow { get; set; }

        /// <summary>
        /// Pictute object
        /// </summary>
        public Picture? Picture { get; set; }

        /// <summary>
        /// The picture path, if not provided the picture data is inspected in the request body.
        /// </summary>
        public string? PicturePath { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>
        /// The image upper left column.
        /// </summary>
        public int? UpperLeftColumn { get; set; }

        /// <summary>
        /// The image upper left row.
        /// </summary>
        public int? UpperLeftRow { get; set; }

        /// <summary>Creates a new <see cref="PutWorksheetAddPictureRequest" /> with its required parameters.</summary>
        public PutWorksheetAddPictureRequest(string name, string sheetName)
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
            var path = "/v3.0/cells/{name}/worksheets/{sheetName}/pictures";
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
            if (this.LowerRightRow.HasValue)
            {
                query.Add("lowerRightRow", RequestFormatter.ToStringInvariant(this.LowerRightRow));
            }
            if (this.LowerRightColumn.HasValue)
            {
                query.Add("lowerRightColumn", RequestFormatter.ToStringInvariant(this.LowerRightColumn));
            }
            if (this.PicturePath != null)
            {
                query.Add("picturePath", RequestFormatter.ToStringInvariant(this.PicturePath));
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
            return this.Picture;
        }

        /// <summary>The multipart form fields ('@'-prefixed keys are file parts), or null when the operation has no form data.</summary>
        public Dictionary<string, object>? GetMultipartForm()
        {
            return null;
        }
    }
}
