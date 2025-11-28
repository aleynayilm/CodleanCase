using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts(bool trackChanges);
        Product GetOneProduct(int id, bool trackChanges);
        Product AddOneProduct(Product product);
        void UpdateOneProduct(int id, Product product, bool trackChanges);
        void DeleteOneProduct(int id, bool trackChanges);
    }
}
