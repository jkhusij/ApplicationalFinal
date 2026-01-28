using System.Diagnostics;
using static MudBlazor.CategoryTypes;

namespace JournalApp.Models;

/// <summary>
/// Contains all available moods categorized by sentiment
/// This is like a menu of moods you can choose from
/// </summary>
public static class MoodOptions
{
    // HAPPY MOODS (make you feel good)
    public static readonly Dictionary<string, string> PositiveMoods = new()
    {
        { "Happy", "Positive" },
        { "Excited", "Positive" },
        { "Relaxed", "Positive" },
        { "Grateful", "Positive" },
        { "Confident", "Positive" }
    };

    // NEUTRAL MOODS (neither good nor bad)
    public static readonly Dictionary<string, string> NeutralMoods = new()
    {
        { "Calm", "Neutral" },
        { "Thoughtful", "Neutral" },
        { "Curious", "Neutral" },
        { "Nostalgic", "Neutral" },
        { "Bored", "Neutral" }
    };

    // SAD MOODS (might need attention)
    public static readonly Dictionary<string, string> NegativeMoods = new()
    {
        { "Sad", "Negative" },
        { "Angry", "Negative" },
        { "Stressed", "Negative" },
        { "Lonely", "Negative" },
        { "Anxious", "Negative" }
    };

    // Get ALL moods together
    public static Dictionary<string, string> AllMoods()
    {
        var all = new Dictionary<string, string>();
        foreach (var mood in PositiveMoods) all.Add(mood.Key, mood.Value);
        foreach (var mood in NeutralMoods) all.Add(mood.Key, mood.Value);
        foreach (var mood in NegativeMoods) all.Add(mood.Key, mood.Value);
        return all;
    }

    // Find category for a specific mood
    public static string GetCategory(string mood)
    {
        var allMoods = AllMoods();
        return allMoods.ContainsKey(mood) ? allMoods[mood] : "Neutral";
    }
}

/// <summary>
/// Pre-defined tags for categorizing entries
/// Like stickers you can put on your journal pages
/// </summary>
public static class TagOptions
{
    public static readonly List<string> PrebuiltTags = new()
    {
        "Work", "Career", "Studies", "Family", "Friends", "Relationships",
        "Health", "Fitness", "Personal Growth", "Self-care", "Hobbies",
        "Travel", "Nature", "Finance", "Spirituality", "Birthday",
        "Holiday", "Vacation", "Celebration", "Exercise", "Reading",
        "Writing", "Cooking", "Meditation", "Yoga", "Music", "Shopping",
        "Parenting", "Projects", "Planning", "Reflection"
    };
}