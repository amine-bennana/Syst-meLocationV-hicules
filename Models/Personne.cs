using System;
using System.Collections.Generic;

namespace SystèmeLocationVéhicules.Models;

public partial class Personne
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MotDePasse { get; set; } = null!;

    public string TypePersonne { get; set; } = null!;

    public DateTime? DateCreation { get; set; }

    public virtual ICollection<Location> Locations { get; set; } = new List<Location>();
}
