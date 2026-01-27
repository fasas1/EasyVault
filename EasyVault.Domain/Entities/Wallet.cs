using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyVault.Domain.Entities;

public class Wallet
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public decimal Balance { get; private set; }
    public string Currency { get; private set; } = "NGN";
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation properties
    public ApplicationUser ApplicationUser { get; private set; } = null!;
    public ICollection<Transaction> SentTransactions { get; private set; } = new List<Transaction>();
    public ICollection<Transaction> ReceivedTransactions { get; private set; } = new List<Transaction>();

    private Wallet() { }

    public static Wallet Create(string userId, string currency = "USD")
    {
        return new Wallet
        {
            UserId = userId,
            Currency = currency,
            Balance = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");
        Balance += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");
        if (Balance < amount)
            throw new InvalidOperationException("Insufficient funds");
        Balance -= amount;
        UpdatedAt = DateTime.UtcNow;
    }
}
