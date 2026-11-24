using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.Converter;
using Aspose.Cells.Cloud.SDK.DataSources;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    /// <summary>Converts a local workbook to PDF with the high-level converter facade.</summary>
    public static class Example_QuickStart
    {
        public static void Run(AsposeCellsCloudClient client)
        {
            Conversion.Convert(
                client,
                new FilePathSource("EmployeeSalesSummary.xlsx"),
                new FilePathSink("EmployeeSalesSummary.pdf"),
                Formats.Pdf);
        }
    }
}
