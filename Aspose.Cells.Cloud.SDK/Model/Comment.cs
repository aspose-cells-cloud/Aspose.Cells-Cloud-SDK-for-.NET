// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Comment.cs">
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
    /// Encapsulates the object that represents a cell comment.
    /// </summary>
    public class Comment : LinkElement
    {
        /// <summary>
        /// Property: CellName attribute with XmlElement tag in the class.
        /// </summary>
        [JsonPropertyName("CellName")]
        public string? CellName { get; set; }

        /// <summary>
        /// Gets and sets Name of the original comment author
        /// </summary>
        [JsonPropertyName("Author")]
        public string? Author { get; set; }

        /// <summary>
        /// Gets and sets the html string which contains data and some formats in this comment.
        /// </summary>
        [JsonPropertyName("HtmlNote")]
        public string? HtmlNote { get; set; }

        /// <summary>
        /// Represents the content of comment.
        /// </summary>
        [JsonPropertyName("Note")]
        public string? Note { get; set; }

        /// <summary>
        /// Indicates if size of comment is adjusted automatically according to its content.
        /// </summary>
        [JsonPropertyName("AutoSize")]
        public bool? AutoSize { get; set; }

        /// <summary>
        /// Represents if the comment is visible or not.
        /// </summary>
        [JsonPropertyName("IsVisible")]
        public bool? IsVisible { get; set; }

        /// <summary>
        /// Represents the width of the comment, in unit of pixels.
        /// </summary>
        [JsonPropertyName("Width")]
        public int? Width { get; set; }

        /// <summary>
        /// Represents the Height of the comment, in unit of pixels.
        /// </summary>
        [JsonPropertyName("Height")]
        public int? Height { get; set; }

        /// <summary>
        /// Gets and sets the text horizontal alignment type of the comment.
        /// </summary>
        [JsonPropertyName("TextHorizontalAlignment")]
        public string? TextHorizontalAlignment { get; set; }

        /// <summary>
        /// Gets and sets the text orientation type of the comment.
        /// </summary>
        [JsonPropertyName("TextOrientationType")]
        public string? TextOrientationType { get; set; }

        /// <summary>
        /// Gets and sets the text vertical alignment type of the comment.
        /// </summary>
        [JsonPropertyName("TextVerticalAlignment")]
        public string? TextVerticalAlignment { get; set; }

    }
}
