using System;
using System.Collections.Generic;

namespace SystèmeLocationVéhicules.Models;

public partial class Location
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int VehiculeId { get; set; }

    public DateTime DateDebut { get; set; }

    public DateTime DateFin { get; set; }

    public string? Statut { get; set; }

    public decimal PrixTotal { get; set; }

    public DateTime? DateCreation { get; set; }

    public virtual ICollection<Amende> Amendes { get; set; } = new List<Amende>();

    public virtual Personne Client { get; set; } = null!;

    public virtual ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();

    public virtual Vehicule Vehicule { get; set; } = null!;
}
