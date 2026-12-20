// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="MoveFileRequest.cs">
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
    /// Request for the MoveFile operation: PUT /v4.0/cells/storage/file/move/{srcPath}.
    /// </summary>
    public class MoveFileRequest : IRequestOption
    {
        /// <summary>
        /// Destination file path e.g. '/dest.ext'
        /// </summary>
        public string DestPath { get; set; }

        /// <summary>
        /// Source file path e.g. '/src.ext'
        /// </summary>
        public string SrcPath { get; set; }

        /// <summary>
        /// Destination storage name
        /// </summary>
        public string? DestStorageName { get; set; }

        /// <summary>
        /// Source storage name
        /// </summary>
        public string? SrcStorageName { get; set; }

        /// <summary>
        /// File version ID to move
        /// </summary>
        public string? VersionId { get; set; }

        /// <summary>Creates a new <see cref="MoveFileRequest" /> with its required parameters.</summary>
        public MoveFileRequest(string destPath, string srcPath)
        {
            this.DestPath = destPath;
            this.SrcPath = srcPath;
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
            var path = "/v4.0/cells/storage/file/move/{srcPath}";
            path = path.Replace("{srcPath}", RequestFormatter.ToPathSegment(this.SrcPath));
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("destPath", RequestFormatter.ToStringInvariant(this.DestPath));
            if (this.SrcStorageName != null)
            {
                query.Add("srcStorageName", RequestFormatter.ToStringInvariant(this.SrcStorageName));
            }
            if (this.DestStorageName != null)
            {
                query.Add("destStorageName", RequestFormatter.ToStringInvariant(this.DestStorageName));
            }
            if (this.VersionId != null)
            {
                query.Add("versionId", RequestFormatter.ToStringInvariant(this.VersionId));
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
