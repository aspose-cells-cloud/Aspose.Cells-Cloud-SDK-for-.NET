// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="WorksheetEditor.cs">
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

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.DataSources;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.Editor
{
    /// <summary>Worksheet-management helpers for local spreadsheets (v4.0 API).</summary>
    public static class WorksheetEditor
    {
        /// <summary>Adds a worksheet and writes the updated workbook to <paramref name="sink"/>.</summary>
        public static async Task AddWorksheetAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string sheetName,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            if (sink is null)
            {
                throw new ArgumentNullException(nameof(sink));
            }

            SdkUtil.Require(sheetName, nameof(sheetName));

            var request = new AddWorksheetToSpreadsheetRequest(SdkUtil.SpreadsheetFile(src));
            var allOptions = Combine(new[] { FacadeOptions.CommonParameter("sheetName", sheetName) }, options);
            var response = await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="AddWorksheetAsync"/>.</summary>
        public static void AddWorksheet(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string sheetName,
            params FacadeOption[] options) =>
            AddWorksheetAsync(client, src, sink, sheetName, options).GetAwaiter().GetResult();

        /// <summary>Deletes a worksheet and writes the updated workbook to <paramref name="sink"/>.</summary>
        public static async Task DeleteWorksheetAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string sheetName,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            if (sink is null)
            {
                throw new ArgumentNullException(nameof(sink));
            }

            SdkUtil.Require(sheetName, nameof(sheetName));

            var request = new DeleteWorksheetFromSpreadsheetRequest(sheetName, SdkUtil.SpreadsheetFile(src));
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="DeleteWorksheetAsync"/>.</summary>
        public static void DeleteWorksheet(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string sheetName,
            params FacadeOption[] options) =>
            DeleteWorksheetAsync(client, src, sink, sheetName, options).GetAwaiter().GetResult();

        /// <summary>Renames a worksheet and writes the updated workbook to <paramref name="sink"/>.</summary>
        public static async Task RenameWorksheetAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string oldName,
            string newName,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            if (sink is null)
            {
                throw new ArgumentNullException(nameof(sink));
            }

            SdkUtil.Require(oldName, nameof(oldName));
            SdkUtil.Require(newName, nameof(newName));

            var request = new RenameWorksheetInSpreadsheetRequest(
                oldName, SdkUtil.SpreadsheetFile(src), newName);
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="RenameWorksheetAsync"/>.</summary>
        public static void RenameWorksheet(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string oldName,
            string newName,
            params FacadeOption[] options) =>
            RenameWorksheetAsync(client, src, sink, oldName, newName, options).GetAwaiter().GetResult();

        /// <summary>Moves a worksheet to a zero-based position in the updated workbook.</summary>
        public static async Task MoveWorksheetAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string worksheet,
            int position,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            if (sink is null)
            {
                throw new ArgumentNullException(nameof(sink));
            }

            SdkUtil.Require(worksheet, nameof(worksheet));

            var request = new MoveWorksheetInSpreadsheetRequest(
                position, SdkUtil.SpreadsheetFile(src), worksheet);
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="MoveWorksheetAsync"/>.</summary>
        public static void MoveWorksheet(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string worksheet,
            int position,
            params FacadeOption[] options) =>
            MoveWorksheetAsync(client, src, sink, worksheet, position, options).GetAwaiter().GetResult();

        /// <summary>Returns the worksheets of a local spreadsheet.</summary>
        public static async Task<List<Worksheet>> ListWorksheetsAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            var request = new GetWorksheetsWithLocalSpreadsheetRequest(SdkUtil.SpreadsheetFile(src));
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);

            var payload = response.Body.Length == 0
                ? new List<WorksheetInfoDto>()
                : JsonSerializer.Deserialize<List<WorksheetInfoDto>>(response.Body) ?? new List<WorksheetInfoDto>();

            var worksheets = new List<Worksheet>(payload.Count);
            foreach (var item in payload)
            {
                worksheets.Add(new Worksheet(item.WorksheetName ?? string.Empty, item.SheetType ?? string.Empty));
            }

            return worksheets;
        }

        /// <summary>Synchronous wrapper for <see cref="ListWorksheetsAsync"/>.</summary>
        public static List<Worksheet> ListWorksheets(
            AsposeCellsCloudClient client,
            DataSource src,
            params FacadeOption[] options) =>
            ListWorksheetsAsync(client, src, options).GetAwaiter().GetResult();

        /// <summary>
        /// Creates a new workbook and writes it to <paramref name="sink"/>.
        /// Initialize it from a cloud template with <see cref="EditorOptions.Template"/>.
        /// </summary>
        public static async Task CreateSpreadsheetAsync(
            AsposeCellsCloudClient client,
            DataSink sink,
            params FacadeOption[] options)
        {
            if (sink is null)
            {
                throw new ArgumentNullException(nameof(sink));
            }

            var request = new CreateSpreadsheetRequest();
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="CreateSpreadsheetAsync"/>.</summary>
        public static void CreateSpreadsheet(
            AsposeCellsCloudClient client,
            DataSink sink,
            params FacadeOption[] options) =>
            CreateSpreadsheetAsync(client, sink, options).GetAwaiter().GetResult();

        private static FacadeOption[] Combine(FacadeOption[] first, FacadeOption[]? second)
        {
            var combined = new List<FacadeOption>(first);
            if (second is not null)
            {
                combined.AddRange(second);
            }

            return combined.ToArray();
        }

        private sealed class WorksheetInfoDto
        {
            [JsonPropertyName("WorksheetName")]
            public string? WorksheetName { get; set; }

            [JsonPropertyName("SheetType")]
            public string? SheetType { get; set; }
        }
    }
}
