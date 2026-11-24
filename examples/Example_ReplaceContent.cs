using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.DataSources;
using Aspose.Cells.Cloud.SDK.Searcher;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    /// <summary>Replaces text in a local workbook.</summary>
    public static class Example_ReplaceContent
    {
        public static void Run(AsposeCellsCloudClient client)
        {
            // BookText.xlsx contains the word "Bike"; replace it with "Bike Cloud".
            TextSearcher.Replace(
                client,
                new FilePathSource("BookText.xlsx"),
                new FilePathSink("BookText_Replaced.xlsx"),
                "Bike",
                "Bike Cloud");
        }
    }
}
