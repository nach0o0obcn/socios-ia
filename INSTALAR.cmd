@echo off
rem Doble clic para instalar (o actualizar) la oficina virtual Socios en este PC.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0instalar.ps1"
echo.
pause
