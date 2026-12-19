# Compila Socios.exe, genera su icono y crea el acceso directo "Socios" en el escritorio.
# Uso: powershell -ExecutionPolicy Bypass -File build.ps1 [-NombreAcceso Socios] [-SinAcceso]   (no necesita instalar nada)
param([string]$NombreAcceso = 'Socios', [switch]$SinAcceso, [switch]$Escritorio)
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
Add-Type -AssemblyName System.Drawing

# ---------- Icono: mesa redonda vista desde arriba con 7 asientos de colores ----------
function New-IconPng([int]$s) {
  $bmp = New-Object System.Drawing.Bitmap $s, $s
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.SmoothingMode = 'AntiAlias'
  $g.Clear([System.Drawing.Color]::Transparent)
  $r = [int]($s * 0.22)
  $path = New-Object System.Drawing.Drawing2D.GraphicsPath
  $w = $s - 1
  $path.AddArc(0, 0, $r, $r, 180, 90); $path.AddArc($w - $r, 0, $r, $r, 270, 90)
  $path.AddArc($w - $r, $w - $r, $r, $r, 0, 90); $path.AddArc(0, $w - $r, $r, $r, 90, 90); $path.CloseFigure()
  $g.FillPath((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 13, 30, 48))), $path)
  $c = $s / 2.0; $tr = $s * 0.22
  $g.FillEllipse((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 90, 229, 200))), [float]($c - $tr), [float]($c - $tr), [float]($tr * 2), [float]($tr * 2))
  $cols = '#FBD49A', '#FFF1DB', '#A1F4DF', '#60DDCF', '#50BFE5', '#A8D9FF', '#FFF1DB'
  for ($i = 0; $i -lt 7; $i++) {
    $a = [Math]::PI / 2 + $i * 2 * [Math]::PI / 7
    $x = $c + [Math]::Cos($a) * $s * 0.34; $y = $c + [Math]::Sin($a) * $s * 0.34; $d = $s * 0.13
    $g.FillEllipse((New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($cols[$i]))), [float]($x - $d / 2), [float]($y - $d / 2), [float]$d, [float]$d)
  }
  $g.Dispose()
  $ms = New-Object System.IO.MemoryStream
  $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
  , $ms.ToArray()
}
$sizes = 256, 64, 48, 32, 16
$pngs = $sizes | % { , (New-IconPng $_) }
$ico = New-Object System.IO.MemoryStream
$bw = New-Object System.IO.BinaryWriter $ico
$bw.Write([UInt16]0); $bw.Write([UInt16]1); $bw.Write([UInt16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
  $sz = $sizes[$i]; $len = $pngs[$i].Length
  $bw.Write([byte]($(if ($sz -ge 256) { 0 } else { $sz }))); $bw.Write([byte]($(if ($sz -ge 256) { 0 } else { $sz })))
  $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([UInt16]1); $bw.Write([UInt16]32)
  $bw.Write([UInt32]$len); $bw.Write([UInt32]$offset); $offset += $len
}
foreach ($p in $pngs) { $bw.Write($p) }
$bw.Flush(); [IO.File]::WriteAllBytes("$here\socios.ico", $ico.ToArray())
Copy-Item "$here\socios.ico" "$here\..\Sala\socios.ico" -Force

# ---------- Compilar ----------
$fw = @("$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319", "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319") |
  Where-Object { Test-Path "$_\csc.exe" } | Select-Object -First 1
if (-not $fw) { throw "No encuentro .NET Framework 4 (csc.exe). Viene con Windows 10/11; si falta, activalo en 'Activar o desactivar las caracteristicas de Windows'." }
$csc = "$fw\csc.exe"
$out = "$here\Socios.exe"
$resource = @()
if ($Escritorio) {
  $SinAcceso = $true
  $template = (Resolve-Path "$here\..\..").Path
  $out = Join-Path (Split-Path $template) 'Socios.exe'
  # Empaquetar solo la plantilla del repositorio, nunca una oficina activa.
  if ((Split-Path $template -Leaf) -ne 'plantilla' -or
      (Test-Path "$template\SOCIOS IA\empresa.json") -or (Test-Path "$template\SOCIOS IA\Chat") -or
      (Test-Path "$template\CLAUDE.md")) { throw 'Usa una plantilla vacia para el ejecutable de escritorio.' }
  Add-Type -AssemblyName System.IO.Compression.FileSystem
  $tmp = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString() + '.zip')
  $archive = [IO.Compression.ZipFile]::Open($tmp, 'Create')
  try {
    Get-ChildItem -LiteralPath $template -File -Recurse -Force | ForEach-Object {
      $key = $_.FullName.Substring($template.Length + 1).Replace('\','/')
      if (!$key.StartsWith('SOCIOS IA/App/') -and $_.Name -notin 'desktop.ini','Thumbs.db') {
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $_.FullName, $key) | Out-Null
      }
    }
  } finally { $archive.Dispose() }
  $resource = @("/resource:$tmp,Oficina.zip")
}
# Si la app que se va a reemplazar esta abierta, se cierra (si no, el .exe esta bloqueado y la actualizacion falla)
Get-Process Socios -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $out } | ForEach-Object {
  Write-Host "  Cerrando la app Socios abierta para actualizarla..."
  $_ | Stop-Process -Force; Start-Sleep -Milliseconds 800
}
try {
  & $csc /nologo /target:winexe /optimize+ /codepage:65001 "/out:$out" "/win32icon:$here\socios.ico" @resource `
    "/r:$fw\System.Web.Extensions.dll" "/r:$fw\System.Windows.Forms.dll" "/r:$fw\System.Core.dll" "/r:$fw\System.IO.Compression.dll" "/r:$fw\System.Security.dll" `
    "$here\Socios.cs" "$here\Motores.cs" "$here\Conexiones.cs"
  if ($LASTEXITCODE -ne 0) { throw "Error al compilar" }
} finally { if ($Escritorio) { Remove-Item -LiteralPath $tmp } }

# ---------- Acceso directo en el escritorio ----------
if ($SinAcceso) { "OK: $out (sin acceso directo)"; return }
$desk = [Environment]::GetFolderPath('Desktop')
$sh = New-Object -ComObject WScript.Shell
$lnk = $sh.CreateShortcut("$desk\$NombreAcceso.lnk")
$lnk.TargetPath = "$here\Socios.exe"
$lnk.WorkingDirectory = $here
$lnk.IconLocation = "$here\Socios.exe,0"
$lnk.Description = "Oficina virtual: consejo de socios IA"
$lnk.Save()
"OK: $here\Socios.exe  y  $desk\$NombreAcceso.lnk"
