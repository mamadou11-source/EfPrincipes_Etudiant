namespace EfCodeFirst.Models;

public class Livre
{
    public int Id { get; set; }

    public string Titre { get; set; } = string.Empty;

    public int AnneePublication { get; set; }

    // Clé étrangère : l'Id de l'auteur de ce livre
    public int AuteurId { get; set; }

    // Navigation : l'objet Auteur lui-même
    public Auteur? Auteur { get; set; }
    //Exercice : ajouter une propriété "NombrePages" de type int? (nullable)
    //pour stocker le nombre de pages du livre
    public int? NombrePages { get; set; }
}
