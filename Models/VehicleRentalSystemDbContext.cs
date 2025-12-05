using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SystèmeLocationVéhicules.Models;

public partial class VehicleRentalSystemDbContext : DbContext
{
    public VehicleRentalSystemDbContext()
    {
    }

    public VehicleRentalSystemDbContext(DbContextOptions<VehicleRentalSystemDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Amende> Amendes { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<Maintenance> Maintenances { get; set; }

    public virtual DbSet<Paiement> Paiements { get; set; }

    public virtual DbSet<Personne> Personnes { get; set; }

    public virtual DbSet<TypeMaintenance> TypeMaintenances { get; set; }

    public virtual DbSet<TypePaiement> TypePaiements { get; set; }

    public virtual DbSet<Vehicule> Vehicules { get; set; }

    public virtual DbSet<VueLocationsActive> VueLocationsActives { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=VehicleRentalSystemDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Amende>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Amendes__3213E83FD845D309");

            entity.HasIndex(e => e.LocationId, "IX_Amendes_LocationId");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateCreation)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateCreation");
            entity.Property(e => e.EstReglee)
                .HasDefaultValue(false)
                .HasColumnName("estReglee");
            entity.Property(e => e.LocationId).HasColumnName("locationId");
            entity.Property(e => e.Montant)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("montant");
            entity.Property(e => e.Raison)
                .HasMaxLength(255)
                .HasColumnName("raison");

            entity.HasOne(d => d.Location).WithMany(p => p.Amendes)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Amendes__locatio__60A75C0F");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Location__3213E83FD9694FD6");

            entity.ToTable("Location");

            entity.HasIndex(e => e.ClientId, "IX_Location_ClientId");

            entity.HasIndex(e => e.Statut, "IX_Location_Statut");

            entity.HasIndex(e => e.VehiculeId, "IX_Location_VehiculeId");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClientId).HasColumnName("clientId");
            entity.Property(e => e.DateCreation)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateCreation");
            entity.Property(e => e.DateDebut)
                .HasColumnType("datetime")
                .HasColumnName("dateDebut");
            entity.Property(e => e.DateFin)
                .HasColumnType("datetime")
                .HasColumnName("dateFin");
            entity.Property(e => e.PrixTotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("prixTotal");
            entity.Property(e => e.Statut)
                .HasMaxLength(20)
                .HasDefaultValue("En attente")
                .HasColumnName("statut");
            entity.Property(e => e.VehiculeId).HasColumnName("vehiculeId");

            entity.HasOne(d => d.Client).WithMany(p => p.Locations)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Location__client__5535A963");

            entity.HasOne(d => d.Vehicule).WithMany(p => p.Locations)
                .HasForeignKey(d => d.VehiculeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Location__vehicu__5629CD9C");
        });

        modelBuilder.Entity<Maintenance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Maintena__3213E83FEBF23029");

            entity.ToTable("Maintenance");

