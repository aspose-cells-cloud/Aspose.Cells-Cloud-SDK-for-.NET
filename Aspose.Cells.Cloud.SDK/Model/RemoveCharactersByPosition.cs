// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="RemoveCharactersByPosition.cs">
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
    /// Specifies which characters to remove based on their position within the text.
    /// </summary>
    public class RemoveCharactersByPosition
    {
        /// <summary>
        /// Gets or sets TheFirstNCharacters.
        /// </summary>
        [JsonPropertyName("TheFirstNCharacters")]
        public int? TheFirstNCharacters { get; set; }

        /// <summary>
        /// Gets or sets TheLastNCharacters.
        /// </summary>
        [JsonPropertyName("TheLastNCharacters")]
        public int? TheLastNCharacters { get; set; }

        /// <summary>
        /// Gets or sets AllCharactersBeforeText.
        /// </summary>
        [JsonPropertyName("AllCharactersBeforeText")]
        public string? AllCharactersBeforeText { get; set; }

        /// <summary>
        /// Gets or sets AllCharactersAfterText.
        /// </summary>
        [JsonPropertyName("AllCharactersAfterText")]
        public string? AllCharactersAfterText { get; set; }

    }
}
