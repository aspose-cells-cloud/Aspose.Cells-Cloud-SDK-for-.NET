// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="TrimCharacterRequest.cs">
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
    /// Request for the TrimCharacter operation: PUT /v4.0/cells/content/trim.
    /// </summary>
    public class TrimCharacterRequest : IRequestOption
    {
        /// <summary>
        /// Upload spreadsheet file.
        /// </summary>
        public FileParameter Spreadsheet { get; set; }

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
        /// Specify the worksheet range of spreadsheet.
        /// </summary>
        public string? Range { get; set; }

        /// <summary>
        /// Spreadsheet region/language setting (e.g., `en-US`, `fr-FR`). Influences number formatting, date
        /// parsing, and locale‑specific behavior.
        /// </summary>
        public string? Region { get; set; }

        /// <summary>
        /// Remove all line breaks.
        /// </summary>
        public bool? RemoveAllLineBreaks { get; set; }

        /// <summary>
        /// Remove extra line breaks.
        /// </summary>
        public bool? RemoveExtraLineBreaks { get; set; }

        /// <summary>
        /// Specify the trim content.
        /// </summary>
        public string? TrimContent { get; set; }

        /// <summary>
        /// Specify to trim content from the beginning.
        /// </summary>
        public bool? TrimLeading { get; set; }

        /// <summary>
        /// Remove non-breaking spaces.
        /// </summary>
        public bool? TrimNonBreakingSpaces { get; set; }

        /// <summary>
        /// Remove excess spaces between words within a cell.
        /// </summary>
        public bool? TrimSpaceBetweenWordTo1 { get; set; }

        /// <summary>
        /// Specify to trim content from the end.
        /// </summary>
        public bool? TrimTrailing { get; set; }

        /// <summary>
        /// Specify the worksheet of spreadsheet.
        /// </summary>
        public string? Worksheet { get; set; }

        /// <summary>Creates a new <see cref="TrimCharacterRequest" /> with its required parameters.</summary>
        public TrimCharacterRequest(FileParameter spreadsheet)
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
            var path = "/v4.0/cells/content/trim";
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            if (this.TrimContent != null)
            {
                query.Add("trimContent", RequestFormatter.ToStringInvariant(this.TrimContent));
            }
            if (this.TrimLeading.HasValue)
            {
                query.Add("trimLeading", RequestFormatter.ToStringInvariant(this.TrimLeading));
            }
            if (this.TrimTrailing.HasValue)
            {
                query.Add("trimTrailing", RequestFormatter.ToStringInvariant(this.TrimTrailing));
            }
            if (this.TrimSpaceBetweenWordTo1.HasValue)
            {
                query.Add("trimSpaceBetweenWordTo1", RequestFormatter.ToStringInvariant(this.TrimSpaceBetweenWordTo1));
            }
            if (this.TrimNonBreakingSpaces.HasValue)
            {
                query.Add("trimNonBreakingSpaces", RequestFormatter.ToStringInvariant(this.TrimNonBreakingSpaces));
            }
            if (this.RemoveExtraLineBreaks.HasValue)
            {
                query.Add("removeExtraLineBreaks", RequestFormatter.ToStringInvariant(this.RemoveExtraLineBreaks));
            }
            if (this.RemoveAllLineBreaks.HasValue)
            {
                query.Add("removeAllLineBreaks", RequestFormatter.ToStringInvariant(this.RemoveAllLineBreaks));
            }
            if (this.Worksheet != null)
            {
                query.Add("worksheet", RequestFormatter.ToStringInvariant(this.Worksheet));
            }
            if (this.Range != null)
            {
                query.Add("range", RequestFormatter.ToStringInvariant(this.Range));
            }
            if (this.OutPath != null)
            {
                query.Add("outPath", RequestFormatter.ToStringInvariant(this.OutPath));
            }
            if (this.OutStorageName != null)
            {
                query.Add("outStorageName", RequestFormatter.ToStringInvariant(this.OutStorageName));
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
