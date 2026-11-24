using System;
using Aspose.Cells.Cloud;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    public static class Program
    {
        private static readonly (string Name, string Description, Action<AsposeCellsCloudClient> Run)[] Examples =
        {
            ("quickstart", "Convert a local workbook to PDF.", Example_QuickStart.Run),
            ("merge", "Merge local and cloud spreadsheets.", Example_MergeSpreadsheet.Run),
            ("protect", "Protect and unprotect a local workbook.", Example_Protect.Run),
            ("repair", "Repair a local workbook.", Example_Repair.Run),
            ("replace", "Replace text in a local workbook.", Example_ReplaceContent.Run),
            ("trim", "Trim content in a local workbook.", Example_TrimContent.Run),
            ("wordcase", "Change word case in a local workbook.", Example_WordCase.Run),
            ("chart", "Export a cloud worksheet chart to an image.", Example_ChartToImage.Run),
            ("upload-download", "Upload and then download a workbook.", Example_UploadDownload.Run),
        };

        public static int Main(string[] args)
        {
            if (args.Length == 0 || IsHelp(args[0]))
            {
                PrintUsage();
                return 0;
            }

            using var client = ExampleSupport.CreateClient();
            var selection = args[0];

            if (selection.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var example in Examples)
                {
                    Console.WriteLine($"== {example.Name} ==");
                    example.Run(client);
                }

                return 0;
            }

            foreach (var example in Examples)
            {
                if (example.Name.Equals(selection, StringComparison.OrdinalIgnoreCase))
                {
                    example.Run(client);
                    return 0;
                }
            }

            Console.Error.WriteLine($"Unknown example: {selection}");
            PrintUsage();
            return 1;
        }

        private static bool IsHelp(string value) =>
            value.Equals("help", StringComparison.OrdinalIgnoreCase) ||
            value.Equals("-h", StringComparison.OrdinalIgnoreCase) ||
            value.Equals("--help", StringComparison.OrdinalIgnoreCase) ||
            value.Equals("list", StringComparison.OrdinalIgnoreCase);

        private static void PrintUsage()
        {
            Console.WriteLine("Usage: dotnet run -- <example>");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            foreach (var example in Examples)
            {
                Console.WriteLine($"  {example.Name,-16} {example.Description}");
            }

            Console.WriteLine($"  {"all",-16} Run every example in order.");
        }
    }
}
