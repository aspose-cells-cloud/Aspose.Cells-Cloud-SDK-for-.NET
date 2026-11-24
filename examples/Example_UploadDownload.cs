using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    /// <summary>Uploads a workbook to cloud storage and downloads it again.</summary>
    public static class Example_UploadDownload
    {
        public static void Run(AsposeCellsCloudClient client)
        {
            const string remotePath = "NetSDK/EmployeeSalesSummary.xlsx";
            ExampleSupport.Upload(client, "EmployeeSalesSummary.xlsx", remotePath);

            var response = client.Do(new DownloadFileRequest(remotePath));
            ExampleSupport.Save(response.Body, "EmployeeSalesSummary_Downloaded.xlsx");
        }
    }
}
