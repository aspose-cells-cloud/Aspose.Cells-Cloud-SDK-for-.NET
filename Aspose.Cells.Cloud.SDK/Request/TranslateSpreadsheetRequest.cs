// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="TranslateSpreadsheetRequest.cs">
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
    /// Request for the TranslateSpreadsheet operation: PUT /v4.0/cells/ai/translate/spreadsheet.
    /// </summary>
    public class TranslateSpreadsheetRequest : IRequestOption
    {
        /// <summary>
        /// Upload spreadsheet file.
        /// </summary>
        public FileParameter Spreadsheet { get; set; }

        /// <summary>
        /// The target language code for translation (e.g., "es", "fr", "de").
        /// </summary>
        public string TargetLanguage { get; set; }

        /// <summary>
        /// Optional. API key for the custom AI service.
        /// </summary>
        public string? CustomApiKey { get; set; }

        /// <summary>
        /// Optional. Full Chat Completions endpoint URL.
        /// </summary>
        public string? CustomEndpoint { get; set; }

        /// <summary>
        /// Optional. Model name to use.
        /// </summary>
        public string? CustomModel { get; set; }

        /// <summary>
        /// The password for opening spreadsheet file.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// Spreadsheet region/language setting (e.g., `en-US`, `fr-FR`). Influences number formatting, date
        /// parsing, and locale‑specific behavior.
        /// </summary>
        public string? Region { get; set; }

        /// <summary>Creates a new <see cref="TranslateSpreadsheetRequest" /> with its required parameters.</summary>
        public TranslateSpreadsheetRequest(FileParameter spreadsheet, string targetLanguage)
        {
            this.Spreadsheet = spreadsheet;
            this.TargetLanguage = targetLanguage;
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
            var path = "/v4.0/cells/ai/translate/spreadsheet";
            return path;
        }

        /// <summary>The query string parameters (wire name to value).</summary>
        public Dictionary<string, string> GetQueryParameters()
        {
            var query = new Dictionary<string, string>();
            query.Add("targetLanguage", RequestFormatter.ToStringInvariant(this.TargetLanguage));
            if (this.CustomEndpoint != null)
            {
                query.Add("customEndpoint", RequestFormatter.ToStringInvariant(this.CustomEndpoint));
            }
            if (this.CustomApiKey != null)
            {
                query.Add("customApiKey", RequestFormatter.ToStringInvariant(this.CustomApiKey));
            }
            if (this.CustomModel != null)
            {
                query.Add("customModel", RequestFormatter.ToStringInvariant(this.CustomModel));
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
