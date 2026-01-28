using SQLite;
using JournalApp.Models;
namespace JournalApp.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection _db;
    async Task Init()
    {
        if (_db != null) return;
        _db = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "Journal.db3"));
        await _db.CreateTableAsync<JournalEntry>();
    }
    public async Task<string> SaveEntryAsync(JournalEntry entry)
    {
        await Init();
        var today = DateTime.Today;
        // Rule: Only one entry per day
        var existing = await _db.Table<JournalEntry>().Where(x => x.CreatedAt >= today).FirstOrDefaultAsync();
        if (existing != null && entry.Id == 0) return "Error: Already written today!";
        await _db.InsertAsync(entry);
        return "Success";
    }
    public async Task<List<JournalEntry>> GetEntriesAsync()
    {
        await Init();
        return await _db.Table<JournalEntry>().ToListAsync();
    }
}