namespace JournalApp.Models;

/// <summary>
/// Represents a user account for the journal application
/// This is like a registration form - it stores username and password
/// </summary>
public class User
{
    // ID number for this user (automatically assigned by database)
    public int Id { get; set; }

    // Username (like "john_doe")
    public string Username { get; set; } = "default_user";

    // Password (encrypted for security)
    public string PasswordHash { get; set; } = string.Empty;

    // When this account was created
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // All journal entries belonging to this user
    public virtual ICollection<JournalEntry> Entries { get; set; } = new List<JournalEntry>();
}