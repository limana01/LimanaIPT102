using System.Collections.Generic;
using Domain.Models;

namespace Framework.Services
{
    public interface IProductService
    {
        IEnumerable<Product> GetAll();
        IEnumerable<Product> Search(string keyword);
        void Create(Product product);
        void Edit(Product product);
        void Remove(int id);
    }
}
