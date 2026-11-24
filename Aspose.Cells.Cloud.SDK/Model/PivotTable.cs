// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="PivotTable.cs">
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
    /// Summary description for PivotTable.
    /// </summary>
    public class PivotTable : LinkElement
    {
        /// <summary>
        /// Gets the description of the alt text
        /// </summary>
        [JsonPropertyName("AltTextDescription")]
        public string? AltTextDescription { get; set; }

        /// <summary>
        /// Gets or sets AltTextTitle.
        /// </summary>
        [JsonPropertyName("AltTextTitle")]
        public string? AltTextTitle { get; set; }

        /// <summary>
        /// Gets or sets AutoFormatType.
        /// </summary>
        [JsonPropertyName("AutoFormatType")]
        public string? AutoFormatType { get; set; }

        /// <summary>
        /// Gets or sets BaseFields.
        /// </summary>
        [JsonPropertyName("BaseFields")]
        public List<PivotField>? BaseFields { get; set; }

        /// <summary>
        /// Gets or sets ColumnFields.
        /// </summary>
        [JsonPropertyName("ColumnFields")]
        public List<PivotField>? ColumnFields { get; set; }

        /// <summary>
        /// Gets or sets ColumnGrand.
        /// </summary>
        [JsonPropertyName("ColumnGrand")]
        public bool? ColumnGrand { get; set; }

        /// <summary>
        /// Gets or sets ColumnHeaderCaption.
        /// </summary>
        [JsonPropertyName("ColumnHeaderCaption")]
        public string? ColumnHeaderCaption { get; set; }

        /// <summary>
        /// Gets or sets ColumnRange.
        /// </summary>
        [JsonPropertyName("ColumnRange")]
        public CellArea? ColumnRange { get; set; }

        /// <summary>
        /// Gets or sets CustomListSort.
        /// </summary>
        [JsonPropertyName("CustomListSort")]
        public bool? CustomListSort { get; set; }

        /// <summary>
        /// Gets or sets DataBodyRange.
        /// </summary>
        [JsonPropertyName("DataBodyRange")]
        public CellArea? DataBodyRange { get; set; }

        /// <summary>
        /// Gets or sets DataField.
        /// </summary>
        [JsonPropertyName("DataField")]
        public PivotField? DataField { get; set; }

        /// <summary>
        /// Gets or sets DataFields.
        /// </summary>
        [JsonPropertyName("DataFields")]
        public List<PivotField>? DataFields { get; set; }

        /// <summary>
        /// Gets or sets DataSource.
        /// </summary>
        [JsonPropertyName("DataSource")]
        public List<string>? DataSource { get; set; }

        /// <summary>
        /// Gets or sets DisplayErrorString.
        /// </summary>
        [JsonPropertyName("DisplayErrorString")]
        public bool? DisplayErrorString { get; set; }

        /// <summary>
        /// Gets or sets DisplayImmediateItems.
        /// </summary>
        [JsonPropertyName("DisplayImmediateItems")]
        public bool? DisplayImmediateItems { get; set; }

        /// <summary>
        /// Gets or sets DisplayNullString.
        /// </summary>
        [JsonPropertyName("DisplayNullString")]
        public bool? DisplayNullString { get; set; }

        /// <summary>
        /// Gets or sets EnableDataValueEditing.
        /// </summary>
        [JsonPropertyName("EnableDataValueEditing")]
        public bool? EnableDataValueEditing { get; set; }

        /// <summary>
        /// Gets or sets EnableDrilldown.
        /// </summary>
        [JsonPropertyName("EnableDrilldown")]
        public bool? EnableDrilldown { get; set; }

        /// <summary>
        /// Gets or sets EnableFieldDialog.
        /// </summary>
        [JsonPropertyName("EnableFieldDialog")]
        public bool? EnableFieldDialog { get; set; }

        /// <summary>
        /// Gets or sets EnableFieldList.
        /// </summary>
        [JsonPropertyName("EnableFieldList")]
        public bool? EnableFieldList { get; set; }

        /// <summary>
        /// Gets or sets EnableWizard.
        /// </summary>
        [JsonPropertyName("EnableWizard")]
        public bool? EnableWizard { get; set; }

        /// <summary>
        /// Gets or sets ErrorString.
        /// </summary>
        [JsonPropertyName("ErrorString")]
        public string? ErrorString { get; set; }

        /// <summary>
        /// Gets or sets FieldListSortAscending.
        /// </summary>
        [JsonPropertyName("FieldListSortAscending")]
        public bool? FieldListSortAscending { get; set; }

        /// <summary>
        /// Gets or sets GrandTotalName.
        /// </summary>
        [JsonPropertyName("GrandTotalName")]
        public string? GrandTotalName { get; set; }

        /// <summary>
        /// Gets or sets HasBlankRows.
        /// </summary>
        [JsonPropertyName("HasBlankRows")]
        public bool? HasBlankRows { get; set; }

        /// <summary>
        /// Gets or sets Indent.
        /// </summary>
        [JsonPropertyName("Indent")]
        public int? Indent { get; set; }

        /// <summary>
        /// Gets or sets IsAutoFormat.
        /// </summary>
        [JsonPropertyName("IsAutoFormat")]
        public bool? IsAutoFormat { get; set; }

        /// <summary>
        /// Gets or sets IsGridDropZones.
        /// </summary>
        [JsonPropertyName("IsGridDropZones")]
        public bool? IsGridDropZones { get; set; }

        /// <summary>
        /// Gets or sets IsMultipleFieldFilters.
        /// </summary>
        [JsonPropertyName("IsMultipleFieldFilters")]
        public bool? IsMultipleFieldFilters { get; set; }

        /// <summary>
        /// Gets or sets IsSelected.
        /// </summary>
        [JsonPropertyName("IsSelected")]
        public bool? IsSelected { get; set; }

        /// <summary>
        /// Gets or sets ItemPrintTitles.
        /// </summary>
        [JsonPropertyName("ItemPrintTitles")]
        public bool? ItemPrintTitles { get; set; }

        /// <summary>
        /// Gets or sets ManualUpdate.
        /// </summary>
        [JsonPropertyName("ManualUpdate")]
        public bool? ManualUpdate { get; set; }

        /// <summary>
        /// Gets or sets MergeLabels.
        /// </summary>
        [JsonPropertyName("MergeLabels")]
        public bool? MergeLabels { get; set; }

        /// <summary>
        /// Gets or sets MissingItemsLimit.
        /// </summary>
        [JsonPropertyName("MissingItemsLimit")]
        public string? MissingItemsLimit { get; set; }

        /// <summary>
        /// Represents pivot table name.
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets NullString.
        /// </summary>
        [JsonPropertyName("NullString")]
        public string? NullString { get; set; }

        /// <summary>
        /// Gets or sets PageFieldOrder.
        /// </summary>
        [JsonPropertyName("PageFieldOrder")]
        public string? PageFieldOrder { get; set; }

        /// <summary>
        /// Gets or sets PageFields.
        /// </summary>
        [JsonPropertyName("PageFields")]
        public List<PivotField>? PageFields { get; set; }

        /// <summary>
        /// Gets or sets PageFieldWrapCount.
        /// </summary>
        [JsonPropertyName("PageFieldWrapCount")]
        public int? PageFieldWrapCount { get; set; }

        /// <summary>
        /// Gets or sets PivotFilters.
        /// </summary>
        [JsonPropertyName("PivotFilters")]
        public List<PivotFilter>? PivotFilters { get; set; }

        /// <summary>
        /// Gets or sets PivotTableStyleName.
        /// </summary>
        [JsonPropertyName("PivotTableStyleName")]
        public string? PivotTableStyleName { get; set; }

        /// <summary>
        /// Gets or sets PivotTableStyleType.
        /// </summary>
        [JsonPropertyName("PivotTableStyleType")]
        public string? PivotTableStyleType { get; set; }

        /// <summary>
        /// Gets or sets PreserveFormatting.
        /// </summary>
        [JsonPropertyName("PreserveFormatting")]
        public bool? PreserveFormatting { get; set; }

        /// <summary>
        /// Gets or sets PrintDrill.
        /// </summary>
        [JsonPropertyName("PrintDrill")]
        public bool? PrintDrill { get; set; }

        /// <summary>
        /// Gets or sets PrintTitles.
        /// </summary>
        [JsonPropertyName("PrintTitles")]
        public bool? PrintTitles { get; set; }

        /// <summary>
        /// Gets or sets RefreshDataFlag.
        /// </summary>
        [JsonPropertyName("RefreshDataFlag")]
        public bool? RefreshDataFlag { get; set; }

        /// <summary>
        /// Gets or sets RefreshDataOnOpeningFile.
        /// </summary>
        [JsonPropertyName("RefreshDataOnOpeningFile")]
        public bool? RefreshDataOnOpeningFile { get; set; }

        /// <summary>
        /// Gets or sets RowFields.
        /// </summary>
        [JsonPropertyName("RowFields")]
        public List<PivotField>? RowFields { get; set; }

        /// <summary>
        /// Gets or sets RowGrand.
        /// </summary>
        [JsonPropertyName("RowGrand")]
        public bool? RowGrand { get; set; }

        /// <summary>
        /// Gets or sets RowHeaderCaption.
        /// </summary>
        [JsonPropertyName("RowHeaderCaption")]
        public string? RowHeaderCaption { get; set; }

        /// <summary>
        /// Gets or sets RowRange.
        /// </summary>
        [JsonPropertyName("RowRange")]
        public CellArea? RowRange { get; set; }

        /// <summary>
        /// Gets or sets SaveData.
        /// </summary>
        [JsonPropertyName("SaveData")]
        public bool? SaveData { get; set; }

        /// <summary>
        /// Gets or sets ShowDataTips.
        /// </summary>
        [JsonPropertyName("ShowDataTips")]
        public bool? ShowDataTips { get; set; }

        /// <summary>
        /// Gets or sets ShowDrill.
        /// </summary>
        [JsonPropertyName("ShowDrill")]
        public bool? ShowDrill { get; set; }

        /// <summary>
        /// Gets or sets ShowEmptyCol.
        /// </summary>
        [JsonPropertyName("ShowEmptyCol")]
        public bool? ShowEmptyCol { get; set; }

        /// <summary>
        /// Gets or sets ShowEmptyRow.
        /// </summary>
        [JsonPropertyName("ShowEmptyRow")]
        public bool? ShowEmptyRow { get; set; }

        /// <summary>
        /// Gets or sets ShowMemberPropertyTips.
        /// </summary>
        [JsonPropertyName("ShowMemberPropertyTips")]
        public bool? ShowMemberPropertyTips { get; set; }

        /// <summary>
        /// Gets or sets ShowPivotStyleColumnHeader.
        /// </summary>
        [JsonPropertyName("ShowPivotStyleColumnHeader")]
        public bool? ShowPivotStyleColumnHeader { get; set; }

        /// <summary>
        /// Gets or sets ShowPivotStyleColumnStripes.
        /// </summary>
        [JsonPropertyName("ShowPivotStyleColumnStripes")]
        public bool? ShowPivotStyleColumnStripes { get; set; }

        /// <summary>
        /// Gets or sets ShowPivotStyleLastColumn.
        /// </summary>
        [JsonPropertyName("ShowPivotStyleLastColumn")]
        public bool? ShowPivotStyleLastColumn { get; set; }

        /// <summary>
        /// Gets or sets ShowPivotStyleRowHeader.
        /// </summary>
        [JsonPropertyName("ShowPivotStyleRowHeader")]
        public bool? ShowPivotStyleRowHeader { get; set; }

        /// <summary>
        /// Gets or sets ShowPivotStyleRowStripes.
        /// </summary>
        [JsonPropertyName("ShowPivotStyleRowStripes")]
        public bool? ShowPivotStyleRowStripes { get; set; }

        /// <summary>
        /// Gets or sets ShowRowHeaderCaption.
        /// </summary>
        [JsonPropertyName("ShowRowHeaderCaption")]
        public bool? ShowRowHeaderCaption { get; set; }

        /// <summary>
        /// Gets or sets ShowValuesRow.
        /// </summary>
        [JsonPropertyName("ShowValuesRow")]
        public bool? ShowValuesRow { get; set; }

        /// <summary>
        /// Gets or sets SubtotalHiddenPageItems.
        /// </summary>
        [JsonPropertyName("SubtotalHiddenPageItems")]
        public bool? SubtotalHiddenPageItems { get; set; }

        /// <summary>
        /// Gets or sets TableRange1.
        /// </summary>
        [JsonPropertyName("TableRange1")]
        public CellArea? TableRange1 { get; set; }

        /// <summary>
        /// Gets or sets TableRange2.
        /// </summary>
        [JsonPropertyName("TableRange2")]
        public CellArea? TableRange2 { get; set; }

        /// <summary>
        /// Gets or sets Tag.
        /// </summary>
        [JsonPropertyName("Tag")]
        public string? Tag { get; set; }

    }
}
