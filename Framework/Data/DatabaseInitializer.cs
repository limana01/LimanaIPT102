using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Framework.Data
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;
        private readonly string _dbName;

        public DatabaseInitializer(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
            var builder = new SqlConnectionStringBuilder(_connectionString);
            _dbName = builder.InitialCatalog;
        }

        public void Initialize()
        {
            EnsureDatabaseExists();
            EnsureTableExists();
            EnsureStoredProceduresExist();
        }

        private void EnsureDatabaseExists()
        {
            var builder = new SqlConnectionStringBuilder(_connectionString)
            {
                InitialCatalog = "master"
            };
            using var conn = new SqlConnection(builder.ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = $@"
                IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{_dbName}')
                BEGIN
                    CREATE DATABASE [{_dbName}]
                END";
            cmd.ExecuteNonQuery();
        }

        private void EnsureTableExists()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = conn.CreateCommand();

            // Rename old table names if needed
            foreach (var oldName in new[] { "TShirt", "Employee", "Barber" })
            {
                cmd.CommandText = $@"
                    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='{oldName}')
                    AND NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='Product')
                    BEGIN EXEC sp_rename 'dbo.{oldName}', 'Product' END";
                cmd.ExecuteNonQuery();
            }

            // Create table if not exists
            cmd.CommandText = @"
                IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='Product')
                BEGIN
                    CREATE TABLE [dbo].[Product]
                    (
                        Id          INT IDENTITY(1,1) PRIMARY KEY,
                        Name        NVARCHAR(100) NOT NULL,
                        Category    NVARCHAR(100) NOT NULL,
                        Description NVARCHAR(100) NOT NULL,
                        Price       DECIMAL(18,2) NOT NULL
                    )
                END";
            cmd.ExecuteNonQuery();

            // Migrate old column names -> new ones
            var renames = new[]
            {
                ("Brand",  "Name"),
                ("Type",   "Category"),
                ("Design", "Description"),
            };

            foreach (var (oldCol, newCol) in renames)
            {
                cmd.CommandText = $@"
                    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Product' AND COLUMN_NAME='{oldCol}')
                    AND NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Product' AND COLUMN_NAME='{newCol}')
                    BEGIN EXEC sp_rename 'dbo.Product.{oldCol}', '{newCol}', 'COLUMN' END";
                cmd.ExecuteNonQuery();
            }

            // Add missing columns if table exists but columns are missing
            var columns = new[]
            {
                ("Name",        "NVARCHAR(100) NOT NULL DEFAULT ''"),
                ("Category",    "NVARCHAR(100) NOT NULL DEFAULT ''"),
                ("Description", "NVARCHAR(100) NOT NULL DEFAULT ''"),
                ("Price",       "DECIMAL(18,2) NOT NULL DEFAULT 0"),
            };
            foreach (var (col, def) in columns)
            {
                cmd.CommandText = $@"
                    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Product' AND COLUMN_NAME='{col}')
                    BEGIN ALTER TABLE [dbo].[Product] ADD [{col}] {def} END";
                cmd.ExecuteNonQuery();
            }
        }

        private void EnsureStoredProceduresExist()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            foreach (var (name, sql) in GetStoredProcedures())
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = $@"
                    IF EXISTS (SELECT 1 FROM sys.objects WHERE type='P' AND name='{name}')
                        DROP PROCEDURE [dbo].[{name}]";
                cmd.ExecuteNonQuery();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }

        private static IEnumerable<(string Name, string Sql)> GetStoredProcedures()
        {
            yield return ("GetAllProducts", @"
                CREATE PROCEDURE [dbo].[GetAllProducts]
                AS BEGIN
                    SELECT * FROM Product ORDER BY Id DESC
                END");

            yield return ("AddProduct", @"
                CREATE PROCEDURE [dbo].[AddProduct]
                    @Name        NVARCHAR(100),
                    @Category    NVARCHAR(100),
                    @Description NVARCHAR(100),
                    @Price       DECIMAL(18,2)
                AS BEGIN
                    INSERT INTO Product (Name, Category, Description, Price)
                    VALUES (@Name, @Category, @Description, @Price)
                END");

            yield return ("UpdateProduct", @"
                CREATE PROCEDURE [dbo].[UpdateProduct]
                    @Id          INT,
                    @Name        NVARCHAR(100),
                    @Category    NVARCHAR(100),
                    @Description NVARCHAR(100),
                    @Price       DECIMAL(18,2)
                AS BEGIN
                    UPDATE Product
                    SET Name        = @Name,
                        Category    = @Category,
                        Description = @Description,
                        Price       = @Price
                    WHERE Id = @Id
                END");

            yield return ("DeleteProduct", @"
                CREATE PROCEDURE [dbo].[DeleteProduct]
                    @Id INT
                AS BEGIN
                    DELETE FROM Product WHERE Id = @Id
                END");

            yield return ("SearchProduct", @"
                CREATE PROCEDURE [dbo].[SearchProduct]
                    @Keyword NVARCHAR(100)
                AS BEGIN
                    SELECT * FROM Product
                    WHERE Name        LIKE '%' + @Keyword + '%'
                       OR Category    LIKE '%' + @Keyword + '%'
                       OR Description LIKE '%' + @Keyword + '%'
                    ORDER BY Id DESC
                END");
        }
    }
}
