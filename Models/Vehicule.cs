using System;
using System.Collections.Generic;

namespace SystèmeLocationVéhicules.Models;

public partial class Vehicule
{
    public int Id { get; set; }

    public string Marque { get; set; } = null!;

    public string Modele { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string? UrlImage { get; set; }

    public decimal PrixParJour { get; set; }

    public bool? Disponible { get; set; }

    public DateTime? DateAjout { get; set; }

    public virtual ICollection<Location> Locations { get; set; } = new List<Location>();

    public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
}
