using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API_medico.Models;

public partial class ClinicaContext : DbContext
{
    public ClinicaContext()
    {
    }

    public ClinicaContext(DbContextOptions<ClinicaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CitaMedica> CitaMedicas { get; set; }

    public virtual DbSet<HistorialMedico> HistorialMedico { get; set; }

    public virtual DbSet<Medico> Medicos { get; set; }

    public virtual DbSet<Paciente> Pacientes { get; set; }

    public virtual DbSet<Prescripcion> Prescripciones { get; set; }

    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CitaMedica>(entity =>
        {
            entity.HasKey(e => e.IdCita).HasName("PK__CitaMedi__394B02024E23C96A");

            entity.ToTable("CitaMedica");

            entity.Property(e => e.Cipapaciente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CIPAPaciente");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FechaHora).HasColumnType("datetime");
            entity.Property(e => e.IdMedico)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Motivo).HasMaxLength(255);
        });

        modelBuilder.Entity<HistorialMedico>(entity =>
        {
            entity.HasKey(e => e.IdHistorialMedico).HasName("PK__Historia__8F4C4A76BA388B34");

            entity.ToTable("HistorialMedico");

            entity.Property(e => e.Alergias).IsUnicode(false);
            entity.Property(e => e.CirugiasPrevias).IsUnicode(false);
            entity.Property(e => e.EnfermedadesCronicas).IsUnicode(false);
            entity.Property(e => e.GrupoSanguineo)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.MedicamentosActuales).IsUnicode(false);
        });

        modelBuilder.Entity<Medico>(entity =>
        {
            entity.HasKey(e => e.NumeroColegialo).HasName("PK_Meidoc");

            entity.ToTable("Medico");

            entity.Property(e => e.NumeroColegialo)
                .HasMaxLength(50)
                .HasColumnName("numeroColegialo");
            entity.Property(e => e.Apellidos).HasMaxLength(50);
            entity.Property(e => e.Especialidad).HasMaxLength(50);
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Paciente>(entity =>
        {
            entity.HasKey(e => e.Cipa);

            entity.ToTable("Paciente");

            entity.Property(e => e.Cipa)
                .HasMaxLength(50)
                .HasColumnName("CIPA");
            entity.Property(e => e.Apellidos).HasMaxLength(50);
            entity.Property(e => e.Direccion).HasMaxLength(50);
            entity.Property(e => e.Edad).HasMaxLength(50);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Sexo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Prescripcion>(entity =>
        {
            entity.HasKey(e => e.IdPrescripcion).HasName("PK__Prescrip__F5935D5E7B346F93");

            entity.ToTable("Prescripcion");

            entity.Property(e => e.IdPrescripcion).HasColumnName("id_Prescripcion");
            entity.Property(e => e.CipaPaciente)
                .HasMaxLength(50)
                .HasColumnName("CIPA_Paciente");
            entity.Property(e => e.Dosis).HasMaxLength(50);
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.FechaFinal).HasColumnName("Fecha_final");
            entity.Property(e => e.FechaInicio).HasColumnName("Fecha_inicio");
            entity.Property(e => e.Frecuencia).HasMaxLength(50);
            entity.Property(e => e.IdMedicamento)
                .HasMaxLength(50)
                .HasColumnName("id_medicamento");
            entity.Property(e => e.IdMedico)
                .HasMaxLength(50)
                .HasColumnName("id_Medico");
            entity.Property(e => e.NombreComercial)
                .HasMaxLength(100)
                .HasColumnName("NombreComercial");
                entity.Property(e => e.FechaUltimaDispensacion)
            .HasColumnName("Fecha_UltimaDispensacion");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
