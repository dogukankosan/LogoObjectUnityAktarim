/* =============================================================================
   LogoObjectUnity License API - SQL Server setup script (schema only, no data)
   Usage : Run in SSMS. Safe to re-run (objects are created only if missing).
   Matches: Services/DbService.cs (Licenses SELECT, ApiLogs INSERT)
   ============================================================================= */

IF DB_ID(N'LogoObjectUnityLicenseDB') IS NULL
    CREATE DATABASE LogoObjectUnityLicenseDB;
GO

USE LogoObjectUnityLicenseDB;
GO

/* ---------------------------------------------------------------------------
   Licenses : one row per licensed machine (looked up by HardwareId)
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Licenses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Licenses
    (
        Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Licenses PRIMARY KEY,
        HardwareId    NVARCHAR(200)     NOT NULL,
        CustomerName  NVARCHAR(200)     NOT NULL,
        CustomerEmail NVARCHAR(200)     NULL,
        IsActive      BIT               NOT NULL CONSTRAINT DF_Licenses_IsActive  DEFAULT (1),
        ExpiryDate    DATETIME2(0)      NOT NULL,
        CreatedAt     DATETIME2(0)      NOT NULL CONSTRAINT DF_Licenses_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt     DATETIME2(0)      NOT NULL CONSTRAINT DF_Licenses_UpdatedAt DEFAULT (SYSUTCDATETIME())
    );

    CREATE UNIQUE INDEX UX_Licenses_HardwareId ON dbo.Licenses (HardwareId);
END
GO

/* ---------------------------------------------------------------------------
   ApiLogs : every license check request (Result: VALID / INVALID / ERROR)
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.ApiLogs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApiLogs
    (
        Id         BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ApiLogs PRIMARY KEY,
        HardwareId NVARCHAR(200)        NULL,
        RequestIp  NVARCHAR(64)         NULL,
        Result     NVARCHAR(20)         NOT NULL,
        Message    NVARCHAR(MAX)        NULL,
        CreatedAt  DATETIME2(3)         NOT NULL CONSTRAINT DF_ApiLogs_CreatedAt DEFAULT (SYSUTCDATETIME())
    );

    CREATE INDEX IX_ApiLogs_CreatedAt  ON dbo.ApiLogs (CreatedAt DESC);
    CREATE INDEX IX_ApiLogs_HardwareId ON dbo.ApiLogs (HardwareId);
END
GO

/* ---------------------------------------------------------------------------
   Optional: least-privilege login for the API.
   Replace <STRONG_PASSWORD> and uncomment.
   --------------------------------------------------------------------------- */
-- CREATE LOGIN logo_license_api WITH PASSWORD = N'<STRONG_PASSWORD>', CHECK_POLICY = ON;
-- CREATE USER  logo_license_api FOR LOGIN logo_license_api;
-- GRANT SELECT         ON dbo.Licenses TO logo_license_api;
-- GRANT INSERT         ON dbo.ApiLogs  TO logo_license_api;
-- GO

/* ---------------------------------------------------------------------------
   Optional: sample license (replace values, then uncomment)
   --------------------------------------------------------------------------- */
-- INSERT INTO dbo.Licenses (HardwareId, CustomerName, CustomerEmail, IsActive, ExpiryDate)
-- VALUES (N'<HARDWARE_ID>', N'Example Company', N'user@example.com', 1, '2027-12-31');
-- GO
