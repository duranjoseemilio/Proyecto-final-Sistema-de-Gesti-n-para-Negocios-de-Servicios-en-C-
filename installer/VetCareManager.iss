; =============================================================================
;  VetCareManager - Instalador (Inno Setup 6)
;  Instala la aplicación, los scripts SQL, el respaldo .bak, la muestra CSV y los
;  manuales, y opcionalmente crea la base de datos VetCareDB en SQL Server.
;  La aplicación depende del .NET 10 Desktop Runtime: si el equipo no lo tiene,
;  el instalador lo descarga de Microsoft y lo instala automáticamente. Así el
;  instalador pesa unos 4 MB en lugar de 37 MB.
;
;  Compilar:  installer\BuildInstaller.bat   (publica y luego ejecuta ISCC)
; =============================================================================
#define AppName "VetCareManager"
#define AppVersion "1.2.0"
#define AppPublisher "Equipo D"
#define AppExe "VetCare.UI.exe"
#define PublishDir "publish"
#define RuntimeUrl "https://aka.ms/dotnet/10.0/windowsdesktop-runtime-win-x64.exe"
#define RuntimeFile "windowsdesktop-runtime-10-win-x64.exe"
#ifndef PrivReq
  #define PrivReq "admin"
#endif

[Setup]
AppId={{8F3C2A10-6D4B-4E21-9A77-1B2C3D4E5F60}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
OutputDir=Output
OutputBaseFilename=VetCareManagerSetup
SetupIconFile=..\VetCare.UI\vetcare.ico
UninstallDisplayIcon={app}\{#AppExe}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired={#PrivReq}
MinVersion=10.0

[Languages]
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
es.DesktopIcon=Crear acceso directo en el escritorio
en.DesktopIcon=Create a desktop shortcut
es.Shortcuts=Accesos directos:
en.Shortcuts=Shortcuts:
es.CreateDb=Crear la base de datos VetCareDB con datos de prueba (requiere SQL Server)
en.CreateDb=Create the VetCareDB database with sample data (requires SQL Server)
es.Database=Base de datos:
en.Database=Database:
es.SqlTitle=SQL Server
en.SqlTitle=SQL Server
es.SqlCaption=Instancia donde se creará VetCareDB
en.SqlCaption=Instance where VetCareDB will be created
es.SqlDescription=Se usará autenticación de Windows. Ejemplos: .\SQLEXPRESS (SQL Server Express) o localhost (instancia predeterminada).
en.SqlDescription=Windows authentication will be used. Examples: .\SQLEXPRESS (SQL Server Express) or localhost (default instance).
es.SqlServer=Servidor\Instancia:
en.SqlServer=Server\Instance:
es.CreatingDb=Creando la base de datos VetCareDB...
en.CreatingDb=Creating the VetCareDB database...
es.DbFailed=No se pudo crear o verificar la base de datos en %1.%n%nLa aplicación quedó instalada. Puede crear la base después ejecutando database\Schema.sql en SSMS o restaurando database\VetCareDB.bak (ver el Manual de instalación).%n%nDetalle: %2
en.DbFailed=The database could not be created or verified on %1.%n%nThe application was installed. You can create it later by running database\Schema.sql in SSMS or restoring database\VetCareDB.bak (see the installation manual).%n%nDetail: %2
es.Launch=Iniciar VetCareManager
en.Launch=Launch VetCareManager
es.Manuals=Manuales
en.Manuals=Manuals
es.RuntimeTitle=Descargando .NET 10 Desktop Runtime
en.RuntimeTitle=Downloading .NET 10 Desktop Runtime
es.RuntimeDescription=VetCareManager necesita el entorno de ejecución de .NET 10 (unos 60 MB, descarga oficial de Microsoft).
en.RuntimeDescription=VetCareManager requires the .NET 10 runtime (about 60 MB, official Microsoft download).
es.RuntimeInstalling=Instalando .NET 10 Desktop Runtime...
en.RuntimeInstalling=Installing .NET 10 Desktop Runtime...
es.RuntimeFailed=No se pudo instalar el .NET 10 Desktop Runtime (código %1).%n%nInstálelo manualmente desde https://dotnet.microsoft.com/download/dotnet/10.0 y vuelva a ejecutar este instalador.
en.RuntimeFailed=The .NET 10 Desktop Runtime could not be installed (code %1).%n%nInstall it manually from https://dotnet.microsoft.com/download/dotnet/10.0 and run this setup again.
es.RuntimeDownloadFailed=No se pudo descargar el .NET 10 Desktop Runtime: %1%n%nRevise la conexión a Internet o instálelo manualmente desde https://dotnet.microsoft.com/download/dotnet/10.0
en.RuntimeDownloadFailed=The .NET 10 Desktop Runtime could not be downloaded: %1%n%nCheck the Internet connection or install it manually from https://dotnet.microsoft.com/download/dotnet/10.0
es.Uninstall=Desinstalar VetCareManager
en.Uninstall=Uninstall VetCareManager

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"; GroupDescription: "{cm:Shortcuts}"
Name: "createdb"; Description: "{cm:CreateDb}"; GroupDescription: "{cm:Database}"

[Files]
; Aplicación publicada (incluye appsettings.json; el runtime de .NET se instala aparte si falta).
Source: "{#PublishDir}\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: recursesubdirs ignoreversion
; Base de datos: script de creación, respaldo/restauración y respaldo real.
Source: "..\database\Schema.sql"; DestDir: "{app}\database"; Flags: ignoreversion
Source: "..\database\Backup.sql"; DestDir: "{app}\database"; Flags: ignoreversion
Source: "..\database\Restore.sql"; DestDir: "{app}\database"; Flags: ignoreversion
Source: "..\database\VetCareDB.bak"; DestDir: "{app}\database"; Flags: ignoreversion skipifsourcedoesntexist
Source: "install-db.ps1"; DestDir: "{app}\database"; Flags: ignoreversion
; Muestra de importación y manuales.
Source: "..\samples\catalogo.csv"; DestDir: "{app}\samples"; Flags: ignoreversion
Source: "..\docs\*.docx"; DestDir: "{app}\docs"; Flags: ignoreversion skipifsourcedoesntexist
Source: "..\docs\Guia_Pruebas_SQL.md"; DestDir: "{app}\docs"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{group}\{cm:Manuals}"; Filename: "{app}\docs"
Name: "{group}\{cm:Uninstall}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:Launch}"; Flags: postinstall nowait skipifsilent

[Code]
var
  SqlPage: TInputQueryWizardPage;
  DownloadPage: TDownloadWizardPage;

{ Página para indicar la instancia de SQL Server (sólo si se eligió crear la BD). }
procedure InitializeWizard;
begin
  SqlPage := CreateInputQueryPage(wpSelectTasks,
    CustomMessage('SqlTitle'), CustomMessage('SqlCaption'), CustomMessage('SqlDescription'));
  SqlPage.Add(CustomMessage('SqlServer'), False);
  SqlPage.Values[0] := '.\SQLEXPRESS';
  DownloadPage := CreateDownloadPage(CustomMessage('RuntimeTitle'), CustomMessage('RuntimeDescription'), nil);
end;

{ Indica si el equipo ya tiene algún .NET 10 Desktop Runtime (Microsoft.WindowsDesktop.App 10.x). }
function IsDesktopRuntimeInstalled: Boolean;
var
  FindRec: TFindRec;
begin
#ifdef ForceRuntimeDownload
  Result := False;
#else
  Result := FindFirst(ExpandConstant('{commonpf64}\dotnet\shared\Microsoft.WindowsDesktop.App\10.*'), FindRec);
  if Result then
    FindClose(FindRec);
#endif
end;

{ Antes de copiar archivos: si falta el runtime, lo descarga de Microsoft y lo instala.
  Funciona también en modo silencioso (/VERYSILENT). Devolver texto cancela la instalación. }
function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  Code: Integer;
begin
  Result := '';
  if IsDesktopRuntimeInstalled then
    Exit;

  if not WizardSilent then
  begin
    DownloadPage.Clear;
    DownloadPage.Add('{#RuntimeUrl}', '{#RuntimeFile}', '');
    DownloadPage.Show;
  end;
  try
    try
      if WizardSilent then
        DownloadTemporaryFile('{#RuntimeUrl}', '{#RuntimeFile}', '', nil)
      else
        DownloadPage.Download;
#ifdef TestDownloadOnly
      Exit;
#endif
      if not WizardSilent then
        DownloadPage.SetText(CustomMessage('RuntimeInstalling'), '');
      if not Exec(ExpandConstant('{tmp}\{#RuntimeFile}'), '/install /quiet /norestart', '', SW_HIDE,
                  ewWaitUntilTerminated, Code) then
        Code := -1;
      { 0 = instalado, 3010 = requiere reinicio, 1638 = ya existe una versión igual o mayor }
      if Code = 3010 then
        NeedsRestart := True
      else if (Code <> 0) and (Code <> 1638) then
        Result := FmtMessage(CustomMessage('RuntimeFailed'), [IntToStr(Code)]);
    except
      Result := FmtMessage(CustomMessage('RuntimeDownloadFailed'), [GetExceptionMessage]);
    end;
  finally
    if not WizardSilent then
      DownloadPage.Hide;
  end;
end;

function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := (PageID = SqlPage.ID) and not WizardIsTaskSelected('createdb');
end;

{ Después de copiar archivos: ejecuta install-db.ps1, que crea VetCareDB sólo si
  no existe y escribe la cadena de conexión en appsettings.json. }
procedure CurStepChanged(CurStep: TSetupStep);
var
  Server, LogFile, Params: String;
  Code: Integer;
  LogText: AnsiString;
begin
  if (CurStep <> ssPostInstall) or not WizardIsTaskSelected('createdb') then
    Exit;

  Server := Trim(SqlPage.Values[0]);
  if Server = '' then
    Server := '.\SQLEXPRESS';
  LogFile := ExpandConstant('{tmp}\install-db.log');
  WizardForm.StatusLabel.Caption := CustomMessage('CreatingDb');

  Params := '-NoProfile -ExecutionPolicy Bypass -File "' + ExpandConstant('{app}\database\install-db.ps1') + '"' +
            ' -Server "' + Server + '" -AppDir "' + ExpandConstant('{app}') + '" -LogFile "' + LogFile + '"';

  if not Exec(ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe'), Params, '', SW_HIDE,
              ewWaitUntilTerminated, Code) or (Code <> 0) then
  begin
    if not LoadStringFromFile(LogFile, LogText) then
      LogText := 'powershell.exe';
    MsgBox(FmtMessage(CustomMessage('DbFailed'), [Server, String(LogText)]), mbError, MB_OK);
  end;
end;
