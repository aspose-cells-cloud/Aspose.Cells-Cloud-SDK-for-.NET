// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="TextSearcher.cs">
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

namespace Aspose.Cells.Cloud.SDK.Searcher
{
    /// <summary>Find-and-replace helpers for local and cloud spreadsheets (v4.0 API).</summary>
    public static class TextSearcher
    {
        /// <summary>Searches a local spreadsheet for <paramref name="text"/> within <paramref name="worksheet"/>.</summary>
        public static async Task<List<TextItem>> SearchAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            string worksheet,
            string text,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            SdkUtil.Require(worksheet, nameof(worksheet));
            SdkUtil.Require(text, nameof(text));

            var request = new SearchSpreadsheetContentRequest(text, SdkUtil.SpreadsheetFile(src));
            var allOptions = new List<FacadeOption>
            {
                FacadeOptions.CommonParameter("worksheet", worksheet),
            };
            if (options is not null)
            {
                allOptions.AddRange(options);
            }

            var response = await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
            return DecodeTextItems(response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="SearchAsync"/>.</summary>
        public static List<TextItem> Search(
            AsposeCellsCloudClient client,
            DataSource src,
            string worksheet,
            string text,
            params FacadeOption[] options) =>
            SearchAsync(client, src, worksheet, text, options).GetAwaiter().GetResult();

        /// <summary>Replaces text in a local spreadsheet and writes the result to <paramref name="sink"/>.</summary>
        public static async Task ReplaceAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string oldValue,
            string newValue,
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

            var request = new ReplaceSpreadsheetContentRequest(
                newValue, oldValue, SdkUtil.SpreadsheetFile(src));
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="ReplaceAsync"/>.</summary>
        public static void Replace(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string oldValue,
            string newValue,
            params FacadeOption[] options) =>
            ReplaceAsync(client, src, sink, oldValue, newValue, options).GetAwaiter().GetResult();

        /// <summary>Searches text in a worksheet of a cloud workbook.</summary>
        public static async Task<List<TextItem>> SearchWorksheetAsync(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string worksheet,
            string text,
            params FacadeOption[] options)
        {
            if (reference is null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            SdkUtil.Require(worksheet, nameof(worksheet));
            SdkUtil.Require(text, nameof(text));

            var request = new SearchContentInRemoteWorksheetRequest(reference.Name, text, worksheet);
            var allOptions = Combine(SdkUtil.WorkbookParams(reference), options);
            var response = await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
            return DecodeTextItems(response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="SearchWorksheetAsync"/>.</summary>
        public static List<TextItem> SearchWorksheet(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string worksheet,
            string text,
            params FacadeOption[] options) =>
            SearchWorksheetAsync(client, reference, worksheet, text, options).GetAwaiter().GetResult();

        /// <summary>Searches text in a cell range of a cloud worksheet.</summary>
        public static async Task<List<TextItem>> SearchRangeAsync(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string worksheet,
            string cellArea,
            string text,
            params FacadeOption[] options)
        {
            if (reference is null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            SdkUtil.Require(worksheet, nameof(worksheet));
            SdkUtil.Require(cellArea, nameof(cellArea));
            SdkUtil.Require(text, nameof(text));

            var request = new SearchContentInRemoteRangeRequest(
                cellArea, reference.Name, text, worksheet);
            var allOptions = Combine(SdkUtil.WorkbookParams(reference), options);
            var response = await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
            return DecodeTextItems(response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="SearchRangeAsync"/>.</summary>
        public static List<TextItem> SearchRange(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string worksheet,
            string cellArea,
            string text,
            params FacadeOption[] options) =>
            SearchRangeAsync(client, reference, worksheet, cellArea, text, options).GetAwaiter().GetResult();

        /// <summary>Replaces text in a cloud workbook in place.</summary>
        public static async Task ReplaceWorkbookAsync(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string oldValue,
            string newValue,
            params FacadeOption[] options)
        {
            if (reference is null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            SdkUtil.Require(oldValue, nameof(oldValue));
            SdkUtil.Require(newValue, nameof(newValue));

            var request = new ReplaceContentInRemoteSpreadsheetRequest(
                reference.Name, newValue, oldValue);
            var allOptions = Combine(SdkUtil.WorkbookParams(reference), options);
            await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
        }

        /// <summary>Synchronous wrapper for <see cref="ReplaceWorkbookAsync"/>.</summary>
        public static void ReplaceWorkbook(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string oldValue,
            string newValue,
            params FacadeOption[] options) =>
            ReplaceWorkbookAsync(client, reference, oldValue, newValue, options).GetAwaiter().GetResult();

        /// <summary>Replaces text in a worksheet of a cloud workbook in place.</summary>
        public static async Task ReplaceWorksheetAsync(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string worksheet,
            string oldValue,
            string newValue,
            params FacadeOption[] options)
        {
            if (reference is null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            SdkUtil.Require(worksheet, nameof(worksheet));
            SdkUtil.Require(oldValue, nameof(oldValue));
            SdkUtil.Require(newValue, nameof(newValue));

            var request = new ReplaceContentInRemoteWorksheetRequest(
                reference.Name, newValue, oldValue, worksheet);
            var allOptions = Combine(SdkUtil.WorkbookParams(reference), options);
            await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
        }

        /// <summary>Synchronous wrapper for <see cref="ReplaceWorksheetAsync"/>.</summary>
        public static void ReplaceWorksheet(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string worksheet,
            string oldValue,
            string newValue,
            params FacadeOption[] options) =>
            ReplaceWorksheetAsync(client, reference, worksheet, oldValue, newValue, options).GetAwaiter().GetResult();

        /// <summary>Replaces text in a cell range of a cloud worksheet in place.</summary>
        public static async Task ReplaceRangeAsync(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string worksheet,
            string cellArea,
            string oldValue,
            string newValue,
            params FacadeOption[] options)
        {
            if (reference is null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            SdkUtil.Require(worksheet, nameof(worksheet));
            SdkUtil.Require(cellArea, nameof(cellArea));
            SdkUtil.Require(oldValue, nameof(oldValue));
            SdkUtil.Require(newValue, nameof(newValue));

            var request = new ReplaceContentInRemoteRangeRequest(
                cellArea, reference.Name, newValue, oldValue, worksheet);
            var allOptions = Combine(SdkUtil.WorkbookParams(reference), options);
            await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
        }

        /// <summary>Synchronous wrapper for <see cref="ReplaceRangeAsync"/>.</summary>
        public static void ReplaceRange(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string worksheet,
            string cellArea,
            string oldValue,
            string newValue,
            params FacadeOption[] options) =>
            ReplaceRangeAsync(client, reference, worksheet, cellArea, oldValue, newValue, options).GetAwaiter().GetResult();

        private static List<TextItem> DecodeTextItems(byte[] body)
        {
            var payload = body.Length == 0
                ? null
                : JsonSerializer.Deserialize<SearchResponseDto>(body);

            var items = new List<TextItem>();
            if (payload?.TextItems is null)
            {
                return items;
            }

            foreach (var item in payload.TextItems)
            {
                items.Add(new TextItem(
                    item.Content ?? string.Empty,
                    item.Worksheet ?? string.Empty,
                    item.Position ?? string.Empty));
            }

            return items;
        }

        private static FacadeOption[] Combine(FacadeOption[] first, FacadeOption[]? second)
        {
            var combined = new List<FacadeOption>(first);
            if (second is not null)
            {
                combined.AddRange(second);
            }

            return combined.ToArray();
        }

        private sealed class SearchResponseDto
        {
            [JsonPropertyName("TextItems")]
            public List<TextItemDto>? TextItems { get; set; }
        }

        private sealed class TextItemDto
        {
            [JsonPropertyName("Filename")]
            public string? Filename { get; set; }

            [JsonPropertyName("Worksheet")]
            public string? Worksheet { get; set; }

            [JsonPropertyName("Position")]
            public string? Position { get; set; }

            [JsonPropertyName("Content")]
            public string? Content { get; set; }
        }
    }
}
