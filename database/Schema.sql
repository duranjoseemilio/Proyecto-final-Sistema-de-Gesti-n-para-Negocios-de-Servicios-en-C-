/*
===============================================================================
  VetCareManager - Creación de base de datos, tablas, llaves y datos de prueba
  Motor: Microsoft SQL Server (2019 o superior)
  Ejecutar con: sqlcmd -S localhost -U sa -P <password> -i database\Schema.sql
  o desde SQL Server Management Studio (SSMS).
===============================================================================
*/
SET NOCOUNT ON;
GO

IF DB_ID(N'VetCareDB') IS NULL
BEGIN
    CREATE DATABASE VetCareDB;
END;
GO

USE VetCareDB;
GO

-- Se eliminan en orden inverso a las llaves foráneas para poder re-ejecutar el script.
IF OBJECT_ID(N'dbo.OrderDetails', N'U') IS NOT NULL DROP TABLE dbo.OrderDetails;
IF OBJECT_ID(N'dbo.ServiceOrders', N'U') IS NOT NULL DROP TABLE dbo.ServiceOrders;
IF OBJECT_ID(N'dbo.CatalogItems', N'U') IS NOT NULL DROP TABLE dbo.CatalogItems;
IF OBJECT_ID(N'dbo.Technicians', N'U') IS NOT NULL DROP TABLE dbo.Technicians;
IF OBJECT_ID(N'dbo.Pets', N'U') IS NOT NULL DROP TABLE dbo.Pets;
IF OBJECT_ID(N'dbo.Clients', N'U') IS NOT NULL DROP TABLE dbo.Clients;
GO

CREATE TABLE dbo.Clients
(
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clients PRIMARY KEY,
    Name        NVARCHAR(120) NOT NULL,
    Phone       NVARCHAR(30)  NULL,
    Email       NVARCHAR(120) NULL,
    [Address]   NVARCHAR(250) NULL,
    IsActive    BIT NOT NULL CONSTRAINT DF_Clients_IsActive DEFAULT (1),
    CreatedAt   DATETIME2(0) NOT NULL CONSTRAINT DF_Clients_CreatedAt DEFAULT (SYSDATETIME())
);
GO

CREATE TABLE dbo.Pets
(
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Pets PRIMARY KEY,
    ClientId    INT NOT NULL CONSTRAINT FK_Pets_Clients FOREIGN KEY REFERENCES dbo.Clients(Id),
    Name        NVARCHAR(80) NOT NULL,
    Species     NVARCHAR(40) NOT NULL,
    Breed       NVARCHAR(60) NULL,
    BirthDate   DATE NULL,
    IsActive    BIT NOT NULL CONSTRAINT DF_Pets_IsActive DEFAULT (1)
);
GO

CREATE TABLE dbo.Technicians
(
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Technicians PRIMARY KEY,
    Name        NVARCHAR(120) NOT NULL,
    Specialty   NVARCHAR(80) NULL,
    IsActive    BIT NOT NULL CONSTRAINT DF_Technicians_IsActive DEFAULT (1)
);
GO

CREATE TABLE dbo.CatalogItems
(
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CatalogItems PRIMARY KEY,
    Code        NVARCHAR(40) NOT NULL CONSTRAINT UQ_CatalogItems_Code UNIQUE,
    Name        NVARCHAR(120) NOT NULL,
    Category    NVARCHAR(60) NULL,
    Price       DECIMAL(18,2) NOT NULL CONSTRAINT CK_CatalogItems_Price CHECK (Price >= 0),
    Kind        NVARCHAR(20) NOT NULL CONSTRAINT DF_CatalogItems_Kind DEFAULT (N'Estandar'),
    IsActive    BIT NOT NULL CONSTRAINT DF_CatalogItems_IsActive DEFAULT (1),
    UpdatedAt   DATETIME2(0) NOT NULL CONSTRAINT DF_CatalogItems_UpdatedAt DEFAULT (SYSDATETIME())
);
GO

