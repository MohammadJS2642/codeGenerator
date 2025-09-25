using AspireApp1.ApiService.Models;
using Microsoft.EntityFrameworkCore;

namespace AspireApp1.ApiService;

public class ApiServiceDbContext(DbContextOptions<ApiServiceDbContext> options) : DbContext(options)
{
    public DbSet<InformationSchemaTable> InformationSchemaTables { get; set; }
    public DbSet<InformationSchemaColumn> InformationSchemaColumns { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<InformationSchemaTable>(tb =>
        {
            tb.HasNoKey();
            tb.ToView("TABLES", "INFORMATION_SCHEMA");
        });

        modelBuilder.Entity<InformationSchemaColumn>(sc =>
        {
            sc.HasNoKey();
            sc.ToView("COLUMNS", "INFORMATION_SCHEMA");
        });
    }
}
