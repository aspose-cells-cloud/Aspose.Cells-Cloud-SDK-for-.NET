// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="WorkbookRef.cs">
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

namespace Aspose.Cells.Cloud.SDK
{
    /// <summary>
    /// Locates a workbook stored in Aspose.Cells Cloud storage. <see cref="Name"/>
    /// is required; <see cref="Folder"/> and <see cref="StorageName"/> are
    /// optional and are only sent when non-empty.
    /// </summary>
    public sealed class WorkbookRef
    {
        /// <summary>Creates a workbook reference.</summary>
        public WorkbookRef(string name, string folder = "", string storageName = "")
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("name is required", nameof(name));
            }

            Name = name;
            Folder = folder ?? string.Empty;
            StorageName = storageName ?? string.Empty;
        }

        /// <summary>Gets the cloud file name.</summary>
        public string Name { get; }

        /// <summary>Gets the cloud folder that contains the workbook.</summary>
        public string Folder { get; }

        /// <summary>Gets the cloud storage name that contains the workbook.</summary>
        public string StorageName { get; }

        /// <summary>Creates a workbook reference with the given cloud file name.</summary>
        public static WorkbookRef Create(string name) => new WorkbookRef(name);

        /// <summary>Converts a cloud file name into a workbook reference.</summary>
        public static implicit operator WorkbookRef(string name) => new WorkbookRef(name);
    }
}
