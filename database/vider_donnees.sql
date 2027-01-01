-- =============================================================
--  Vider toutes les tables de gestion_stages (garde les tables)
--  Les comptes (UTILISATEUR) restent : on peut toujours se connecter.
--  Utile pour tester l'application en partant de zéro.
--  SSMS -> File -> Open -> ce fichier -> F5
-- =============================================================
USE gestion_stages;
GO

-- On supprime dans l'ordre inverse des clés étrangères :
-- d'abord les tables qui pointent vers les autres
DELETE FROM EVALUATION;
DELETE FROM EFFECTUER;
DELETE FROM STAGE;
DELETE FROM OFFRE_STAGE;
DELETE FROM ENCADRANT;
DELETE FROM ETUDIANT;
DELETE FROM ENTREPRISE;

-- On remet les compteurs IDENTITY à zéro : le prochain id sera 1
DBCC CHECKIDENT ('EVALUATION',  RESEED, 0);
DBCC CHECKIDENT ('STAGE',       RESEED, 0);
DBCC CHECKIDENT ('OFFRE_STAGE', RESEED, 0);
DBCC CHECKIDENT ('ENCADRANT',   RESEED, 0);
DBCC CHECKIDENT ('ETUDIANT',    RESEED, 0);
DBCC CHECKIDENT ('ENTREPRISE',  RESEED, 0);
GO

-- Vérification : tout doit être à 0
SELECT (SELECT COUNT(*) FROM ENTREPRISE) AS entreprises,
       (SELECT COUNT(*) FROM OFFRE_STAGE) AS offres,
       (SELECT COUNT(*) FROM ETUDIANT)    AS etudiants,
       (SELECT COUNT(*) FROM ENCADRANT)   AS encadrants,
       (SELECT COUNT(*) FROM STAGE)       AS stages,
       (SELECT COUNT(*) FROM EVALUATION)  AS evaluations;
