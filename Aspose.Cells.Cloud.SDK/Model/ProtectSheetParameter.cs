// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ProtectSheetParameter.cs">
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
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Class Summary: The features discussed include natural language processing, image recognition, data
    /// visualization, clustering, regression, classification, and recommendation systems.
    /// </summary>
    public class ProtectSheetParameter
    {
        /// <summary>
        /// Property Summary: Defines a public string property for the ProtectionType.
        /// </summary>
        [JsonPropertyName("ProtectionType")]
        public string? ProtectionType { get; set; }

        /// <summary>
        /// Gets or sets Password.
        /// </summary>
        [JsonPropertyName("Password")]
        public string? Password { get; set; }

        /// <summary>
        /// Gets or sets AllowEditArea.
        /// </summary>
        [JsonPropertyName("AllowEditArea")]
        public List<string>? AllowEditArea { get; set; }

        /// <summary>
        /// Gets or sets AllowDeletingColumn.
        /// </summary>
        [JsonPropertyName("AllowDeletingColumn")]
        public string? AllowDeletingColumn { get; set; }

        /// <summary>
        /// Gets or sets AllowDeletingRow.
        /// </summary>
        [JsonPropertyName("AllowDeletingRow")]
        public string? AllowDeletingRow { get; set; }

        /// <summary>
        /// Gets or sets AllowFiltering.
        /// </summary>
        [JsonPropertyName("AllowFiltering")]
        public string? AllowFiltering { get; set; }

        /// <summary>
        /// Gets or sets AllowFormattingCell.
        /// </summary>
        [JsonPropertyName("AllowFormattingCell")]
        public string? AllowFormattingCell { get; set; }

        /// <summary>
        /// Gets or sets AllowFormattingColumn.
        /// </summary>
        [JsonPropertyName("AllowFormattingColumn")]
        public string? AllowFormattingColumn { get; set; }

        /// <summary>
        /// Gets or sets AllowFormattingRow.
        /// </summary>
        [JsonPropertyName("AllowFormattingRow")]
        public string? AllowFormattingRow { get; set; }

        /// <summary>
        /// Gets or sets AllowInsertingColumn.
        /// </summary>
        [JsonPropertyName("AllowInsertingColumn")]
        public string? AllowInsertingColumn { get; set; }

        /// <summary>
        /// Gets or sets AllowInsertingHyperlink.
        /// </summary>
        [JsonPropertyName("AllowInsertingHyperlink")]
        public string? AllowInsertingHyperlink { get; set; }

        /// <summary>
        /// Gets or sets AllowInsertingRow.
        /// </summary>
        [JsonPropertyName("AllowInsertingRow")]
        public string? AllowInsertingRow { get; set; }

        /// <summary>
        /// Gets or sets AllowSelectingLockedCell.
        /// </summary>
        [JsonPropertyName("AllowSelectingLockedCell")]
        public string? AllowSelectingLockedCell { get; set; }

        /// <summary>
        /// Gets or sets AllowSelectingUnlockedCell.
        /// </summary>
        [JsonPropertyName("AllowSelectingUnlockedCell")]
        public string? AllowSelectingUnlockedCell { get; set; }

        /// <summary>
        /// Gets or sets AllowSorting.
        /// </summary>
        [JsonPropertyName("AllowSorting")]
        public string? AllowSorting { get; set; }

        /// <summary>
        /// Gets or sets AllowUsingPivotTable.
        /// </summary>
        [JsonPropertyName("AllowUsingPivotTable")]
        public string? AllowUsingPivotTable { get; set; }

    }
}
