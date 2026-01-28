using Microsoft.EntityFrameworkCore;
using JournalApp.Data;
using JournalApp.Models;

namespace JournalApp.Services;

/// <summary>
/// Handles all journal entry operations (create, read, update, delete)
/// This is like a filing clerk who organizes your journal entries
/// </summary>
public class JournalService
{
    private readonly JournalDbContext _context;
    private readonly AuthService _authService;

    public JournalService(JournalDbContext context, AuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    /// <summary>
    /// Get entry for a specific date
    /// </summary>
    public async Task<JournalEntry?> GetEntryByDateAsync(DateOnly date)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return null;

        return await _context.JournalEntries
            .FirstOrDefaultAsync(e => e.UserId == user.Id && e.EntryDate == date);
    }

    /// <summary>
    /// Get today's entry
    /// </summary>
    public async Task<JournalEntry?> GetTodayEntryAsync()
    {
        return await GetEntryByDateAsync(DateOnly.FromDateTime(DateTime.Today));
    }

    /// <summary>
    /// Create new entry (only if one doesn't exist for that date)
    /// </summary>
    public async Task<JournalEntry?> CreateEntryAsync(JournalEntry entry)
    {
        try
        {
            var user = await _authService.GetCurrentUserAsync();
            if (user == null) return null;

            // Check if entry already exists for this date
            var existing = await GetEntryByDateAsync(entry.EntryDate);
            if (existing != null)
                return null; // One entry per day rule!

            entry.UserId = user.Id;
            entry.CreatedAt = DateTime.Now;
            entry.UpdatedAt = DateTime.Now;
            entry.WordCount = CountWords(entry.Content);

            _context.JournalEntries.Add(entry);
            await _context.SaveChangesAsync();

            return entry;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Update existing entry
    /// </summary>
    public async Task<bool> UpdateEntryAsync(JournalEntry entry)
    {
        try
        {
            var existing = await _context.JournalEntries.FindAsync(entry.Id);
            if (existing == null) return false;

            existing.Title = entry.Title;
            existing.Content = entry.Content;
            existing.PrimaryMood = entry.PrimaryMood;
            existing.PrimaryMoodCategory = entry.PrimaryMoodCategory;
            existing.SecondaryMood1 = entry.SecondaryMood1;
            existing.SecondaryMood1Category = entry.SecondaryMood1Category;
            existing.SecondaryMood2 = entry.SecondaryMood2;
            existing.SecondaryMood2Category = entry.SecondaryMood2Category;
            existing.Category = entry.Category;
            existing.Tags = entry.Tags;
            existing.UpdatedAt = DateTime.Now;
            existing.WordCount = CountWords(entry.Content);

            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Delete entry
    /// </summary>
    public async Task<bool> DeleteEntryAsync(int entryId)
    {
        try
        {
            var entry = await _context.JournalEntries.FindAsync(entryId);
            if (entry == null) return false;

            _context.JournalEntries.Remove(entry);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Get all entries (with pagination - 10 per page)
    /// </summary>
    public async Task<List<JournalEntry>> GetEntriesAsync(int page = 1, int pageSize = 10)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return new List<JournalEntry>();

        return await _context.JournalEntries
            .Where(e => e.UserId == user.Id)
            .OrderByDescending(e => e.EntryDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    /// <summary>
    /// Get total number of entries
    /// </summary>
    public async Task<int> GetTotalEntriesAsync()
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return 0;

        return await _context.JournalEntries
            .Where(e => e.UserId == user.Id)
            .CountAsync();
    }

    /// <summary>
    /// Search entries by title or content
    /// </summary>
    public async Task<List<JournalEntry>> SearchEntriesAsync(string searchTerm)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return new List<JournalEntry>();

        return await _context.JournalEntries
            .Where(e => e.UserId == user.Id &&
                       (e.Title.Contains(searchTerm) || e.Content.Contains(searchTerm)))
            .OrderByDescending(e => e.EntryDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get entries in a date range
    /// </summary>
    public async Task<List<JournalEntry>> GetEntriesByDateRangeAsync(DateOnly startDate, DateOnly endDate)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return new List<JournalEntry>();

        return await _context.JournalEntries
            .Where(e => e.UserId == user.Id &&
                       e.EntryDate >= startDate &&
                       e.EntryDate <= endDate)
            .OrderByDescending(e => e.EntryDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get entries by mood
    /// </summary>
    public async Task<List<JournalEntry>> GetEntriesByMoodAsync(string mood)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return new List<JournalEntry>();

        return await _context.JournalEntries
            .Where(e => e.UserId == user.Id &&
                       (e.PrimaryMood == mood ||
                        e.SecondaryMood1 == mood ||
                        e.SecondaryMood2 == mood))
            .OrderByDescending(e => e.EntryDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get entries by tag
    /// </summary>
    public async Task<List<JournalEntry>> GetEntriesByTagAsync(string tag)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return new List<JournalEntry>();

        return await _context.JournalEntries
            .Where(e => e.UserId == user.Id && e.Tags.Contains(tag))
            .OrderByDescending(e => e.EntryDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get entries for a specific month (for calendar view)
    /// </summary>
    public async Task<Dictionary<DateOnly, JournalEntry>> GetEntriesForMonthAsync(int year, int month)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return new Dictionary<DateOnly, JournalEntry>();

        var startDate = new DateOnly(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var entries = await _context.JournalEntries
            .Where(e => e.UserId == user.Id &&
                       e.EntryDate >= startDate &&
                       e.EntryDate <= endDate)
            .ToListAsync();

        return entries.ToDictionary(e => e.EntryDate, e => e);
    }

    /// <summary>
    /// Count words in content
    /// </summary>
    private int CountWords(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return 0;

        return content.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}