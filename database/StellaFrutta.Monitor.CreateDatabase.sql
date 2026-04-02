IF DB_ID(N'StellaFruttaMonitorDb') IS NULL
BEGIN
    CREATE DATABASE [StellaFruttaMonitorDb];
END
GO

USE [StellaFruttaMonitorDb];
GO

IF OBJECT_ID(N'dbo.[Log]', N'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.[Log];
END
GO

IF OBJECT_ID(N'dbo.[Trace]', N'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.[Trace];
END
GO

IF OBJECT_ID(N'dbo.[Query]', N'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.[Query];
END
GO

CREATE TABLE dbo.[Log]
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Log PRIMARY KEY,
    Caa NVARCHAR(100) NULL,
    CorrelationId NVARCHAR(200) NULL,
    TimeStamp NVARCHAR(100) NULL,
    LogLevelId INT NOT NULL,
    EventId INT NOT NULL,
    Category NVARCHAR(500) NULL,
    Message NVARCHAR(1000) NULL,
    StackTrace NVARCHAR(MAX) NULL,
    Parameters NVARCHAR(MAX) NULL,
    UserName NVARCHAR(200) NULL,
    MethodName NVARCHAR(200) NULL,
    HostName NVARCHAR(200) NULL,
    ServerIpAddress NVARCHAR(100) NULL,
    Metadata NVARCHAR(MAX) NULL
);
GO

CREATE TABLE dbo.[Trace]
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Trace PRIMARY KEY,
    LogLevelId INT NOT NULL,
    RequestHeaders NVARCHAR(MAX) NULL,
    RequestQueryString NVARCHAR(2000) NULL,
    RequestBody NVARCHAR(MAX) NULL,
    Method NVARCHAR(500) NULL,
    Host NVARCHAR(500) NULL,
    Path NVARCHAR(500) NULL,
    Scheme NVARCHAR(50) NULL,
    ResponseStatusCode NVARCHAR(100) NULL,
    ResponseHeaders NVARCHAR(MAX) NULL,
    ResponseBody NVARCHAR(MAX) NULL,
    Caa NVARCHAR(100) NULL,
    CorrelationId NVARCHAR(200) NULL,
    TimeStamp NVARCHAR(100) NULL,
    ElapsedMS INT NULL,
    Metadata NVARCHAR(MAX) NULL
);
GO

CREATE TABLE dbo.[Query]
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Query PRIMARY KEY,
    LogLevelId INT NOT NULL,
    CommandType NVARCHAR(100) NULL,
    CommandTimeout INT NULL,
    CommandText NVARCHAR(MAX) NULL,
    StackTrace NVARCHAR(MAX) NULL,
    Caa NVARCHAR(100) NULL,
    CorrelationId NVARCHAR(200) NULL,
    TimeStamp NVARCHAR(100) NULL,
    ElapsedMS INT NOT NULL,
    UserName NVARCHAR(200) NULL,
    Parameters NVARCHAR(MAX) NULL,
    Metadata NVARCHAR(MAX) NULL
);
GO

CREATE INDEX IX_Log_CorrelationId ON dbo.[Log] (CorrelationId);
GO

CREATE INDEX IX_Log_TimeStamp ON dbo.[Log] (TimeStamp);
GO

CREATE INDEX IX_Trace_CorrelationId ON dbo.[Trace] (CorrelationId);
GO

CREATE INDEX IX_Trace_TimeStamp ON dbo.[Trace] (TimeStamp);
GO

CREATE INDEX IX_Query_CorrelationId ON dbo.[Query] (CorrelationId);
GO

CREATE INDEX IX_Query_TimeStamp ON dbo.[Query] (TimeStamp);
GO
