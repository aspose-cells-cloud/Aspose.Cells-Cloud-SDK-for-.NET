// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="RequestFormatter.cs">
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
using System.Globalization;

namespace Aspose.Cells.Cloud.SDK.Request;

/// <summary>
/// Culture-invariant formatting helpers shared by every generated request class. Path segments and
/// query values must not depend on the machine's current culture (decimal separators, date
/// formats), so all generated <c>GetPath</c>/<c>GetQueryParameters</c> code routes through these
/// overloads instead of calling <c>ToString()</c> directly.
/// </summary>
public static class RequestFormatter
{
    /// <summary>Formats a string parameter; <c>null</c> becomes the empty string.</summary>
    public static string ToStringInvariant(string? value) => value ?? string.Empty;

    /// <summary>Formats an integer parameter with the invariant culture.</summary>
    public static string ToStringInvariant(int? value) =>
        value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;

    /// <summary>Formats a long parameter with the invariant culture.</summary>
    public static string ToStringInvariant(long? value) =>
        value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;

    /// <summary>Formats a floating-point parameter with the invariant culture.</summary>
    public static string ToStringInvariant(double? value) =>
        value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;

    /// <summary>Formats a boolean parameter as lowercase <c>true</c>/<c>false</c> (wire format).</summary>
    public static string ToStringInvariant(bool? value) =>
        value.HasValue ? (value.Value ? "true" : "false") : string.Empty;

    /// <summary>Formats a date-time parameter as round-trippable ISO 8601.</summary>
    public static string ToStringInvariant(DateTime? value) =>
        value?.ToString("o", CultureInfo.InvariantCulture) ?? string.Empty;

    // Path parameters are percent-encoded so special characters (spaces, '#', '?', '%') cannot
    // corrupt the URL. '/' is deliberately NOT encoded: several operations take path-like
    // parameters ("folder/my file.xlsx" for the storage file APIs), and the service expects the
    // slashes to stay structural -- the same choice the published Aspose SDKs make.

    /// <summary>Percent-encodes a string parameter for use in the URL path ('/' preserved).</summary>
    public static string ToPathSegment(string? value) => EncodePath(ToStringInvariant(value));

    /// <summary>Percent-encodes an integer parameter for use in the URL path.</summary>
    public static string ToPathSegment(int? value) => EncodePath(ToStringInvariant(value));

    /// <summary>Percent-encodes a long parameter for use in the URL path.</summary>
    public static string ToPathSegment(long? value) => EncodePath(ToStringInvariant(value));

    /// <summary>Percent-encodes a floating-point parameter for use in the URL path.</summary>
    public static string ToPathSegment(double? value) => EncodePath(ToStringInvariant(value));

    /// <summary>Percent-encodes a boolean parameter for use in the URL path.</summary>
    public static string ToPathSegment(bool? value) => EncodePath(ToStringInvariant(value));

    /// <summary>Percent-encodes a date-time parameter for use in the URL path.</summary>
    public static string ToPathSegment(DateTime? value) => EncodePath(ToStringInvariant(value));

    private static string EncodePath(string value) =>
        Uri.EscapeDataString(value).Replace("%2F", "/");
}
