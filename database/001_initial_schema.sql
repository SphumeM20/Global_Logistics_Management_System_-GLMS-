IF DB_ID('GLMSDb') IS NULL
BEGIN
    CREATE DATABASE GLMSDb;
END
GO

USE GLMSDb;
GO

IF OBJECT_ID('dbo.ServiceRequests', 'U') IS NOT NULL DROP TABLE dbo.ServiceRequests;
IF OBJECT_ID('dbo.Contracts', 'U') IS NOT NULL DROP TABLE dbo.Contracts;
IF OBJECT_ID('dbo.Clients', 'U') IS NOT NULL DROP TABLE dbo.Clients;
GO

CREATE TABLE dbo.Clients
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clients PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    ContactDetails NVARCHAR(500) NOT NULL,
    Region NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE dbo.Contracts
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Contracts PRIMARY KEY,
    ClientId INT NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    ServiceLevel NVARCHAR(100) NOT NULL,
    SignedAgreementFileName NVARCHAR(255) NULL,
    SignedAgreementPath NVARCHAR(1000) NULL,
    CONSTRAINT FK_Contracts_Clients_ClientId FOREIGN KEY (ClientId) REFERENCES dbo.Clients(Id),
    CONSTRAINT CK_Contracts_Status CHECK (Status IN ('Draft','Active','Expired','OnHold'))
);
GO

CREATE INDEX IX_Contracts_Status_StartDate_EndDate ON dbo.Contracts(Status, StartDate, EndDate);
GO

CREATE TABLE dbo.ServiceRequests
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ServiceRequests PRIMARY KEY,
    ContractId INT NOT NULL,
    Description NVARCHAR(1000) NOT NULL,
    CostUsd DECIMAL(18,2) NOT NULL,
    ExchangeRate DECIMAL(18,6) NOT NULL,
    LocalCostZar DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ServiceRequests_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_ServiceRequests_Contracts_ContractId FOREIGN KEY (ContractId) REFERENCES dbo.Contracts(Id),
    CONSTRAINT CK_ServiceRequests_Status CHECK (Status IN ('New','Submitted','Approved','Declined','Completed'))
);
GO

CREATE INDEX IX_ServiceRequests_ContractId ON dbo.ServiceRequests(ContractId);
GO

INSERT INTO dbo.Clients (Name, ContactDetails, Region)
VALUES
('Cape Freight Brokers', 'ops@capefreight.example | +27 21 555 0101', 'Africa'),
('EuroBridge Imports', 'contracts@eurobridge.example | +44 20 555 0199', 'Europe');

INSERT INTO dbo.Contracts (ClientId, StartDate, EndDate, Status, ServiceLevel)
VALUES
(1, '2026-01-01', '2026-12-31', 'Active', 'Gold SLA - 24 hour escalation'),
(2, '2025-01-01', '2025-12-31', 'Expired', 'Standard SLA');
GO
