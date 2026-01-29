using EasyVault.Domain.Entities;
using EasyVault.Domain.Enums;
using EasyVault.Domain.Interface;
using EasyVault.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
//using System.Transactions;

namespace EasyVault.Infrastructure.Repositories
{
    public class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(ApplicationDbContext db) :base(db) 
        {
            
        }

        public async Task<Transaction?> GetByReferenceAsync(string reference)
        {
            return await _dbSet
                          .Include(t => t.FromWallet)
                          .Include(t => t.ToWallet)
                          .FirstOrDefaultAsync(t => t.Reference == reference);
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByStatusAsync(TransactionStatus status)
        {
            return await _dbSet 
                 .Where(t => t.Status == status)
                 .OrderByDescending(t => t.CreatedAt)
                 .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetUserTransactionsAsync(string userId, int page, int pageSize)
        {
             return await  _dbSet 
                      .Include(t =>t.FromWallet)
                      .Include(t => t.ToWallet)
                      .Where(t => t.FromWallet!.UserId == userId || t.ToWallet!.UserId == userId)
                      .OrderByDescending(t => t.CreatedAt)
                       .Skip((page - 1) * pageSize)
                      .Take(pageSize)
                      .ToListAsync();
        }

        public async Task<int> GetWalletTransactionCountAsync(Guid walletId)
        {
            return  await _dbSet 
                      .CountAsync(t => t.FromWalletId == walletId || t.ToWalletId == walletId);
                      
        }

        public async Task<IEnumerable<Transaction>> GetWalletTransactionsAsync(Guid walletId, int page, int pageSize)
        {
            return await _dbSet 
                    .Where(t => t.FromWalletId == t.FromWalletId ||  t.ToWalletId == walletId)
                    .OrderByDescending(t => t.CreatedAt)
                    .Skip((page -1) * pageSize) 
                    .Take(pageSize)
                    .ToListAsync();
        }
    }
}
