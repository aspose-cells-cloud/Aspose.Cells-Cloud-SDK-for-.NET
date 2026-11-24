using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    /// <summary>Protects and then unprotects a local workbook.</summary>
    public static class Example_Protect
    {
        public static void Run(AsposeCellsCloudClient client)
        {
            const string password = "123456";
            const string modifyPassword = "654321";

            var protectedWorkbook = client.Do(new ProtectSpreadsheetRequest(
                modifyPassword, password, FileParameter.FromPath("EmployeeSalesSummary.xlsx")));
            ExampleSupport.Save(protectedWorkbook.Body, "EmployeeSalesSummary_Locked.xlsx");

            var unlockedWorkbook = client.Do(new UnprotectSpreadsheetRequest(
                modifyPassword, password, FileParameter.FromPath("EmployeeSalesSummary_Locked.xlsx")));
            ExampleSupport.Save(unlockedWorkbook.Body, "EmployeeSalesSummary_Unlocked.xlsx");
        }
    }
}
