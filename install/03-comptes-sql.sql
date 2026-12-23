-- 03 : Utilisateurs de base et droits de l'application.
--
-- A exécuter sur la base oasis, après 01-schema.sql et 02-referentiels.sql.
-- Les connexions oasis_web et oasis_client doivent exister (00-base-et-logins.sql).
-- Rejouable.
--
-- Principe. /api/login remet au poste client une chaîne de connexion, chiffrée
-- avec une clé que ClickOnce installe sur ce même poste : quiconque possède le
-- client peut donc ouvrir une connexion SQL directe avec oasis_client. Tout ce
-- que oasis_client peut faire, il faut supposer qu'un utilisateur peut le faire.
--
--   oasis_web     le serveur. Lit et écrit tout le schéma applicatif, y compris
--                 les colonnes secrètes : il vérifie les mots de passe, signe les
--                 ordonnances, envoie les mails.
--   oasis_client  mêmes droits métier, sauf :
--                   * lecture refusée sur les colonnes secrètes ;
--                   * écriture refusée sur les comptes utilisateurs et les profils ;
--                   * suppression limitée aux tables que le code supprime.
--
-- Ni l'un ni l'autre n'est db_owner ni ne peut modifier le schéma.
--
-- Pas de USE : le script s'applique à la base courante (les tests d'intégration
-- le rejouent sur leur propre base).

SET XACT_ABORT ON;
SET NOCOUNT ON;

-- ---------------------------------------------------------------------------
-- 1. Utilisateurs de base

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'oasis_web')
    CREATE USER oasis_web FOR LOGIN oasis_web;
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'oasis_client')
    CREATE USER oasis_client FOR LOGIN oasis_client;
GO

-- ---------------------------------------------------------------------------
-- 2. Droits métier

GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::oasis TO oasis_web;
GRANT EXECUTE ON SCHEMA::oasis TO oasis_web;

-- Pas de DELETE au niveau du schéma pour le poste : les dossiers, épisodes,
-- ordonnances, antécédents et comptes se désactivent par un indicateur, ils ne
-- se suppriment pas. Une ligne supprimée par une connexion directe ne laisse
-- aucune trace ; le droit n'est rendu qu'aux tables listées en section 4.
-- REVOKE (et non DENY) au niveau du schéma, pour que les GRANT par table de la
-- section 4 restent effectifs.
GRANT SELECT, INSERT, UPDATE ON SCHEMA::oasis TO oasis_client;
GRANT EXECUTE ON SCHEMA::oasis TO oasis_client;
REVOKE DELETE ON SCHEMA::oasis FROM oasis_client;
GO

-- ---------------------------------------------------------------------------
-- 3. Ce que le poste ne doit ni lire ni écrire
--
--    Un refus l'emporte sur toute autorisation, y compris celle du schéma.
--    Conséquence : un SELECT * sur une de ces tables échoue en bloc pour le
--    poste. Les requêtes concernées listent leurs colonnes (UserDao,
--    ParametreMailDao) ; ne pas revenir en arrière.

-- Clé privée de signature et empreinte du mot de passe des utilisateurs. La
-- signature passe par /api/signature, la vérification du mot de passe par
-- /api/login.
DENY SELECT ON oasis.oa_utilisateur (cle_privee) TO oasis_client;
DENY SELECT ON oasis.oa_utilisateur (oa_password) TO oasis_client;

-- Écriture des comptes : refusée sur toute la table. Le refus ne portait que sur
-- la clé et le mot de passe ; un poste pouvait donc mettre oa_utilisateur_admin à
-- 1 sur sa propre fiche, ou insérer un compte administrateur, puis changer le mot
-- de passe de n'importe quel confrère par /api/motdepasse. Tout passe par
-- /api/utilisateur, /api/motdepasse et /api/signature/cle.
--
-- Sur une base antérieure, les trois refus par colonne d'UPDATE peuvent subsister.
-- Ils sont redondants : ne pas les retirer par REVOKE, qui sur une colonne ouvre
-- une exception au refus posé sur la table.
DENY INSERT, UPDATE ON oasis.oa_utilisateur TO oasis_client;

-- Clés de signature retirées : /Sign/Check accepte une ordonnance signée par l'une
-- d'elles. Un poste qui en ajouterait une signerait au nom du prescripteur.
DENY INSERT, UPDATE ON oasis.oa_utilisateur_cle_signature TO oasis_client;

-- Le type du profil décide de l'accès aux documents (HabilitationsDocuments) :
-- modifier le profil reviendrait à modifier ses propres droits. Aucun écran
-- n'écrit cette table.
DENY INSERT, UPDATE ON oasis.oa_r_profil TO oasis_client;

-- Comptes du portail patient : le poste les crée et les réinitialise depuis la
-- fiche patient, mais n'a pas à lire l'empreinte ni la clé de récupération.
DENY SELECT ON oasis.oa_internaute (password) TO oasis_client;
DENY SELECT ON oasis.oa_internaute (recovery) TO oasis_client;

-- Identifiants du compte SMTP : l'envoi passe par /api/sendMail.
DENY SELECT ON oasis.oa_r_mail_parameter (smtp_params) TO oasis_client;

-- Un compte utilisateur se désactive (oa_utilisateur_etat), il ne se supprime
-- pas : on ferme ainsi le contournement « supprimer puis recréer avec une clé
-- choisie ».
DENY DELETE ON oasis.oa_utilisateur TO oasis_client;
GO

-- Limites connues :
--   * Le poste peut écrire une clé de récupération du portail patient.
--   * Un utilisateur peut lire, par connexion directe, des données cliniques que
--     son profil ne lui montre pas à l'écran.
-- Les deux se ferment en passant les écritures et lectures derrière l'API.

