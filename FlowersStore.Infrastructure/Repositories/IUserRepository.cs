using FlowersStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        User GetByUsername(string username);
        User GetByEmail(string email);
        bool ValidateCredentials(string username, string password);
        void UpdateLastLogin(int userId);
    }
}