            entity.HasIndex(e => e.VehiculeId, "IX_Maintenance_VehiculeId");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cout)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("cout");
            entity.Property(e => e.DateDebut)
                .HasColumnType("datetime")
                .HasColumnName("dateDebut");
            entity.Property(e => e.DateFin)
                .HasColumnType("datetime")
                .HasColumnName("dateFin");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.Statut)
                .HasMaxLength(20)
                .HasDefaultValue("Planifiée")
                .HasColumnName("statut");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
            entity.Property(e => e.TypeMaintenanceId).HasColumnName("typeMaintenanceId");
            entity.Property(e => e.VehiculeId).HasColumnName("vehiculeId");

            entity.HasOne(d => d.TypeMaintenance).WithMany(p => p.Maintenances)
                .HasForeignKey(d => d.TypeMaintenanceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Maintenan__typeM__7E37BEF6");

            entity.HasOne(d => d.Vehicule).WithMany(p => p.Maintenances)
                .HasForeignKey(d => d.VehiculeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Maintenan__vehic__656C112C");
        });

        modelBuilder.Entity<Paiement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Paiement__3213E83F104A2915");

            entity.ToTable("Paiement");

            entity.HasIndex(e => e.LocationId, "IX_Paiement_LocationId");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DatePaiement)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("datePaiement");
            entity.Property(e => e.LocationId).HasColumnName("locationId");
            entity.Property(e => e.Methode)
                .HasMaxLength(30)
                .HasColumnName("methode");
            entity.Property(e => e.Montant)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("montant");
            entity.Property(e => e.Statut)
                .HasMaxLength(20)
                .HasDefaultValue("En attente")
                .HasColumnName("statut");
            entity.Property(e => e.TypePaiementId).HasColumnName("typePaiementId");

            entity.HasOne(d => d.Location).WithMany(p => p.Paiements)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Paiement__locati__5BE2A6F2");

            entity.HasOne(d => d.TypePaiement).WithMany(p => p.Paiements)
                .HasForeignKey(d => d.TypePaiementId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Paiement__typePa__7D439ABD");
        });

        modelBuilder.Entity<Personne>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Personne__3213E83FD7CBB941");

            entity.ToTable("Personne");

            entity.HasIndex(e => e.Email, "IX_Personne_Email");

            entity.HasIndex(e => e.Email, "UQ__Personne__AB6E6164556F2A92").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateCreation)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateCreation");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.MotDePasse)
                .HasMaxLength(255)
                .HasColumnName("motDePasse");
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .HasColumnName("nom");
            entity.Property(e => e.Prenom)
                .HasMaxLength(50)
                .HasColumnName("prenom");
            entity.Property(e => e.TypePersonne)
                .HasMaxLength(20)
                .HasColumnName("typePersonne");
        });

        modelBuilder.Entity<TypeMaintenance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TypeMain__3213E83F26BF5740");

            entity.ToTable("TypeMaintenance");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CoutMoyen)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("coutMoyen");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.FrequenceKm).HasColumnName("frequenceKm");
            entity.Property(e => e.FrequenceMois).HasColumnName("frequenceMois");
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .HasColumnName("nom");
        });

        modelBuilder.Entity<TypePaiement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TypePaie__3213E83F17DDE7CA");

            entity.ToTable("TypePaiement");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Actif)
                .HasDefaultValue(true)
                .HasColumnName("actif");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .HasColumnName("nom");
        });

        modelBuilder.Entity<Vehicule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Vehicule__3213E83F8E912106");

            entity.ToTable("Vehicule");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateAjout)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateAjout");
            entity.Property(e => e.Disponible)
                .HasDefaultValue(true)
                .HasColumnName("disponible");
            entity.Property(e => e.Marque)
                .HasMaxLength(50)
                .HasColumnName("marque");
            entity.Property(e => e.Modele)
                .HasMaxLength(50)
                .HasColumnName("modele");
            entity.Property(e => e.PrixParJour)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("prixParJour");
            entity.Property(e => e.Type)
                .HasMaxLength(30)
                .HasColumnName("type");
            entity.Property(e => e.UrlImage)
                .HasMaxLength(255)
                .HasColumnName("urlImage");
        });

        modelBuilder.Entity<VueLocationsActive>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Vue_LocationsActives");

            entity.Property(e => e.ClientNom)
                .HasMaxLength(101)
                .HasColumnName("clientNom");
            entity.Property(e => e.DateDebut)
                .HasColumnType("datetime")
                .HasColumnName("dateDebut");
            entity.Property(e => e.DateFin)
                .HasColumnType("datetime")
                .HasColumnName("dateFin");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PrixTotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("prixTotal");
            entity.Property(e => e.Statut)
                .HasMaxLength(20)
                .HasColumnName("statut");
            entity.Property(e => e.Vehicule)
                .HasMaxLength(101)
                .HasColumnName("vehicule");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
