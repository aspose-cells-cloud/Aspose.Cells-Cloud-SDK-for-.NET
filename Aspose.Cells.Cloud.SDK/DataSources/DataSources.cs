// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="DataSources.cs">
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
using System.IO;

namespace Aspose.Cells.Cloud.SDK.DataSources
{
    /// <summary>A readable source of spreadsheet bytes.</summary>
    public abstract class DataSource
    {
        /// <summary>Reads the complete source payload.</summary>
        public abstract byte[] Read();

        /// <summary>Converts a local file path into a data source.</summary>
        public static implicit operator DataSource(string path) => new FilePathSource(path);

        /// <summary>Converts in-memory bytes into a data source.</summary>
        public static implicit operator DataSource(byte[] data) => new BytesSource(data);

        /// <summary>Converts a readable stream into a data source.</summary>
        public static implicit operator DataSource(Stream stream) => new StreamSource(stream);
    }

    /// <summary>A writable destination for spreadsheet bytes.</summary>
    public abstract class DataSink
    {
        /// <summary>Writes the complete payload to the sink.</summary>
        public abstract void Write(byte[] data);

        /// <summary>Converts a local file path into a data sink.</summary>
        public static implicit operator DataSink(string path) => new FilePathSink(path);

        /// <summary>Converts a writable stream into a data sink.</summary>
        public static implicit operator DataSink(Stream stream) => new StreamSink(stream);
    }

    /// <summary>Reads a spreadsheet from a local file path.</summary>
    public sealed class FilePathSource : DataSource
    {
        public FilePathSource(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentException("path is required", nameof(path));
            }

            Path = path;
        }

        /// <summary>Gets the local path the source reads from.</summary>
        public string Path { get; }

        public override byte[] Read() => File.ReadAllBytes(Path);
    }

    /// <summary>Reads a spreadsheet from an in-memory byte string.</summary>
    public sealed class BytesSource : DataSource
    {
        public BytesSource(byte[] data)
        {
            Data = data ?? throw new ArgumentNullException(nameof(data));
        }

        /// <summary>Gets the source bytes.</summary>
        public byte[] Data { get; }

        public override byte[] Read() => Data;
    }

    /// <summary>
    /// Reads a spreadsheet from a caller-owned readable stream. The stream is
    /// read from its current position and is not closed by the facade.
    /// </summary>
    public sealed class StreamSource : DataSource
    {
        private readonly Stream _stream;

        public StreamSource(Stream stream)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        }

        public override byte[] Read()
        {
            using var buffer = new MemoryStream();
            _stream.CopyTo(buffer);
            return buffer.ToArray();
        }
    }

    /// <summary>Writes the result to a local file path.</summary>
    public sealed class FilePathSink : DataSink
    {
        public FilePathSink(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentException("path is required", nameof(path));
            }

            Path = path;
        }

        /// <summary>Gets the local path the sink writes to.</summary>
        public string Path { get; }

        public override void Write(byte[] data) => File.WriteAllBytes(Path, data ?? Array.Empty<byte>());
    }

    /// <summary>Collects the result in memory.</summary>
    public sealed class BytesSink : DataSink
    {
        private readonly MemoryStream _buffer = new MemoryStream();

        public override void Write(byte[] data)
        {
            if (data is not null)
            {
                _buffer.Write(data, 0, data.Length);
            }
        }

        /// <summary>Returns the collected bytes.</summary>
        public byte[] ToBytes() => _buffer.ToArray();

        /// <summary>Gets the collected bytes.</summary>
        public byte[] Value => ToBytes();
    }

    /// <summary>
    /// Writes the result to a caller-owned writable stream. The stream is not
    /// closed by the facade.
    /// </summary>
    public sealed class StreamSink : DataSink
    {
        private readonly Stream _stream;

        public StreamSink(Stream stream)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        }

        public override void Write(byte[] data)
        {
            if (data is not null)
            {
                _stream.Write(data, 0, data.Length);
            }
        }
    }
}
