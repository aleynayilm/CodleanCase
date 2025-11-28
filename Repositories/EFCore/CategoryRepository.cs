using Entities.Models;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EFCore
{
    public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
    {
        public CategoryRepository(RepositoryContext context) : base(context)
        {
        }
        public void AddCategory(Category category) => Create(category);

        public void DeleteCategory(Category category) => Delete(category);

        public IQueryable<Category> GetAllCategories(bool trackChanges) =>
            FindAll(trackChanges).
            OrderBy(b=>b.Id);
        public Category GetOneCategory(int id, bool trackChanges) => FindByCondition(p => p.Id.Equals(id), trackChanges).
            SingleOrDefault();

        public void UpdateCategory(Category category) => Update(category);
    }
}
