namespace EfDatabaseFirst.Models;

public partial class Auteur
{
    // Propriété calculée : EF l'ignore (pas de colonne en base)
    public string NomComplet => $"{Prenom} {Nom}";
}