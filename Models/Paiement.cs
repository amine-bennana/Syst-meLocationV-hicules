using System;
using System.Collections.Generic;

namespace SystèmeLocationVéhicules.Models;

public partial class Paiement
{
    public int Id { get; set; }

    public int LocationId { get; set; }

    public decimal Montant { get; set; }

    public DateTime? DatePaiement { get; set; }

    public string Methode { get; set; } = null!;

    public string? Statut { get; set; }

    public int TypePaiementId { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual TypePaiement TypePaiement { get; set; } = null!;
}
