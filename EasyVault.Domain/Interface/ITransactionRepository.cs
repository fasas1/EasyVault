using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace EasyVault.Domain.Interface
{
    public interface ITransactionRepository : IRepository<Transaction>
    {

        Task<IEnumerable<Transaction>> GetWalletTransactionsAsync(Guid walletId, int page, int pageSize);
        Task<IEnumerable<Transaction>> GetUserTransactionsAsync(Guid userId, int page, int pageSize);
        Task<Transaction?> GetByReferenceAsync(string reference);
        Task<IEnumerable<Transaction>> GetTransactionsByStatusAsync(TransactionStatus status);
        Task<int> GetWalletTransactionCountAsync(Guid walletId);
    }
}
