using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EFCore
{
    public class UserRepository : RepositoryBase<User>, IUserRepository
    {
        public UserRepository(RepositoryContext context) : base(context)
        {
        }

        public void AddUser(User user) => Create(user);

        public void UpdateUser(User user) => Update(user);
        public User GetOneUser(int id, bool trackChanges) => FindByCondition(p => p.Id.Equals(id), trackChanges).
            SingleOrDefault();
        public async Task<User> GetByEmailAsync(string email)
        {
            return await FindByCondition(u => u.Email == email, false).FirstOrDefaultAsync();
        }
    }
}
