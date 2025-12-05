using System;
using System.Collections.Generic;

namespace SystèmeLocationVéhicules.Models;

public partial class Maintenance
{
    public int Id { get; set; }

    public int VehiculeId { get; set; }

    public DateTime DateDebut { get; set; }

    public DateTime? DateFin { get; set; }

    public string Type { get; set; } = null!;

    public decimal? Cout { get; set; }

    public string? Description { get; set; }

    public string? Statut { get; set; }

    public int TypeMaintenanceId { get; set; }

    public virtual TypeMaintenance TypeMaintenance { get; set; } = null!;

    public virtual Vehicule Vehicule { get; set; } = null!;
}
