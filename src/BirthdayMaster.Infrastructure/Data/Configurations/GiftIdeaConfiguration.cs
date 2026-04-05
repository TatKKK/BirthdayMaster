using BirthdayMaster.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BirthdayMaster.Infrastructure.Data.Configurations;

public class GiftIdeaConfiguration : IEntityTypeConfiguration<GiftIdea>
{
    public void Configure(EntityTypeBuilder<GiftIdea> builder)
    {
        builder.ToTable("GiftIdeas");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.EstimatedPrice).HasPrecision(18, 2);
        builder.Property(x => x.Link).HasMaxLength(2000);
        builder.Property(x => x.CreatedAtUtc).IsRequired();
    }
}
