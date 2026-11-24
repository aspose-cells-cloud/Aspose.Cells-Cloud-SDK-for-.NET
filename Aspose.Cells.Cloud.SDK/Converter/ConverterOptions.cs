// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="ConverterOptions.cs">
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


namespace Aspose.Cells.Cloud.SDK.Converter
{
    /// <summary>Options for conversion and export operations.</summary>
    public static class ConverterOptions
    {
        /// <summary>Sets the workbook open password.</summary>
        public static FacadeOption Password(string value) =>
            FacadeOptions.CommonParameter("password", value);

        /// <summary>Sets the region.</summary>
        public static FacadeOption Region(string value) =>
            FacadeOptions.CommonParameter("region", value);

        /// <summary>
        /// Sets the location of the fonts used for conversion. The service uses
        /// the capitalised wire name for this group.
        /// </summary>
        public static FacadeOption FontsLocation(string value) =>
            FacadeOptions.CommonParameter("FontsLocation", value);

        /// <summary>Writes the output file to this cloud path instead of returning it.</summary>
        public static FacadeOption OutPath(string value) =>
            FacadeOptions.CommonParameter("outPath", value);

        /// <summary>Sets the cloud storage name for the output file.</summary>
        public static FacadeOption OutStorageName(string value) =>
            FacadeOptions.CommonParameter("outStorageName", value);

        /// <summary>Sets the cloud storage name that contains the workbook.</summary>
        public static FacadeOption StorageName(string value) =>
            FacadeOptions.CommonParameter("storageName", value);

        /// <summary>Sets the cloud folder that contains the workbook.</summary>
        public static FacadeOption Folder(string value) =>
            FacadeOptions.CommonParameter("folder", value);

        /// <summary>Fits rows automatically before conversion.</summary>
        public static FacadeOption AutoRowsFit(bool value) =>
            FacadeOptions.CommonParameter("AutoRowsFit", value);

        /// <summary>Fits columns automatically before conversion.</summary>
        public static FacadeOption AutoColumnsFit(bool value) =>
            FacadeOptions.CommonParameter("AutoColumnsFit", value);

        /// <summary>Checks the Excel restriction before conversion.</summary>
        public static FacadeOption CheckExcelRestriction(bool value) =>
            FacadeOptions.CommonParameter("checkExcelRestriction", value);

        /// <summary>Fits each worksheet onto one page for PDF output.</summary>
        public static FacadeOption OnePagePerSheet(bool value) =>
            FacadeOptions.CommonParameter("onePagePerSheet", value);

        /// <summary>Attaches a SaveOptions model, mapping, or JSON string.</summary>
        public static FacadeOption SaveOptions(object? value) =>
            FacadeOptions.SaveOptions(value);
    }
}
