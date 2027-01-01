-- =============================================================
--  Base de données : gestion_stages        (SQL Server 2019 - SSMS)
--  Créée à partir du MCD "Gestion des stages"
--  Exécution : SSMS -> File -> Open -> File... -> ce fichier -> F5
--
--  ATTENTION : ce script efface la base gestion_stages et la recrée
--  avec les tables, les règles (CHECK, UNIQUE) et des données de test.
--  Les règles ont un nom (CONSTRAINT ...) : si SQL Server refuse une
--  ligne, le message dit laquelle n'est pas respectée.
-- =============================================================

-- 1) Créer la base
--    On se place dans master, on supprime l'ancienne base si elle existe
--    (pour pouvoir relancer le script), puis on la recrée.
USE master;
GO
IF DB_ID('gestion_stages') IS NOT NULL
BEGIN
    ALTER DATABASE gestion_stages SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE gestion_stages;
END
GO
CREATE DATABASE gestion_stages;
GO
USE gestion_stages;
SET QUOTED_IDENTIFIER ON;   -- nécessaire pour les index avec WHERE (déjà actif dans SSMS)
GO

-- =============================================================
-- 2) Les tables sans clé étrangère   (Règle 1 : entité -> table)
-- =============================================================

CREATE TABLE ENTREPRISE (
    idEntreprise INT IDENTITY(1,1) PRIMARY KEY,
    nom          NVARCHAR(100) NOT NULL,
    adresse      NVARCHAR(200),
    ville        NVARCHAR(50),
    telephone    VARCHAR(20),
    CONSTRAINT UQ_ENTREPRISE_nom UNIQUE (nom),                 -- pas deux fois la même entreprise
    CONSTRAINT CK_ENTREPRISE_telephone CHECK (LEN(telephone) = 10 AND telephone NOT LIKE '%[^0-9]%')   -- 10 chiffres (ou NULL)
);

CREATE TABLE ETUDIANT (
    idEtudiant INT IDENTITY(1,1) PRIMARY KEY,
    nom        NVARCHAR(50) NOT NULL,
    prenom     NVARCHAR(50) NOT NULL,
    email      VARCHAR(100),
    telephone  VARCHAR(20),
    filiere    NVARCHAR(50),
    niveau     NVARCHAR(20),
    CONSTRAINT CK_ETUDIANT_telephone CHECK (LEN(telephone) = 10 AND telephone NOT LIKE '%[^0-9]%')
);

CREATE TABLE ENCADRANT (
    idEncadrant INT IDENTITY(1,1) PRIMARY KEY,
    nom         NVARCHAR(50) NOT NULL,
    prenom      NVARCHAR(50) NOT NULL,
    email       VARCHAR(100),
    telephone   VARCHAR(20),
    specialite  NVARCHAR(100),
    CONSTRAINT CK_ENCADRANT_telephone CHECK (LEN(telephone) = 10 AND telephone NOT LIKE '%[^0-9]%')
);

-- Un email ne peut servir qu'une fois. Un simple UNIQUE n'accepterait qu'un seul NULL :
-- le WHERE permet à plusieurs personnes de ne pas avoir d'email.
CREATE UNIQUE INDEX UQ_ETUDIANT_email  ON ETUDIANT(email)  WHERE email IS NOT NULL;
CREATE UNIQUE INDEX UQ_ENCADRANT_email ON ENCADRANT(email) WHERE email IS NOT NULL;

-- UTILISATEUR : les comptes pour ouvrir l'application (table technique, pas dans le MCD).
--   On n'écrit jamais le mot de passe : seulement son hash (PBKDF2, SHA-256, 100 000 tours)
--   et le sel (des octets au hasard, pour que deux mots de passe égaux aient un hash différent).
CREATE TABLE UTILISATEUR (
    idUtilisateur  INT IDENTITY(1,1) PRIMARY KEY,
    nomUtilisateur NVARCHAR(50)  NOT NULL,
    sel            VARBINARY(16) NOT NULL,
    hash           VARBINARY(32) NOT NULL,
    CONSTRAINT UQ_UTILISATEUR_nom UNIQUE (nomUtilisateur)
);

