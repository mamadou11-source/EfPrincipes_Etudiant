using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfDatabaseFirst.Models;

public partial class Auteur
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Prenom { get; set; } = null!;

    [StringLength(50)]
    public string Nom { get; set; } = null!;

    public DateOnly? DateNaissance { get; set; }

    [InverseProperty("Auteur")]
    public virtual ICollection<Livre> Livres { get; set; } = new List<Livre>();
}
