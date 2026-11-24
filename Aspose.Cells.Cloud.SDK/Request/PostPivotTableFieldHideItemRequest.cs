// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PostPivotTableFieldHideItemRequest.cs">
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
    /// Request for the PostPivotTableFieldHideItem operation: POST
    /// /v3.0/cells/{name}/worksheets/{sheetName}/pivottables/{pivotTableIndex}/PivotField/Hide.
    /// </summary>
    public class PostPivotTableFieldHideItemRequest : IRequestOption
    {
        /// <summary>
        /// The pivot field index.
        /// </summary>
        public int FieldIndex { get; set; }

        /// <summary>
        /// Whether the specific PivotItem is hidden(true/false).
        /// </summary>
        public bool IsHide { get; set; }

        /// <summary>
        /// The index of the pivot item in the pivot field.
        /// </summary>
        public int ItemIndex { get; set; }

        /// <summary>
        /// The file name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Represents PivotTable field type(Undefined/Row/Column/Page/Data).
        /// </summary>
        public string PivotFieldType { get; set; }

        /// <summary>
        /// The PivotTable index.
        /// </summary>
        public int PivotTableIndex { get; set; }

        /// <summary>
        /// The worksheet name.
        /// </summary>
        public string SheetName { get; set; }

        /// <summary>
        /// The folder where the file is situated.
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// Whether the specific PivotTable calculate(true/false).
        /// </summary>
        public bool? NeedReCalculate { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>Creates a new <see cref="PostPivotTableFieldHideItemRequest" /> with its required parameters.</summary>
        public PostPivotTableFieldHideItemRequest(int fieldIndex, bool isHide, int itemIndex, string name, string pivotFieldType, int pivotTableIndex, string sheetName)
        {
            this.FieldIndex = fieldIndex;
            this.IsHide = isHide;
            this.ItemIndex = itemIndex;
            this.Name = name;
            this.PivotFieldType = pivotFieldType;
            this.PivotTableIndex = pivotTableIndex;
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
            return "POST";
        }

        /// <summary>The request path with every {param} placeholder substituted.</summary>
        public string GetPath()
        {
            var path = "/v3.0/cells/{name}/worksheets/{sheetName}/pivottables/{pivotTableIndex}/PivotField/Hide";
            path = path.Replace("{name}", RequestFormatter.ToPathSegment(this.Name));
            path = path.Replace("{sheetName}", RequestFormatter.ToPathSegment(this.SheetName));
            path = path.Replace("{pivotTableIndex}", RequestFormatter.ToPathSegment(this.PivotTableIndex));
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("pivotFieldType", RequestFormatter.ToStringInvariant(this.PivotFieldType));
            query.Add("fieldIndex", RequestFormatter.ToStringInvariant(this.FieldIndex));
            query.Add("itemIndex", RequestFormatter.ToStringInvariant(this.ItemIndex));
            query.Add("isHide", RequestFormatter.ToStringInvariant(this.IsHide));
            if (this.NeedReCalculate.HasValue)
            {
                query.Add("needReCalculate", RequestFormatter.ToStringInvariant(this.NeedReCalculate));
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
