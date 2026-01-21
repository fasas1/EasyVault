

namespace EasyVault.Domain.Entities
{
    public class ApplicationUser 
    {
        public string? FullName { get; set; }
        public ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
    }
}
