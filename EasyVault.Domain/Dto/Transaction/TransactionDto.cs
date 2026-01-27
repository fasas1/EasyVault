using EasyVault.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyVault.Domain.Dto.Transaction
{
    public class TransactionDto
    {
        public Guid Id { get; set; }
        public Guid? FromWalletId { get; set; }
        public Guid? ToWalletId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public TransactionStatus Status { get; set; }
        public TransactionType Type { get; set; }
        public string? Description { get; set; }
        public decimal? ExchangeRate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
