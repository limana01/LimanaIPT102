CREATE PROCEDURE [dbo].[AddProduct]
    @Name        NVARCHAR(100),
    @Category    NVARCHAR(100),
    @Description NVARCHAR(100),
    @Price       DECIMAL(18,2)
AS
BEGIN
    INSERT INTO Product (Name, Category, Description, Price)
    VALUES (@Name, @Category, @Description, @Price);
END
