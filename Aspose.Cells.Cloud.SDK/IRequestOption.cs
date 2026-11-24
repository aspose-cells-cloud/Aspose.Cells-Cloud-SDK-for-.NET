// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="IRequestOption.cs">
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

using System.Collections.Generic;

namespace Aspose.Cells.Cloud;

/// <summary>
/// Common interface implemented by every API request option. A request object resolves the HTTP
/// method, path, query, headers, and payload for a single API operation.
/// </summary>
public interface IRequestOption
{
    /// <summary>Returns the HTTP verb (GET, POST, PUT, or DELETE).</summary>
    string GetMethod();

    /// <summary>Returns the request path with every <c>{param}</c> placeholder already substituted.</summary>
    string GetPath();

    /// <summary>Returns the query string parameters (wire name → value).</summary>
    Dictionary<string, string> GetQueryParameters();

    /// <summary>Returns the header parameters (name → value).</summary>
    Dictionary<string, string> GetHeaderParameters();

    /// <summary>Returns the JSON body object, or <c>null</c> when the operation has no body.</summary>
    object? GetJsonBody();

    /// <summary>Returns the multipart form fields, or <c>null</c> when the operation has no form data.</summary>
    Dictionary<string, object>? GetMultipartForm();
}
