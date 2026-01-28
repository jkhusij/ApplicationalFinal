using QuestPDF.Fluent;
using JournalApp.Models;
using JournalApp.Data;

namespace JournalApp.Services;

public class ExportServices : IExportService
{
    private readonly DatabaseContext _db;
    public ExportServices(DatabaseContext db) => _db = db;

    public async Task ExportJournalToPdf(DateTime start, DateTime end)
    {
        var entries = await _db.GetEntriesAsync();

        Document.Create(container => {
            container.Page(page => {
                page.Margin(30);
                page.Content().Column(col => {
                    foreach (var entry in entries.Where(e => e.CreatedAt >= start && e.CreatedAt <= end))
                    {
                        col.Item().PaddingBottom(5).Text(entry.Title).FontSize(18).SemiBold();
                        col.Item().PaddingBottom(10).Text(entry.Content);
                    }
                });
            });
        }).GeneratePdf("JournalExport.pdf");
    }
} // <--- Only one brace here to close the class