CREATE TABLE dbo.ServiceOrders
(
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ServiceOrders PRIMARY KEY,
    Folio         NVARCHAR(30) NOT NULL CONSTRAINT UQ_ServiceOrders_Folio UNIQUE,
    ClientId      INT NOT NULL CONSTRAINT FK_ServiceOrders_Clients FOREIGN KEY REFERENCES dbo.Clients(Id),
    PetId         INT NOT NULL CONSTRAINT FK_ServiceOrders_Pets FOREIGN KEY REFERENCES dbo.Pets(Id),
    TechnicianId  INT NOT NULL CONSTRAINT FK_ServiceOrders_Technicians FOREIGN KEY REFERENCES dbo.Technicians(Id),
    ScheduledAt   DATETIME2(0) NOT NULL,
    FinishedAt    DATETIME2(0) NULL,
    Status        NVARCHAR(20) NOT NULL CONSTRAINT DF_ServiceOrders_Status DEFAULT (N'Pendiente'),
    Urgency       NVARCHAR(20) NOT NULL CONSTRAINT DF_ServiceOrders_Urgency DEFAULT (N'Normal'),
    Diagnosis     NVARCHAR(500) NULL,
    Notes         NVARCHAR(500) NULL,
    Subtotal      DECIMAL(18,2) NOT NULL CONSTRAINT DF_ServiceOrders_Subtotal DEFAULT (0),
    Tax           DECIMAL(18,2) NOT NULL CONSTRAINT DF_ServiceOrders_Tax DEFAULT (0),
    Total         DECIMAL(18,2) NOT NULL CONSTRAINT DF_ServiceOrders_Total DEFAULT (0),
    IsMember      BIT NOT NULL CONSTRAINT DF_ServiceOrders_IsMember DEFAULT (0),
    CreatedAt     DATETIME2(0) NOT NULL CONSTRAINT DF_ServiceOrders_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_ServiceOrders_Status CHECK (Status IN (N'Pendiente', N'EnProceso', N'Finalizada', N'Cancelada')),
    CONSTRAINT CK_ServiceOrders_Urgency CHECK (Urgency IN (N'Normal', N'Urgente', N'Critica'))
);
GO

CREATE TABLE dbo.OrderDetails
(
    Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderDetails PRIMARY KEY,
    OrderId        INT NOT NULL CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY REFERENCES dbo.ServiceOrders(Id) ON DELETE CASCADE,
    CatalogItemId  INT NOT NULL CONSTRAINT FK_OrderDetails_Catalog FOREIGN KEY REFERENCES dbo.CatalogItems(Id),
    Quantity       INT NOT NULL CONSTRAINT CK_OrderDetails_Quantity CHECK (Quantity > 0),
    UnitPrice      DECIMAL(18,2) NOT NULL,
    Discount       DECIMAL(18,2) NOT NULL CONSTRAINT DF_OrderDetails_Discount DEFAULT (0),
    Subtotal       DECIMAL(18,2) NOT NULL,
    CONSTRAINT UQ_OrderDetails_OrderItem UNIQUE (OrderId, CatalogItemId)
);
GO

CREATE INDEX IX_Pets_ClientId ON dbo.Pets(ClientId);
CREATE INDEX IX_ServiceOrders_Schedule ON dbo.ServiceOrders(TechnicianId, ScheduledAt);
CREATE INDEX IX_ServiceOrders_Status ON dbo.ServiceOrders(Status);
CREATE INDEX IX_OrderDetails_OrderId ON dbo.OrderDetails(OrderId);
GO

-------------------------------------------------------------------------------
-- Datos de prueba (IDs explícitos para que las órdenes apunten a registros conocidos)
-------------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Clients ON;
INSERT dbo.Clients (Id, Name, Phone, Email, [Address], IsActive, CreatedAt) VALUES
 (1, N'María López', N'555-0101', N'maria.lopez@example.com', N'Av. Central 12', 1, '2026-11-01T09:00:00'),
 (2, N'Carlos Ramírez', N'555-0102', N'carlos.ramirez@example.com', N'Calle 8 #45', 1, '2026-11-02T10:30:00'),
 (3, N'Ana Torres', N'555-0103', N'ana.torres@example.com', N'Col. Unidos 7', 1, '2026-11-03T11:15:00'),
 (4, N'Jorge Méndez', N'555-0104', N'jorge.mendez@example.com', N'Blvd. Norte 88', 0, '2026-11-04T12:00:00');
