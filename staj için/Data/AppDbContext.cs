using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using staj_için.Models;

namespace staj_için.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Intern> Intern { get; set; }

    public virtual DbSet<Mentorler> Mentorler { get; set; }

    public virtual DbSet<Projeler> Projeler { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Intern>(entity =>
        {
            entity.HasKey(e => e.ID).HasName("PK__Intern__3214EC2709D24CC2");

            entity.Property(e => e.TotalDayOfIntern).HasComputedColumnSql("(datediff(day,[StartOfIntern],[EndOfIntern]))", true);
        });

        modelBuilder.Entity<Mentorler>(entity =>
        {
            entity.HasKey(e => e.ID).HasName("PK__Mentorle__3214EC27598175A0");
        });

        modelBuilder.Entity<Projeler>(entity =>
        {
            entity.HasKey(e => e.ID).HasName("PK__Projeler__3214EC27B16D255C");

            entity.HasOne(d => d.Intern).WithOne(p => p.Projeler)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Projeler__Intern__4CA06362");

            entity.HasOne(d => d.Mentor).WithMany(p => p.Projelers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Projeler__Mentor__4D94879B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
