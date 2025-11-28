using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Repositories.Contracts;
using Repositories.EFCore;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<ICategoryService> _categoryService;
        private readonly Lazy<IProductService> _productService;
        private readonly Lazy<IUserService> _userService;
        public ServiceManager(IRepositoryManager manager, IPasswordHasher<User> passwordHasher,
            IConfiguration configuration) {
            _categoryService = new Lazy<ICategoryService>(() => new CategoryManager(manager));
            _productService = new Lazy<IProductService>(() => new ProductManager(manager));
            _userService = new Lazy<IUserService>(() => new UserManager(manager, passwordHasher, configuration));
        }
        public ICategoryService CategoryService => _categoryService.Value;

        public IProductService ProductService => _productService.Value;

        public IUserService UserService => _userService.Value;
    }
}
