-- 04 — Premier compte utilisateur.
--
-- Une base neuve n'a aucun compte : sans celui-ci, personne ne peut se connecter
-- au client pour créer les autres depuis l'écran Utilisateurs.
--
-- A exécuter dans SSMS, connecté en administrateur, sur la base oasis, après
-- 03-comptes-sql.sql. Rien n'est écrit si une vérification échoue.
--
-- Avant de lancer, remplissez les valeurs ci-dessous :
--   @empreinte  la ligne PBKDF2$200000$... produite par install/Empreinte-MotDePasse.ps1.
--               Le mot de passe lui-même n'apparaît jamais dans ce script.
--   @profil     un profil actif de oasis.oa_r_profil. La liste s'affiche si la
--               valeur est refusée. INFORMATICIEN pour un compte technique.
--   @admin      1 donne accès aux écrans d'administration (dont Utilisateurs).
--
-- Site, unité sanitaire et siège restent vides : à renseigner ensuite dans
-- l'écran Utilisateurs. La clé de signature n'est générée que pour un
-- prescripteur, depuis le client (/api/signature/cle).
-- Ne commitez jamais ce fichier rempli.

USE oasis;
SET NOCOUNT ON;

DECLARE @login     NVARCHAR(100) = N'prenom.nom';
DECLARE @prenom    NVARCHAR(100) = N'Prenom';
DECLARE @nom       NVARCHAR(100) = N'NOM';
DECLARE @profil    NVARCHAR(50)  = N'INFORMATICIEN';
DECLARE @empreinte NVARCHAR(200) = N'COLLER_ICI_LA_LIGNE_PBKDF2';
DECLARE @admin     BIT           = 1;

IF @empreinte NOT LIKE N'PBKDF2$%'
BEGIN
    RAISERROR(N'@empreinte doit être la ligne PBKDF2$... produite par Empreinte-MotDePasse.ps1.', 16, 1);
    RETURN;
END

IF @login = N'prenom.nom'
BEGIN
    RAISERROR(N'Renseignez @login, @prenom et @nom.', 16, 1);
    RETURN;
END

IF EXISTS (SELECT 1 FROM oasis.oa_utilisateur WHERE oa_utilisateur_login = @login)
BEGIN
    RAISERROR(N'Cet identifiant existe déjà.', 16, 1);
    RETURN;
END

IF NOT EXISTS (SELECT 1 FROM oasis.oa_r_profil
               WHERE oa_r_profil_id = @profil AND COALESCE(oa_r_profil_inactif, 'false') = 'false')
BEGIN
    RAISERROR(N'Profil inconnu ou inactif. Profils actifs disponibles :', 16, 1);
    SELECT oa_r_profil_id FROM oasis.oa_r_profil
     WHERE COALESCE(oa_r_profil_inactif, 'false') = 'false' ORDER BY oa_r_profil_id;
    RETURN;
END

INSERT INTO oasis.oa_utilisateur (
    oa_utilisateur_prenom, oa_utilisateur_nom, oa_utilisateur_profil_id, oa_utilisateur_login,
    oa_utilisateur_date_entree, oa_utilisateur_date_sortie, oa_utilisateur_etat,
    oa_password, oa_utilisateur_admin, oa_utilisateur_password_is_unique_usage,
    oa_utilisateur_tentatives, oa_utilisateur_verrou_jusqua)
VALUES (
    @prenom, @nom, @profil, @login,
    GETDATE(), '2999-12-31', 'A',
    @empreinte, @admin, 0,
    0, NULL);

SELECT SCOPE_IDENTITY() AS nouvel_id, @login AS identifiant, @profil AS profil;
