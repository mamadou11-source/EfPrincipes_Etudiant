using EfDatabaseFirst.Models;
using Microsoft.EntityFrameworkCore;

// Pour afficher correctement les accents dans la console
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Le DbContext généré par EF est notre "pont" vers la base de données
using var db = new BibliothequeContext();

// ---------------------------------------------------------
// READ : lire les auteurs et leurs livres
// ---------------------------------------------------------
Console.WriteLine("\n--- LECTURE : auteurs et leurs livres ---");

// Include = "charge aussi les livres de chaque auteur"
var auteurs = db.Auteurs.Include(a => a.Livres).ToList();

foreach (var auteur in auteurs)
{
    //Exercice_4: ajout de la date de naissance
    Console.WriteLine($"{auteur.Prenom} {auteur.Nom} - Date de naissance : {auteur.DateNaissance}");
    foreach (var livre in auteur.Livres)
    {
        Console.WriteLine(
            $"   - {livre.Titre} ({livre.AnneePublication})");
    }
}

// ---------------------------------------------------------
// LINQ : livres publiés après 1850, triés par titre
// Les deux écritures donnent exactement le même résultat.
// ---------------------------------------------------------

// Option 1 : syntaxe Query (ressemble à SQL)
var livresQuery =
    from l in db.Livres
    where l.AnneePublication > 1850
    orderby l.Titre
    select l;

// Option 2 : syntaxe Method (méthodes enchaînées)
var livresMethod = db.Livres
    .Where(l => l.AnneePublication > 1850)
    .OrderBy(l => l.Titre);

Console.WriteLine("\n--- LINQ syntaxe Query ---");
foreach (var l in livresQuery)
{
    Console.WriteLine($"   {l.Titre} ({l.AnneePublication})");
}

Console.WriteLine("\n--- LINQ syntaxe Method ---");
foreach (var l in livresMethod)
{
    Console.WriteLine($"   {l.Titre} ({l.AnneePublication})");
}

// ToQueryString() montre le SQL que EF a fabriqué pour nous
Console.WriteLine("\n--- SQL généré par EF ---");
Console.WriteLine(livresMethod.ToQueryString());

// ---------------------------------------------------------
// LINQ : nombre de livres par auteur
// ---------------------------------------------------------

// Option 1 : syntaxe Query
var nbQuery =
    from a in db.Auteurs
    select new { a.Nom, Nombre = a.Livres.Count };

// Option 2 : syntaxe Method
var nbMethod = db.Auteurs
    .Select(a => new { a.Nom, Nombre = a.Livres.Count });

Console.WriteLine("\n--- Nombre de livres (syntaxe Query) ---");
foreach (var x in nbQuery)
{
    Console.WriteLine($"   {x.Nom} : {x.Nombre}");
}

Console.WriteLine("\n--- Nombre de livres (syntaxe Method) ---");
foreach (var x in nbMethod)
{
    Console.WriteLine($"    {x.Nom} : {x.Nombre}");
}

// ---------------------------------------------------------
// CREATE + UPDATE + DELETE sur un livre de test
// ---------------------------------------------------------
Console.WriteLine("\n--- CREATE / UPDATE / DELETE ---");

var premierAuteur = db.Auteurs.OrderBy(a => a.Id).First();

// CREATE : on ajoute un livre, puis SaveChanges envoie un INSERT
var livreTest = new Livre
{
    Titre = "Livre de test",
    AnneePublication = 2000
};

premierAuteur.Livres.Add(livreTest);
db.SaveChanges();
Console.WriteLine($"Livre ajouté (Id = {livreTest.Id})");

// UPDATE : on change une propriété, puis SaveChanges envoie un UPDATE
livreTest.Titre = "Livre de test (modifié)";
db.SaveChanges();
Console.WriteLine($"Livre modifié : {livreTest.Titre}");

// DELETE : on supprime, puis SaveChanges envoie un DELETE
db.Livres.Remove(livreTest);
db.SaveChanges();