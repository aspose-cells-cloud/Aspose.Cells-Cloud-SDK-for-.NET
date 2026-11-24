// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ReportingOptions.cs">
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


namespace Aspose.Cells.Cloud.SDK.Reporting
{
    /// <summary>Options for reporting and AI analysis operations.</summary>
    public static class ReportingOptions
    {
        /// <summary>Restricts an analysis/calculation to a worksheet.</summary>
        public static FacadeOption Worksheet(string value) =>
            FacadeOptions.CommonParameter("worksheet", value);

        /// <summary>Restricts an analysis/calculation to a cell range (A1 style).</summary>
        public static FacadeOption Range(string value) =>
            FacadeOptions.CommonParameter("range", value);

        /// <summary>Sets the aggregation/calculation operation (e.g. <c>count</c>, <c>sum</c>).</summary>
        public static FacadeOption Operation(string value) =>
            FacadeOptions.CommonParameter("operation", value);

        /// <summary>Sets the color position (e.g. <c>fill</c> or <c>font</c>).</summary>
        public static FacadeOption ColorPosition(string value) =>
            FacadeOptions.CommonParameter("colorPosition", value);

        /// <summary>Scopes an AI analysis/calculation to a worksheet by name.</summary>
        public static FacadeOption SheetName(string value) =>
            FacadeOptions.CommonParameter("sheetName", value);

        /// <summary>Names the category column produced by categorize.</summary>
        public static FacadeOption NewColumnName(string value) =>
            FacadeOptions.CommonParameter("newColumnName", value);

        /// <summary>Sets the workbook open password.</summary>
        public static FacadeOption Password(string value) =>
            FacadeOptions.CommonParameter("password", value);

        /// <summary>Sets the region.</summary>
        public static FacadeOption Region(string value) =>
            FacadeOptions.CommonParameter("region", value);
    }
}
