// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DataProcessor.cs">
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
using System.Threading.Tasks;
using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.DataSources;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.DataProcessing
{
    /// <summary>Import, merge, and split helpers for local and cloud spreadsheets.</summary>
    public static class DataProcessor
    {
        /// <summary>Imports XML data into a template spreadsheet at <paramref name="worksheet"/>/<paramref name="startcell"/>.</summary>
        public static Task ImportXmlAsync(
            AsposeCellsCloudClient client,
            DataSource datafile,
            DataSource template,
            DataSink sink,
            string worksheet,
            string startcell,
            params FacadeOption[] options) =>
            ImportAsync(
                client,
                (file, templateFile) => new ImportXMLDataIntoSpreadsheetRequest(file, templateFile, startcell, worksheet),
                datafile,
                template,
                sink,
                worksheet,
                startcell,
                options);

        /// <summary>Synchronous wrapper for <see cref="ImportXmlAsync"/>.</summary>
        public static void ImportXml(
            AsposeCellsCloudClient client,
            DataSource datafile,
            DataSource template,
            DataSink sink,
            string worksheet,
            string startcell,
            params FacadeOption[] options) =>
            ImportXmlAsync(client, datafile, template, sink, worksheet, startcell, options).GetAwaiter().GetResult();

        /// <summary>Imports JSON data into a template spreadsheet at <paramref name="worksheet"/>/<paramref name="startcell"/>.</summary>
        public static Task ImportJsonAsync(
            AsposeCellsCloudClient client,
            DataSource datafile,
            DataSource template,
            DataSink sink,
            string worksheet,
            string startcell,
            params FacadeOption[] options) =>
            ImportAsync(
                client,
                (file, templateFile) => new ImportJSONDataIntoSpreadsheetRequest(file, templateFile, startcell, worksheet),
                datafile,
                template,
                sink,
                worksheet,
                startcell,
                options);

        /// <summary>Synchronous wrapper for <see cref="ImportJsonAsync"/>.</summary>
        public static void ImportJson(
            AsposeCellsCloudClient client,
            DataSource datafile,
            DataSource template,
            DataSink sink,
            string worksheet,
            string startcell,
            params FacadeOption[] options) =>
            ImportJsonAsync(client, datafile, template, sink, worksheet, startcell, options).GetAwaiter().GetResult();

        /// <summary>Imports CSV data into a template spreadsheet at <paramref name="worksheet"/>/<paramref name="startcell"/>.</summary>
        public static Task ImportCsvAsync(
            AsposeCellsCloudClient client,
            DataSource datafile,
            DataSource template,
            DataSink sink,
            string worksheet,
            string startcell,
            params FacadeOption[] options) =>
            ImportAsync(
                client,
                (file, templateFile) => new ImportCSVDataIntoSpreadsheetRequest(file, templateFile, startcell, worksheet),
                datafile,
                template,
                sink,
                worksheet,
                startcell,
                options);

        /// <summary>Synchronous wrapper for <see cref="ImportCsvAsync"/>.</summary>
        public static void ImportCsv(
            AsposeCellsCloudClient client,
            DataSource datafile,
            DataSource template,
            DataSink sink,
            string worksheet,
            string startcell,
            params FacadeOption[] options) =>
            ImportCsvAsync(client, datafile, template, sink, worksheet, startcell, options).GetAwaiter().GetResult();

        /// <summary>Imports data whose format the server infers into a template spreadsheet.</summary>
        public static Task ImportDataAsync(
            AsposeCellsCloudClient client,
            DataSource datafile,
            DataSource template,
            DataSink sink,
            string worksheet,
            string startcell,
            params FacadeOption[] options) =>
            ImportAsync(
                client,
                (file, templateFile) => new ImportDataIntoSpreadsheetRequest(file, templateFile, startcell, worksheet),
                datafile,
                template,
                sink,
                worksheet,
                startcell,
                options);

        /// <summary>Synchronous wrapper for <see cref="ImportDataAsync"/>.</summary>
        public static void ImportData(
            AsposeCellsCloudClient client,
            DataSource datafile,
            DataSource template,
            DataSink sink,
            string worksheet,
            string startcell,
            params FacadeOption[] options) =>
            ImportDataAsync(client, datafile, template, sink, worksheet, startcell, options).GetAwaiter().GetResult();

        /// <summary>
        /// Merges the worksheets of a local spreadsheet into one output workbook.
        /// Set the target format with <see cref="DataProcessingOptions.OutFormat"/>.
        /// </summary>
        public static async Task MergeSpreadsheetAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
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

            var request = new MergeSpreadsheetsRequest(SdkUtil.SpreadsheetFile(src));
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="MergeSpreadsheetAsync"/>.</summary>
        public static void MergeSpreadsheet(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            MergeSpreadsheetAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Merges a cloud spreadsheet into another cloud workbook and writes the result to <paramref name="sink"/>.</summary>
        public static async Task MergeRemoteSpreadsheetAsync(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string mergedSpreadsheet,
            DataSink sink,
            params FacadeOption[] options)
        {
            if (reference is null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            if (sink is null)
            {
                throw new ArgumentNullException(nameof(sink));
            }

            SdkUtil.Require(mergedSpreadsheet, nameof(mergedSpreadsheet));

            var request = new MergeRemoteSpreadsheetRequest(mergedSpreadsheet, reference.Name);
            var allOptions = Combine(SdkUtil.WorkbookParams(reference), options);
            var response = await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="MergeRemoteSpreadsheetAsync"/>.</summary>
        public static void MergeRemoteSpreadsheet(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string mergedSpreadsheet,
            DataSink sink,
            params FacadeOption[] options) =>
            MergeRemoteSpreadsheetAsync(client, reference, mergedSpreadsheet, sink, options).GetAwaiter().GetResult();

        /// <summary>
        /// Splits a local spreadsheet by worksheets. Set the target format with
        /// <see cref="DataProcessingOptions.OutFormat"/>.
        /// </summary>
        public static async Task SplitSpreadsheetAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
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

            var request = new SplitSpreadsheetRequest(SdkUtil.SpreadsheetFile(src));
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="SplitSpreadsheetAsync"/>.</summary>
        public static void SplitSpreadsheet(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            SplitSpreadsheetAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>
        /// Splits a cloud spreadsheet into files under <paramref name="outPath"/>.
        /// Returns the raw response so the caller can inspect the file list.
        /// </summary>
        public static async Task<RichResponse> SplitRemoteSpreadsheetAsync(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string outPath,
            params FacadeOption[] options)
        {
            if (reference is null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            SdkUtil.Require(outPath, nameof(outPath));

            var request = new SplitRemoteSpreadsheetRequest(reference.Name);
            var allOptions = new List<FacadeOption>(SdkUtil.WorkbookParams(reference))
            {
                FacadeOptions.CommonParameter("outPath", outPath),
            };
            if (options is not null)
            {
                allOptions.AddRange(options);
            }

            return await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
        }

        /// <summary>Synchronous wrapper for <see cref="SplitRemoteSpreadsheetAsync"/>.</summary>
        public static RichResponse SplitRemoteSpreadsheet(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string outPath,
            params FacadeOption[] options) =>
            SplitRemoteSpreadsheetAsync(client, reference, outPath, options).GetAwaiter().GetResult();

        private static async Task ImportAsync(
            AsposeCellsCloudClient client,
            Func<FileParameter, FileParameter, IRequestOption> requestFactory,
            DataSource datafile,
            DataSource template,
            DataSink sink,
            string worksheet,
            string startcell,
            FacadeOption[] options)
        {
            if (datafile is null)
            {
                throw new ArgumentNullException(nameof(datafile));
            }

            if (template is null)
            {
                throw new ArgumentNullException(nameof(template));
            }

            if (sink is null)
            {
                throw new ArgumentNullException(nameof(sink));
            }

            SdkUtil.Require(worksheet, nameof(worksheet));
            SdkUtil.Require(startcell, nameof(startcell));

            var request = requestFactory(SdkUtil.DataFile(datafile), SdkUtil.SpreadsheetFile(template));
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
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
    }
}
