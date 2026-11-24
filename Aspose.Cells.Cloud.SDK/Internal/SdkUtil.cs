// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="SdkUtil.cs">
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

namespace Aspose.Cells.Cloud.SDK
{
    /// <summary>
    /// Shared execution, I/O, and validation helpers for the convenience
    /// facade packages.
    /// </summary>
    internal static class SdkUtil
    {
        /// <summary>Throws <see cref="ArgumentException"/> when a required string is missing.</summary>
        public static void Require(string? value, string paramName)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException($"{paramName} is required", paramName);
            }
        }

        /// <summary>Reads a data source into bytes.</summary>
        public static byte[] ReadSource(DataSource source)
        {
            if (source is null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            return source.Read();
        }

        /// <summary>Wraps facade data-source bytes as the multipart spreadsheet field.</summary>
        public static FileParameter SpreadsheetFile(DataSource source) =>
            FileParameter.FromBytes(ReadSource(source), "Spreadsheet");

        /// <summary>Wraps facade data-source bytes as the multipart data-file field.</summary>
        public static FileParameter DataFile(DataSource source) =>
            FileParameter.FromBytes(ReadSource(source), "datafile");

        /// <summary>Writes response bytes to a data sink.</summary>
        public static void WriteSink(DataSink sink, byte[] data)
        {
            if (sink is null)
            {
                throw new ArgumentNullException(nameof(sink));
            }

            sink.Write(data ?? Array.Empty<byte>());
        }

        /// <summary>Expands a workbook location into facade options.</summary>
        public static FacadeOption[] WorkbookParams(WorkbookRef reference)
        {
            if (reference is null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            var options = new List<FacadeOption>();
            if (!string.IsNullOrEmpty(reference.Folder))
            {
                options.Add(FacadeOptions.CommonParameter("folder", reference.Folder));
            }

            if (!string.IsNullOrEmpty(reference.StorageName))
            {
                options.Add(FacadeOptions.CommonParameter("storageName", reference.StorageName));
            }

            return options.ToArray();
        }

        /// <summary>
        /// Executes a generated request through the facade adapter. The client
        /// throws <see cref="SDKException"/> for non-2xx responses.
        /// </summary>
        public static async Task<RichResponse> ExecuteAsync(
            AsposeCellsCloudClient client,
            IRequestOption request,
            IEnumerable<FacadeOption>? options)
        {
            if (client is null)
            {
                throw new ArgumentNullException(nameof(client));
            }

            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var facade = new FacadeRequest(request);
            FacadeOptions.Apply(facade, options);
            return await client.DoAsync(facade).ConfigureAwait(false);
        }

        /// <summary>Synchronous wrapper around <see cref="ExecuteAsync"/>.</summary>
        public static RichResponse Execute(
            AsposeCellsCloudClient client,
            IRequestOption request,
            IEnumerable<FacadeOption>? options) =>
            ExecuteAsync(client, request, options).GetAwaiter().GetResult();
    }
}
