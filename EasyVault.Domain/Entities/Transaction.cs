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

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(3)]
        public string Currency { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Reference { get; set; } = string.Empty; 

        [Required]
        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

        [Required]
        public TransactionType Type { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public decimal? ExchangeRate { get; set; } // For currency conversion

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        // Navigation properties
        public Wallet? FromWallet { get; set; }
        public Wallet? ToWallet { get; set; }
    }
}
