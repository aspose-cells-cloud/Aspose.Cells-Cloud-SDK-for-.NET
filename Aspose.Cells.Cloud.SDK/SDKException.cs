// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="SDKException.cs">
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

namespace Aspose.Cells.Cloud;

/// <summary>Exception thrown when an API request fails at the transport or HTTP level.</summary>
public class SDKException : Exception
{
    /// <summary>Gets the HTTP status code, when available.</summary>
    public int? StatusCode { get; }

    /// <summary>Gets the raw response body, when available.</summary>
    public string? ResponseBody { get; }

    public SDKException()
    {
    }

    public SDKException(string message)
        : base(message)
    {
    }

    public SDKException(int statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public SDKException(RichResponse response)
        : base($"HTTP {(response.StatusCode)}: {response}")
    {
        StatusCode = response.StatusCode;
        ResponseBody = response.ToString();
    }

    public SDKException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