-- =============================================================
-- 3) Les tables avec clés étrangères
-- =============================================================

-- PUBLIER (0,n) - (1,1)   -> Règle 2
--   la clé de ENTREPRISE va dans OFFRE_STAGE (côté 1,1)
CREATE TABLE OFFRE_STAGE (
    idOffre      INT IDENTITY(1,1) PRIMARY KEY,
    titre        NVARCHAR(100) NOT NULL,
    typeStage    NVARCHAR(50),
    dureeMois    INT,
    nbPlaces     INT,                    -- NULL = sans limite
    description  NVARCHAR(MAX),
    idEntreprise INT NOT NULL,
    FOREIGN KEY (idEntreprise) REFERENCES ENTREPRISE(idEntreprise),
    CONSTRAINT UQ_OFFRE_titre  UNIQUE (idEntreprise, titre),   -- une entreprise ne publie pas 2 fois la même offre
    CONSTRAINT CK_OFFRE_type   CHECK (typeStage IN (N'Initiation', N'Technique', N'PFE')),
    CONSTRAINT CK_OFFRE_duree  CHECK (dureeMois > 0),
    CONSTRAINT CK_OFFRE_places CHECK (nbPlaces > 0)
);

-- CORRESPONDRE (0,n) - (1,1) et ENCADRER (0,n) - (1,1)   -> Règle 2
--   idOffre et idEncadrant vont dans STAGE (côté 1,1)
CREATE TABLE STAGE (
    idStage     INT IDENTITY(1,1) PRIMARY KEY,
    sujet       NVARCHAR(200) NOT NULL,
    dateDebut   DATE NOT NULL,
    dateFin     DATE NOT NULL,
    statut      NVARCHAR(20) NOT NULL,
    idOffre     INT NOT NULL,
    idEncadrant INT NOT NULL,
    FOREIGN KEY (idOffre)     REFERENCES OFFRE_STAGE(idOffre),
    FOREIGN KEY (idEncadrant) REFERENCES ENCADRANT(idEncadrant),
    CONSTRAINT CK_STAGE_dates  CHECK (dateFin >= dateDebut),
    CONSTRAINT CK_STAGE_statut CHECK (statut IN (N'Prévu', N'En cours', N'Terminé'))
);

-- EFFECTUER (0,n) - (1,n)   -> Règle 3
--   l'association devient une table ;
--   sa clé primaire = concaténation des 2 clés étrangères
CREATE TABLE EFFECTUER (
    idEtudiant INT NOT NULL,
    idStage    INT NOT NULL,
    PRIMARY KEY (idEtudiant, idStage),
    FOREIGN KEY (idEtudiant) REFERENCES ETUDIANT(idEtudiant),
    FOREIGN KEY (idStage)    REFERENCES STAGE(idStage)
);

-- CONCERNER : STAGE (0,1) - EVALUATION (1,1)   -> Règle 2
--   idStage va dans EVALUATION (côté 1,1)
--   + UNIQUE car un stage a au maximum 1 évaluation (le 0,1)
CREATE TABLE EVALUATION (
    idEvaluation    INT IDENTITY(1,1) PRIMARY KEY,
    dateEvaluation  DATE NOT NULL,
    noteSoutenance  DECIMAL(4,2) NOT NULL,
    noteRapport     DECIMAL(4,2) NOT NULL,
    idStage         INT NOT NULL,
    CONSTRAINT UQ_EVALUATION_stage UNIQUE (idStage),
    FOREIGN KEY (idStage) REFERENCES STAGE(idStage),
    CONSTRAINT CK_EVALUATION_soutenance CHECK (noteSoutenance BETWEEN 0 AND 20),
    CONSTRAINT CK_EVALUATION_rapport    CHECK (noteRapport    BETWEEN 0 AND 20)
);
GO

