using EasyVault.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyVault.Domain.Interface
{
 public interface IWalletRepository : IRepository<Wallet>
  {
        Task<IEnumerable<Wallet>> GetUserWalletsAsync(Guid userId);
        Task<Wallet?> GetWalletByCurrencyAsync(Guid userId, string currency);
        Task<decimal> GetTotalBalanceInCurrencyAsync(Guid userId, string targetCurrency);
    }
}
