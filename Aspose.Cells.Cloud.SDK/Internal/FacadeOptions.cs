// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="FacadeOptions.cs">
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
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aspose.Cells.Cloud.SDK
{
    /// <summary>
    /// The mutable view of a generated request handed to facade options. Extra
    /// query parameters are merged over the request's own parameters, so an
    /// option can both set a parameter the generated request models directly
    /// and add one it does not. This is an implementation detail; callers use
    /// the public <see cref="FacadeOption"/> type instead.
    /// </summary>
    internal interface IFacadeRequest
    {
        /// <summary>Gets the underlying generated request.</summary>
        IRequestOption Request { get; }

        /// <summary>Adds or replaces a query parameter.</summary>
        void AddQueryParameter(string name, string value);
    }

    /// <summary>
    /// Wraps a generated request and layers the facade's extra query
    /// parameters over it. This keeps option handling reflection-free while
    /// exposing exactly the <see cref="IRequestOption"/> contract the client
    /// consumes.
    /// </summary>
    internal sealed class FacadeRequest : IFacadeRequest, IRequestOption
    {
        private readonly IRequestOption _request;
        private readonly Dictionary<string, string> _extraQueryParameters =
            new Dictionary<string, string>(StringComparer.Ordinal);

        public FacadeRequest(IRequestOption request)
        {
            _request = request ?? throw new ArgumentNullException(nameof(request));
        }

        public IRequestOption Request => _request;

        public void AddQueryParameter(string name, string value)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("name is required", nameof(name));
            }

            _extraQueryParameters[name] = value ?? string.Empty;
        }

        public string GetMethod() => _request.GetMethod();

        public string GetPath() => _request.GetPath();

        public Dictionary<string, string> GetQueryParameters()
        {
            var query = _request.GetQueryParameters() ?? new Dictionary<string, string>();
            foreach (var pair in _extraQueryParameters)
            {
                query[pair.Key] = pair.Value;
            }

            return query;
        }

        public Dictionary<string, string> GetHeaderParameters() =>
            _request.GetHeaderParameters() ?? new Dictionary<string, string>();

        public object? GetJsonBody() => _request.GetJsonBody();

        public Dictionary<string, object>? GetMultipartForm() => _request.GetMultipartForm();
    }

    /// <summary>
    /// Generic option factories shared by every feature group. Wire names are
    /// passed through verbatim so the group-specific helpers can reproduce the
    /// exact names the service expects (including the inconsistent ones).
    /// Internal: callers create options through the public feature-group
    /// helper classes, not through this factory.
    /// </summary>
    internal static class FacadeOptions
    {
        private static readonly JsonSerializerOptions SaveOptionsSerializerOptions = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };

        /// <summary>Sets a named query parameter, overriding the request's own value.</summary>
        internal static FacadeOption CommonParameter(string name, object? value)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("name is required", nameof(name));
            }

            return new FacadeOption(request => request.AddQueryParameter(name, Stringify(value)));
        }

        /// <summary>Appends a custom query parameter to the request URL.</summary>
        internal static FacadeOption QueryParameter(string name, object? value) =>
            CommonParameter(name, value);

        /// <summary>Appends several custom query parameters.</summary>
        internal static FacadeOption QueryParameters(IReadOnlyDictionary<string, string> parameters)
        {
            if (parameters is null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            return new FacadeOption(request =>
            {
                foreach (var pair in parameters)
                {
                    request.AddQueryParameter(pair.Key, pair.Value);
                }
            });
        }

        /// <summary>Combines several options into one.</summary>
        internal static FacadeOption Raw(params FacadeOption[] options)
        {
            var snapshot = options ?? Array.Empty<FacadeOption>();
            return new FacadeOption(request =>
            {
                foreach (var option in snapshot)
                {
                    option?.Apply(request);
                }
            });
        }

        /// <summary>Applies every option to <paramref name="request"/>.</summary>
        internal static void Apply(IFacadeRequest request, IEnumerable<FacadeOption>? options)
        {
            if (options is null)
            {
                return;
            }

            foreach (var option in options)
            {
                option?.Apply(request);
            }
        }

        /// <summary>Serializes a SaveOptions model or mapping for the wire.</summary>
        internal static FacadeOption SaveOptions(object? value)
        {
            var text = value is string raw
                ? raw
                : JsonSerializer.Serialize(value, SaveOptionsSerializerOptions);
            return QueryParameter("SaveOptions", text);
        }

        /// <summary>Formats an option value as the service's query-string form.</summary>
        internal static string Stringify(object? value)
        {
            switch (value)
            {
                case null:
                    return string.Empty;
                case string text:
                    return text;
                case bool flag:
                    return flag ? "true" : "false";
                case DateTime timestamp:
                    return timestamp.ToString("o", CultureInfo.InvariantCulture);
                case DateTimeOffset timestamp:
                    return timestamp.ToString("o", CultureInfo.InvariantCulture);
                case IFormattable formattable:
                    return formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty;
                default:
                    return value.ToString() ?? string.Empty;
            }
        }
    }
}
