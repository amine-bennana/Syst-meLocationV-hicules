using System;
using System.Collections.Generic;

namespace SystèmeLocationVéhicules.Models;

public partial class VueLocationsActive
{
    public int Id { get; set; }

    public string ClientNom { get; set; } = null!;

    public string Vehicule { get; set; } = null!;

    public DateTime DateDebut { get; set; }

    public DateTime DateFin { get; set; }

    public decimal PrixTotal { get; set; }

    public string? Statut { get; set; }
}
