using Microsoft.EntityFrameworkCore;
using MovieMood.Models;

namespace MovieMood.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<SearchRecord> SearchRecords => Set<SearchRecord>();
}