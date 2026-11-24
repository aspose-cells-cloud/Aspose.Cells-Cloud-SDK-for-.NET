using System;
using System.IO;
using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.Model;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    /// <summary>Repairs a local workbook and saves every returned file.</summary>
    public static class Example_Repair
    {
        public static void Run(AsposeCellsCloudClient client)
        {
            var response = client.Do(new PostRepairRequest(
                FileParameter.FromPath("EmployeeSalesSummary.xlsx")));

            var result = response.GetJson<FilesResult>();
            if (result?.Files is null || result.Files.Count == 0)
            {
                Console.WriteLine("Repair returned no files.");
                return;
            }

            foreach (var file in result.Files)
            {
                if (string.IsNullOrEmpty(file.FileContent))
                {
                    continue;
                }

                var name = string.IsNullOrEmpty(file.Filename)
                    ? "RepairedWorkbook.xlsx"
                    : Path.GetFileName(file.Filename) ?? "RepairedWorkbook.xlsx";
                File.WriteAllBytes(name, Convert.FromBase64String(file.FileContent));
                Console.WriteLine($"Saved {name}");
            }
        }
    }
}
