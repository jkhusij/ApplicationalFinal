using Microsoft.EntityFrameworkCore;
using JournalApp.Data;
using JournalApp.Models;
using BCrypt.Net;

namespace JournalApp.Services;

/// <summary>
/// Handles user authentication and password management
/// This is like a security guard checking if your password is correct
/// </summary>
public class AuthService
{
    private readonly JournalDbContext _context;
    private User? _currentUser;

    public AuthService(JournalDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get or create the default user
    /// </summary>
    public async Task<User> GetOrCreateDefaultUserAsync()
    {
        var user = await _context.Users.FirstOrDefaultAsync();

        if (user == null)
        {
            user = new User
            {
                Username = "default_user",
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        return user;
    }

    /// <summary>
    /// Check if password is set
    /// </summary>
    public async Task<bool> IsPasswordSetAsync()
    {
        var user = await GetOrCreateDefaultUserAsync();
        return !string.IsNullOrEmpty(user.PasswordHash);
    }

    /// <summary>
    /// Set or update password (encrypted for security)
    /// </summary>
    public async Task<bool> SetPasswordAsync(string password)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            var user = await GetOrCreateDefaultUserAsync();

            // Hash the password using BCrypt (makes it unreadable)
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);

            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Verify password - check if the password is correct
    /// </summary>
    public async Task<bool> VerifyPasswordAsync(string password)
    {
        try
        {
            var user = await GetOrCreateDefaultUserAsync();

            if (string.IsNullOrEmpty(user.PasswordHash))
                return true; // No password set yet, allow access

            // Check if password matches the encrypted one
            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Login user
    /// </summary>
    public async Task<bool> LoginAsync(string password)
    {
        var isValid = await VerifyPasswordAsync(password);

        if (isValid)
        {
            _currentUser = await GetOrCreateDefaultUserAsync();
        }

        return isValid;
    }

    /// <summary>
    /// Logout user
    /// </summary>
    public void Logout()
    {
        _currentUser = null;
    }

    /// <summary>
    /// Check if user is logged in
    /// </summary>
    public bool IsLoggedIn()
    {
        return _currentUser != null;
    }

    /// <summary>
    /// Get current user
    /// </summary>
    public async Task<User?> GetCurrentUserAsync()
    {
        if (_currentUser == null)
        {
            _currentUser = await GetOrCreateDefaultUserAsync();
        }
        return _currentUser;
    }
}