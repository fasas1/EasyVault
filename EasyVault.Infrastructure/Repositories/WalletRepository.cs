using EasyVault.Domain.Entities;
using EasyVault.Domain.Interface;
using EasyVault.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EasyVault.Infrastructure.Repositories
{
    public class WalletRepository : Repository<Wallet>, IWalletRepository
    {
      public WalletRepository(ApplicationDbContext db) : base(db)
      {
      }

 public async  Task<decimal> GetTotalBalanceInCurrencyAsync(string userId, string targetCurrency)
        {
            var wallets = await _dbSet
             .Where(w => w.UserId == userId && w.Currency == targetCurrency)
             .ToListAsync();

            return wallets.Sum(w => w.Balance);
        }

        public async Task<IEnumerable<Wallet>> GetUserWalletsAsync(string userId)
        {
            return await _dbSet
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.Currency)
                .ToListAsync();
        }

        public async Task<Wallet?> GetWalletByCurrencyAsync(string userId, string currency)
        {
           return await _dbSet.FirstOrDefaultAsync(w => w.UserId == userId && w.Currency == currency);
        }
    }
}
