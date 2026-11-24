// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DigitalSignature.cs">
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
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Signature in file.
    /// </summary>
    public class DigitalSignature
    {
        /// <summary>
        /// The purpose to signature.
        /// </summary>
        [JsonPropertyName("Comments")]
        public string? Comments { get; set; }

        /// <summary>
        /// The time when the document was signed.
        /// </summary>
        [JsonPropertyName("SignTime")]
        public string? SignTime { get; set; }

        /// <summary>
        /// Specifies a GUID which can be cross-referenced with the GUID of the signature line stored in the
        /// document content. Default value is Empty (all zeroes) Guid.
        /// </summary>
        [JsonPropertyName("Id")]
        public string? Id { get; set; }

        /// <summary>
        /// Specifies the text of actual signature in the digital signature. Default value is Empty.
        /// </summary>
        [JsonPropertyName("Password")]
        public string? Password { get; set; }

        /// <summary>
        /// Specifies an image for the digital signature. Default value is null.
        /// </summary>
        [JsonPropertyName("Image")]
        public List<int>? Image { get; set; }

        /// <summary>
        /// Specifies the class ID of the signature provider. Default value is Empty (all zeroes) Guid.
        /// </summary>
        [JsonPropertyName("ProviderId")]
        public string? ProviderId { get; set; }

        /// <summary>
        /// If this digital signature is valid and the document has not been tampered with, this value will be
        /// true.
        /// </summary>
        [JsonPropertyName("IsValid")]
        public bool? IsValid { get; set; }

        /// <summary>
        /// XAdES type. Default value is None(XAdES is off).
        /// </summary>
        [JsonPropertyName("XAdESType")]
        public string? XAdESType { get; set; }

    }
}
