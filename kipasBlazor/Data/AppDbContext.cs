// Data/AppDbContext.cs
using kipasBlazor.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace kipasBlazor.Data
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Employee> Employees => Set<Employee>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.Entity<Employee>(e =>
            {
                e.ToTable("Employees");

                e.Property(p => p.Title)
                 .HasConversion<string>()
                 .HasMaxLength(16)
                 .IsRequired();

                e.Property(p => p.State)
                 .HasConversion<string>()
                 .HasMaxLength(32)
                 .IsRequired();

                e.Property(p => p.FirstName).IsRequired().HasMaxLength(100);
                e.Property(p => p.LastName).IsRequired().HasMaxLength(100);
                e.Property(p => p.Position).IsRequired().HasMaxLength(100);
                e.Property(p => p.Address).HasMaxLength(250);
                e.Property(p => p.Notes).HasMaxLength(2000);

                e.Property(p => p.BirthDate).HasColumnType("date").IsRequired();
                e.Property(p => p.HireDate).HasColumnType("date").IsRequired();

                e.Property(p => p.CreatedAtUtc)
                 .HasDefaultValueSql("GETUTCDATE()");

                
                e.HasIndex(p => new { p.LastName, p.FirstName });
                e.HasIndex(p => p.HireDate);
                e.HasIndex(p => p.State);
            });
        }
    }
}