SET IDENTITY_INSERT dbo.Clients OFF;
GO

SET IDENTITY_INSERT dbo.Pets ON;
INSERT dbo.Pets (Id, ClientId, Name, Species, Breed, BirthDate, IsActive) VALUES
 (1, 1, N'Luna',   N'Perro', N'Golden Retriever', '2021-04-12', 1),
 (2, 1, N'Milo',   N'Gato',  N'Siamés',           '2022-08-03', 1),
 (3, 2, N'Rocky',  N'Perro', N'Pastor Alemán',    '2019-02-20', 1),
 (4, 3, N'Coco',   N'Ave',   N'Perico',           '2023-01-15', 1),
 (5, 4, N'Bruno',  N'Perro', N'Labrador',         '2020-06-30', 0);
SET IDENTITY_INSERT dbo.Pets OFF;
GO

SET IDENTITY_INSERT dbo.Technicians ON;
INSERT dbo.Technicians (Id, Name, Specialty, IsActive) VALUES
 (1, N'Dra. Elena Ruiz',   N'Medicina general', 1),
 (2, N'Dr. Javier Soto',   N'Cirugía',          1),
 (3, N'Dra. Patricia Vega', N'Dermatología',     1);
SET IDENTITY_INSERT dbo.Technicians OFF;
GO

SET IDENTITY_INSERT dbo.CatalogItems ON;
INSERT dbo.CatalogItems (Id, Code, Name, Category, Price, Kind, IsActive, UpdatedAt) VALUES
 (1, N'SERV-001', N'Consulta general',        N'Consulta',   450.00, N'Estandar', 1, '2026-11-01T08:00:00'),
 (2, N'SERV-002', N'Consulta de urgencia',    N'Consulta',   750.00, N'Express',  1, '2026-11-01T08:00:00'),
 (3, N'SERV-003', N'Vacunación antirrábica',  N'Vacunas',    280.00, N'Estandar', 1, '2026-11-01T08:00:00'),
 (4, N'SERV-004', N'Desparasitación',         N'Tratamientos',320.00, N'Garantia', 1, '2026-11-01T08:00:00'),
 (5, N'INSU-001', N'Jeringa 5 ml',            N'Insumos',     25.50, N'Estandar', 1, '2026-11-01T08:00:00'),
 (6, N'INSU-002', N'Solución fisiológica',    N'Insumos',     45.00, N'Estandar', 1, '2026-11-01T08:00:00'),
 (7, N'INSU-003', N'Antibiótico veterinario', N'Medicamentos',185.00, N'Garantia', 1, '2026-11-01T08:00:00'),
 (8, N'SERV-005', N'Control dermatológico',   N'Consulta',    520.00, N'Garantia', 1, '2026-11-01T08:00:00');
SET IDENTITY_INSERT dbo.CatalogItems OFF;
GO

SET IDENTITY_INSERT dbo.ServiceOrders ON;
INSERT dbo.ServiceOrders
 (Id, Folio, ClientId, PetId, TechnicianId, ScheduledAt, FinishedAt, Status, Urgency, Diagnosis, Notes, Subtotal, Tax, Total, IsMember, CreatedAt)
VALUES
 (1, N'SO-20261126-001', 1, 1, 1, '2026-11-26T09:00:00', '2026-11-26T10:00:00', N'Finalizada', N'Normal', N'Chequeo general', N'Paciente estable', 775.50, 124.08, 899.58, 1, '2026-11-20T09:00:00'),
 (2, N'SO-20261126-002', 2, 3, 2, '2026-11-26T11:30:00', NULL, N'EnProceso', N'Urgente', N'Cojera en extremidad posterior', N'Requiere radiografía', 450.00, 72.00, 522.00, 0, '2026-11-25T14:00:00'),
 (3, N'SO-20261126-003', 3, 4, 3, '2026-11-26T16:00:00', NULL, N'Pendiente', N'Normal', N'Plumas opacas', N'Control dermatológico', 520.00, 83.20, 603.20, 0, '2026-11-26T07:30:00');
