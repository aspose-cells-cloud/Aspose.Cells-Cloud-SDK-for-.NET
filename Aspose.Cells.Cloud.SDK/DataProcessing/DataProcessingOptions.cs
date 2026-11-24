// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DataProcessingOptions.cs">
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


namespace Aspose.Cells.Cloud.SDK.DataProcessing
{
    /// <summary>Options for import, merge, and split operations.</summary>
    public static class DataProcessingOptions
    {
        /// <summary>Inserts data instead of overwriting the target cells.</summary>
        public static FacadeOption Insert(bool value) =>
            FacadeOptions.CommonParameter("insert", value);

        /// <summary>Converts imported numeric strings to numeric cell values.</summary>
        public static FacadeOption ConvertNumericData(bool value) =>
            FacadeOptions.CommonParameter("convertNumericData", value);

        /// <summary>Sets the column delimiter for CSV imports (default <c>","</c>).</summary>
        public static FacadeOption Splitter(string value) =>
            FacadeOptions.CommonParameter("splitter", value);

        /// <summary>Sets the target format of merged or split output.</summary>
        public static FacadeOption OutFormat(string value) =>
            FacadeOptions.CommonParameter("outFormat", value);

        /// <summary>Merges all worksheets into a single sheet.</summary>
        public static FacadeOption MergeInOneSheet(bool value) =>
            FacadeOptions.CommonParameter("mergeInOneSheet", value);

        /// <summary>Starts a split at the given zero-based worksheet index.</summary>
        public static FacadeOption From(int value) =>
            FacadeOptions.CommonParameter("from", value);

        /// <summary>Ends a split at the given zero-based worksheet index.</summary>
        public static FacadeOption To(int value) =>
            FacadeOptions.CommonParameter("to", value);

        /// <summary>Sets the fonts location used for merge/split output.</summary>
        public static FacadeOption FontsLocation(string value) =>
            FacadeOptions.CommonParameter("fontsLocation", value);

        /// <summary>Writes the output to this cloud path instead of returning it.</summary>
        public static FacadeOption OutPath(string value) =>
            FacadeOptions.CommonParameter("outPath", value);

        /// <summary>Sets the cloud storage name for the output file.</summary>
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
