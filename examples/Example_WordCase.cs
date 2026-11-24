using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    /// <summary>Changes the word case of cells in a local workbook.</summary>
    public static class Example_WordCase
    {
        public static void Run(AsposeCellsCloudClient client)
        {
            var response = client.Do(new UpdateWordCaseRequest(
                FileParameter.FromPath("BookText.xlsx"), "ProperCase")
            {
                Worksheet = "Text",
                Range = "J7:J7",
            });

            ExampleSupport.Save(response.Body, "BookText_WordCase.xlsx");
        }
    }
}
