// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="RichResponse.cs">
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
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Aspose.Cells.Cloud;

/// <summary>Carries the raw result of an executed API request: status code, headers, and body bytes.</summary>
public class RichResponse
{
    /// <summary>Gets the HTTP status code.</summary>
    public int StatusCode { get; }

    /// <summary>Gets the response headers (name → joined value).</summary>
    public Dictionary<string, string> Headers { get; }

    /// <summary>Gets the raw response body.</summary>
    public byte[] Body { get; }

    public RichResponse(int statusCode, Dictionary<string, string>? headers, byte[]? body)
    {
        StatusCode = statusCode;
        Headers = headers ?? new Dictionary<string, string>();
        Body = body ?? Array.Empty<byte>();
    }

    /// <summary>Returns the body decoded as UTF-8 text.</summary>
    public override string ToString() => Encoding.UTF8.GetString(Body);

    /// <summary>Returns the raw response body bytes.</summary>
    public byte[] ToBytes() => Body;

    /// <summary>Deserializes the body into the requested type.</summary>
    public T GetJson<T>(JsonSerializerOptions? options = null)
    {
        if (Body.Length == 0)
        {
            return default!;
        }

        var serializerOptions = options ?? new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        return JsonSerializer.Deserialize<T>(Body, serializerOptions)!;
    }
}
