using EfCodeFirst.Data;
using EfCodeFirst.Models;
using Microsoft.EntityFrameworkCore;

// Pour afficher correctement les accents dans la console
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Le DbContext est notre "pont" vers la base de données.
// "using" ferme la connexion automatiquement à la fin du programme.
using var db = new BibliothequeContext();

// ---------------------------------------------------------
// CREATE : ajouter des données (seulement si la base est vide)
// ---------------------------------------------------------
if (!db.Auteurs.Any())
{
    var hugo = new Auteur { Prenom = "Victor", Nom = "Hugo" };
    hugo.Livres.Add(new Livre { Titre = "Les Misérables", AnneePublication = 1862 });
    hugo.Livres.Add(new Livre { Titre = "Notre-Dame de Paris", AnneePublication = 1831 });

    var verne = new Auteur { Prenom = "Jules", Nom = "Verne" };
    verne.Livres.Add(new Livre { Titre = "Vingt mille lieues sous les mers", AnneePublication = 1870 });

    db.Auteurs.AddRange(hugo, verne);

    // C'est ICI que les INSERT partent vers la base
    db.SaveChanges();
    Console.WriteLine("Données ajoutées dans la base.");
}
//Exercice2
var moliere = new Auteur { Prenom = "Molière", Nom = "Molière" };

moliere.Livres.Add(new Livre { Titre = "L'Avare", AnneePublication = 1668 });
moliere.Livres.Add(new Livre { Titre = "Le Malade imaginaire", AnneePublication = 1673 });

db.Auteurs.Add(moliere);
db.SaveChanges();
Console.WriteLine("Molière et ses livres ont été ajoutés.");
// Exercice 3 - Syntaxe Query
var livresMers =
    from l in db.Livres
    where l.Titre.Contains("mers")
    select l;

foreach (var livre in livresMers)
{
    Console.WriteLine(livre.Titre);
}

// ---------------------------------------------------------
// READ : lire les auteurs et leurs livres
// ---------------------------------------------------------
Console.WriteLine("\n--- LECTURE : auteurs et leurs livres ---");

// Include = "charge aussi les livres de chaque auteur"
var auteurs = db.Auteurs.Include(a => a.Livres).ToList();

foreach (var auteur in auteurs)
{
    Console.WriteLine($"{auteur.Prenom} {auteur.Nom}");
    foreach (var livre in auteur.Livres)
    {
        Console.WriteLine($"  - {livre.Titre} ({livre.AnneePublication})");
    }
}

// Exercice 3 - Syntaxe Query
var livresMersMethod = db.Livres
    .Where(l => l.Titre.Contains("mers"))
    .ToList();

foreach (var livre in livresMersMethod)
{
    Console.WriteLine(livre.Titre);
}

// ---------------------------------------------------------
// LINQ : livres publiés après 1850, triés par titre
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
    Console.WriteLine($"  {l.Titre} ({l.AnneePublication})");
}

Console.WriteLine("\n--- LINQ syntaxe Method ---");
foreach (var l in livresMethod)
{
    Console.WriteLine($"  {l.Titre} ({l.AnneePublication})");
}

// ToQueryString() montre le SQL que EF a fabriqué pour nous
Console.WriteLine("\n--- SQL généré par EF ---");
Console.WriteLine(livresMethod.ToQueryString());

// ---------------------------------------------------------
// LINQ : nombre de livres par auteur
// ---------------------------------------------------------
var nbQuery =
    from a in db.Auteurs
    select new { a.Nom, Nombre = a.Livres.Count };

var nbMethod = db.Auteurs
    .Select(a => new { a.Nom, Nombre = a.Livres.Count });

Console.WriteLine("\n--- Nombre de livres (syntaxe Query) ---");
foreach (var x in nbQuery)
{
    Console.WriteLine($"  {x.Nom} : {x.Nombre}");
}

Console.WriteLine("\n--- Nombre de livres (syntaxe Method) ---");
foreach (var x in nbMethod)
{
    Console.WriteLine($"  {x.Nom} : {x.Nombre}");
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
Console.WriteLine("Livre supprimé.");

Console.WriteLine("\nFin du programme. Appuyez sur une touche...");
Console.ReadKey();
