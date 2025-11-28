using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Contracts
{
    public interface IUserRepository : IRepositoryBase<User>
    {
        void AddUser(User user);
        void UpdateUser(User user);
        User GetOneUser(int id, bool trackChanges);
        Task<User> GetByEmailAsync(string email);
    }
}
