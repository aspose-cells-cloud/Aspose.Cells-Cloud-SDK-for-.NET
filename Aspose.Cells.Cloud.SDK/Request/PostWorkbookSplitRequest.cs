// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PostWorkbookSplitRequest.cs">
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
    /// Request for the PostWorkbookSplit operation: POST /v3.0/cells/{name}/split.
    /// </summary>
    public class PostWorkbookSplitRequest : IRequestOption
    {
        /// <summary>
        /// The file name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The folder where the file is situated.
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// Split format.
        /// </summary>
        public string? Format { get; set; }

        /// <summary>
        /// Start worksheet index.
        /// </summary>
        public int? From { get; set; }

        /// <summary>
        /// Image horizontal resolution.
        /// </summary>
        public int? HorizontalResolution { get; set; }

        /// <summary>
        /// Parameter outFolder.
        /// </summary>
        public string? OutFolder { get; set; }

        /// <summary>
        /// Parameter outStorageName.
        /// </summary>
        public string? OutStorageName { get; set; }

        /// <summary>
        /// rule name : sheetname  newguid
        /// </summary>
        public string? SplitNameRule { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>
        /// End worksheet index.
        /// </summary>
        public int? To { get; set; }

        /// <summary>
        /// Image vertical resolution.
        /// </summary>
        public int? VerticalResolution { get; set; }

        /// <summary>Creates a new <see cref="PostWorkbookSplitRequest" /> with its required parameters.</summary>
        public PostWorkbookSplitRequest(string name)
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
            return "POST";
        }

        /// <summary>The request path with every {param} placeholder substituted.</summary>
        public string GetPath()
        {
            var path = "/v3.0/cells/{name}/split";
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
            if (this.OutFolder != null)
            {
                query.Add("outFolder", RequestFormatter.ToStringInvariant(this.OutFolder));
            }
            if (this.From.HasValue)
            {
                query.Add("from", RequestFormatter.ToStringInvariant(this.From));
            }
            if (this.To.HasValue)
            {
                query.Add("to", RequestFormatter.ToStringInvariant(this.To));
            }
            if (this.HorizontalResolution.HasValue)
            {
                query.Add("horizontalResolution", RequestFormatter.ToStringInvariant(this.HorizontalResolution));
            }
            if (this.VerticalResolution.HasValue)
            {
                query.Add("verticalResolution", RequestFormatter.ToStringInvariant(this.VerticalResolution));
            }
            if (this.SplitNameRule != null)
            {
                query.Add("splitNameRule", RequestFormatter.ToStringInvariant(this.SplitNameRule));
            }
            if (this.Folder != null)
            {
                query.Add("folder", RequestFormatter.ToStringInvariant(this.Folder));
            }
            if (this.StorageName != null)
            {
                query.Add("storageName", RequestFormatter.ToStringInvariant(this.StorageName));
            }
            if (this.OutStorageName != null)
            {
                query.Add("outStorageName", RequestFormatter.ToStringInvariant(this.OutStorageName));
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
