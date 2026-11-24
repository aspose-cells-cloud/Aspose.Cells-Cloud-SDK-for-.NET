// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Cleansing.cs">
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
using System.Threading.Tasks;
using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.DataSources;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.Cleansing
{
    /// <summary>High-level spreadsheet cleansing helpers.</summary>
    public static class Cleansing
    {
        /// <summary>Removes blank rows and writes the cleaned workbook to <paramref name="sink"/>.</summary>
        public static Task RemoveBlankRowsAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            CleanAsync(client, src, sink, file => new RemoveSpreadsheetBlankRowsRequest(file), options);

        /// <summary>Synchronous wrapper for <see cref="RemoveBlankRowsAsync"/>.</summary>
        public static void RemoveBlankRows(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            RemoveBlankRowsAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Removes blank columns and writes the cleaned workbook to <paramref name="sink"/>.</summary>
        public static Task RemoveBlankColumnsAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            CleanAsync(client, src, sink, file => new RemoveSpreadsheetBlankColumnsRequest(file), options);

        /// <summary>Synchronous wrapper for <see cref="RemoveBlankColumnsAsync"/>.</summary>
        public static void RemoveBlankColumns(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            RemoveBlankColumnsAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Removes blank worksheets and writes the cleaned workbook to <paramref name="sink"/>.</summary>
        public static Task RemoveBlankWorksheetsAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            CleanAsync(client, src, sink, file => new RemoveSpreadsheetBlankWorksheetsRequest(file), options);

        /// <summary>Synchronous wrapper for <see cref="RemoveBlankWorksheetsAsync"/>.</summary>
        public static void RemoveBlankWorksheets(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            RemoveBlankWorksheetsAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Removes duplicate rows and writes the cleaned workbook to <paramref name="sink"/>.</summary>
        public static Task RemoveDuplicatesAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            CleanAsync(client, src, sink, file => new RemoveDuplicatesRequest(file), options);

        /// <summary>Synchronous wrapper for <see cref="RemoveDuplicatesAsync"/>.</summary>
        public static void RemoveDuplicates(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            RemoveDuplicatesAsync(client, src, sink, options).GetAwaiter().GetResult();

        private static async Task CleanAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            Func<FileParameter, IRequestOption> requestFactory,
            FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            if (sink is null)
            {
                throw new ArgumentNullException(nameof(sink));
            }

            var request = requestFactory(SdkUtil.SpreadsheetFile(src));
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }
    }
}
