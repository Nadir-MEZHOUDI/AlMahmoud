using AlMahmoud.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AlMahmoud.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Message>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200);
            e.Property(x => x.Subject).HasMaxLength(300);
            e.HasIndex(x => x.CreatedAt);
            if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
                e.Property(x => x.ExtraJson).HasColumnType("jsonb");
        });

        b.Entity<Student>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            e.Property(x => x.Tribe).HasMaxLength(200);
            e.Property(x => x.Country).HasMaxLength(120);
            e.Property(x => x.Status).HasConversion<string>();
            e.HasIndex(x => x.Status);
            if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
                e.Property(x => x.ExtraJson).HasColumnType("jsonb");
        });

        b.Entity<Feedback>(e =>
        {
            e.Property(x => x.Type).HasConversion<string>();
            e.Property(x => x.Status).HasConversion<string>();
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.SectionRef).HasMaxLength(200);
            e.HasIndex(x => new { x.Type, x.Status });
            e.HasIndex(x => x.CreatedAt);
            if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
                e.Property(x => x.ExtraJson).HasColumnType("jsonb");
        });
    }
}
