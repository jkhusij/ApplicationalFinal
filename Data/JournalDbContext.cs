using Microsoft.EntityFrameworkCore;
using JournalApp.Models;

namespace JournalApp.Data;

/// <summary>
/// Database context - This is like a filing cabinet manager
/// It handles saving and loading data from the database
/// </summary>
public class JournalDbContext : DbContext
{
    // A table for storing users
    public DbSet<User> Users { get; set; }

    // A table for storing journal entries
    public DbSet<JournalEntry> JournalEntries { get; set; }

    // Constructor - this runs when the database manager is created
    public JournalDbContext(DbContextOptions<JournalDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Configure where the database file is stored
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Create the database in your computer's app data folder
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "JournalApp",
                "journal.db"
            );

            // Create the folder if it doesn't exist
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

            // Tell the database to use SQLite (a simple file-based database)
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }

    /// <summary>
    /// Configure how tables and relationships work
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure JournalEntry table
        modelBuilder.Entity<JournalEntry>(entity =>
        {
            // Set primary key (unique ID)
            entity.HasKey(e => e.Id);

            // Create index for fast date lookups
            entity.HasIndex(e => e.EntryDate);

            // Create index for fast user lookups
            entity.HasIndex(e => e.UserId);

            // Make sure one entry per day per user (unique constraint)
            entity.HasIndex(e => new { e.UserId, e.EntryDate })
                  .IsUnique();

            // Set up relationship: User has many Entries
            entity.HasOne(e => e.User)
                  .WithMany(u => u.Entries)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure User table
        modelBuilder.Entity<User>(entity =>
        {
            // Set primary key
            entity.HasKey(u => u.Id);

            // Username must be unique
            entity.HasIndex(u => u.Username)
                  .IsUnique();
        });
    }
}