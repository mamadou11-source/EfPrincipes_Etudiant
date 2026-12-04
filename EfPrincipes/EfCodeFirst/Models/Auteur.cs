namespace EfCodeFirst.Models;

public class Auteur
{
    // "Id" : EF comprend tout seul que c'est la clé primaire
    public int Id { get; set; }

    public string Prenom { get; set; } = string.Empty;

    public string Nom { get; set; } = string.Empty;

    // Un auteur a PLUSIEURS livres (relation un-à-plusieurs)
    public List<Livre> Livres { get; set; } = new();
}
