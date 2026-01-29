using EasyVault.Domain.Entities;
using EasyVault.Domain.Interface;
using EasyVault.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyVault.Infrastructure.Repositories
{
    public class UserRepository : Repository<ApplicationUser>, IUserRepository
    {
        public UserRepository(ApplicationDbContext db) :base(db) 
        {
            
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
             return await _dbSet
                    .AnyAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<ApplicationUser?> GetByEmailAsync(string email)
        {
            return await _dbSet
                     .Include(u => u.Wallets)
                     .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }
    }
}
