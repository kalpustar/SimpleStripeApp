/* ============================================================================
   SimpleStripeApp - Database Creation Script
   Target: Microsoft SQL Server (MSSQL)
   Creates the database, the Users and Payments tables, indexes,
   constraints and foreign keys.

   HOW TO RUN:
     - Open SQL Server Management Studio (SSMS) or Azure Data Studio.
     - Connect to your SQL Server instance.
     - Open this file and press Execute (F5).
   ========================================================================== */

/* ---- Create database if it does not already exist ---------------------- */
IF DB_ID(N'SimpleStripeApp') IS NULL
BEGIN
    CREATE DATABASE [SimpleStripeApp];
END
GO

USE [SimpleStripeApp];
GO

/* ---- Table: Users ------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId        INT IDENTITY(1,1) NOT NULL,
        FullName      NVARCHAR(150)     NOT NULL,
        Email         NVARCHAR(150)     NOT NULL,
        PasswordHash  NVARCHAR(500)     NOT NULL,
        CreatedDate   DATETIME          NOT NULL CONSTRAINT DF_Users_CreatedDate DEFAULT (GETUTCDATE()),
        IsActive      BIT               NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
        CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (UserId),
        CONSTRAINT UQ_Users_Email UNIQUE (Email)
    );
END
GO

/* ---- Table: Payments --------------------------------------------------- */
IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments
    (
        PaymentId        INT IDENTITY(1,1) NOT NULL,
        UserId           INT               NOT NULL,
        StripeSessionId  NVARCHAR(255)     NULL,
        PaymentIntentId  NVARCHAR(255)     NULL,
        Amount           DECIMAL(18,2)     NOT NULL,
        Currency         NVARCHAR(10)      NOT NULL,
        PaymentStatus    NVARCHAR(50)      NOT NULL CONSTRAINT DF_Payments_Status DEFAULT (N'Pending'),
        CreatedDate      DATETIME          NOT NULL CONSTRAINT DF_Payments_CreatedDate DEFAULT (GETUTCDATE()),
        PaidDate         DATETIME          NULL,
        CONSTRAINT PK_Payments PRIMARY KEY CLUSTERED (PaymentId),
        CONSTRAINT FK_Payments_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId)
    );
END
GO

/* ---- Indexes ----------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Payments_UserId' AND object_id = OBJECT_ID(N'dbo.Payments'))
    CREATE INDEX IX_Payments_UserId ON dbo.Payments (UserId);
GO

/* A session id must be unique when present. A filtered unique index allows
   many NULLs (rows created before the Stripe session exists) but blocks
   duplicate session ids - this helps prevent duplicate payment processing. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Payments_StripeSessionId' AND object_id = OBJECT_ID(N'dbo.Payments'))
    CREATE UNIQUE INDEX UX_Payments_StripeSessionId
        ON dbo.Payments (StripeSessionId)
        WHERE StripeSessionId IS NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Payments_PaymentIntentId' AND object_id = OBJECT_ID(N'dbo.Payments'))
    CREATE INDEX IX_Payments_PaymentIntentId ON dbo.Payments (PaymentIntentId);
GO

PRINT 'SimpleStripeApp database objects created successfully.';
GO
