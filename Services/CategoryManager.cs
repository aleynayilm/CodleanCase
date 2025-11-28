using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CategoryManager : ICategoryService
    {
        private readonly IRepositoryManager _manager;
        public CategoryManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public Category AddOneCategory(Category category)
        {
            if (category is null)
                throw new ArgumentNullException(nameof(category));
            _manager.Category.AddCategory(category);
            _manager.Save();
            return category;
        }

        public void DeleteOneCategory(int id, bool trackChanges)
        {
            var entity = _manager.Category.GetOneCategory(id, trackChanges);
            if (entity is null)
                throw new Exception($"User with id: {id} could not found.");
            _manager.Category.DeleteCategory(entity);
            _manager.Save();
        }

        public IEnumerable<Category> GetAllCategories(bool trackChanges)
        {
            return _manager.Category.GetAllCategories(trackChanges).Include(x => x.Products);
        }

        public Category GetOneCategory(int id, bool trackChanges)
        {
            return _manager.Category.GetOneCategory(id, trackChanges);
        }

        public void UpdateOneCategory(int id, Category category, bool trackChanges)
        {
            var entity = _manager.Category.GetOneCategory(id, trackChanges);
            if (entity is null)
                throw new Exception($"User with id: {id} could not found.");
            if (category is null)
                throw new ArgumentNullException(nameof(category));
            entity.Name = category.Name;

            _manager.Category.UpdateCategory(entity);
            _manager.Save();
        }
    }
}
