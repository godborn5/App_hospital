using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API_medico.ModelsTerminologia;

public partial class TerminologiaContext : DbContext
{
    public TerminologiaContext()
    {
    }

    public TerminologiaContext(DbContextOptions<TerminologiaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Medicamento> Medicamentos { get; set; }

    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Medicamento>(entity =>
        {
            entity.HasKey(e => e.NºRegistro);

            entity.Property(e => e.NºRegistro)
                .HasMaxLength(50)
                .HasColumnName("Nº_Registro");
            entity.Property(e => e.AfectaConducción)
                .HasMaxLength(50)
                .HasColumnName("Afecta_conducción");
            entity.Property(e => e.Comercializado).HasMaxLength(50);
            entity.Property(e => e.CódAtc)
                .HasMaxLength(50)
                .HasColumnName("Cód_ATC");
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.FechaAut).HasColumnName("Fecha_Aut");
            entity.Property(e => e.FechaEstado).HasColumnName("Fecha_Estado");
            entity.Property(e => e.Medicamento1)
                .HasMaxLength(150)
                .HasColumnName("Medicamento");
            entity.Property(e => e.NºPActivos).HasColumnName("Nº_P_Activos");
            entity.Property(e => e.Observaciones).HasMaxLength(100);
            entity.Property(e => e.PrincipiosActivos).HasColumnName("Principios_Activos");
            entity.Property(e => e.ProblemasDeSuministro)
                .HasMaxLength(50)
                .HasColumnName("Problemas_de_suministro");
            entity.Property(e => e.Sustituible).HasMaxLength(100);
            entity.Property(e => e.TrianguloAmarillo)
                .HasMaxLength(50)
                .HasColumnName("Triangulo_Amarillo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
