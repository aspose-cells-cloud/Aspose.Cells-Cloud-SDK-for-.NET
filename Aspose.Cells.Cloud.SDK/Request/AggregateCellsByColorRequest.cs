// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="AggregateCellsByColorRequest.cs">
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
    /// Request for the AggregateCellsByColor operation: PUT /v4.0/cells/calculate/aggregate/color.
    /// </summary>
    public class AggregateCellsByColorRequest : IRequestOption
    {
        /// <summary>
        /// Upload spreadsheet file.
        /// </summary>
        public FileParameter Spreadsheet { get; set; }

        /// <summary>
        /// Indicates the content to sum and count based on background color and/or font color.
        /// </summary>
        public string? ColorPosition { get; set; }

        /// <summary>
        /// Specify calculation operation methods, including Sum, Count, Average, Min, and Max.
        /// </summary>
        public string? Operation { get; set; }

        /// <summary>
        /// The password for opening spreadsheet file.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// Specified range.
        /// </summary>
        public string? Range { get; set; }

        /// <summary>
        /// Spreadsheet region/language setting (e.g., `en-US`, `fr-FR`). Influences number formatting, date
        /// parsing, and locale‑specific behavior.
        /// </summary>
        public string? Region { get; set; }

        /// <summary>
        /// Specified worksheet.
        /// </summary>
        public string? Worksheet { get; set; }

        /// <summary>Creates a new <see cref="AggregateCellsByColorRequest" /> with its required parameters.</summary>
        public AggregateCellsByColorRequest(FileParameter spreadsheet)
        {
            this.Spreadsheet = spreadsheet;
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
            var path = "/v4.0/cells/calculate/aggregate/color";
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            if (this.Worksheet != null)
            {
                query.Add("worksheet", RequestFormatter.ToStringInvariant(this.Worksheet));
            }
            if (this.Range != null)
            {
                query.Add("range", RequestFormatter.ToStringInvariant(this.Range));
            }
            if (this.Operation != null)
            {
                query.Add("operation", RequestFormatter.ToStringInvariant(this.Operation));
            }
            if (this.ColorPosition != null)
            {
                query.Add("colorPosition", RequestFormatter.ToStringInvariant(this.ColorPosition));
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
                ["Content-Type"] = "multipart/form-data",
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
            var form = new Dictionary<string, object>();
            if (this.Spreadsheet != null)
            {
                form.Add("@Spreadsheet", this.Spreadsheet);
            }
            return form;
        }
    }
}
