using CRMConnect.Data;
using CRMConnect.Models;

namespace CRMConnect.Services;

public class UserService
{
    private readonly UserRepository _repository;
    private static readonly string[] ValidRoles = { "Admin", "SalesRep" };

    public UserService(UserRepository repository)
    {
        _repository = repository;
    }

    public List<User> GetAll() => _repository.GetAll();
    public List<User> GetSalesReps() => _repository.GetAll().Where(u => u.Role == "SalesRep").ToList();
    public User? GetById(int id) => _repository.GetById(id);

    public (bool Success, string? Error) Create(string name, string email, string plainPassword, string role)
    {
        var error = Validate(name, email, role);
        if (error != null) return (false, error);
        if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < 6)
            return (false, "Password must be at least 6 characters.");

        if (_repository.GetByEmail(email) != null)
            return (false, "A user with this email already exists.");

        _repository.Insert(new User
        {
            Name = name,
            Email = email,
            PasswordHash = AuthService.HashPassword(plainPassword),
            Role = role
        });
        return (true, null);
    }

    public (bool Success, string? Error) Update(User user, string? newPlainPassword)
    {
        var error = Validate(user.Name, user.Email, user.Role);
        if (error != null) return (false, error);
        if (_repository.GetById(user.UserId) == null) return (false, "User not found.");

        _repository.Update(user);

        if (!string.IsNullOrWhiteSpace(newPlainPassword))
        {
            if (newPlainPassword.Length < 6) return (false, "New password must be at least 6 characters.");
            _repository.UpdatePassword(user.UserId, AuthService.HashPassword(newPlainPassword));
        }

        return (true, null);
    }

    public void Delete(int id) => _repository.Delete(id);

    private static string? Validate(string name, string email, string role)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Name is required.";
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) return "A valid email is required.";
        if (!ValidRoles.Contains(role)) return "Invalid role selected.";
        return null;
    }
}
