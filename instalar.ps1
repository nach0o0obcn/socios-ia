# Instala (o actualiza) la oficina virtual "Socios" en este PC.
#   - Instalacion nueva: copia la oficina VACIA (sin datos) a la carpeta que elijas, compila la app y crea el icono "Socios".
#   - Si en esa carpeta ya hay una oficina: solo actualiza el codigo (app, sala, avatares). Tus datos no se tocan.
# Uso: doble clic en INSTALAR.cmd, o:
#   powershell -ExecutionPolicy Bypass -File instalar.ps1 [-Destino "C:\ruta\Mi Oficina"] [-NombreAcceso Socios] [-SinAcceso]
param(
  [string]$Destino,
  [string]$NombreAcceso = 'Socios',
  [switch]$SinAcceso
)
$ErrorActionPreference = 'Stop'
# Cualquier error se explica en una linea, sin volcados tecnicos
trap {
  Write-Host ''
  Write-Host "  No se pudo instalar: $($_.Exception.Message)" -ForegroundColor Red
  Write-Host '  Si no sabes como seguir, abre un "Issue" en la pagina de GitHub del proyecto y pega este mensaje.'
  Write-Host ''
  exit 1
}
$repo = Split-Path -Parent $MyInvocation.MyCommand.Path
$plantilla = Join-Path $repo 'plantilla'
if (-not (Test-Path (Join-Path $plantilla 'SOCIOS IA\junta.js'))) {
  if ($repo -match '\\(Temp|AppData\\Local\\Temp)\\') { throw "Parece que lo abriste sin descomprimir el ZIP. Haz clic derecho en el ZIP > 'Extraer todo...' y ejecuta INSTALAR.cmd desde la carpeta extraida." }
  throw "No encuentro la carpeta 'plantilla' junto a instalar.ps1. Descarga el proyecto completo y vuelve a intentarlo."
}
if ([Environment]::OSVersion.Platform -ne 'Win32NT') { throw 'Socios funciona solo en Windows 10 u 11.' }
# Archivos descargados de internet: se desbloquean para que Windows no los frene
Get-ChildItem -LiteralPath $repo -Recurse -File -ErrorAction SilentlyContinue | Unblock-File -ErrorAction SilentlyContinue

Write-Host ''
Write-Host '  Socios - oficina virtual con junta de socios IA' -ForegroundColor Cyan
Write-Host ''

