CREATE PROCEDURE [dbo].[UpdateProduct]
    @Id          INT,
    @Name        NVARCHAR(100),
    @Category    NVARCHAR(100),
    @Description NVARCHAR(100),
    @Price       DECIMAL(18,2)
AS
BEGIN
    UPDATE Product
    SET Name        = @Name,
        Category    = @Category,
        Description = @Description,
        Price       = @Price
    WHERE Id = @Id;
END
