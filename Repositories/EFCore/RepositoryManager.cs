using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EFCore
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly RepositoryContext _context;
        private readonly Lazy<ICategoryRepository> _categoryRepository;
        private readonly Lazy<IProductRepository> _productRepository;
        private readonly Lazy<IUserRepository> _userRepository;
        public RepositoryManager(RepositoryContext context) {
        _context = context;
        _categoryRepository= new Lazy<ICategoryRepository>(() => new CategoryRepository(_context));
        _productRepository = new Lazy<IProductRepository>(() => new ProductRrepository(_context));
            _userRepository = new Lazy<IUserRepository>(() => new UserRepository(_context));
        }
        public ICategoryRepository Category => _categoryRepository.Value;

        public IProductRepository Product => _productRepository.Value;

        public IUserRepository User => _userRepository.Value;

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
