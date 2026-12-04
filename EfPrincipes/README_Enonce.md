# Entity Framework Core 8 — Code First et Database First
Solution étudiant (sans corrigé) — C# / .NET 8 / Visual Studio

## Contenu de la solution
- `EfCodeFirst` : entités, DbContext et Program.cs fournis. **Pas de dossier Migrations** : à vous de le créer (A4).
- `EfDatabaseFirst` : scripts SQL et Program.cs fournis. **Pas de dossier Models** : à vous de le générer (B3).

## À faire dans l'ordre
### Partie A — Code First
1. Ouvrir `EfPrincipes.sln`, définir `EfCodeFirst` comme projet de démarrage.
2. Console du gestionnaire de package (projet par défaut : EfCodeFirst) :
   `Add-Migration InitialCreate` puis `Update-Database`.
3. Exécuter (Ctrl+F5) et observer la sortie.
4. Ajouter `public string? Isbn { get; set; }` à `Livre`, puis `Add-Migration AjoutIsbn` et `Update-Database`.
5. Tester l'annulation : `Update-Database InitialCreate`, puis `Remove-Migration`.

### Partie B — Database First
1. Exécuter `Sql/01_CreerBase.sql` (Explorateur d'objets SQL Server, LocalDB).
2. Console (projet par défaut : EfDatabaseFirst) :
   `Scaffold-DbContext "Server=(localdb)\MSSQLLocalDB;Database=BibliothequeDataFirst;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context BibliothequeContext -DataAnnotations`
3. Exécuter le programme.
4. Exécuter `Sql/02_AjoutIsbn.sql`, puis régénérer avec `-Force`.
5. Ajouter `Models/Auteur.Extensions.cs` (classe `partial`) avec une propriété `NomComplet`.

## Exercices
1. (Code First) Ajouter `public int? NombrePages { get; set; }` à `Livre`, créer la migration `AjoutNombrePages`, l'appliquer et vérifier la colonne.
2. (Code First) Ajouter un troisième auteur avec deux livres dans `Program.cs`. Que faut-il changer à `if (!db.Auteurs.Any())` ? Pensez à `SaveChanges()`.
3. (LINQ) Retourner les livres dont le titre contient « mers », en syntaxe Query **et** en syntaxe Method.
4. (Database First) Créer `03_AjoutDateNaissance.sql` (colonne `DateNaissance DATE NULL` dans `Auteurs`), l'exécuter, régénérer avec `-Force`, afficher la date dans `Program.cs`.
5. (Comparaison) Comparer `Auteur.cs` dans les deux projets : noter trois différences.

## Questions de compréhension
1. Que se passe-t-il si on oublie `SaveChanges()` après un `Add` ?
2. Différence entre un `DbContext` et un `DbSet` ?
3. À quoi sert la méthode `Down` d'une migration ?
4. À quoi sert la table `__EFMigrationsHistory` ?
5. Pourquoi ne doit-on pas modifier les fichiers générés en Database First ?
6. Différence entre la syntaxe Query et la syntaxe Method de LINQ ?
