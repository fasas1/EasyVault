
//using System.Transactions;

using EasyVault.Domain.Entities;
using EasyVault.Domain.Enums;

namespace EasyVault.Domain.Interface
{
    public interface ITransactionRepository : IRepository<Transaction>  
    {

        Task<IEnumerable<Transaction>> GetWalletTransactionsAsync(Guid walletId, int page, int pageSize);
        Task<IEnumerable<Transaction>> GetUserTransactionsAsync(string userId, int page, int pageSize);
        Task<Transaction?> GetByReferenceAsync(string reference);
        Task<IEnumerable<Transaction>> GetTransactionsByStatusAsync(TransactionStatus status);
        Task<int> GetWalletTransactionCountAsync(Guid walletId);
    }
}
