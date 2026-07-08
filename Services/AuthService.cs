using System.Security.Cryptography;
using System.Text;
using CRMConnect.Data;
using CRMConnect.Models;

namespace CRMConnect.Services;

public class AuthService
{
    private readonly UserRepository _userRepository;

    public AuthService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <summary>
    /// Hashes a plain-text password with SHA-256 and encodes it as Base64.
    /// NOTE: SHA-256 is used here to keep the assignment dependency-free.
    /// For a production system, use a salted algorithm like BCrypt or PBKDF2 instead.
    /// </summary>
    public static string HashPassword(string plainPassword)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainPassword));
        return Convert.ToBase64String(bytes);
    }

    public User? ValidateLogin(string email, string plainPassword)
    {
        var user = _userRepository.GetByEmail(email);
        if (user == null) return null;

        var hash = HashPassword(plainPassword);
        return hash == user.PasswordHash ? user : null;
    }

    public int Register(string name, string email, string plainPassword, string role)
    {
        var user = new User
        {
            Name = name,
            Email = email,
            PasswordHash = HashPassword(plainPassword),
            Role = role
        };
        return _userRepository.Insert(user);
    }
}
