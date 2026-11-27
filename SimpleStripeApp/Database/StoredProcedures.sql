/* ============================================================================
   SimpleStripeApp - Stored Procedures
   Run this AFTER CreateDatabase.sql.
   All data access in the application goes through these procedures using
   parameterized commands (protection against SQL injection).
   ========================================================================== */

USE [SimpleStripeApp];
GO

/* ---------------------------------------------------------------------------
   Users_Create : register a new user. Returns the new UserId.
   Email is UNIQUE; a duplicate raises a SQL error that the app surfaces
   as "email already registered".
--------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Users_Create', N'P') IS NOT NULL DROP PROCEDURE dbo.Users_Create;
GO
CREATE PROCEDURE dbo.Users_Create
    @FullName     NVARCHAR(150),
    @Email        NVARCHAR(150),
    @PasswordHash NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, CreatedDate, IsActive)
    VALUES (@FullName, @Email, @PasswordHash, GETUTCDATE(), 1);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS UserId;
END
GO

/* ---------------------------------------------------------------------------
   Users_GetByEmail : fetch a user by email (for login).
--------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Users_GetByEmail', N'P') IS NOT NULL DROP PROCEDURE dbo.Users_GetByEmail;
GO
CREATE PROCEDURE dbo.Users_GetByEmail
    @Email NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserId, FullName, Email, PasswordHash, CreatedDate, IsActive
    FROM   dbo.Users
    WHERE  Email = @Email;
END
GO

/* ---------------------------------------------------------------------------
   Users_GetById : fetch a user by id (for dashboard display).
--------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Users_GetById', N'P') IS NOT NULL DROP PROCEDURE dbo.Users_GetById;
GO
CREATE PROCEDURE dbo.Users_GetById
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserId, FullName, Email, PasswordHash, CreatedDate, IsActive
    FROM   dbo.Users
    WHERE  UserId = @UserId;
END
GO

/* ---------------------------------------------------------------------------
   Payments_GetActiveByUserId : the most recent PAID payment for a user,
   used to decide whether the user may enter the dashboard.
--------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Payments_GetActiveByUserId', N'P') IS NOT NULL DROP PROCEDURE dbo.Payments_GetActiveByUserId;
GO
CREATE PROCEDURE dbo.Payments_GetActiveByUserId
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1)
           PaymentId, UserId, StripeSessionId, PaymentIntentId,
           Amount, Currency, PaymentStatus, CreatedDate, PaidDate
    FROM   dbo.Payments
    WHERE  UserId = @UserId
      AND  PaymentStatus = N'Paid'
    ORDER BY PaidDate DESC, PaymentId DESC;
END
GO

/* ---------------------------------------------------------------------------
   Payments_CreatePending : create a pending payment row at the moment a
   Stripe Checkout Session is created. Returns the new PaymentId.
--------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Payments_CreatePending', N'P') IS NOT NULL DROP PROCEDURE dbo.Payments_CreatePending;
GO
CREATE PROCEDURE dbo.Payments_CreatePending
    @UserId          INT,
    @StripeSessionId NVARCHAR(255),
    @Amount          DECIMAL(18,2),
    @Currency        NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Payments (UserId, StripeSessionId, Amount, Currency, PaymentStatus, CreatedDate)
    VALUES (@UserId, @StripeSessionId, @Amount, @Currency, N'Pending', GETUTCDATE());

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS PaymentId;
END
GO

/* ---------------------------------------------------------------------------
   Payments_GetBySessionId : fetch a payment row by Stripe Checkout
   Session id (used by both the success page and the webhook).
--------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Payments_GetBySessionId', N'P') IS NOT NULL DROP PROCEDURE dbo.Payments_GetBySessionId;
GO
CREATE PROCEDURE dbo.Payments_GetBySessionId
    @StripeSessionId NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PaymentId, UserId, StripeSessionId, PaymentIntentId,
           Amount, Currency, PaymentStatus, CreatedDate, PaidDate
    FROM   dbo.Payments
    WHERE  StripeSessionId = @StripeSessionId;
END
GO

/* ---------------------------------------------------------------------------
   Payments_MarkPaid : idempotently mark a pending payment as paid.
   The WHERE clause only updates rows that are NOT already 'Paid', so a
   duplicate webhook event (or a success-page call that races the webhook)
   cannot process the same payment twice. @@ROWCOUNT tells the caller
   whether THIS call was the one that transitioned the row.
--------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Payments_MarkPaid', N'P') IS NOT NULL DROP PROCEDURE dbo.Payments_MarkPaid;
GO
CREATE PROCEDURE dbo.Payments_MarkPaid
    @StripeSessionId NVARCHAR(255),
    @PaymentIntentId NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Payments
    SET    PaymentStatus   = N'Paid',
           PaymentIntentId = @PaymentIntentId,
           PaidDate        = GETUTCDATE()
    WHERE  StripeSessionId = @StripeSessionId
      AND  PaymentStatus  <> N'Paid';

    SELECT @@ROWCOUNT AS RowsUpdated;
END
GO

/* ---------------------------------------------------------------------------
   Payments_MarkFailed : mark a payment as failed (optional, used by webhook
   for expired/failed sessions). Does not touch already-paid rows.
--------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Payments_MarkFailed', N'P') IS NOT NULL DROP PROCEDURE dbo.Payments_MarkFailed;
GO
CREATE PROCEDURE dbo.Payments_MarkFailed
    @StripeSessionId NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Payments
    SET    PaymentStatus = N'Failed'
    WHERE  StripeSessionId = @StripeSessionId
      AND  PaymentStatus  = N'Pending';

    SELECT @@ROWCOUNT AS RowsUpdated;
END
GO

PRINT 'SimpleStripeApp stored procedures created successfully.';
GO
