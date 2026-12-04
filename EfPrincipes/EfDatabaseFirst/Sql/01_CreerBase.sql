IF DB_ID('BibliothequeDataFirst') IS NULL
    CREATE DATABASE BibliothequeDataFirst;
GO

USE BibliothequeDataFirst;
GO

CREATE TABLE Auteurs (
    Id     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Prenom NVARCHAR(50) NOT NULL,
    Nom    NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Livres (
    Id               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Titre            NVARCHAR(200) NOT NULL,
    AnneePublication INT NOT NULL,
    AuteurId         INT NOT NULL,
    CONSTRAINT FK_Livres_Auteurs
        FOREIGN KEY (AuteurId) REFERENCES Auteurs (Id)
);
GO

INSERT INTO Auteurs (Prenom, Nom)
VALUES (N'Victor', N'Hugo'), (N'Jules', N'Verne');

INSERT INTO Livres (Titre, AnneePublication, AuteurId)
VALUES (N'Les Misérables', 1862, 1),
       (N'Notre-Dame de Paris', 1831, 1),
       (N'Vingt mille lieues sous les mers', 1870, 2);
GO
