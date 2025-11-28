using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface IUserService
    {
        void CreateUser(User user, string password);
        void UpdateUser(User user);
        bool ValidateUserPassword(User user, string password);
        string Login(string email, string password);
        User GetUserByEmail(string email);
    }
}
