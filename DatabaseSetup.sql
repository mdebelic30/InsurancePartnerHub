USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'InsurancePartners')
BEGIN
    CREATE DATABASE InsurancePartners;
END
GO

USE InsurancePartners;
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PartnerTypes]') AND type = N'U')
BEGIN
    CREATE TABLE [dbo].[PartnerTypes] (
        [Id] INT PRIMARY KEY,
        [Name] NVARCHAR(50) NOT NULL
    );
    
    INSERT INTO [dbo].[PartnerTypes] ([Id], [Name]) 
    VALUES (1, 'Personal'), (2, 'Legal');
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Partners]') AND type = N'U')
BEGIN
    CREATE TABLE [dbo].[Partners] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [FirstName] NVARCHAR(255) NOT NULL CHECK (LEN([FirstName]) >= 2),
        [LastName] NVARCHAR(255) NOT NULL CHECK (LEN([LastName]) >= 2),
        [Address] NVARCHAR(500) NULL,
        [PartnerNumber] NVARCHAR(20) NOT NULL UNIQUE 
            CHECK (LEN([PartnerNumber]) = 20 AND [PartnerNumber] NOT LIKE '%[^0-9]%'),
        [CroatianPIN] NVARCHAR(11) NULL 
            CHECK ([CroatianPIN] IS NULL OR (LEN([CroatianPIN]) = 11 AND [CroatianPIN] NOT LIKE '%[^0-9]%')),
        [PartnerTypeId] INT NOT NULL,
        [CreatedAtUtc] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [CreateByUser] NVARCHAR(255) NOT NULL 
            CHECK (LEN([CreateByUser]) <= 255 AND [CreateByUser] LIKE '%_@__%.__%'),
        [IsForeign] BIT NOT NULL,
        [ExternalCode] NVARCHAR(20) NULL,
        [Gender] CHAR(1) NOT NULL CHECK ([Gender] IN ('M', 'F', 'N')),
        CONSTRAINT [FK_Partners_PartnerTypes] FOREIGN KEY ([PartnerTypeId]) REFERENCES [dbo].[PartnerTypes]([Id])
    );

    CREATE INDEX [IX_Partners_CreatedAtUtc] ON [dbo].[Partners]([CreatedAtUtc] DESC);
    CREATE INDEX [IX_Partners_PartnerNumber] ON [dbo].[Partners]([PartnerNumber]);
END
GO

DECLARE @ConstraintName NVARCHAR(200);

SELECT @ConstraintName = CONSTRAINT_NAME
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
WHERE TABLE_NAME = 'Partners' AND CONSTRAINT_TYPE = 'UNIQUE'
  AND CONSTRAINT_NAME LIKE '%ExternalCode%';

IF @ConstraintName IS NOT NULL
BEGIN
    DECLARE @SQL NVARCHAR(MAX) = 'ALTER TABLE dbo.Partners DROP CONSTRAINT [' + @ConstraintName + ']';
    EXEC sp_executesql @SQL;
    PRINT 'Uklonjen stari UNIQUE constraint: ' + @ConstraintName;
END
GO

DECLARE @CheckName NVARCHAR(200);

SELECT @CheckName = CONSTRAINT_NAME
FROM INFORMATION_SCHEMA.CHECK_CONSTRAINTS
WHERE TABLE_NAME = 'Partners'
  AND CONSTRAINT_NAME LIKE 'CK_Partners_ExternalCode%';

IF @CheckName IS NOT NULL
BEGIN
    DECLARE @SQL NVARCHAR(MAX) = 'ALTER TABLE dbo.Partners DROP CONSTRAINT [' + @CheckName + ']';
    EXEC sp_executesql @SQL;
    PRINT 'Uklonjen stari CHECK constraint: ' + @CheckName;
END
GO

ALTER TABLE dbo.Partners
ADD CONSTRAINT CK_Partners_ExternalCode_Length
CHECK ([ExternalCode] IS NULL OR (LEN([ExternalCode]) BETWEEN 10 AND 20));
GO

IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'UQ_Partners_ExternalCode' AND object_id = OBJECT_ID('dbo.Partners'))
BEGIN
    DROP INDEX UQ_Partners_ExternalCode ON dbo.Partners;
    PRINT 'Uklonjen stari UQ_Partners_ExternalCode index.';
END
GO

CREATE UNIQUE INDEX UQ_Partners_ExternalCode
ON dbo.Partners (ExternalCode)
WHERE ExternalCode IS NOT NULL;
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Policies]') AND type = N'U')
BEGIN
    CREATE TABLE [dbo].[Policies] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [PartnerId] INT NOT NULL,
        [PolicyNumber] NVARCHAR(15) NOT NULL 
            CHECK (LEN([PolicyNumber]) BETWEEN 10 AND 15),
        [PolicyAmount] DECIMAL(18,2) NOT NULL 
            CHECK ([PolicyAmount] > 0),
        [CreatedAtUtc] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [FK_Policies_Partners] FOREIGN KEY ([PartnerId]) REFERENCES [dbo].[Partners]([Id]) ON DELETE CASCADE
    );

    CREATE INDEX [IX_Policies_PartnerId] ON [dbo].[Policies]([PartnerId]);
    CREATE INDEX [IX_Policies_PolicyNumber] ON [dbo].[Policies]([PolicyNumber]);
END
GO

IF EXISTS (SELECT * FROM sys.views WHERE name = 'vw_PartnerList')
    DROP VIEW [dbo].[vw_PartnerList];
GO

CREATE VIEW [dbo].[vw_PartnerList]
AS
SELECT 
    p.[Id],
    p.[FirstName],
    p.[LastName],
    (p.[FirstName] + ' ' + p.[LastName]) AS [FullName],
    p.[PartnerNumber],
    p.[CroatianPIN],
    p.[PartnerTypeId],
    pt.[Name] AS [PartnerTypeName],
    p.[CreatedAtUtc],
    p.[IsForeign],
    p.[Gender],
    p.[ExternalCode],
    ISNULL(pol.[PolicyCount], 0) AS [PolicyCount],
    ISNULL(pol.[TotalPolicyAmount], 0) AS [TotalPolicyAmount],
    CASE 
        WHEN ISNULL(pol.[PolicyCount], 0) > 5 OR ISNULL(pol.[TotalPolicyAmount], 0) > 5000 THEN 1
        ELSE 0
    END AS [IsHighRisk]
FROM 
    [dbo].[Partners] p
    INNER JOIN [dbo].[PartnerTypes] pt ON p.[PartnerTypeId] = pt.[Id]
    LEFT JOIN (
        SELECT 
            [PartnerId],
            COUNT(*) AS [PolicyCount],
            SUM([PolicyAmount]) AS [TotalPolicyAmount]
        FROM [dbo].[Policies]
        GROUP BY [PartnerId]
    ) pol ON p.[Id] = pol.[PartnerId];
GO

PRINT '✅ Database setup completed successfully (with corrected ExternalCode rules).';
GO
