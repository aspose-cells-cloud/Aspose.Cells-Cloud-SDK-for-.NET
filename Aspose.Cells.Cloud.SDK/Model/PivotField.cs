// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PivotField.cs">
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
    ///            Represents a field in a PivotTable report.
    /// </summary>
    public class PivotField
    {
        /// <summary>
        /// Represent the number of top or bottom items            that are automatically shown in the specified
        /// PivotTable field.
        /// </summary>
        [JsonPropertyName("AutoShowCount")]
        public int? AutoShowCount { get; set; }

        /// <summary>
        /// Gets or sets AutoShowField.
        /// </summary>
        [JsonPropertyName("AutoShowField")]
        public int? AutoShowField { get; set; }

        /// <summary>
        /// Gets or sets AutoSortField.
        /// </summary>
        [JsonPropertyName("AutoSortField")]
        public int? AutoSortField { get; set; }

        /// <summary>
        /// Gets or sets BaseField.
        /// </summary>
        [JsonPropertyName("BaseField")]
        public int? BaseField { get; set; }

        /// <summary>
        /// Gets or sets BaseIndex.
        /// </summary>
        [JsonPropertyName("BaseIndex")]
        public int? BaseIndex { get; set; }

        /// <summary>
        /// Gets or sets BaseItem.
        /// </summary>
        [JsonPropertyName("BaseItem")]
        public int? BaseItem { get; set; }

        /// <summary>
        /// Gets or sets BaseItemPosition.
        /// </summary>
        [JsonPropertyName("BaseItemPosition")]
        public string? BaseItemPosition { get; set; }

        /// <summary>
        /// Gets or sets CurrentPageItem.
        /// </summary>
        [JsonPropertyName("CurrentPageItem")]
        public int? CurrentPageItem { get; set; }

        /// <summary>
        /// Gets or sets DataDisplayFormat.
        /// </summary>
        [JsonPropertyName("DataDisplayFormat")]
        public string? DataDisplayFormat { get; set; }

        /// <summary>
        /// Gets or sets DisplayName.
        /// </summary>
        [JsonPropertyName("DisplayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Gets or sets DragToColumn.
        /// </summary>
        [JsonPropertyName("DragToColumn")]
        public bool? DragToColumn { get; set; }

        /// <summary>
        /// Gets or sets DragToData.
        /// </summary>
        [JsonPropertyName("DragToData")]
        public bool? DragToData { get; set; }

        /// <summary>
        /// Gets or sets DragToHide.
        /// </summary>
        [JsonPropertyName("DragToHide")]
        public bool? DragToHide { get; set; }

        /// <summary>
        /// Gets or sets DragToPage.
        /// </summary>
        [JsonPropertyName("DragToPage")]
        public bool? DragToPage { get; set; }

        /// <summary>
        /// Gets or sets DragToRow.
        /// </summary>
        [JsonPropertyName("DragToRow")]
        public bool? DragToRow { get; set; }

        /// <summary>
        /// Gets or sets Function.
        /// </summary>
        [JsonPropertyName("Function")]
        public string? Function { get; set; }

        /// <summary>
        /// Gets or sets InsertBlankRow.
        /// </summary>
        [JsonPropertyName("InsertBlankRow")]
        public bool? InsertBlankRow { get; set; }

        /// <summary>
        /// Gets or sets IsAscendShow.
        /// </summary>
        [JsonPropertyName("IsAscendShow")]
        public bool? IsAscendShow { get; set; }

        /// <summary>
        /// Gets or sets IsAscendSort.
        /// </summary>
        [JsonPropertyName("IsAscendSort")]
        public bool? IsAscendSort { get; set; }

        /// <summary>
        /// Gets or sets IsAutoShow.
        /// </summary>
        [JsonPropertyName("IsAutoShow")]
        public bool? IsAutoShow { get; set; }

        /// <summary>
        /// Gets or sets IsAutoSort.
        /// </summary>
        [JsonPropertyName("IsAutoSort")]
        public bool? IsAutoSort { get; set; }

        /// <summary>
        /// Gets or sets IsAutoSubtotals.
        /// </summary>
        [JsonPropertyName("IsAutoSubtotals")]
        public bool? IsAutoSubtotals { get; set; }

        /// <summary>
        /// Gets or sets IsCalculatedField.
        /// </summary>
        [JsonPropertyName("IsCalculatedField")]
        public bool? IsCalculatedField { get; set; }

        /// <summary>
        /// Gets or sets IsIncludeNewItemsInFilter.
        /// </summary>
        [JsonPropertyName("IsIncludeNewItemsInFilter")]
        public bool? IsIncludeNewItemsInFilter { get; set; }

        /// <summary>
        /// Gets or sets IsInsertPageBreaksBetweenItems.
        /// </summary>
        [JsonPropertyName("IsInsertPageBreaksBetweenItems")]
        public bool? IsInsertPageBreaksBetweenItems { get; set; }

        /// <summary>
        /// Gets or sets IsMultipleItemSelectionAllowed.
        /// </summary>
        [JsonPropertyName("IsMultipleItemSelectionAllowed")]
        public bool? IsMultipleItemSelectionAllowed { get; set; }

        /// <summary>
        /// Gets or sets IsRepeatItemLabels.
        /// </summary>
        [JsonPropertyName("IsRepeatItemLabels")]
        public bool? IsRepeatItemLabels { get; set; }

        /// <summary>
        /// Gets or sets ItemCount.
        /// </summary>
        [JsonPropertyName("ItemCount")]
        public int? ItemCount { get; set; }

        /// <summary>
        /// Gets or sets Items.
        /// </summary>
        [JsonPropertyName("Items")]
        public List<string>? Items { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets Number.
        /// </summary>
        [JsonPropertyName("Number")]
        public int? Number { get; set; }

        /// <summary>
        /// Gets or sets NumberFormat.
        /// </summary>
        [JsonPropertyName("NumberFormat")]
        public string? NumberFormat { get; set; }

        /// <summary>
        /// Gets or sets OriginalItems.
        /// </summary>
        [JsonPropertyName("OriginalItems")]
        public List<string>? OriginalItems { get; set; }

        /// <summary>
        /// Gets or sets PivotItems.
        /// </summary>
        [JsonPropertyName("PivotItems")]
        public List<PivotItem>? PivotItems { get; set; }

        /// <summary>
        /// Gets or sets Position.
        /// </summary>
        [JsonPropertyName("Position")]
        public int? Position { get; set; }

        /// <summary>
        /// Gets or sets ShowAllItems.
        /// </summary>
        [JsonPropertyName("ShowAllItems")]
        public bool? ShowAllItems { get; set; }

        /// <summary>
        /// Gets or sets ShowCompact.
        /// </summary>
        [JsonPropertyName("ShowCompact")]
        public bool? ShowCompact { get; set; }

        /// <summary>
        /// Gets or sets ShowInOutlineForm.
        /// </summary>
        [JsonPropertyName("ShowInOutlineForm")]
        public bool? ShowInOutlineForm { get; set; }

        /// <summary>
        /// Gets or sets ShowSubtotalAtTop.
        /// </summary>
        [JsonPropertyName("ShowSubtotalAtTop")]
        public bool? ShowSubtotalAtTop { get; set; }

    }
}
