using System;
using System.IO;
using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    /// <summary>Shared helpers for the sample programs.</summary>
    internal static class ExampleSupport
    {
        /// <summary>
        /// Creates a client from the ProductClientId / ProductClientSecret
        /// environment variables. CellsCloudApiBaseUrl is optional; when it is
        /// empty the SDK uses its default endpoint.
        /// </summary>
        public static AsposeCellsCloudClient CreateClient() =>
            new AsposeCellsCloudClient(
                Environment.GetEnvironmentVariable("ProductClientId") ?? string.Empty,
                Environment.GetEnvironmentVariable("ProductClientSecret") ?? string.Empty,
                Environment.GetEnvironmentVariable("CellsCloudApiBaseUrl"));

        /// <summary>Uploads a local file to the given cloud path.</summary>
        public static void Upload(AsposeCellsCloudClient client, string localPath, string remotePath)
        {
            client.Do(new UploadFileRequest(remotePath, FileParameter.FromPath(localPath)));
        }

        /// <summary>Writes response bytes to a local file.</summary>
        public static void Save(byte[]? data, string path)
        {
            File.WriteAllBytes(path, data ?? Array.Empty<byte>());
        }
    }
}