$interactivo = -not $Destino
if (-not $Destino) {
  $porDefecto = Join-Path ([Environment]::GetFolderPath('Desktop')) 'Mi Oficina'
  $r = Read-Host "  Carpeta donde instalar la oficina [Enter = $porDefecto]"
  $Destino = if ($r.Trim()) { $r.Trim().Trim('"') } else { $porDefecto }
}
$Destino = [IO.Path]::GetFullPath($Destino)
if (($Destino.TrimEnd('\') + '\').StartsWith($repo.TrimEnd('\') + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Instala la oficina fuera de la carpeta del repositorio (asi tus datos nunca se suben a GitHub).' }

$existe = Test-Path (Join-Path $Destino 'SOCIOS IA\junta.js')
if ($existe) {
  Write-Host "  Ya hay una oficina en $Destino : actualizo solo el codigo, tus datos no se tocan." -ForegroundColor Yellow
  $codigo = 'SOCIOS IA\App\Socios.cs', 'SOCIOS IA\App\Motores.cs', 'SOCIOS IA\App\Conexiones.cs', 'SOCIOS IA\Sala\control.js', 'SOCIOS IA\Sala\control.css', 'SOCIOS IA\App\build.ps1', 'SOCIOS IA\Sala\socios.html', 'SOCIOS IA\Sala\sala3d.html', 'SOCIOS IA\Sala\plano.html', 'SOCIOS IA\Sala\movil.css', 'SOCIOS IA\Sala\sala.css', 'SOCIOS IA\Sala\interior.js', 'SOCIOS IA\plantillas\CLAUDE.md'
  $codigo += Get-ChildItem -LiteralPath (Join-Path $plantilla 'SOCIOS IA\Sala\three') -File | ForEach-Object { 'SOCIOS IA\Sala\three\' + $_.Name }
  foreach ($c in $codigo) {
    $o = Join-Path $plantilla $c; $d = Join-Path $Destino $c
    New-Item -ItemType Directory -Force (Split-Path $d) | Out-Null
    if (Test-Path $d) {
      $hist = Join-Path $Destino ("Documentos\99_Archivo_Historico\codigo_anterior_" + (Get-Date -Format 'yyyy-MM-dd'))
      New-Item -ItemType Directory -Force $hist | Out-Null
      Copy-Item -LiteralPath $d (Join-Path $hist (Split-Path $c -Leaf)) -Force
    }
    Copy-Item -LiteralPath $o $d -Force
  }
  foreach ($c in 'SOCIOS IA\Sala\avatares', 'SOCIOS IA\Sala\referencias') {
    Get-ChildItem -LiteralPath (Join-Path $plantilla $c) -File | ForEach-Object {
      $d = Join-Path (Join-Path $Destino $c) $_.Name
      if (-not (Test-Path -LiteralPath $d)) { New-Item -ItemType Directory -Force (Split-Path $d) | Out-Null; Copy-Item -LiteralPath $_.FullName $d }
    }
  }
} else {
  Write-Host "  Instalando la oficina vacia en $Destino ..."
  New-Item -ItemType Directory -Force $Destino | Out-Null
  Get-ChildItem -LiteralPath $plantilla -Force | ForEach-Object { Copy-Item -LiteralPath $_.FullName (Join-Path $Destino $_.Name) -Recurse -Force }
  Get-ChildItem -LiteralPath $Destino -Recurse -Force -Filter '.gitkeep' | Remove-Item -Force
}

Write-Host '  Compilando la app Socios...'
$build = Join-Path $Destino 'SOCIOS IA\App\build.ps1'
if ($SinAcceso) { & $build -SinAcceso } else { & $build -NombreAcceso $NombreAcceso }

# Claude Code hace falta para que los socios respondan
$local = [Environment]::GetFolderPath('LocalApplicationData'); $home2 = [Environment]::GetFolderPath('UserProfile')
$claude = @((Join-Path $local 'Claude-Data'), (Join-Path $local 'Packages\Claude_pzs8sxrjxfjjc\LocalCache\Local\Claude-Data'), (Join-Path $home2 '.local\bin'), (Join-Path $local 'Programs\claude')) |
  Where-Object { Test-Path $_ } | ForEach-Object { Get-ChildItem $_ -Recurse -Filter claude.exe -ErrorAction SilentlyContinue } | Select-Object -First 1
if (-not $claude) { $claude = Get-Command claude.exe -ErrorAction SilentlyContinue }
if (-not $claude) { $claude = Test-Path (Join-Path $env:APPDATA 'npm\node_modules\@anthropic-ai\claude-code\bin\claude.exe') }

Write-Host ''
Write-Host '  Listo.' -ForegroundColor Green
if (-not $SinAcceso) { Write-Host "  Abre la oficina con el icono '$NombreAcceso' del escritorio." }
if ($existe) { Write-Host '  Tus socios, actas, chats y documentos siguen como estaban.' }
else { Write-Host '  La primera vez te pedira los datos de tu empresa: con eso los socios empiezan a trabajar.' }
if (-not $claude) {
  Write-Host ''
  Write-Host '  OJO: no encuentro Claude Code en este PC. Los socios lo necesitan para responder.' -ForegroundColor Yellow
  Write-Host '  Instala la app de Claude (https://claude.ai/download) o Claude Code:  irm https://claude.ai/install.ps1 | iex'
}
Write-Host ''
if ($interactivo -and -not $SinAcceso) {
  $r = Read-Host '  Abrir la oficina ahora? [S/n]'
  if ($r -notmatch '^\s*[nN]') { Start-Process -FilePath (Join-Path $Destino 'SOCIOS IA\App\Socios.exe') -WorkingDirectory (Join-Path $Destino 'SOCIOS IA\App') }
}
