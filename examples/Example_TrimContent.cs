using Aspose.Cells.Cloud;
using Aspose.Cells.Cloud.SDK.Request;

namespace Aspose.Cells.Cloud.SDK.Examples
{
    /// <summary>Trims content in a local workbook.</summary>
    public static class Example_TrimContent
    {
        public static void Run(AsposeCellsCloudClient client)
        {
            var response = client.Do(new TrimCharacterRequest(
                FileParameter.FromPath("BookText.xlsx"))
            {
                TrimLeading = true,
                TrimTrailing = true,
                TrimSpaceBetweenWordTo1 = true,
                TrimNonBreakingSpaces = true,
                RemoveExtraLineBreaks = true,
                RemoveAllLineBreaks = true,
                Worksheet = "Text",
                Range = "J7:J7",
            });

            ExampleSupport.Save(response.Body, "BookText_TrimContent.xlsx");
        }
    }
}
