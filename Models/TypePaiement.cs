using System;
using System.Collections.Generic;

namespace SystèmeLocationVéhicules.Models;

public partial class TypePaiement
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string? Description { get; set; }

    public bool? Actif { get; set; }

    public virtual ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
}
