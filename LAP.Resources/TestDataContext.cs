using Microsoft.EntityFrameworkCore;

namespace LAP.Resources;

internal sealed class TestDataContext : DbContext
{
    private readonly string _databasePath;

    public TestDataContext(string databasePath)
    {
        _databasePath = databasePath;
    }

    public DbSet<TestDataRecord> Records => Set<TestDataRecord>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_databasePath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TestDataRecord>(entity =>
        {
            entity.ToTable("TestData");
            entity.HasKey(record => record.Id);
            entity.Property(record => record.DataSet).IsRequired();
            entity.Property(record => record.Payload).IsRequired();
            entity.HasIndex(record => new { record.DataSet, record.Position })
                .IsUnique();
        });
    }
}