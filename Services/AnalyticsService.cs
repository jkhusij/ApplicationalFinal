using JournalApp.Data;
using JournalApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Controls;
using System.Diagnostics;

namespace JournalApp.Services;

/// <summary>
/// Handles all analytics and statistics calculations
/// This is like an accountant who calculates your journal stats
/// </summary>
public class AnalyticsService
{
    private readonly JournalDbContext _context;
    private readonly AuthService _authService;

    public AnalyticsService(JournalDbContext context, AuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    /// <summary>
    /// Calculate current daily streak (how many days in a row you've written)
    /// </summary>
    public async Task<int> GetCurrentStreakAsync()
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return 0;

        var entries = await _context.JournalEntries
            .Where(e => e.UserId == user.Id)
            .OrderByDescending(e => e.EntryDate)
            .Select(e => e.EntryDate)
            .ToListAsync();

        if (entries.Count == 0) return 0;

        var streak = 0;
        var currentDate = DateOnly.FromDateTime(DateTime.Today);

        foreach (var entryDate in entries)
        {
            if (entryDate == currentDate || entryDate == currentDate.AddDays(-streak))
            {
                streak++;
                currentDate = entryDate.AddDays(-1);
            }
            else
            {
                break;
            }
        }

        return streak;
    }

    /// <summary>
    /// Calculate longest streak ever achieved
    /// </summary>
    public async Task<int> GetLongestStreakAsync()
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return 0;

        var entries = await _context.JournalEntries
            .Where(e => e.UserId == user.Id)
            .OrderBy(e => e.EntryDate)
            .Select(e => e.EntryDate)
            .ToListAsync();

        if (entries.Count == 0) return 0;

        int longestStreak = 1;
        int currentStreak = 1;

        for (int i = 1; i < entries.Count; i++)
        {
            if (entries[i].DayNumber == entries[i - 1].DayNumber + 1)
            {
                currentStreak++;
                longestStreak = Math.Max(longestStreak, currentStreak);
            }
            else
            {
                currentStreak = 1;
            }
        }

        return longestStreak;
    }

    /// <summary>
    /// Get missed days (days you didn't write)
    /// </summary>
    public async Task<List<DateOnly>> GetMissedDaysAsync(DateOnly startDate, DateOnly endDate)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return new List<DateOnly>();

        var entries = await _context.JournalEntries
            .Where(e => e.UserId == user.Id &&
                       e.EntryDate >= startDate &&
                       e.EntryDate <= endDate)
            .Select(e => e.EntryDate)
            .ToListAsync();

        var entryDates = new HashSet<DateOnly>(entries);
        var missedDays = new List<DateOnly>();

        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            if (!entryDates.Contains(date))
            {
                missedDays.Add(date);
            }
        }

        return missedDays;
    }

    /// <summary>
    /// Get mood distribution (percentage of Positive, Neutral, Negative)
    /// </summary>
    public async Task<Dictionary<string, double>> GetMoodDistributionAsync(DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return new Dictionary<string, double>();

        var query = _context.JournalEntries.Where(e => e.UserId == user.Id);

        if (startDate.HasValue)
            query = query.Where(e => e.EntryDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(e => e.EntryDate <= endDate.Value);

        var entries = await query.ToListAsync();

        if (entries.Count == 0)
            return new Dictionary<string, double>
            {
                { "Positive", 0 },
                { "Neutral", 0 },
                { "Negative", 0 }
            };

        var positive = entries.Count(e => e.PrimaryMoodCategory == "Positive");
        var neutral = entries.Count(e => e.PrimaryMoodCategory == "Neutral");
        var negative = entries.Count(e => e.PrimaryMoodCategory == "Negative");

        var total = entries.Count;

        return new Dictionary<string, double>
        {
            { "Positive", (positive / (double)total) * 100 },
            { "Neutral", (neutral / (double)total) * 100 },
            { "Negative", (negative / (double)total) * 100 }
        };
    }

    /// <summary>
    /// Get most frequent mood
    /// </summary>
    public async Task<string?> GetMostFrequentMoodAsync(DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return null;

        var query = _context.JournalEntries.Where(e => e.UserId == user.Id);

        if (startDate.HasValue)
            query = query.Where(e => e.EntryDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(e => e.EntryDate <= endDate.Value);

        var moods = await query
            .Select(e => e.PrimaryMood)
            .ToListAsync();

        if (moods.Count == 0) return null;

        return moods.GroupBy(m => m)
                   .OrderByDescending(g => g.Count())
                   .First()
                   .Key;
    }

    /// <summary>
    /// Get most used tags
    /// </summary>
    public async Task<Dictionary<string, int>> GetMostUsedTagsAsync(DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var user = await _authService.GetCurrentUserAsync();
        if (user == null) return new Dictionary<string, int>();

        var query = _context.JournalEntries.Where(e => e.UserId == user.Id);

        if (startDate.HasValue)
            query = query.Where(e => e.EntryDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(e => e.EntryDate <= endDate.Value);

        var entries = await query
            .Select(e => e.Tags)
            .ToListAsync();

        var tagCounts = new Dictionary<string, int>();

        foreach (var tagString in entries)
        {
            if (string.IsNullOrWhiteSpace(tagString)) continue;

            var tags = tagString.Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tag in tags)
            {
                var trimmedTag = tag.Trim();
                if (tagCounts.ContainsKey(trimmedTag))
                    tagCounts[trimmedTag]++;
                else
                    tagCounts[trimmedTag] = 1;
            }
        }

        return tagCounts.OrderByDescending(kvp => kvp.Value)
                       .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
    }
}