using System.Security.Cryptography;
using MediLink.Data;
using MediLink.Models;
using Microsoft.EntityFrameworkCore;

namespace MediLink.Services;

public class AuthenticationService
{
    private readonly MediLinkDbContext _dbContext;

    public AuthenticationService(MediLinkDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public User? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser != null;

    public async Task<bool> LoginAsync(string username, string password)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(account => account.Username == username && account.IsActive);

        if (user == null || !VerifyPassword(password, user.PasswordHash))
        {
            return false;
        }

        CurrentUser = user;
        return true;
    }

    public void Logout()
    {
        CurrentUser = null;
    }

    public static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        const int iterations = 100_000;

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);

        return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string storedHash)
    {
        var parts = storedHash.Split('.');

        if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations))
        {
            return false;
        }

        var salt = Convert.FromBase64String(parts[1]);
        var expectedHash = Convert.FromBase64String(parts[2]);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        var actualHash = pbkdf2.GetBytes(32);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}


