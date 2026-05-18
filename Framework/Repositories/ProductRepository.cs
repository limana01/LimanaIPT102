using System.Collections.Generic;
using System.Data;
using Dapper;
using Domain.Models;
using Framework.Data;

namespace Framework.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAll()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Product>(
                "GetAllProducts",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Product> Search(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Product>(
                "SearchProduct",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Product product)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "AddProduct",
                new
                {
                    product.Name,
                    product.Category,
                    product.Description,
                    product.Price
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(Product product)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "UpdateProduct",
                product,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "DeleteProduct",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}
