using JournalApp.Models;

namespace JournalApp.Services;

/// <summary>
/// Represents a single journal entry for a specific day
/// This is like one page in your diary
/// </summary>
public class JournalEntry
{
    // Unique ID for this entry
    public int Id { get; set; }

    // What date is this entry for? (e.g., January 15, 2026)
    public DateOnly EntryDate { get; set; }

    // Title of your entry (like "My Amazing Day")
    public string Title { get; set; } = string.Empty;

    // The actual content (what you wrote)
    public string Content { get; set; } = string.Empty;

    // When you first created this entry
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // When you last edited it
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Your main mood (REQUIRED - like "Happy")
    public string PrimaryMood { get; set; } = string.Empty;

    // Is it Positive, Neutral, or Negative?
    public string PrimaryMoodCategory { get; set; } = string.Empty;

    // Optional second mood (like "Excited")
    public string? SecondaryMood1 { get; set; }
    public string? SecondaryMood1Category { get; set; }

    // Optional third mood (like "Grateful")
    public string? SecondaryMood2 { get; set; }
    public string? SecondaryMood2Category { get; set; }

    // Category (like "Personal" or "Work")
    public string? Category { get; set; }

    // Tags separated by commas (like "work,health,fitness")
    public string Tags { get; set; } = string.Empty;

    // How many words you wrote
    public int WordCount { get; set; }

    // Which user owns this entry
    public int UserId { get; set; }
    public virtual User? User { get; set; }

    /// <summary>
    /// Helper: Get tags as a list instead of comma-separated
    /// </summary>
    public List<string> GetTagsList()
    {
        if (string.IsNullOrWhiteSpace(Tags))
            return new List<string>();

        return Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                  .Select(t => t.Trim())
                  .ToList();
    }

    /// <summary>
    /// Helper: Set tags from a list
    /// </summary>
    public void SetTagsList(List<string> tags)
    {
        Tags = string.Join(",", tags.Where(t => !string.IsNullOrWhiteSpace(t)));
    }
}