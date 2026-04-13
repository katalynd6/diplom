using FlowersStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;

namespace FlowersStore.Infrastructure.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(Data.AppDbContext context) : base(context)
        {

        }

        public User GetByUsername(string username)
        {
            return _dbSet.FirstOrDefault(x => x.Username == username && !x.IsDeleted);
        }

        public User GetByEmail(string email)
        {
            return _dbSet.FirstOrDefault(x => x.Email == email && !x.IsDeleted);
        }

        public bool ValidateCredentials(string username, string password)
        {
            var user=GetByUsername(username);
            if (user == null)
            {
                return false;
            }

            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        }

        public void UpdateLastLogin(int userId)
        {
            var user = GetById(userId);
            if (user != null)
            {
                user.LastLoginAt = DateTime.Now;
                Update(user);
                SaveChanges();
            }
        }

    }
}
