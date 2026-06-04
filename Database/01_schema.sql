-- =============================================================
-- Customer Engagement & Service Analytics
-- Database: CustomerSupportDb
-- File: 01_schema.sql  (DDL)
-- Target: Microsoft SQL Server 2019+
-- =============================================================

IF DB_ID('CustomerSupportDb') IS NULL
BEGIN
    CREATE DATABASE CustomerSupportDb;
END
GO

USE CustomerSupportDb;
GO

-- -------------------------------------------------------------
-- Drop existing objects (idempotent)
-- -------------------------------------------------------------
IF OBJECT_ID('dbo.trg_Tickets_UpdatedDate', 'TR') IS NOT NULL DROP TRIGGER dbo.trg_Tickets_UpdatedDate;
IF OBJECT_ID('dbo.Tickets',   'U')  IS NOT NULL DROP TABLE dbo.Tickets;
IF OBJECT_ID('dbo.Customers', 'U')  IS NOT NULL DROP TABLE dbo.Customers;
GO

-- -------------------------------------------------------------
-- Table: Customers
-- -------------------------------------------------------------
CREATE TABLE dbo.Customers
(
    CustomerId    INT IDENTITY(1,1) NOT NULL,
    Name          NVARCHAR(100)     NOT NULL,
    Email         NVARCHAR(150)     NOT NULL,
    PasswordHash  NVARCHAR(MAX)     NOT NULL,
    Role          NVARCHAR(20)      NOT NULL CONSTRAINT DF_Customers_Role DEFAULT ('Customer'),

    CONSTRAINT PK_Customers      PRIMARY KEY CLUSTERED (CustomerId),
    CONSTRAINT UQ_Customers_Email UNIQUE (Email),
    CONSTRAINT CK_Customers_Role  CHECK (Role IN ('Customer','Admin'))
);
GO

-- -------------------------------------------------------------
-- Table: Tickets
-- -------------------------------------------------------------
CREATE TABLE dbo.Tickets
(
    TicketId     INT IDENTITY(1,1) NOT NULL,
    Title        NVARCHAR(150)     NOT NULL,
    Description  NVARCHAR(2000)    NOT NULL,
    Status       INT               NOT NULL CONSTRAINT DF_Tickets_Status      DEFAULT (0),  -- 0=Open,1=InProgress,2=Closed
    CreatedDate  DATETIME2(7)      NOT NULL CONSTRAINT DF_Tickets_CreatedDate DEFAULT (SYSUTCDATETIME()),
    UpdatedDate  DATETIME2(7)      NULL,
    CustomerId   INT               NOT NULL,

    CONSTRAINT PK_Tickets             PRIMARY KEY CLUSTERED (TicketId),
    CONSTRAINT FK_Tickets_Customers   FOREIGN KEY (CustomerId)
        REFERENCES dbo.Customers (CustomerId) ON DELETE CASCADE,
    CONSTRAINT CK_Tickets_Status      CHECK (Status BETWEEN 0 AND 2)
);
GO

CREATE INDEX IX_Tickets_CustomerId ON dbo.Tickets (CustomerId);
CREATE INDEX IX_Tickets_Status     ON dbo.Tickets (Status);
GO

-- -------------------------------------------------------------
-- Trigger: auto-update UpdatedDate when a ticket row is changed
-- -------------------------------------------------------------
CREATE TRIGGER dbo.trg_Tickets_UpdatedDate
ON dbo.Tickets
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE t
       SET UpdatedDate = SYSUTCDATETIME()
      FROM dbo.Tickets t
     INNER JOIN inserted i ON i.TicketId = t.TicketId;
END;
GO

PRINT 'Schema created successfully.';
GO
