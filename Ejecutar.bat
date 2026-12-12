@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"

echo ==========================================
echo   VetCareManager - Ejecutar aplicacion
echo ==========================================
echo.

where dotnet >nul 2>nul
if errorlevel 1 (
    echo [ERROR] No se encontro el SDK de .NET 10.
    echo         Instale el SDK desde https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo Si la aplicacion no conecta con SQL Server, revise ConnectionString en
echo %%AppData%%\VetCareManager\appsettings.json o en la pestana Configuracion.
echo.

echo [1/3] Restaurando paquetes...
dotnet restore VetCareManager.sln
if errorlevel 1 goto :fallo

echo [2/3] Compilando en Release...
dotnet build VetCareManager.sln -c Release --no-restore
if errorlevel 1 goto :fallo

echo [3/3] Iniciando VetCare.UI...
dotnet run --project VetCare.UI -c Release --no-build
if errorlevel 1 goto :fallo

echo.
echo La aplicacion se cerro correctamente.
pause
exit /b 0

:fallo
echo.
echo [ERROR] La operacion anterior fallo. Revise el mensaje de arriba.
echo         Manual: docs\Manual_Tecnico.md
pause
exit /b 1
