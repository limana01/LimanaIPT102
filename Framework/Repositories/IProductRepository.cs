using System.Collections.Generic;
using Domain.Models;

namespace Framework.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        IEnumerable<Product> Search(string keyword);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
