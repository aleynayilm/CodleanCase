using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ProductManager : IProductService
    {
        private readonly IRepositoryManager _manager;

        public ProductManager(IRepositoryManager manager)
        {
            _manager= manager;
        }

        public Product AddOneProduct(Product product)
        {
            if (product is null)
                throw new ArgumentNullException(nameof(product));
            _manager.Product.AddProduct(product);
            _manager.Save();
            return product;
        }

        public void DeleteOneProduct(int id, bool trackChanges)
        {
            var entity = _manager.Product.GetOneProduct(id, trackChanges);
            if (entity is null)
                throw new Exception($"User with id: {id} could not found.");
            _manager.Product.DeleteProduct(entity);
            _manager.Save();
        }

        public IEnumerable<Product> GetAllProducts(bool trackChanges)
        {
            return _manager.Product.GetAllProducts(trackChanges);
        }

        public Product GetOneProduct(int id, bool trackChanges)
        {
            return _manager.Product.GetOneProduct(id, trackChanges);
        }

        public void UpdateOneProduct(int id, Product product, bool trackChanges)
        {
            var entity = _manager.Product.GetOneProduct(id, trackChanges);
            if (entity is null)
                throw new Exception($"User with id: {id} could not found.");
            if (product is null)
                throw new ArgumentNullException(nameof(product));
            entity.Name = product.Name;
            entity.Description = product.Description;
            entity.Price = product.Price;

            _manager.Product.UpdateProduct(entity);
            _manager.Save();
        }
    }
}
