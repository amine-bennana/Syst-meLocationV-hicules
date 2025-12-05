using System;
using System.Collections.Generic;

namespace SystèmeLocationVéhicules.Models;

public partial class Amende
{
    public int Id { get; set; }

    public int LocationId { get; set; }

    public string Raison { get; set; } = null!;

    public decimal Montant { get; set; }

    public bool? EstReglee { get; set; }

    public DateTime? DateCreation { get; set; }

    public virtual Location Location { get; set; } = null!;
}
