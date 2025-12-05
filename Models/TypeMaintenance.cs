using System;
using System.Collections.Generic;

namespace SystèmeLocationVéhicules.Models;

public partial class TypeMaintenance
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string? Description { get; set; }

    public int? FrequenceKm { get; set; }

    public int? FrequenceMois { get; set; }

    public decimal? CoutMoyen { get; set; }

    public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
}
