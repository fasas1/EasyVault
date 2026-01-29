using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using EasyVault.Domain.Enums;
using TransactionStatus = EasyVault.Domain.Enums.TransactionStatus;

namespace EasyVault.Domain.Entities
{
    public class Transaction
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();    
        public Guid? FromWalletId { get; set; }
        public Guid? ToWalletId { get; set; }
        public decimal Amount { get; set; }    
        public string Currency { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty; 

        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
        public TransactionType Type { get; set; }
        public string? Description { get; set; }

        public decimal? ExchangeRate { get; set; } // For currency conversion

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        // Navigation properties
        public virtual Wallet? FromWallet { get; set; }
        public virtual Wallet? ToWallet { get; set; }


        public static string GenerateReference()
        {
            var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
            var randomPart = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            return $"TXN_{datePart}_{randomPart}";
        }
        public void MarkAsSuccess()
        {
            Status = TransactionStatus.Success;
            CompletedAt = DateTime.UtcNow;
        }
        public void MarkAsFailed()
        {
            Status = TransactionStatus.Failed;
            CompletedAt = DateTime.UtcNow;
        }
    }
}