-- =============================================================
-- 4) Le compte pour ouvrir l'application
--    nom d'utilisateur : admin     (mot de passe de démonstration : demo-internships)
-- =============================================================
INSERT INTO UTILISATEUR (nomUtilisateur, sel, hash) VALUES
(N'admin', 0xA7C322597FE06ACDBB0BD13800F0C9C2, 0x3172B48AC1F54C2D13DE4B079AA9D835F078A2F8CB73A28FC3BE58E13A7CEFD0);
GO

-- =============================================================
--    Données de test
-- =============================================================
-- IDENTITY_INSERT ON : on donne nous-mêmes les id (pour pouvoir les utiliser plus bas)

-- =============================================================
-- 5) ENTREPRISES (7)
-- =============================================================
SET IDENTITY_INSERT ENTREPRISE ON;
INSERT INTO ENTREPRISE (idEntreprise, nom, adresse, ville, telephone) VALUES
(1, N'Atlas Digital',         N'12 Bd Zerktouni',        N'Casablanca', '0522000001'),
(2, N'Sahara Tech',           N'5 Av Mohammed V',        N'Rabat',      '0537000002'),
(3, N'Nova Solutions',        N'8 Rue de la Liberté',    N'Marrakech',  '0524000003'),
(4, N'Fès Informatique',      N'21 Av Hassan II',        N'Fès',        '0535000004'),
(5, N'Tanger Logistique',     N'3 Zone Franche',         N'Tanger',     '0539000005'),
(6, N'Agadir Data',           N'14 Bd du 20 Août',       N'Agadir',     '0528000006'),
(7, N'Rabat Cloud Services',  N'9 Technopolis',          N'Rabat',      '0537000007');
SET IDENTITY_INSERT ENTREPRISE OFF;

-- =============================================================
-- 6) OFFRES (10) - nbPlaces NULL = sans limite
-- =============================================================
SET IDENTITY_INSERT OFFRE_STAGE ON;
INSERT INTO OFFRE_STAGE (idOffre, titre, typeStage, dureeMois, nbPlaces, description, idEntreprise) VALUES
(1,  N'C# Developer',          N'PFE',        4, 3,    N'WinForms management application with SQL Server', 1),
(2,  N'Web Developer',         N'Technique',  2, 2,    N'Website in HTML, CSS and JavaScript',             1),
(3,  N'Data Analyst',        N'Technique',  2, 2,    N'Dashboards and SQL queries',                2),
(4,  N'Data Engineer',           N'PFE',        6, 2,    N'Data processing pipeline',                2),
(5,  N'Network Administrator',   N'Technique',  2, 3,    N'Network installation and security',              3),
(6,  N'Mobile Developer',      N'PFE',        4, 2,    N'Android application',                             4),
(7,  N'IT Support',    N'Initiation', 1, 4,    N'User support and computer maintenance', 4),
(8,  N'ERP Developer',         N'PFE',        5, 2,    N'Stock management module',                    5),
(9,  N'BI Analyst',             N'Technique',  3, 2,    N'Sales reports and indicators',               6),
(10, N'Cloud Engineer',         N'PFE',        6, NULL, N'Server migration to the cloud',             7);
SET IDENTITY_INSERT OFFRE_STAGE OFF;

-- =============================================================
-- 7) ENCADRANTS (6)
-- =============================================================
SET IDENTITY_INSERT ENCADRANT ON;
INSERT INTO ENCADRANT (idEncadrant, nom, prenom, email, telephone, specialite) VALUES
(1, N'Tazi',      N'Karim',  'k.tazi@example.com',      '0611000001', N'Web development'),
(2, N'Fassi',     N'Nadia',  'n.fassi@example.com',     '0611000002', N'Databases'),
(3, N'Berrada',   N'Omar',   'o.berrada@example.com',   '0611000003', N'Networks'),
(4, N'El Amrani', N'Salma',  's.elamrani@example.com',  '0611000004', N'Artificial intelligence'),
(5, N'Chraibi',   N'Youssef','y.chraibi@example.com',   '0611000005', N'Software engineering'),
(6, N'Lahlou',    N'Meryem', 'm.lahlou@example.com',    '0611000006', N'Information systems');
SET IDENTITY_INSERT ENCADRANT OFF;

