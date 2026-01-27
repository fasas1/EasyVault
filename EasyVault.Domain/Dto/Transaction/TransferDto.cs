using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyVault.Domain.Dto.Transaction
{
    public class TransferDto
    {
        [Required]
        public Guid FromWalletId { get; set; }

        [Required]
        public Guid ToWalletId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "PIN must be 4 digits")]
        public string TransactionPin { get; set; } = string.Empty;
    }
}
