// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DataCleansingOptions.cs">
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


namespace Aspose.Cells.Cloud.SDK.Cleansing
{
    /// <summary>Options for data-cleansing operations.</summary>
    public static class DataCleansingOptions
    {
        /// <summary>Scopes duplicate removal to one worksheet.</summary>
        public static FacadeOption Worksheet(string value) =>
            FacadeOptions.CommonParameter("worksheet", value);

        /// <summary>Scopes duplicate removal to one cell range (A1 style, e.g. <c>A1:D20</c>).</summary>
        public static FacadeOption Range(string value) =>
            FacadeOptions.CommonParameter("range", value);

        /// <summary>Scopes duplicate removal to a named table.</summary>
        public static FacadeOption Table(string value) =>
            FacadeOptions.CommonParameter("table", value);

        /// <summary>Writes the cleaned workbook to this cloud path.</summary>
        public static FacadeOption OutPath(string value) =>
            FacadeOptions.CommonParameter("outPath", value);

        /// <summary>Sets the cloud storage name for the output workbook.</summary>
        public static FacadeOption OutStorageName(string value) =>
            FacadeOptions.CommonParameter("outStorageName", value);

        /// <summary>Sets the workbook open password.</summary>
        public static FacadeOption Password(string value) =>
            FacadeOptions.CommonParameter("password", value);

        /// <summary>Sets the region.</summary>
        public static FacadeOption Region(string value) =>
            FacadeOptions.CommonParameter("region", value);
    }
}
