USE master;
GO

IF DB_ID(N'BoardGameRental') IS NULL
    CREATE DATABASE BoardGameRental;
GO

USE BoardGameRental;
GO

IF OBJECT_ID(N'dbo.Game', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Game
    (
        GameId int IDENTITY NOT NULL CONSTRAINT PK_Game PRIMARY KEY,
        Name nvarchar(150) NOT NULL,
        DailyRate decimal(10, 2) NOT NULL,
        AddedAt datetime2(0) NOT NULL CONSTRAINT DF_Game_AddedAt DEFAULT SYSUTCDATETIME(),
        IsAvailable bit NOT NULL CONSTRAINT DF_Game_IsAvailable DEFAULT 1,
        CONSTRAINT CK_Game_DailyRate CHECK (DailyRate > 0)
    );
END;
