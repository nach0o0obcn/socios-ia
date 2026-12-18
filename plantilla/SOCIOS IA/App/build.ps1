# Compila Socios.exe, genera su icono y crea el acceso directo "Socios" en el escritorio.
# Uso: powershell -ExecutionPolicy Bypass -File build.ps1 [-NombreAcceso Socios] [-SinAcceso]   (no necesita instalar nada)
param([string]$NombreAcceso = 'Socios', [switch]$SinAcceso)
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
  $g.FillPath((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 243, 236, 226))), $path)
  $c = $s / 2.0; $tr = $s * 0.22
  $g.FillEllipse((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 200, 162, 122))), [float]($c - $tr), [float]($c - $tr), [float]($tr * 2), [float]($tr * 2))
  $cols = '#1F2937', '#2563EB', '#059669', '#DC2626', '#D97706', '#7C3AED', '#0891B2'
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
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$fw = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
& $csc /nologo /target:winexe /optimize+ /codepage:65001 "/out:$here\Socios.exe" "/win32icon:$here\socios.ico" `
  "/r:$fw\System.Web.Extensions.dll" "/r:$fw\System.Windows.Forms.dll" "/r:$fw\System.Core.dll" "$here\Socios.cs"
if ($LASTEXITCODE -ne 0) { throw "Error al compilar" }

# ---------- Acceso directo en el escritorio ----------
if ($SinAcceso) { "OK: $here\Socios.exe (sin acceso directo)"; return }
$desk = [Environment]::GetFolderPath('Desktop')
$sh = New-Object -ComObject WScript.Shell
$lnk = $sh.CreateShortcut("$desk\$NombreAcceso.lnk")
$lnk.TargetPath = "$here\Socios.exe"
$lnk.WorkingDirectory = $here
$lnk.IconLocation = "$here\Socios.exe,0"
$lnk.Description = "Oficina virtual: consejo de socios IA"
$lnk.Save()
"OK: $here\Socios.exe  y  $desk\$NombreAcceso.lnk"
