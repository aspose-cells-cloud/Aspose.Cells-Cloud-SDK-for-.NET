// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="SearcherOptions.cs">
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


namespace Aspose.Cells.Cloud.SDK.Searcher
{
    /// <summary>Options for search and replace operations.</summary>
    public static class SearcherOptions
    {
        /// <summary>Scopes the search or replace to one worksheet.</summary>
        public static FacadeOption Worksheet(string value) =>
            FacadeOptions.CommonParameter("worksheet", value);

        /// <summary>Scopes the search or replace to a cell range (A1 style).</summary>
        public static FacadeOption CellArea(string value) =>
            FacadeOptions.CommonParameter("cellArea", value);

        /// <summary>Requests a case-insensitive search.</summary>
        public static FacadeOption IgnoringCase(bool value) =>
            FacadeOptions.CommonParameter("ignoringCase", value);

        /// <summary>Sets the workbook open password.</summary>
        public static FacadeOption Password(string value) =>
            FacadeOptions.CommonParameter("password", value);

        /// <summary>Sets the region.</summary>
        public static FacadeOption Region(string value) =>
            FacadeOptions.CommonParameter("region", value);

        /// <summary>Sets the cloud folder that contains the workbook.</summary>
        public static FacadeOption Folder(string value) =>
            FacadeOptions.CommonParameter("folder", value);

        /// <summary>Sets the cloud storage name.</summary>
        public static FacadeOption StorageName(string value) =>
            FacadeOptions.CommonParameter("storageName", value);
    }
}
