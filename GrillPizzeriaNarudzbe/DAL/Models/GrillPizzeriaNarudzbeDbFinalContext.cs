using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public partial class GrillPizzeriaNarudzbeDbFinalContext : DbContext
{
    public GrillPizzeriaNarudzbeDbFinalContext()
    {
    }

    public GrillPizzeriaNarudzbeDbFinalContext(DbContextOptions<GrillPizzeriaNarudzbeDbFinalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alergen> Alergens { get; set; }

    public virtual DbSet<Hrana> Hranas { get; set; }

    public virtual DbSet<Kategorija> Kategorijas { get; set; }

    public virtual DbSet<Korisnik> Korisniks { get; set; }

    public virtual DbSet<Log> Logs { get; set; }

    public virtual DbSet<Narudzba> Narudzbas { get; set; }

    public virtual DbSet<NarudzbaStavka> NarudzbaStavkas { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
   => optionsBuilder.UseSqlServer("name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hrana>(entity =>
        {
            entity.HasOne(d => d.Kategorija).WithMany(p => p.Hranas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_KategorijaId");

            entity.HasMany(d => d.Alergens).WithMany(p => p.Hranas)
                .UsingEntity<Dictionary<string, object>>(
                    "HranaAlergen",
                    r => r.HasOne<Alergen>().WithMany()
                        .HasForeignKey("AlergenId")
                        .HasConstraintName("FK_AlergenId"),
                    l => l.HasOne<Hrana>().WithMany()
                        .HasForeignKey("HranaId")
                        .HasConstraintName("FK_HranaId_HranaAlergen"),
                    j =>
                    {
                        j.HasKey("HranaId", "AlergenId");
                        j.ToTable("HranaAlergen");
                    });
        });

        modelBuilder.Entity<Korisnik>(entity =>
        {
            entity.Property(e => e.UserRoleId).HasDefaultValue(1);

            entity.HasOne(d => d.UserRole).WithMany(p => p.Korisniks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRole");
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.Property(e => e.Timestamp).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Narudzba>(entity =>
        {
            entity.Property(e => e.Datum).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Korisnik).WithMany(p => p.Narudzbas).HasConstraintName("FK_KorisnikId");
        });

        modelBuilder.Entity<NarudzbaStavka>(entity =>
        {
            entity.HasOne(d => d.Hrana).WithMany(p => p.NarudzbaStavkas).HasConstraintName("FK_HranaId_NarudzbaStavka");

            entity.HasOne(d => d.Narudzba).WithMany(p => p.NarudzbaStavkas).HasConstraintName("FK_NarudzbaId");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
