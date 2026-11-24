// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="LoadOptions.cs">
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

namespace Aspose.Cells.Cloud.SDK.Model
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Represents the options of loading the file.
    /// </summary>
    public class LoadOptions
    {
        /// <summary>
        /// This class has a public property named "ConvertNumericData" of type string that can be read from and
        /// written to.
        /// </summary>
        [JsonPropertyName("ConvertNumericData")]
        public string? ConvertNumericData { get; set; }

        /// <summary>
        /// Gets and sets the interrupt monitor.
        /// </summary>
        [JsonPropertyName("InterruptMonitor")]
        public string? InterruptMonitor { get; set; }

        /// <summary>
        /// Gets or sets the user interface language of the Workbook version based on CountryCode that has saved
        /// the file.
        /// </summary>
        [JsonPropertyName("LanguageCode")]
        public string? LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets LoadDataOptions.
        /// </summary>
        [JsonPropertyName("LoadDataOptions")]
        public string? LoadDataOptions { get; set; }

        /// <summary>
        /// Gets the load format.
        /// </summary>
        [JsonPropertyName("LoadFormat")]
        public string? LoadFormat { get; set; }

        /// <summary>
        /// Gets or sets OnlyLoadDocumentProperties.
        /// </summary>
        [JsonPropertyName("OnlyLoadDocumentProperties")]
        public string? OnlyLoadDocumentProperties { get; set; }

        /// <summary>
        /// Indicates whether parsing the formula when reading the file.
        /// </summary>
        [JsonPropertyName("ParsingFormulaOnOpen")]
        public string? ParsingFormulaOnOpen { get; set; }

        /// <summary>
        /// Gets and set the password of the workbook.
        /// </summary>
        [JsonPropertyName("Password")]
        public string? Password { get; set; }

        /// <summary>
        /// Gets or sets the system regional settings based on CountryCode at the time the file was loaded.
        /// </summary>
        [JsonPropertyName("Region")]
        public string? Region { get; set; }

        /// <summary>
        /// Sets the default standard font name
        /// </summary>
        [JsonPropertyName("StandardFont")]
        public string? StandardFont { get; set; }

        /// <summary>
        /// Sets the default standard font size.
        /// </summary>
        [JsonPropertyName("StandardFontSize")]
        public double? StandardFontSize { get; set; }

    }
}
