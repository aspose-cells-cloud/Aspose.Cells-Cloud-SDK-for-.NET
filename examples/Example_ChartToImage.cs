using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    /// <summary>Exports a chart from a cloud workbook to an image.</summary>
    public static class Example_ChartToImage
    {
        private const string RemoteFolder = "NetSDK";

        public static void Run(AsposeCellsCloudClient client)
        {
            const string workbook = "EmployeeSalesSummary.xlsx";
            ExampleSupport.Upload(client, workbook, RemoteFolder + "/" + workbook);

            // Export chart 0 of worksheet "Sales" with the v4.0 export endpoint.
            var response = client.Do(new ExportChartAsFormatRequest(0, "svg", workbook, "Sales")
            {
                Folder = RemoteFolder,
            });

            ExampleSupport.Save(response.Body, "EmployeeSalesSummary_Sales_Chart.svg");
        }
    }
}
