using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ApiGestionBiblioteca.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Libro> Libros { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Libro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Libro__3214EC076A0EDF0B");

            entity.ToTable("Libro");

            entity.Property(e => e.FechaPrestamo).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.NombreUsuario).HasMaxLength(150);
            entity.Property(e => e.Titulo).HasMaxLength(250);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