-- =============================================================
-- 8) ÉTUDIANTS (20)
--    1 à 10  : ont un stage en cours ou prévu
--    11 à 20 : n'ont aucun stage (ils apparaissent dans Affectation)
-- =============================================================
SET IDENTITY_INSERT ETUDIANT ON;
INSERT INTO ETUDIANT (idEtudiant, nom, prenom, email, telephone, filiere, niveau) VALUES
(1,  N'Alaoui',     N'Sara',    'sara.alaoui@example.com',     '0600000001', N'ISI', N'3rd year'),
(2,  N'Bennani',    N'Youssef', 'youssef.bennani@example.com', '0600000002', N'ISI', N'3rd year'),
(3,  N'Idrissi',    N'Imane',   'imane.idrissi@example.com',   '0600000003', N'GI',  N'3rd year'),
(4,  N'Kettani',    N'Ayoub',   'ayoub.kettani@example.com',   '0600000004', N'RSI', N'2nd year'),
(5,  N'El Idrissi', N'Hamza',   'hamza.elidrissi@example.com', '0600000005', N'RSI', N'2nd year'),
(6,  N'Benjelloun', N'Omar',    'omar.benjelloun@example.com', '0600000006', N'ISI', N'3rd year'),
(7,  N'Alami',      N'Nour',    'nour.alami@example.com',      '0600000007', N'GI',  N'3rd year'),
(8,  N'Benali',     N'Khadija', 'khadija.benali@example.com',  '0600000008', N'ISI', N'3rd year'),
(9,  N'Ouazzani',   N'Mehdi',   'mehdi.ouazzani@example.com',  '0600000009', N'ISI', N'3rd year'),
(10, N'Tahiri',     N'Rania',   'rania.tahiri@example.com',    '0600000010', N'GI',  N'3rd year'),
(11, N'Chakir',     N'Salma',   'salma.chakir@example.com',    '0600000011', N'ISI', N'2nd year'),
(12, N'Haddad',     N'Zineb',   'zineb.haddad@example.com',    '0600000012', N'GI',  N'2nd year'),
(13, N'Mansouri',   N'Anas',    'anas.mansouri@example.com',   '0600000013', N'RSI', N'1st year'),
(14, N'Sqalli',     N'Yasmine', 'yasmine.sqalli@example.com',  '0600000014', N'ISI', N'1st year'),
(15, N'Filali',     N'Adam',    'adam.filali@example.com',     '0600000015', N'ISI', N'2nd year'),
(16, N'Bouzid',     N'Lina',    'lina.bouzid@example.com',     '0600000016', N'GI',  N'1st year'),
(17, N'Naciri',     N'Reda',    'reda.naciri@example.com',     '0600000017', N'RSI', N'3rd year'),
(18, N'Lamrani',    N'Hiba',    'hiba.lamrani@example.com',    '0600000018', N'ISI', N'3rd year'),
(19, N'Tounsi',     N'Ilyas',   'ilyas.tounsi@example.com',    '0600000019', N'GI',  N'2nd year'),
(20, N'Rami',       N'Aya',     'aya.rami@example.com',        '0600000020', N'ISI', N'1st year');
SET IDENTITY_INSERT ETUDIANT OFF;