SET IDENTITY_INSERT dbo.ServiceOrders OFF;
GO

SET IDENTITY_INSERT dbo.OrderDetails ON;
INSERT dbo.OrderDetails (Id, OrderId, CatalogItemId, Quantity, UnitPrice, Discount, Subtotal) VALUES
 (1, 1, 1, 1, 450.00, 0, 450.00),
 (2, 1, 3, 1, 280.00, 0, 280.00),
 (3, 1, 5, 1,  25.50, 0,  25.50),
 (4, 2, 2, 1, 750.00, 300.00, 450.00),
 (5, 3, 8, 1, 520.00, 0, 520.00);
SET IDENTITY_INSERT dbo.OrderDetails OFF;
GO

-------------------------------------------------------------------------------
-- Órdenes de demostración con fechas RELATIVAS al día en que se ejecuta el
-- script, para que el tablero, el código de colores y el corte de caja del día
-- siempre muestren datos al presentar el sistema.
-------------------------------------------------------------------------------
DECLARE @today DATE = CAST(SYSDATETIME() AS DATE);
DECLARE @d0 DATETIME2(0) = CAST(@today AS DATETIME2(0));
DECLARE @d1 DATETIME2(0) = DATEADD(DAY, 1, @d0);
DECLARE @p0 NVARCHAR(12) = N'SO-' + CONVERT(NVARCHAR(8), @today, 112) + N'-';
DECLARE @p1 NVARCHAR(12) = N'SO-' + CONVERT(NVARCHAR(8), DATEADD(DAY, 1, @today), 112) + N'-';

SET IDENTITY_INSERT dbo.ServiceOrders ON;
INSERT dbo.ServiceOrders
 (Id, Folio, ClientId, PetId, TechnicianId, ScheduledAt, FinishedAt, Status, Urgency, Diagnosis, Notes, Subtotal, Tax, Total, IsMember, CreatedAt)
VALUES
 (4, @p0 + N'001', 1, 2, 1, DATEADD(HOUR, 9, @d0),  DATEADD(MINUTE, 600, @d0), N'Finalizada', N'Normal',  N'Vacunación anual', N'Sin reacciones', 280.00, 44.80, 324.80, 1, @d0),
 (5, @p0 + N'002', 2, 3, 2, DATEADD(HOUR, 12, @d0), NULL, N'EnProceso',  N'Urgente', N'Herida en almohadilla', N'Curación y vendaje', 495.00, 79.20, 574.20, 0, @d0),
 (6, @p1 + N'001', 3, 4, 1, DATEADD(HOUR, 10, @d1), NULL, N'Pendiente',  N'Critica', N'Dificultad respiratoria', N'Atender de inmediato', 862.50, 138.00, 1000.50, 0, @d0),
 (7, @p1 + N'002', 1, 1, 3, DATEADD(HOUR, 17, @d1), NULL, N'Pendiente',  N'Normal',  N'Revisión de piel', N'Seguimiento', 520.00, 83.20, 603.20, 1, @d0);
SET IDENTITY_INSERT dbo.ServiceOrders OFF;

SET IDENTITY_INSERT dbo.OrderDetails ON;
INSERT dbo.OrderDetails (Id, OrderId, CatalogItemId, Quantity, UnitPrice, Discount, Subtotal) VALUES
 (6, 4, 3, 1, 280.00, 0, 280.00),
 (7, 5, 1, 1, 450.00, 0, 450.00),
 (8, 5, 6, 1,  45.00, 0,  45.00),
 (9, 6, 2, 1, 750.00, 0, 862.50),
 (10, 7, 8, 1, 520.00, 0, 520.00);
SET IDENTITY_INSERT dbo.OrderDetails OFF;
GO

PRINT N'VetCareDB creada y cargada correctamente.';
GO
