$ErrorActionPreference = 'Stop'
$app = Join-Path (Split-Path $PSScriptRoot) 'plantilla\SOCIOS IA\App'
$fw = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$exe = Join-Path ([IO.Path]::GetTempPath()) ('SociosTests-' + [guid]::NewGuid().ToString('N') + '.exe')
try {
  & "$fw\csc.exe" /nologo /target:exe /main:ControlTests /codepage:65001 "/out:$exe" `
      "/r:$fw\System.Web.Extensions.dll" "/r:$fw\System.Windows.Forms.dll" "/r:$fw\System.Core.dll" `
      "/r:$fw\System.IO.Compression.dll" "/r:$fw\System.Security.dll" `
      "$app\Socios.cs" "$app\Motores.cs" "$app\Conexiones.cs" "$PSScriptRoot\ControlTests.cs"
  if ($LASTEXITCODE -ne 0) { throw 'Error de compilacion' }
  & $exe
  if ($LASTEXITCODE -ne 0) { throw 'Fallo en las pruebas' }
} finally {
  if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe }
}
