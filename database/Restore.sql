/*
===============================================================================
  VetCareManager - Restauración de VetCareDB desde VetCareDB.bak
  Funciona en cualquier instancia: mueve los archivos .mdf/.ldf a la carpeta de
  datos predeterminada de la instancia destino (WITH MOVE).

  Ejecutar (autenticación de Windows):
    sqlcmd -S .\SQLEXPRESS -E -C -v BakFile="C:\VetCareBackups\VetCareDB.bak" -i database\Restore.sql

  IMPORTANTE: el servicio de SQL Server debe poder LEER el archivo .bak.
  Si está en Escritorio/Documentos, cópielo antes a C:\VetCareBackups\.
  ADVERTENCIA: reemplaza la base VetCareDB existente (WITH REPLACE).

  Los nombres lógicos VetCareDB y VetCareDB_log son los que SQL Server asigna
  al ejecutar "CREATE DATABASE VetCareDB" en Schema.sql.
===============================================================================
*/
:setvar BakFile "C:\VetCareBackups\VetCareDB.bak"
SET NOCOUNT ON;
GO

IF DB_ID(N'VetCareDB') IS NOT NULL
    ALTER DATABASE VetCareDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

DECLARE @dataPath NVARCHAR(400) = CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(400));
DECLARE @logPath  NVARCHAR(400) = CAST(SERVERPROPERTY('InstanceDefaultLogPath')  AS NVARCHAR(400));
DECLARE @mdf NVARCHAR(500) = @dataPath + N'VetCareDB.mdf';
DECLARE @ldf NVARCHAR(500) = @logPath + N'VetCareDB_log.ldf';

RESTORE DATABASE VetCareDB
FROM DISK = N'$(BakFile)'
WITH REPLACE, CHECKSUM, STATS = 10,
     MOVE N'VetCareDB' TO @mdf,
     MOVE N'VetCareDB_log' TO @ldf;
GO

IF DB_ID(N'VetCareDB') IS NOT NULL
    ALTER DATABASE VetCareDB SET MULTI_USER;
GO

PRINT N'VetCareDB restaurada correctamente.';
GO
