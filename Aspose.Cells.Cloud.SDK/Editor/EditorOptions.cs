// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="EditorOptions.cs">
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


namespace Aspose.Cells.Cloud.SDK.Editor
{
    /// <summary>Options for worksheet editing operations.</summary>
    public static class EditorOptions
    {
        /// <summary>Sets the insert position of a new worksheet.</summary>
        public static FacadeOption Position(int value) =>
            FacadeOptions.CommonParameter("position", value);

        /// <summary>Sets the sheet type for a new worksheet (e.g. <c>"Worksheet"</c>).</summary>
        public static FacadeOption SheetType(string value) =>
            FacadeOptions.CommonParameter("sheetType", value);

        /// <summary>Initializes a new workbook from a cloud template file path.</summary>
        public static FacadeOption Template(string value) =>
            FacadeOptions.CommonParameter("template", value);

        /// <summary>Sets the output format of a created workbook.</summary>
        public static FacadeOption Format(string value) =>
            FacadeOptions.CommonParameter("format", value);

        /// <summary>Writes the edited workbook to this cloud path.</summary>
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
