using BirthdayMaster.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BirthdayMaster.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Person> Persons => Set<Person>();
    public DbSet<GiftIdea> GiftIdeas => Set<GiftIdea>();
    public DbSet<ReminderSetting> ReminderSettings => Set<ReminderSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
