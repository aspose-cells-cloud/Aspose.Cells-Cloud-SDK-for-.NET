// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PostWorkbookSaveAsRequest.cs">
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
    /// Request for the PostWorkbookSaveAs operation: POST /v3.0/cells/{name}/SaveAs.
    /// </summary>
    public class PostWorkbookSaveAsRequest : IRequestOption
    {
        /// <summary>
        /// The workbook name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// newfilename to save the result.The `newfilename` should encompass both the filename and extension.
        /// </summary>
        public string Newfilename { get; set; }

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
        /// Indicates if Autofit columns in workbook.
        /// </summary>
        public bool? IsAutoFitColumns { get; set; }

        /// <summary>
        /// Indicates if Autofit rows in workbook.
        /// </summary>
        public bool? IsAutoFitRows { get; set; }

        /// <summary>
        /// Parameter onePagePerSheet.
        /// </summary>
        public bool? OnePagePerSheet { get; set; }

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
        /// The regional settings for workbook.
        /// </summary>
        public string? Region { get; set; }

        /// <summary>
        /// Parameter saveOptions.
        /// </summary>
        public SaveOptions? SaveOptions { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>Creates a new <see cref="PostWorkbookSaveAsRequest" /> with its required parameters.</summary>
        public PostWorkbookSaveAsRequest(string name, string newfilename)
        {
            this.Name = name;
            this.Newfilename = newfilename;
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
            var path = "/v3.0/cells/{name}/SaveAs";
            path = path.Replace("{name}", RequestFormatter.ToPathSegment(this.Name));
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("newfilename", RequestFormatter.ToStringInvariant(this.Newfilename));
            if (this.IsAutoFitRows.HasValue)
            {
                query.Add("isAutoFitRows", RequestFormatter.ToStringInvariant(this.IsAutoFitRows));
            }
            if (this.IsAutoFitColumns.HasValue)
            {
                query.Add("isAutoFitColumns", RequestFormatter.ToStringInvariant(this.IsAutoFitColumns));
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
            return this.SaveOptions;
        }

        /// <summary>The multipart form fields ('@'-prefixed keys are file parts), or null when the operation has no form data.</summary>
        public Dictionary<string, object>? GetMultipartForm()
        {
            return null;
        }
    }
}
