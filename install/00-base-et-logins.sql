-- 00 — Base et connexions SQL Server.
--
-- A exécuter dans SSMS sur l'instance cible, connecté avec un compte
-- administrateur (sysadmin), dans la base master. Voir install/README.md.
--
-- Crée la base oasis, son schéma, et les deux connexions de l'application :
--
--   oasis_web     le serveur (Oasis_Web) et lui seul. Sa chaîne de connexion est
--                 dans Oasis_Web/Web.config et ne quitte jamais le serveur.
--   oasis_client  la connexion que /api/login remet aux postes. Ses droits sont
--                 restreints par 03-comptes-sql.sql.
--
-- Avant de lancer : remplacez les deux mots de passe ci-dessous par deux valeurs
-- distinctes tirées au hasard (au moins 24 caractères), par exemple avec :
--   -join ((48..57)+(65..90)+(97..122) | Get-Random -Count 32 | ForEach-Object {[char]$_})
-- Notez-les : ils iront dans Web.config. Ne commitez jamais ce fichier rempli.
--
-- Rejouable : une base ou une connexion existante n'est pas recréée.

USE master;
SET NOCOUNT ON;

DECLARE @mdpWeb    NVARCHAR(128) = N'MOT_DE_PASSE_OASIS_WEB';
DECLARE @mdpClient NVARCHAR(128) = N'MOT_DE_PASSE_OASIS_CLIENT';

IF @mdpWeb LIKE N'MOT_DE_PASSE%' OR @mdpClient LIKE N'MOT_DE_PASSE%'
BEGIN
    RAISERROR(N'Remplacez d''abord les deux mots de passe en tête du script.', 16, 1);
    SET NOEXEC ON;  -- les lots suivants ne s'exécutent pas non plus
END
IF @mdpWeb = @mdpClient
BEGIN
    RAISERROR(N'Les deux mots de passe doivent être différents.', 16, 1);
    SET NOEXEC ON;
END

IF DB_ID(N'oasis') IS NULL
BEGIN
    -- Classement par défaut de l'instance. Il doit être le même que celui de
    -- 01-schema.sql (voir install/README.md, « Classement »).
    CREATE DATABASE oasis;
    PRINT 'Base oasis créée.';
END
ELSE
    PRINT 'Base oasis déjà présente.';

DECLARE @sql NVARCHAR(MAX);

IF SUSER_ID(N'oasis_web') IS NULL
BEGIN
    SET @sql = N'CREATE LOGIN oasis_web WITH PASSWORD = ' + QUOTENAME(@mdpWeb, '''') +
               N', DEFAULT_DATABASE = oasis, CHECK_POLICY = ON, CHECK_EXPIRATION = OFF;';
    EXEC (@sql);
    PRINT 'Connexion oasis_web créée.';
END
ELSE
    PRINT 'Connexion oasis_web déjà présente : mot de passe inchangé.';

IF SUSER_ID(N'oasis_client') IS NULL
BEGIN
    SET @sql = N'CREATE LOGIN oasis_client WITH PASSWORD = ' + QUOTENAME(@mdpClient, '''') +
               N', DEFAULT_DATABASE = oasis, CHECK_POLICY = ON, CHECK_EXPIRATION = OFF;';
    EXEC (@sql);
    PRINT 'Connexion oasis_client créée.';
END
ELSE
    PRINT 'Connexion oasis_client déjà présente : mot de passe inchangé.';
GO

USE oasis;
GO
IF SCHEMA_ID(N'oasis') IS NULL
    EXEC (N'CREATE SCHEMA oasis AUTHORIZATION dbo;');
GO
SET NOEXEC OFF;
GO
