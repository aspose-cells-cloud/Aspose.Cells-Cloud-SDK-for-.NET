// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DeleteWorksheetDateFilterRequest.cs">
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
    /// Request for the DeleteWorksheetDateFilter operation: DELETE
    /// /v3.0/cells/{name}/worksheets/{sheetName}/autoFilter/dateFilter.
    /// </summary>
    public class DeleteWorksheetDateFilterRequest : IRequestOption
    {
        /// <summary>
        /// Specifies how to group dateTime values.
        /// </summary>
        public string DateTimeGroupingType { get; set; }

        /// <summary>
        /// The integer offset of the field on which you want to base the filter (from the left of the list; the
        /// leftmost field is field 0).
        /// </summary>
        public int FieldIndex { get; set; }

        /// <summary>
        /// The workbook name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The worksheet name.
        /// </summary>
        public string SheetName { get; set; }

        /// <summary>
        /// The day.
        /// </summary>
        public int? Day { get; set; }

        /// <summary>
        /// The folder where the file is situated.
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// The hour.
        /// </summary>
        public int? Hour { get; set; }

        /// <summary>
        /// The minute.
        /// </summary>
        public int? Minute { get; set; }

        /// <summary>
        /// The month.
        /// </summary>
        public int? Month { get; set; }

        /// <summary>
        /// The second.
        /// </summary>
        public int? Second { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>
        /// The year.
        /// </summary>
        public int? Year { get; set; }

        /// <summary>Creates a new <see cref="DeleteWorksheetDateFilterRequest" /> with its required parameters.</summary>
        public DeleteWorksheetDateFilterRequest(string dateTimeGroupingType, int fieldIndex, string name, string sheetName)
        {
            this.DateTimeGroupingType = dateTimeGroupingType;
            this.FieldIndex = fieldIndex;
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
            return "DELETE";
        }

        /// <summary>The request path with every {param} placeholder substituted.</summary>
        public string GetPath()
        {
            var path = "/v3.0/cells/{name}/worksheets/{sheetName}/autoFilter/dateFilter";
            path = path.Replace("{name}", RequestFormatter.ToPathSegment(this.Name));
            path = path.Replace("{sheetName}", RequestFormatter.ToPathSegment(this.SheetName));
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("fieldIndex", RequestFormatter.ToStringInvariant(this.FieldIndex));
            query.Add("dateTimeGroupingType", RequestFormatter.ToStringInvariant(this.DateTimeGroupingType));
            if (this.Year.HasValue)
            {
                query.Add("year", RequestFormatter.ToStringInvariant(this.Year));
            }
            if (this.Month.HasValue)
            {
                query.Add("month", RequestFormatter.ToStringInvariant(this.Month));
            }
            if (this.Day.HasValue)
            {
                query.Add("day", RequestFormatter.ToStringInvariant(this.Day));
            }
            if (this.Hour.HasValue)
            {
                query.Add("hour", RequestFormatter.ToStringInvariant(this.Hour));
            }
            if (this.Minute.HasValue)
            {
                query.Add("minute", RequestFormatter.ToStringInvariant(this.Minute));
            }
            if (this.Second.HasValue)
            {
                query.Add("second", RequestFormatter.ToStringInvariant(this.Second));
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
