using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfDatabaseFirst.Models;

public partial class Livre
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string Titre { get; set; } = null!;

    public int AnneePublication { get; set; }

    public int AuteurId { get; set; }

    [StringLength(20)]
    public string? Isbn { get; set; }

    [ForeignKey("AuteurId")]
    [InverseProperty("Livres")]
    public virtual Auteur Auteur { get; set; } = null!;
}