-- ---------------------------------------------------------------------------
-- 4. Tables que le code supprime réellement
--
--    Relevé de toute instruction DELETE (avec ou sans FROM, quelle que soit la
--    casse) dans Oasis_Common, oasis, Oasis_Web et OasisAdmini. Il s'agit de
--    lignes de liaison et de brouillons de saisie, pas de dossiers.
--
--      ChaineEpisodeDao              oa_chaine_episode, oa_relation_chaine_episode
--      TraitementDao                 oa_traitement
--      ValenceDao                    oa_relation_vaccin_valence, oa_valence
--      CGVDateDao                    oa_vaccin_cgv_date, oa_vaccin_cgv_valence,
--                                    oa_vaccin_cgv_relation_valence_date
--      VaccinDao                     oa_vaccin_program_relation
--                                    (VaccinDao supprime aussi dans oa_vaccin_program,
--                                    table absente du schéma : ce code échoue de
--                                    toute façon, il ne justifie aucun droit)
--      OrdonnanceDetailDao           oa_patient_ordonnance_detail
--      EpisodeParametreDao           oa_episode_parametre
--      EpisodeActeParamedicalDao     oa_episode_acte_paramedical
--      EpisodeContexteDao            oa_episode_contexte
--      SousEpisodeReponseDao         oa_sous_episode_reponse
--      DrcActeParamedicalAssoDao     oa_drc_acte_paramedical
--      DrcStandardDao                oa_drc_standard
--      ParametreDrcDao               oa_drc_parametre
--      AutoSuiviDao                  oa_r_autosuivi
--      RadFDrcSynonymeDetailEdit     oa_drc_synonyme
--
--    Les DataSet générés contiennent aussi des DeleteCommand, mais aucun code
--    n'appelle Update ou Delete sur leurs TableAdapter : ils ne justifient aucun
--    droit.
--
--    Toute nouvelle suppression dans le code demande une ligne ici. C'est voulu :
--    « pourquoi cette table doit-elle être supprimable » mérite d'être posée.

DECLARE @tables TABLE (nom SYSNAME);
INSERT INTO @tables VALUES
    ('oa_chaine_episode'), ('oa_relation_chaine_episode'), ('oa_traitement'),
    ('oa_relation_vaccin_valence'), ('oa_valence'),
    ('oa_vaccin_cgv_date'), ('oa_vaccin_cgv_valence'), ('oa_vaccin_cgv_relation_valence_date'),
    ('oa_vaccin_program_relation'),
    ('oa_patient_ordonnance_detail'), ('oa_episode_parametre'), ('oa_episode_acte_paramedical'),
    ('oa_episode_contexte'), ('oa_sous_episode_reponse'), ('oa_drc_acte_paramedical'),
    ('oa_drc_standard'), ('oa_drc_parametre'), ('oa_r_autosuivi'), ('oa_drc_synonyme');

DECLARE @nom SYSNAME, @sql NVARCHAR(400);
DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT nom FROM @tables;
OPEN c;
FETCH NEXT FROM c INTO @nom;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF OBJECT_ID(N'oasis.' + @nom, N'U') IS NULL
        RAISERROR(N'Table oasis.%s absente : le schéma ne correspond pas au code.', 16, 1, @nom);
    SET @sql = N'GRANT DELETE ON oasis.' + QUOTENAME(@nom) + N' TO oasis_client;';
    EXEC (@sql);
    FETCH NEXT FROM c INTO @nom;
END
CLOSE c;
DEALLOCATE c;
GO

-- ---------------------------------------------------------------------------
-- 5. Base Thériaque
--
--    TheriaqueDao lit [Theriak].[theriaque] : des tables (SELECT) et surtout des
--    procédures GET_THE_* (EXECUTE). Les deux comptes ont besoin des deux droits,
--    et de rien d'autre. Sans eux, la recherche de médicaments et les contrôles
--    d'allergies échouent. Ignoré si la base n'est pas encore installée :
--    relancer ce script après son installation.

IF DB_ID(N'Theriak') IS NOT NULL
    EXEC Theriak.sys.sp_executesql N'
        IF USER_ID(N''oasis_web'') IS NULL CREATE USER oasis_web FOR LOGIN oasis_web;
        IF USER_ID(N''oasis_client'') IS NULL CREATE USER oasis_client FOR LOGIN oasis_client;
        GRANT SELECT, EXECUTE ON SCHEMA::theriaque TO oasis_web;
        GRANT SELECT, EXECUTE ON SCHEMA::theriaque TO oasis_client;';
ELSE
    PRINT 'Base Theriak absente : droits de lecture à poser après son installation.';
GO

-- ---------------------------------------------------------------------------
-- 6. Contrôle
--    Première requête : douze refus (les refus d'UPDATE par colonne sur
--    oa_utilisateur, hérités d'une version antérieure, sont écartés). Seconde : dix-neuf tables.

SELECT p.permission_name, OBJECT_NAME(p.major_id) AS objet, c.name AS colonne
  FROM sys.database_permissions p
  LEFT JOIN sys.columns c ON c.object_id = p.major_id AND c.column_id = p.minor_id
 WHERE p.grantee_principal_id = DATABASE_PRINCIPAL_ID('oasis_client')
   AND p.state_desc = 'DENY'
   AND NOT (p.permission_name = 'UPDATE' AND p.minor_id > 0
            AND p.major_id = OBJECT_ID(N'oasis.oa_utilisateur'))
 ORDER BY objet, colonne;

SELECT OBJECT_NAME(p.major_id) AS table_supprimable
  FROM sys.database_permissions p
 WHERE p.grantee_principal_id = DATABASE_PRINCIPAL_ID('oasis_client')
   AND p.permission_name = 'DELETE' AND p.state_desc = 'GRANT' AND p.class = 1
 ORDER BY table_supprimable;
