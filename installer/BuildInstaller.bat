@echo off
rem ==========================================================================
rem  Genera installer\Output\VetCareManagerSetup.exe
rem  1. Publica la aplicacion para win-x64 dependiente del runtime de .NET 10
rem     (el instalador descarga el runtime si el equipo no lo tiene).
rem  2. Compila VetCareManager.iss con Inno Setup 6 (ISCC.exe).
rem  Requisitos: .NET 10 SDK e Inno Setup 6 (winget install JRSoftware.InnoSetup).
rem ==========================================================================
setlocal
pushd "%~dp0.."

if exist "installer\publish" rmdir /s /q "installer\publish"
dotnet publish VetCare.UI\VetCare.UI.csproj -c Release -r win-x64 --self-contained false -o installer\publish
if errorlevel 1 goto :error

set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=ISCC.exe"

"%ISCC%" /Q installer\VetCareManager.iss
if errorlevel 1 goto :error

echo.
echo Instalador generado: installer\Output\VetCareManagerSetup.exe
popd
exit /b 0

:error
echo.
echo ERROR: no se pudo publicar la aplicacion o compilar el instalador.
popd
exit /b 1
