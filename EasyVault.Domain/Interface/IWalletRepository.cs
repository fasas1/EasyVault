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
        Task<IEnumerable<Wallet>> GetUserWalletsAsync(string userId);   
        Task<Wallet?> GetWalletByCurrencyAsync(string userId, string currency);
        Task<decimal> GetTotalBalanceInCurrencyAsync(string userId, string targetCurrency);
    }
}
