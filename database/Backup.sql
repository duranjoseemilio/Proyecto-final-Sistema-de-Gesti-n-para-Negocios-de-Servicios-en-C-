/*
===============================================================================
  VetCareManager - Respaldo completo de VetCareDB
  Compatible con SQL Server Express (no usa COMPRESSION, que Express no admite).

  Ejecutar (autenticación de Windows):
    sqlcmd -S .\SQLEXPRESS -E -C -i database\Backup.sql

  Para cambiar la carpeta destino:
    sqlcmd -S .\SQLEXPRESS -E -C -v BackupDir="D:\Respaldos" -i database\Backup.sql

  Nota: la carpeta la crea y escribe el SERVICIO de SQL Server, no el usuario.
===============================================================================
*/
:setvar BackupDir "C:\VetCareBackups"
SET NOCOUNT ON;
GO

-- Crea la carpeta destino si no existe (procedimiento extendido de SQL Server).
EXEC master.dbo.xp_create_subdir N'$(BackupDir)';
GO

BACKUP DATABASE VetCareDB
TO DISK = N'$(BackupDir)\VetCareDB.bak'
WITH INIT, CHECKSUM, STATS = 10,
     NAME = N'VetCareDB - respaldo completo';
GO

-- Comprueba que el archivo de respaldo sea legible y que el CHECKSUM sea correcto.
RESTORE VERIFYONLY FROM DISK = N'$(BackupDir)\VetCareDB.bak' WITH CHECKSUM;
GO

PRINT N'Respaldo generado y verificado en $(BackupDir)\VetCareDB.bak';
GO
