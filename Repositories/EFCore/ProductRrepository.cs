using Entities.Models;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EFCore
{
    public class ProductRrepository : RepositoryBase<Product>, IProductRepository
    {
        public ProductRrepository(RepositoryContext context) : base(context)
        {
        }

        public void AddProduct(Product product) => Create(product);

        public void DeleteProduct(Product product) => Delete(product);

        public IQueryable<Product> GetAllProducts(bool trackChanges) =>
            FindAll(trackChanges).
            OrderBy(b => b.Id);

        public Product GetOneProduct(int id, bool trackChanges) =>
            FindByCondition(p => p.Id.Equals(id), trackChanges).
            SingleOrDefault();

        public void UpdateProduct(Product product) => Update(product);
    }
}
