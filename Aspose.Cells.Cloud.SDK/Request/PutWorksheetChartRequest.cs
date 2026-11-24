// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PutWorksheetChartRequest.cs">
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
    /// Request for the PutWorksheetChart operation: PUT /v3.0/cells/{name}/worksheets/{sheetName}/charts.
    /// </summary>
    public class PutWorksheetChartRequest : IRequestOption
    {
        /// <summary>
        /// Chart type, please refer property Type in chart resource.
        /// </summary>
        public string ChartType { get; set; }

        /// <summary>
        /// The file name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The worksheet name.
        /// </summary>
        public string SheetName { get; set; }

        /// <summary>
        /// Specify the values from which to plot the data series.
        /// </summary>
        public string? Area { get; set; }

        /// <summary>
        /// Get or set the range of category axis values. It can be a range of cells (e.g., "D1:E10").
        /// </summary>
        public string? CategoryData { get; set; }

        /// <summary>
        /// Represents the specified chart's data label values display behavior. True to display the values,
        /// False to hide them.
        /// </summary>
        public bool? DataLabels { get; set; }

        /// <summary>
        /// Represents data label position
        /// (Center/InsideBase/InsideEnd/OutsideEnd/Above/Below/Left/Right/BestFit/Moved).
        /// </summary>
        public string? DataLabelsPosition { get; set; }

        /// <summary>
        /// The folder where the file is situated.
        /// </summary>
        public string? Folder { get; set; }

        /// <summary>
        /// Specify whether to auto-update the serial name.
        /// </summary>
        public bool? IsAutoGetSerialName { get; set; }

        /// <summary>
        /// Specify whether to plot the series from a range of cell values by row or by column.
        /// </summary>
        public bool? IsVertical { get; set; }

        /// <summary>
        /// Lower-left column for the new chart.
        /// </summary>
        public int? LowerRightColumn { get; set; }

        /// <summary>
        /// Lower-left row for the new chart.
        /// </summary>
        public int? LowerRightRow { get; set; }

        /// <summary>
        /// The pivot table name.
        /// </summary>
        public string? PivotTableName { get; set; }

        /// <summary>
        /// The source is the data of the pivotTable. If PivotSource is not empty, the chart is a PivotChart.
        /// </summary>
        public string? PivotTableSheet { get; set; }

        /// <summary>
        /// The storage name where the file is situated.
        /// </summary>
        public string? StorageName { get; set; }

        /// <summary>
        /// Specify the chart title name.
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Upper-left column for the new chart.
        /// </summary>
        public int? UpperLeftColumn { get; set; }

        /// <summary>
        /// Upper-left row for the new chart.
        /// </summary>
        public int? UpperLeftRow { get; set; }

        /// <summary>Creates a new <see cref="PutWorksheetChartRequest" /> with its required parameters.</summary>
        public PutWorksheetChartRequest(string chartType, string name, string sheetName)
        {
            this.ChartType = chartType;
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
            var path = "/v3.0/cells/{name}/worksheets/{sheetName}/charts";
            path = path.Replace("{name}", RequestFormatter.ToPathSegment(this.Name));
            path = path.Replace("{sheetName}", RequestFormatter.ToPathSegment(this.SheetName));
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("chartType", RequestFormatter.ToStringInvariant(this.ChartType));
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
            if (this.Area != null)
            {
                query.Add("area", RequestFormatter.ToStringInvariant(this.Area));
            }
            if (this.IsVertical.HasValue)
            {
                query.Add("isVertical", RequestFormatter.ToStringInvariant(this.IsVertical));
            }
            if (this.CategoryData != null)
            {
                query.Add("categoryData", RequestFormatter.ToStringInvariant(this.CategoryData));
            }
            if (this.IsAutoGetSerialName.HasValue)
            {
                query.Add("isAutoGetSerialName", RequestFormatter.ToStringInvariant(this.IsAutoGetSerialName));
            }
            if (this.Title != null)
            {
                query.Add("title", RequestFormatter.ToStringInvariant(this.Title));
            }
            if (this.Folder != null)
            {
                query.Add("folder", RequestFormatter.ToStringInvariant(this.Folder));
            }
            if (this.DataLabels.HasValue)
            {
                query.Add("dataLabels", RequestFormatter.ToStringInvariant(this.DataLabels));
            }
            if (this.DataLabelsPosition != null)
            {
                query.Add("dataLabelsPosition", RequestFormatter.ToStringInvariant(this.DataLabelsPosition));
            }
            if (this.PivotTableSheet != null)
            {
                query.Add("pivotTableSheet", RequestFormatter.ToStringInvariant(this.PivotTableSheet));
            }
            if (this.PivotTableName != null)
            {
                query.Add("pivotTableName", RequestFormatter.ToStringInvariant(this.PivotTableName));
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
