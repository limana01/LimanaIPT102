using System;
using System.Collections.Generic;
using Domain.Models;
using Framework.Repositories;

namespace Framework.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Product> GetAll()
            => _repository.GetAll();

        public IEnumerable<Product> Search(string keyword)
            => _repository.Search(keyword);

        public void Create(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new Exception("Name is required");

            _repository.Add(product);
        }

        public void Edit(Product product)
            => _repository.Update(product);

        public void Remove(int id)
            => _repository.Delete(id);
    }
}
