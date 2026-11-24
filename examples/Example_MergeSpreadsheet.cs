using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK;
using Aspose.Cells.Cloud.SDK.Converter;
using Aspose.Cells.Cloud.SDK.DataProcessing;
using Aspose.Cells.Cloud.SDK.DataSources;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    /// <summary>Merges local and cloud spreadsheets.</summary>
    public static class Example_MergeSpreadsheet
    {
        public static void Run(AsposeCellsCloudClient client)
        {
            MergedLocalFiles(client);
            MergeSpreadsheetsInRemoteFolder(client);
            MergeRemoteSpreadsheet(client);
        }

        private static void MergedLocalFiles(AsposeCellsCloudClient client)
        {
            // v4.0 merges the worksheets of one local workbook. The legacy
            // map-of-local-files form is no longer part of the generated API.
            DataProcessor.MergeSpreadsheet(
                client,
                new FilePathSource("CompanySales.xlsx"),
                new FilePathSink("MergedLocalFiles.pdf"),
                DataProcessingOptions.OutFormat(Formats.Pdf),
                DataProcessingOptions.MergeInOneSheet(true));
        }

        private static void MergeSpreadsheetsInRemoteFolder(AsposeCellsCloudClient client)
        {
            const string folder = "RemoteFolder";
            ExampleSupport.Upload(client, "CompanySales.xlsx", folder + "/CompanySales.xlsx");
            ExampleSupport.Upload(client, "EmployeeSalesSummary.xlsx", folder + "/EmployeeSalesSummary.xlsx");

            var response = client.Do(new MergeSpreadsheetsInRemoteFolderRequest(folder)
            {
                FileMatchExpression = "*xlsx$",
                OutFormat = Formats.Pdf,
            });
            ExampleSupport.Save(response.Body, "MergedResultOutPutToLocalFile.pdf");
        }

        private static void MergeRemoteSpreadsheet(AsposeCellsCloudClient client)
        {
            const string sourceFolder = "RemoteFolder1";
            const string mergedFolder = "RemoteFolder2";
            ExampleSupport.Upload(client, "CompanySales.xlsx", sourceFolder + "/CompanySales.xlsx");
            ExampleSupport.Upload(client, "EmployeeSalesSummary.xlsx", mergedFolder + "/EmployeeSalesSummary.xlsx");

            DataProcessor.MergeRemoteSpreadsheet(
                client,
                new WorkbookRef("CompanySales.xlsx", sourceFolder),
                mergedFolder + "/EmployeeSalesSummary.xlsx",
                new FilePathSink("MergedResultOutPutToLocalFile2.pdf"),
                DataProcessingOptions.OutFormat(Formats.Pdf));
        }
    }
}
