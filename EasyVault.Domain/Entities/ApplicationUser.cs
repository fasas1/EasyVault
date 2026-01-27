namespace EasyVault.Domain.Entities;

public class ApplicationUser
{
    public string Id { get; private set; } = string.Empty; // Will match Identity's Id
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    // Navigation properties
    public ICollection<Wallet> Wallets { get; private set; } = new List<Wallet>();

    private ApplicationUser() { } // EF Core constructor

    public static ApplicationUser Create(string id, string fullName, string email)
    {
        return new ApplicationUser
        {
            Id = id,
            FullName = fullName,
            Email = email,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateFullName(string fullName)
    {
        FullName = fullName;
    }
}