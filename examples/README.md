# Aspose.Cells Cloud .NET SDK examples

These examples target the new-model .NET SDK (v4.0 API) and replace the legacy
`examples` project from `cells.cloud-sdk-net`.

## Prerequisites

- .NET 8 SDK (the SDK project targets `net8.0`)
- Aspose.Cells Cloud credentials from
  <https://dashboard.aspose.cloud/#/applications>

Set the credentials for the current shell:

PowerShell:

```powershell
$env:ProductClientId="your-client-id"
$env:ProductClientSecret="your-client-secret"
# Optional; defaults to the SDK endpoint when empty.
$env:CellsCloudApiBaseUrl="https://api.aspose.cloud"
```

cmd:

```cmd
set ProductClientId=your-client-id
set ProductClientSecret=your-client-secret
```

Git Bash:

```bash
export ProductClientId=your-client-id
export ProductClientSecret=your-client-secret
```

## Build and run

Run the samples from this directory so the bundled workbooks resolve:

```bash
cd sdks/dotnet_sdk/examples
dotnet run -- quickstart
```

With no argument (or `help`/`list`) the program prints the available samples.
Run every sample in order with:

```bash
dotnet run -- all
```

Available sample names:

| Name | Description |
| --- | --- |
| `quickstart` | Convert a local workbook to PDF. |
| `merge` | Merge local and cloud spreadsheets. |
| `protect` | Protect and unprotect a local workbook. |
| `repair` | Repair a local workbook. |
| `replace` | Replace text in a local workbook. |
| `trim` | Trim content in a local workbook. |
| `wordcase` | Change word case in a local workbook. |
| `chart` | Export a cloud worksheet chart to an image. |
| `upload-download` | Upload and then download a workbook. |

## Sample map

| Legacy sample | New-model API |
| --- | --- |
| `Example_QuickStart.cs` | `Conversion.Convert` |
| `Example_MergeSpreadsheet.cs` | `DataProcessor.MergeSpreadsheet`, `DataProcessor.MergeRemoteSpreadsheet`, `MergeSpreadsheetsInRemoteFolderRequest` |
| `Example_Protect.cs` | `ProtectSpreadsheetRequest`, `UnprotectSpreadsheetRequest` |
| `Example_Repair.cs` | `PostRepairRequest` |
| `Example_ReplaceContent .cs` | `TextSearcher.Replace` |
| `Example_TrimContent.cs` | `TrimCharacterRequest` |
| `Example_WordCase.cs` | `UpdateWordCaseRequest` |
| `Example_ChartToImage.cs` | `ExportChartAsFormatRequest` |
| `Program.cs` (download) | `UploadFileRequest`, `DownloadFileRequest` |

## What changed in the new model

- Input and output are expressed with `DataSources.DataSource` /
  `DataSources.DataSink` (`FilePathSource`, `BytesSource`, `StreamSource`,
  `FilePathSink`, `BytesSink`, `StreamSink`) instead of writing the returned
  `Stream` to a `LocalOutPath`.
- The convenience facades (`Converter`, `DataProcessing`, `Editor`, `Searcher`,
  `Cleansing`) wrap the generated requests and write the response bytes to a
  sink.
- Raw operations use the generated `Aspose.Cells.Cloud.SDK.Request` classes
  with `client.Do(...)`. The client throws `SDKException` for non-2xx responses.
- v4.0 endpoints that return a workbook as raw bytes can be written directly;
  legacy endpoints such as repair still return base64 `FileInfo` content.
- The legacy multi-file local merge (a map of file names to streams) is no
  longer part of the generated API; the sample merges the worksheets of one
  local workbook instead.

## Notes

- Outputs are written to the current directory.
- `Example_ChartToImage` and `Example_UploadDownload` use the cloud folder
  `NetSDK`; `Example_MergeSpreadsheet` uses `RemoteFolder`, `RemoteFolder1`,
  and `RemoteFolder2`.
- Several samples upload files and modify cloud storage. Use a test account.
