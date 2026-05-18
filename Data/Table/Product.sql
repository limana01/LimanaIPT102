CREATE TABLE [dbo].[Product]
(
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    Category    NVARCHAR(100) NOT NULL,
    Description NVARCHAR(100) NOT NULL,
    Price       DECIMAL(18,2) NOT NULL
);
