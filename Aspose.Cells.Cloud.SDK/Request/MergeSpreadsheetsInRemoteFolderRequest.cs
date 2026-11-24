// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="MergeSpreadsheetsInRemoteFolderRequest.cs">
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
    /// Request for the MergeSpreadsheetsInRemoteFolder operation: PUT
    /// /v4.0/cells/merge/remote-spreadsheets.
    /// </summary>
    public class MergeSpreadsheetsInRemoteFolderRequest : IRequestOption
    {
        /// <summary>
        /// The folder used to store the merged files.
        /// </summary>
        public string Folder { get; set; }

        /// <summary>
        /// Parameter fileMatchExpression.
        /// </summary>
        public string? FileMatchExpression { get; set; }

        /// <summary>
        /// Use Custom fonts.
        /// </summary>
        public string? FontsLocation { get; set; }

        /// <summary>
        /// Whether to combine all data into a single worksheet.
        /// </summary>
        public bool? MergeInOneSheet { get; set; }

        /// <summary>
        /// The out file format.
        /// </summary>
        public string? OutFormat { get; set; }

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
        /// (Optional) The name of the storage if using custom cloud storage. Use default storage if omitted.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>Creates a new <see cref="MergeSpreadsheetsInRemoteFolderRequest" /> with its required parameters.</summary>
        public MergeSpreadsheetsInRemoteFolderRequest(string folder)
        {
            this.Folder = folder;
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
            var path = "/v4.0/cells/merge/remote-spreadsheets";
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("folder", RequestFormatter.ToStringInvariant(this.Folder));
            if (this.FileMatchExpression != null)
            {
                query.Add("fileMatchExpression", RequestFormatter.ToStringInvariant(this.FileMatchExpression));
            }
            if (this.OutFormat != null)
            {
                query.Add("outFormat", RequestFormatter.ToStringInvariant(this.OutFormat));
            }
            if (this.MergeInOneSheet.HasValue)
            {
                query.Add("mergeInOneSheet", RequestFormatter.ToStringInvariant(this.MergeInOneSheet));
            }
            if (this.StorageName != null)
            {
                query.Add("storageName", RequestFormatter.ToStringInvariant(this.StorageName));
            }
            if (this.OutPath != null)
            {
                query.Add("outPath", RequestFormatter.ToStringInvariant(this.OutPath));
            }
            if (this.OutStorageName != null)
            {
                query.Add("outStorageName", RequestFormatter.ToStringInvariant(this.OutStorageName));
            }
            if (this.FontsLocation != null)
            {
                query.Add("fontsLocation", RequestFormatter.ToStringInvariant(this.FontsLocation));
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
