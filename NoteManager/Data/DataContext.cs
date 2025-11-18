using Microsoft.EntityFrameworkCore;
using NoteManager.Data.Entity;

namespace NoteManager.Data;

public class DataContext: DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }
    
    public DbSet<Note> Notes { get; set; }
    public DbSet<Category> Categories { get; set; }
}