$path = "d:\repos\Winform RDLC Practice\RDLC-Test\RDLC-Test\SecondRDLC.rdlc"
$content = Get-Content $path
if ($content[-1] -match "</Report>") {
    $params = "  <ReportParameters>
    <ReportParameter Name=`"ImagePath`">
      <DataType>String</DataType>
      <Nullable>true</Nullable>
      <AllowBlank>true</AllowBlank>
      <Prompt>ReportParameter1</Prompt>
    </ReportParameter>
    <ReportParameter Name=`"StartPageNumber`">
      <DataType>String</DataType>
      <Nullable>true</Nullable>
      <AllowBlank>true</AllowBlank>
      <Prompt>ReportParameter1</Prompt>
    </ReportParameter>
    <ReportParameter Name=`"TotalPages`">
      <DataType>String</DataType>
      <Nullable>true</Nullable>
      <AllowBlank>true</AllowBlank>
      <Prompt>ReportParameter1</Prompt>
    </ReportParameter>
  </ReportParameters>"
    $newContent = $content[0..($content.Length-2)] + $params + $content[-1]
    $newContent | Set-Content $path
    Write-Host "Success"
} else {
    Write-Host "Last line was not </Report>. It was: $($content[-1])"
}
