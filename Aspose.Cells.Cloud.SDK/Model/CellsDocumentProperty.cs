// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="CellsDocumentProperty.cs">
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

namespace Aspose.Cells.Cloud.SDK.Model
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Cells document property.
    /// </summary>
    public class CellsDocumentProperty
    {
        /// <summary>
        /// Returns the name of the property.
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the value of the property.
        /// </summary>
        [JsonPropertyName("Value")]
        public string? Value { get; set; }

        /// <summary>
        /// Indicates whether this property is linked to content
        /// </summary>
        [JsonPropertyName("IsLinkedToContent")]
        public string? IsLinkedToContent { get; set; }

        /// <summary>
        /// The linked content source.
        /// </summary>
        [JsonPropertyName("Source")]
        public string? Source { get; set; }

        /// <summary>
        /// Gets the data type of the property.
        /// </summary>
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

        /// <summary>
        /// Returns true if this property does not have a name in the OLE2 storage and a   unique name was
        /// generated only for the public API.
        /// </summary>
        [JsonPropertyName("IsGeneratedName")]
        public string? IsGeneratedName { get; set; }

    }
}