-- =============================================================
-- 9) STAGES (11)
--    1 à 7  : stages en cours ou prévus  (les 10 premiers étudiants)
--    8 à 11 : anciens stages terminés    (pour les évaluations)
--    Le statut est recalculé plus bas avec les dates.
-- =============================================================
SET IDENTITY_INSERT STAGE ON;
INSERT INTO STAGE (idStage, sujet, dateDebut, dateFin, statut, idOffre, idEncadrant) VALUES
-- stages actuels
(1,  N'Stock management application',  '2026-11-01', '2027-02-28', N'En cours', 1,  1),
(2,  N'Sales dashboard',         '2026-12-01', '2027-02-28', N'En cours', 9,  6),
(3,  N'Securing the branch network','2026-11-15', '2027-01-15', N'En cours', 5,  3),
(4,  N'Mobile booking application',  '2027-02-01', '2027-05-31', N'Prévu',    6,  5),
(5,  N'Customer data pipeline',        '2027-02-15', '2027-08-14', N'Prévu',    4,  4),
(6,  N'Moving the servers to the cloud','2027-03-01','2027-08-31', N'Prévu',    10, 6),
(7,  N'ERP stock management module',   '2027-02-01', '2027-06-30', N'Prévu',    8,  5),
-- anciens stages terminés
(8,  N'2025 sales analysis',            '2026-07-01', '2026-08-31', N'Terminé',  3,  2),
(9,  N'Computer maintenance',   '2026-07-01', '2026-07-31', N'Terminé',  7,  3),
(10, N'Company website',      '2026-08-01', '2026-09-30', N'Terminé',  2,  1),
(11, N'Workstation installation', '2026-09-01', '2026-09-30', N'Terminé',  7,  3);
SET IDENTITY_INSERT STAGE OFF;

-- =============================================================
-- 10) EFFECTUER : quel étudiant fait quel stage
-- =============================================================
INSERT INTO EFFECTUER (idEtudiant, idStage) VALUES
-- stages actuels : les étudiants 1 à 10
(1, 1), (2, 1),          -- Sara et Youssef : stage 1 (ensemble)
(3, 2),                  -- Imane
(4, 3), (5, 3),          -- Ayoub et Hamza
(6, 4),                  -- Omar
(7, 5),                  -- Nour
(8, 6), (9, 6),          -- Khadija et Mehdi
(10, 7),                 -- Rania
-- anciens stages (déjà finis)
(3, 8),                  -- Imane
(5, 9), (8, 9),          -- Hamza et Khadija
(9, 10),                 -- Mehdi
(4, 11);                 -- Ayoub (pas encore évalué)

-- =============================================================
-- 11) ÉVALUATIONS (3 stages terminés ; le stage 11 attend encore la sienne)
-- =============================================================
SET IDENTITY_INSERT EVALUATION ON;
INSERT INTO EVALUATION (idEvaluation, dateEvaluation, noteSoutenance, noteRapport, idStage) VALUES
(1, '2026-09-10', 15.50, 14.00, 8),
(2, '2026-08-05', 13.00, 12.50, 9),
(3, '2026-10-08', 17.00, 16.00, 10);
SET IDENTITY_INSERT EVALUATION OFF;
GO

-- =============================================================
-- 12) Statut calculé avec la date du jour (même règle que l'application)
-- =============================================================
UPDATE STAGE SET statut =
    CASE
        WHEN dateFin < CAST(GETDATE() AS DATE)    THEN N'Terminé'
        WHEN dateDebut <= CAST(GETDATE() AS DATE) THEN N'En cours'
        ELSE N'Prévu'
    END;
GO

-- =============================================================
-- 13) Vérification
-- =============================================================
SELECT (SELECT COUNT(*) FROM ENTREPRISE)  AS entreprises,
       (SELECT COUNT(*) FROM OFFRE_STAGE) AS offres,
       (SELECT COUNT(*) FROM ENCADRANT)   AS encadrants,
       (SELECT COUNT(*) FROM ETUDIANT)    AS etudiants,
       (SELECT COUNT(*) FROM STAGE)       AS stages,
       (SELECT COUNT(*) FROM EVALUATION)  AS evaluations;

-- Étudiants SANS stage en cours (doit donner 10)
SELECT et.nom, et.prenom
FROM ETUDIANT et
WHERE NOT EXISTS (SELECT * FROM EFFECTUER f JOIN STAGE s ON s.idStage = f.idStage
                  WHERE f.idEtudiant = et.idEtudiant AND s.statut <> N'Terminé');
