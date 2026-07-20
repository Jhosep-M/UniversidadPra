using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Blazor.Server.Models;

public partial class BdUniversidadContext : DbContext
{
    public BdUniversidadContext()
    {
    }

    public BdUniversidadContext(DbContextOptions<BdUniversidadContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alumno> Alumnos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alumno>(entity =>
        {
            entity.HasKey(e => e.Codigoalumno).HasName("PK__ALUMNOS__C9DADE6D6412A788");

            entity.ToTable("ALUMNOS");

            entity.Property(e => e.Codigoalumno).HasColumnName("CODIGOALUMNO");
            entity.Property(e => e.Fechanacimiento).HasColumnName("FECHANACIMIENTO");
            entity.Property(e => e.Genero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("GENERO");
            entity.Property(e => e.Latitud).HasColumnName("LATITUD");
            entity.Property(e => e.Longitud).HasColumnName("LONGITUD");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Telefono)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TELEFONO");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
