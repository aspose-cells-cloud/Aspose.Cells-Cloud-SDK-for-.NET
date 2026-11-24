// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Reporter.cs">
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

namespace Aspose.Cells.Cloud.SDK.Reporting
{
    /// <summary>AI report-analysis and calculation helpers (v4.0 API).</summary>
    public static class Reporter
    {
        /// <summary>Runs an AI report analysis and returns the raw response (markdown text).</summary>
        public static async Task<RichResponse> ReportAnalysisAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            var request = new ReportAIAnalysisRequest(SdkUtil.SpreadsheetFile(src));
            return await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
        }

        /// <summary>Synchronous wrapper for <see cref="ReportAnalysisAsync"/>.</summary>
        public static RichResponse ReportAnalysis(
            AsposeCellsCloudClient client,
            DataSource src,
            params FacadeOption[] options) =>
            ReportAnalysisAsync(client, src, options).GetAwaiter().GetResult();

        /// <summary>Generates an AI summary and writes the markdown text to <paramref name="sink"/>.</summary>
        public static async Task SummarizeAsync(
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

            var request = new SummarizeSpreadsheetRequest(SdkUtil.SpreadsheetFile(src));
            var response = await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
            SdkUtil.WriteSink(sink, response.Body);
        }

        /// <summary>Synchronous wrapper for <see cref="SummarizeAsync"/>.</summary>
        public static void Summarize(
            AsposeCellsCloudClient client,
            DataSource src,
            DataSink sink,
            params FacadeOption[] options) =>
            SummarizeAsync(client, src, sink, options).GetAwaiter().GetResult();

        /// <summary>Aggregates cells by color and returns the raw response.</summary>
        public static async Task<RichResponse> AggregateByColorAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            var request = new AggregateCellsByColorRequest(SdkUtil.SpreadsheetFile(src));
            return await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
        }

        /// <summary>Synchronous wrapper for <see cref="AggregateByColorAsync"/>.</summary>
        public static RichResponse AggregateByColor(
            AsposeCellsCloudClient client,
            DataSource src,
            params FacadeOption[] options) =>
            AggregateByColorAsync(client, src, options).GetAwaiter().GetResult();

        /// <summary>
        /// Runs a math calculation over <paramref name="value"/> and returns the
        /// raw response. <paramref name="operation"/> is <c>Add</c>, <c>Minus</c>,
        /// <c>Multiply</c>, <c>Divide</c>, or <c>Percentage</c>.
        /// </summary>
        public static async Task<RichResponse> MathCalculateAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            string operation,
            string value,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            var request = new MathCalculateRequest(operation, SdkUtil.SpreadsheetFile(src), value);
            return await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
        }

        /// <summary>Synchronous wrapper for <see cref="MathCalculateAsync"/>.</summary>
        public static RichResponse MathCalculate(
            AsposeCellsCloudClient client,
            DataSource src,
            string operation,
            string value,
            params FacadeOption[] options) =>
            MathCalculateAsync(client, src, operation, value, options).GetAwaiter().GetResult();

        /// <summary>Evaluates a formula against a worksheet and returns the raw response.</summary>
        public static async Task<RichResponse> CalculateFormulaAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            string worksheet,
            string formula,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            var request = new CalculationFormulaRequest(formula, SdkUtil.SpreadsheetFile(src), worksheet);
            return await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
        }

        /// <summary>Synchronous wrapper for <see cref="CalculateFormulaAsync"/>.</summary>
        public static RichResponse CalculateFormula(
            AsposeCellsCloudClient client,
            DataSource src,
            string worksheet,
            string formula,
            params FacadeOption[] options) =>
            CalculateFormulaAsync(client, src, worksheet, formula, options).GetAwaiter().GetResult();

        /// <summary>Classifies a column into logical groups and returns the raw response.</summary>
        public static async Task<RichResponse> CategorizeSpreadsheetAsync(
            AsposeCellsCloudClient client,
            DataSource src,
            string targetColumn,
            params FacadeOption[] options)
        {
            if (src is null)
            {
                throw new ArgumentNullException(nameof(src));
            }

            var request = new CategorizeSpreadsheetRequest(SdkUtil.SpreadsheetFile(src), targetColumn);
            return await SdkUtil.ExecuteAsync(client, request, options).ConfigureAwait(false);
        }

        /// <summary>Synchronous wrapper for <see cref="CategorizeSpreadsheetAsync"/>.</summary>
        public static RichResponse CategorizeSpreadsheet(
            AsposeCellsCloudClient client,
            DataSource src,
            string targetColumn,
            params FacadeOption[] options) =>
            CategorizeSpreadsheetAsync(client, src, targetColumn, options).GetAwaiter().GetResult();
    }
}
