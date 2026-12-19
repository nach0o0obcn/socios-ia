@echo off
rem Compila la plantilla local sin instalar ni abrir la oficina.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0plantilla\SOCIOS IA\App\build.ps1" -Escritorio
if errorlevel 1 (
  echo No se pudo crear Socios.exe. Revisa el error anterior.
  pause
  exit /b 1
)
echo Copia Socios.exe al escritorio con el nombre Socios IA.exe.
pause
