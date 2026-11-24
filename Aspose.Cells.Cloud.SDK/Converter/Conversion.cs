// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Conversion.cs">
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

namespace Aspose.Cells.Cloud.SDK.Converter
{
    /// <summary>High-level spreadsheet conversion and export helpers (v4.0 API).</summary>
    public static class Conversion
    {
        /// <summary>
        /// Converts a local spreadsheet to <paramref name="format"/> and writes
        /// the result to <paramref name="sink"/>.
        /// </summary>
        public static async Task ConvertAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string format,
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

            SdkUtil.Require(format, nameof(format));

            var request = new ConvertSpreadsheetRequest(format, SdkUtil.SpreadsheetFile(src));
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="ConvertAsync"/>.</summary>
        public static void Convert(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            string format,
            params FacadeOption[] options) =>
            ConvertAsync(client, src, sink, format, options).GetAwaiter().GetResult();

        /// <summary>Converts a spreadsheet to PDF.</summary>
        public static Task ConvertToPdfAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertAsync(client, src, sink, Formats.Pdf, options);

        /// <summary>Synchronous wrapper for <see cref="ConvertToPdfAsync"/>.</summary>
        public static void ConvertToPdf(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertToPdfAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Converts a spreadsheet to CSV.</summary>
        public static Task ConvertToCsvAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertAsync(client, src, sink, Formats.Csv, options);

        /// <summary>Synchronous wrapper for <see cref="ConvertToCsvAsync"/>.</summary>
        public static void ConvertToCsv(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertToCsvAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Converts a spreadsheet to JSON.</summary>
        public static Task ConvertToJsonAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertAsync(client, src, sink, Formats.Json, options);

        /// <summary>Synchronous wrapper for <see cref="ConvertToJsonAsync"/>.</summary>
        public static void ConvertToJson(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertToJsonAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Converts a spreadsheet to HTML.</summary>
        public static Task ConvertToHtmlAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertAsync(client, src, sink, Formats.Html, options);

        /// <summary>Synchronous wrapper for <see cref="ConvertToHtmlAsync"/>.</summary>
        public static void ConvertToHtml(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertToHtmlAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Converts a spreadsheet to XLSX.</summary>
        public static Task ConvertToXlsxAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertAsync(client, src, sink, Formats.Xlsx, options);

        /// <summary>Synchronous wrapper for <see cref="ConvertToXlsxAsync"/>.</summary>
        public static void ConvertToXlsx(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertToXlsxAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Converts a spreadsheet to PNG.</summary>
        public static Task ConvertToPngAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertAsync(client, src, sink, Formats.Png, options);

        /// <summary>Synchronous wrapper for <see cref="ConvertToPngAsync"/>.</summary>
        public static void ConvertToPng(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertToPngAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Converts a spreadsheet to DOCX.</summary>
        public static Task ConvertToDocxAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertAsync(client, src, sink, Formats.Docx, options);

        /// <summary>Synchronous wrapper for <see cref="ConvertToDocxAsync"/>.</summary>
        public static void ConvertToDocx(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertToDocxAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Converts a spreadsheet to SQL.</summary>
        public static Task ConvertToSqlAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertAsync(client, src, sink, Formats.Sql, options);

        /// <summary>Synchronous wrapper for <see cref="ConvertToSqlAsync"/>.</summary>
        public static void ConvertToSql(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            ConvertToSqlAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>
        /// Exports a cloud workbook to <paramref name="format"/> and writes the
        /// result to <paramref name="sink"/>.
        /// </summary>
        public static async Task WorkbookExportAsync(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            DataSink sink,
            string format,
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

            SdkUtil.Require(format, nameof(format));

            var request = new ExportSpreadsheetAsFormatRequest(format, reference.Name);
            var allOptions = Combine(SdkUtil.WorkbookParams(reference), options);
            var response = await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="WorkbookExportAsync"/>.</summary>
        public static void WorkbookExport(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            DataSink sink,
            string format,
            params FacadeOption[] options) =>
            WorkbookExportAsync(client, reference, sink, format, options).GetAwaiter().GetResult();

        /// <summary>
        /// Exports one worksheet of a cloud workbook to <paramref name="format"/>
        /// and writes the result to <paramref name="sink"/>.
        /// </summary>
        public static async Task WorksheetExportAsync(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string worksheetName,
            DataSink sink,
            string format,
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

            SdkUtil.Require(worksheetName, nameof(worksheetName));
            SdkUtil.Require(format, nameof(format));

            var request = new ExportWorksheetAsFormatRequest(format, reference.Name, worksheetName);
            var allOptions = Combine(SdkUtil.WorkbookParams(reference), options);
            var response = await SdkUtil.ExecuteAsync(client, request, allOptions).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="WorksheetExportAsync"/>.</summary>
        public static void WorksheetExport(
            AsposeCellsCloudClient client,
            WorkbookRef reference,
            string worksheetName,
            DataSink sink,
            string format,
            params FacadeOption[] options) =>
            WorksheetExportAsync(client, reference, worksheetName, sink, format, options).GetAwaiter().GetResult();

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
