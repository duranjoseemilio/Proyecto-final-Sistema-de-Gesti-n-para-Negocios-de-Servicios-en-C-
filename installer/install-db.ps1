<#
.SYNOPSIS
    Crea la base de datos VetCareDB y ajusta la cadena de conexión de VetCareManager.

.DESCRIPTION
    Lo ejecuta el instalador (Inno Setup) al final de la instalación, pero también
    puede ejecutarse a mano. Pasos:
      1. Prueba la conexión a la instancia indicada con autenticación de Windows.
      2. Si VetCareDB NO existe, ejecuta Schema.sql (lote por lote, separando en GO).
         Si ya existe, no la modifica (Schema.sql borra y recrea las tablas).
      3. Escribe la cadena de conexión en appsettings.json de la carpeta de instalación.
    No requiere sqlcmd: usa System.Data.SqlClient, incluido en Windows PowerShell.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File install-db.ps1 -Server ".\SQLEXPRESS" -AppDir "C:\Program Files\VetCareManager"
#>
param(
    [Parameter(Mandatory = $true)] [string] $Server,
    [Parameter(Mandatory = $true)] [string] $AppDir,
    [string] $LogFile = (Join-Path $env:TEMP 'VetCareManager_install_db.log')
)

$ErrorActionPreference = 'Stop'

function Write-Log([string] $message) {
    $line = '{0:yyyy-MM-dd HH:mm:ss}  {1}' -f (Get-Date), $message
    Add-Content -Path $LogFile -Value $line -Encoding UTF8
    Write-Output $line
}

function New-Connection([string] $database) {
    $cs = "Server=$Server;Database=$database;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=15"
    $connection = New-Object System.Data.SqlClient.SqlConnection $cs
    $connection.Open()
    return $connection
}

try {
    Write-Log "Instancia: $Server | Carpeta: $AppDir"

    # 1. Conexión y existencia de la base.
    $master = New-Connection 'master'
    $command = $master.CreateCommand()
    $command.CommandText = "SELECT CASE WHEN DB_ID(N'VetCareDB') IS NULL THEN 0 ELSE 1 END"
    $exists = [int]$command.ExecuteScalar() -eq 1
    $master.Close()

    # 2. Creación con Schema.sql sólo si no existe.
    if ($exists) {
        Write-Log 'VetCareDB ya existe: no se modifica.'
    }
    else {
        $schemaPath = Join-Path $AppDir 'database\Schema.sql'
        $script = [System.IO.File]::ReadAllText($schemaPath, [System.Text.Encoding]::UTF8)
        # Separa lotes por líneas que contienen sólo GO (como lo hacen sqlcmd y SSMS).
        $batches = [System.Text.RegularExpressions.Regex]::Split($script, '^\s*GO\s*$', 'Multiline, IgnoreCase') |
            Where-Object { $_.Trim().Length -gt 0 }

        $connection = New-Connection 'master'
        foreach ($batch in $batches) {
            $cmd = $connection.CreateCommand()
            $cmd.CommandTimeout = 120
            $cmd.CommandText = $batch
            [void]$cmd.ExecuteNonQuery()
        }
        $connection.Close()
        Write-Log "VetCareDB creada con $($batches.Count) lotes de Schema.sql."
    }

    # 3. Cadena de conexión en appsettings.json (se edita como JSON, no como texto).
    $settingsPath = Join-Path $AppDir 'appsettings.json'
    $json = [System.IO.File]::ReadAllText($settingsPath, [System.Text.Encoding]::UTF8) | ConvertFrom-Json
    $json.ConnectionString = "Server=$Server;Database=VetCareDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;"
    $utf8 = New-Object System.Text.UTF8Encoding $false
    [System.IO.File]::WriteAllText($settingsPath, ($json | ConvertTo-Json -Depth 5), $utf8)
    Write-Log 'appsettings.json actualizado.'
    exit 0
}
catch {
    Write-Log "ERROR: $($_.Exception.Message)"
    exit 1
}
