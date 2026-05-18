CREATE PROCEDURE [dbo].[SearchProduct]
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT * FROM Product
    WHERE Name        LIKE '%' + @Keyword + '%'
       OR Category    LIKE '%' + @Keyword + '%'
       OR Description LIKE '%' + @Keyword + '%'
    ORDER BY Id DESC;
END
