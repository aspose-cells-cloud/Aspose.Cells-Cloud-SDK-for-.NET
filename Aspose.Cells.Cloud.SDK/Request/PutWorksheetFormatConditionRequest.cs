// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PutWorksheetFormatConditionRequest.cs">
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
    /// Request for the PutWorksheetFormatCondition operation: PUT
    /// /v3.0/cells/{name}/worksheets/{sheetName}/conditionalFormattings/{index}.
    /// </summary>
    public class PutWorksheetFormatConditionRequest : IRequestOption
    {
        /// <summary>
        /// Adds a conditional formatted cell range.
        /// </summary>
        public string CellArea { get; set; }

        /// <summary>
        /// The value or expression associated with conditional formatting.
        /// </summary>
        public string Formula1 { get; set; }

        /// <summary>
        /// The value or expression associated with conditional formatting.
        /// </summary>
        public string Formula2 { get; set; }

        /// <summary>
        /// Gets the Conditional Formatting element at the specified index.
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// The file name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Represents the operator type of conditional format and data
        /// validation(Between/Equal/GreaterThan/GreaterOrEqual/LessThan/None/NotBetween/NotEqual).
        /// </summary>
        public string OperatorType { get; set; }

        /// <summary>
        /// The worksheet name.
        /// </summary>
        public string SheetName { get; set; }

        /// <summary>
        /// Format condition
        /// type(CellValue/Expression/ColorScale/DataBar/IconSet/Top10/UniqueValues/DuplicateValues/ContainsText/NotContainsText/BeginsWith/EndsWith/ContainsBlanks/NotContainsBlanks/ContainsErrors/NotContainsErrors/TimePeriod/AboveAverage).
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// The folder where the file is situated.
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>Creates a new <see cref="PutWorksheetFormatConditionRequest" /> with its required parameters.</summary>
        public PutWorksheetFormatConditionRequest(string cellArea, string formula1, string formula2, int index, string name, string operatorType, string sheetName, string type)
        {
            this.CellArea = cellArea;
            this.Formula1 = formula1;
            this.Formula2 = formula2;
            this.Index = index;
            this.Name = name;
            this.OperatorType = operatorType;
            this.SheetName = sheetName;
            this.Type = type;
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
            var path = "/v3.0/cells/{name}/worksheets/{sheetName}/conditionalFormattings/{index}";
            path = path.Replace("{name}", RequestFormatter.ToPathSegment(this.Name));
            path = path.Replace("{sheetName}", RequestFormatter.ToPathSegment(this.SheetName));
            path = path.Replace("{index}", RequestFormatter.ToPathSegment(this.Index));
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("cellArea", RequestFormatter.ToStringInvariant(this.CellArea));
            query.Add("type", RequestFormatter.ToStringInvariant(this.Type));
            query.Add("operatorType", RequestFormatter.ToStringInvariant(this.OperatorType));
            query.Add("formula1", RequestFormatter.ToStringInvariant(this.Formula1));
            query.Add("formula2", RequestFormatter.ToStringInvariant(this.Formula2));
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
