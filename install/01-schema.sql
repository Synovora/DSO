-- 01 - Database schema (tables, views, procedures, defaults, foreign keys).
--
-- Run on the oasis database, after 00-base-et-logins.sql.
-- Generated from an SSMS "Schema only" export, then cleaned by
-- install/Nettoyer-Export-Schema.ps1. Do not edit by hand: regenerate it
-- (install/README.md, section "Regenerer 01-schema.sql").
USE [oasis]
GO
IF SCHEMA_ID(N'oasis') IS NULL EXEC (N'CREATE SCHEMA [oasis] AUTHORIZATION dbo');
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/****** Object:  Table [oasis].[oa_r_specialite] ******/
CREATE TABLE [oasis].[oa_r_specialite](
	[oa_r_specialite_id] [bigint] IDENTITY(40,1) NOT NULL,
	[oa_specialite_code] [nvarchar](50) NOT NULL,
	[oa_r_specialite_description] [nvarchar](max) NULL,
	[oa_r_specialite_nature] [nvarchar](50) NULL,
	[oa_r_specialite_genre] [nchar](1) NULL,
	[oa_r_parcours] [bit] NULL,
	[oa_r_oasis] [bit] NULL,
	[oa_r_specialite_age_min] [int] NULL,
	[oa_r_specialite_age_max] [int] NULL,
	[oa_r_delaiPriseEnCharge] [int] NULL,
	[oa_r_specialite_inactif] [bit] NULL,
	[oa_r_code_nos_g15_profession] [int] NULL,
	[oa_r_code_nos_r04_type_savoir_faire] [char](5) NULL,
	[oa_r_code_savoir_faire] [char](5) NULL,
 CONSTRAINT [PK_oa_r_specialite_oa_r_specialite_id] PRIMARY KEY CLUSTERED ([oa_r_specialite_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_tache] ******/
CREATE TABLE [oasis].[oa_tache](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[parent_id] [bigint] NULL,
	[emetteur_user_id] [bigint] NOT NULL,
	[emetteur_fonction_id] [bigint] NOT NULL,
	[unite_sanitaire_id] [bigint] NULL,
	[site_id] [bigint] NULL,
	[patient_id] [bigint] NULL,
	[parcours_id] [bigint] NULL,
	[episode_id] [bigint] NULL,
	[sous_episode_id] [bigint] NULL,
	[traite_user_id] [bigint] NULL,
	[traite_fonction_id] [bigint] NOT NULL,
	[destinataire_fonction_id] [bigint] NOT NULL,
	[priorite] [int] NULL,
	[ordre_affichage] [int] NULL,
	[categorie] [nvarchar](50) NOT NULL,
	[type] [nvarchar](50) NOT NULL,
	[nature] [nvarchar](50) NULL,
	[duree_mn] [int] NULL,
	[emetteur_commentaire] [nvarchar](max) NULL,
	[horodate_creation] [datetime] NOT NULL,
	[horodate_attrib] [datetime] NULL,
	[horodate_cloture] [datetime] NULL,
	[etat] [nvarchar](50) NOT NULL,
	[cloture] [bit] NULL,
	[type_demande_rendez_vous] [nvarchar](50) NULL,
	[date_rendez_vous] [datetime] NULL,
	[date_traitement_demande_rendez_vous] [datetime] NULL,
 CONSTRAINT [PK_oasis.oa_tache] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_ror] ******/
CREATE TABLE [oasis].[oa_ror](
	[oa_ror_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_ror_specialite_id] [bigint] NULL,
	[oa_ror_oasis] [bit] NULL,
	[oa_ror_nom] [nvarchar](max) NULL,
	[oa_ror_type] [nvarchar](50) NULL,
	[oa_ror_structure_id] [bigint] NULL,
	[oa_ror_structure_nom] [nvarchar](max) NULL,
	[oa_ror_adresse1] [nvarchar](max) NULL,
	[oa_ror_adresse2] [nvarchar](max) NULL,
	[oa_ror_code_postal] [nvarchar](max) NULL,
	[oa_ror_ville] [nvarchar](max) NULL,
	[oa_ror_code] [nvarchar](50) NULL,
	[oa_ror_telephone] [nvarchar](max) NULL,
	[oa_ror_email] [nvarchar](max) NULL,
	[oa_ror_commentaire] [nvarchar](max) NULL,
	[oa_ror_rpps] [bigint] NULL,
	[oa_ror_finess] [bigint] NULL,
	[oa_ror_adeli] [bigint] NULL,
	[oa_ror_inactif] [bit] NULL,
	[oa_ror_user_creation] [bigint] NULL,
	[oa_ror_date_creation] [date] NULL,
	[oa_ror_user_modification] [bigint] NULL,
	[oa_ror_date_modification] [date] NULL,
	[oa_ror_extraction_annuaire] [bit] NULL,
	[oa_ror_identifiant_national_pp] [char](20) NULL,
	[oa_ror_identifiant_technique_structure] [varchar](30) NULL,
	[oa_ror_code_nos_r23_mode_exercice] [char](1) NULL,
	[oa_ror_code_nos_g15_profession_sante] [int] NULL,
	[oa_ror_code_nos_r04_type_savoir_faire] [char](5) NULL,
	[oa_ror_code_savoir_faire] [char](5) NULL,
	[oa_ror_cle_reference] [bigint] NULL,
	[oa_ror_annuaire_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_professionnel] PRIMARY KEY CLUSTERED ([oa_ror_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_parcours] ******/
CREATE TABLE [oasis].[oa_patient_parcours](
	[oa_parcours_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_parcours_patient_id] [bigint] NOT NULL,
	[oa_parcours_specialite] [bigint] NOT NULL,
	[oa_parcours_categorie_id] [bigint] NOT NULL,
	[oa_parcours_sous_categorie_id] [bigint] NOT NULL,
	[oa_parcours_intervenant_oasis] [bit] NULL,
	[oa_parcours_ror_id] [bigint] NULL,
	[oa_parcours_commentaire] [nvarchar](max) NULL,
	[oa_parcours_base] [nvarchar](50) NULL,
	[oa_parcours_rythme] [int] NULL,
	[oa_parcours_cacher] [bit] NULL,
	[oa_parcours_inactif] [bit] NULL,
	[oa_parcours_utilisateur_creation] [bigint] NULL,
	[oa_parcours_date_creation] [date] NULL,
	[oa_parcours_utilisateur_modification] [bigint] NULL,
	[oa_parcours_date_modification] [date] NULL,
 CONSTRAINT [PK_oa_patient_parcours] PRIMARY KEY CLUSTERED ([oa_parcours_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient] ******/
CREATE TABLE [oasis].[oa_patient](
	[oa_patient_id] [bigint] IDENTITY(69,1) NOT NULL,
	[oa_patient_nir] [bigint] NULL,
	[oa_patient_nir_modulo] [int] NULL,
	[oa_patient_INS] [bigint] NULL,
	[oa_patient_prenom] [nvarchar](max) NULL,
	[oa_patient_nom] [nvarchar](max) NULL,
	[oa_patient_nom_usuel] [nvarchar](max) NULL,
	[oa_patient_nom_marital] [nvarchar](max) NULL,
	[oa_patient_date_naissance] [date] NULL,
	[oa_patient_lieu_naissance] [nvarchar](max) NULL,
	[oa_patient_taille] [int] NULL,
	[oa_patient_genre_id] [char](1) NULL,
	[oa_patient_profession] [nvarchar](max) NULL,
	[oa_patient_adresse1] [nvarchar](max) NULL,
	[oa_patient_adresse2] [nvarchar](max) NULL,
	[oa_patient_code_postal] [char](5) NULL,
	[oa_patient_ville] [nvarchar](max) NULL,
	[oa_patient_tel1] [nvarchar](max) NULL,
	[oa_patient_tel2] [nvarchar](max) NULL,
	[oa_patient_email] [nvarchar](max) NULL,
	[oa_patient_date_entree_oasis] [date] NULL,
	[oa_patient_date_sortie_oasis] [date] NULL,
	[oa_patient_commentaire_sortie] [nvarchar](max) NULL,
	[oa_patient_date_deces] [date] NULL,
	[oa_patient_site_id] [bigint] NULL,
	[oa_patient_siege_id] [bigint] NULL,
	[oa_patient_unite_sanitaire_id] [bigint] NULL,
	[oa_patient_pharmacie_id] [bigint] NULL,
	[oa_patient_synthese_date_maj] [date] NULL,
	[oa_patient_couverture_internet] [bit] NULL,
	[oa_patient_creation_interne] [nchar](1) NULL,
	[oa_patient_date_interface_entrante] [date] NULL,
	[oa_patient_date_interface_sortante] [date] NULL,
	[oa_patient_blocage_medical] [bit] NULL,
 CONSTRAINT [PK_oa_patient_oa_patient_id] PRIMARY KEY CLUSTERED ([oa_patient_id] ASC),
 CONSTRAINT [oa_patient$oa_patient_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_patient_id] ASC)
)
GO
/****** Object:  View [oasis].[v_intervenant_sans_rdv] ******/
CREATE   VIEW [oasis].[v_intervenant_sans_rdv]
AS
SELECT [oa_parcours_id],[oa_parcours_patient_id],[oa_parcours_specialite],[oa_parcours_intervenant_oasis],[oa_parcours_ror_id],
      [oa_parcours_base], [oa_parcours_rythme],[oa_parcours_cacher],[oa_parcours_inactif],
	  R.oa_ror_nom, R.oa_ror_structure_nom, R.oa_ror_specialite_id, P.oa_patient_prenom, P.oa_patient_nom,
	  (SELECT TOP(1) [date_rendez_vous] FROM oasis.[oa_tache] T
	  WHERE oa_parcours_id = T.parcours_id
	  AND ([type] = 'RDV' or [type] = 'RDV_SPECIALISTE' OR [type] = 'RDV_DEMANDE')
	  AND (etat = 'EN_COURS' OR etat = 'EN_ATTENTE')) As DATE_RDV,
	  oa_r_specialite_description, oa_specialite_code
  FROM oasis.[oa_patient_parcours]
  LEFT JOIN oasis.oa_ror R ON oa_ror_id = oa_parcours_ror_id
  LEFT JOIN oasis.oa_r_specialite S ON oa_r_specialite_id = oa_ror_specialite_id
  LEFT JOIN oasis.oa_patient P ON P.oa_patient_id = [oa_parcours_patient_id]
  WHERE [oa_parcours_rythme] <> 0
  AND ([oa_parcours_inactif] = 'False' OR [oa_parcours_inactif] IS NULL)
GO
/****** Object:  Table [oasis].[oa_site] ******/
CREATE TABLE [oasis].[oa_site](
	[oa_site_id] [bigint] NOT NULL,
	[oa_site_description] [varchar](45) NULL,
	[oa_site_territoire_id] [bigint] NULL,
	[oa_site_unite_sanitaire_id] [bigint] NULL,
	[oa_site_adresse1] [nvarchar](max) NULL,
	[oa_site_adresse2] [nvarchar](max) NULL,
	[oa_site_ville] [nvarchar](max) NULL,
	[oa_site_code_postal] [nchar](5) NULL,
	[telephone] [nvarchar](max) NULL,
	[mail] [nvarchar](max) NULL,
	[fax] [nvarchar](max) NULL,
	[oa_site_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_site_oa_site_id] PRIMARY KEY CLUSTERED ([oa_site_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_utilisateur] ******/
CREATE TABLE [oasis].[oa_utilisateur](
	[oa_utilisateur_id] [bigint] IDENTITY(11,1) NOT NULL,
	[oa_utilisateur_prenom] [nvarchar](max) NULL,
	[oa_utilisateur_nom] [nvarchar](max) NULL,
	[oa_utilisateur_profil_id] [nvarchar](50) NULL,
	[oa_utilisateur_login] [nvarchar](45) NULL,
	[oa_utilisateur_siege_id] [bigint] NULL,
	[oa_utilisateur_unite_sanitaire_id] [bigint] NULL,
	[oa_utilisateur_site_id] [bigint] NULL,
	[oa_utilisateur_date_entree] [date] NULL,
	[oa_utilisateur_date_sortie] [date] NULL,
	[oa_utilisateur_etat] [nchar](1) NULL,
	[oa_password] [nvarchar](200) NULL,
	[oa_utilisateur_admin] [bit] NULL,
	[oa_utilisateur_telephone] [varchar](max) NULL,
	[oa_utilisateur_fax] [varchar](max) NULL,
	[oa_utilisateur_mail] [varchar](max) NULL,
	[oa_utilisateur_rpps] [varchar](11) NULL,
	[oa_utilisateur_password_is_unique_usage] [bit] NOT NULL,
	[cle_privee] [varchar](max) NULL,
	[cle_publique] [varchar](max) NULL,
	[oa_utilisateur_tentatives] [int] NOT NULL,
	[oa_utilisateur_verrou_jusqua] [datetime2](7) NULL,
 CONSTRAINT [PK_oa_utilisateur_oa_utilisateur_id] PRIMARY KEY CLUSTERED ([oa_utilisateur_id] ASC),
 CONSTRAINT [oa_utilisateur$LoginUnique] UNIQUE NONCLUSTERED ([oa_utilisateur_login] ASC),
 CONSTRAINT [oa_utilisateur$oa_utilisateur_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_utilisateur_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_utilisateur_cle_signature] ******/
-- Adresses des clés de signature remplacées. Sans elles, une ordonnance signée avant
-- un changement de clé ne serait plus reconnue. Écrite par le serveur seul.
CREATE TABLE [oasis].[oa_utilisateur_cle_signature](
	[utilisateur_id] [bigint] NOT NULL,
	[adresse] [varchar](100) NOT NULL,
	[date_retrait] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_oa_utilisateur_cle_signature] PRIMARY KEY CLUSTERED ([utilisateur_id] ASC, [adresse] ASC)
)
GO
/****** Object:  Table [oasis].[oa_unite_sanitaire] ******/
CREATE TABLE [oasis].[oa_unite_sanitaire](
	[oa_unite_sanitaire_id] [bigint] IDENTITY(6,1) NOT NULL,
	[oa_unite_sanitaire_description] [nvarchar](45) NULL,
	[oa_unite_sanitaire_siege_id] [bigint] NULL,
	[oa_unite_sanitaire_adresse1] [nvarchar](max) NULL,
	[oa_unite_sanitaire_adresse2] [nvarchar](max) NULL,
	[oa_unite_sanitaire_ville] [nvarchar](max) NULL,
	[oa_unite_sanitaire_code_postal] [nchar](5) NULL,
	[telephone] [nvarchar](max) NULL,
	[mail] [nvarchar](max) NULL,
	[fax] [nvarchar](max) NULL,
	[numero_structure] [bigint] NULL,
	[oa_unite_sanitaire_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_unite_sanitaire_oa_unite_sanitaire_id] PRIMARY KEY CLUSTERED ([oa_unite_sanitaire_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_synonyme] ******/
CREATE TABLE [oasis].[oa_drc_synonyme](
	[oa_drc_synonyme_id] [bigint] IDENTITY(382,1) NOT NULL,
	[oa_drc_id] [bigint] NULL,
	[oa_drc_synonyme_libelle] [nvarchar](max) NULL,
 CONSTRAINT [PK_oa_drc_synonyme_oa_drc_synonyme_id] PRIMARY KEY CLUSTERED ([oa_drc_synonyme_id] ASC),
 CONSTRAINT [oa_drc_synonyme$oa_drc_synonyme_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_drc_synonyme_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_categorie_majeure] ******/
CREATE TABLE [oasis].[oa_r_categorie_majeure](
	[oa_r_categorie_majeure_id] [bigint] NOT NULL,
	[oa_r_categorie_majeure_code] [nchar](2) NULL,
	[oa_r_categorie_majeure_description] [nvarchar](max) NULL,
	[oa_r_categorie_majeure_compteur_cat1] [bigint] NULL,
	[oa_r_categorie_majeure_compteur_cat2] [bigint] NULL,
	[oa_r_categorie_majeure_compteur_cat3] [bigint] NULL,
	[oa_r_categorie_majeure_compteur_cat4] [bigint] NULL,
	[oa_r_categorie_majeure_compteur_cat5] [bigint] NULL,
	[oa_r_categorie_majeure_compteur_cat6] [bigint] NULL,
	[oa_r_categorie_majeure_compteur_cat7] [bigint] NULL,
	[oa_r_categorie_majeure_compteur_cat8] [bigint] NULL,
	[oa_r_categorie_majeure_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_r_categorie_majeure_oa_r_categorie_majeure_id] PRIMARY KEY CLUSTERED ([oa_r_categorie_majeure_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc] ******/
CREATE TABLE [oasis].[oa_drc](
	[oa_drc_id] [bigint] NOT NULL,
	[oa_drc_libelle] [nvarchar](150) NULL,
	[oa_drc_categorie_majeure_id] [bigint] NULL,
	[oa_drc_oasis] [bit] NULL,
	[oa_drc_oasis_categorie] [int] NULL,
	[oa_drc_oasis_invalide] [bit] NULL,
	[oa_drc_sexe] [int] NULL,
	[oa_drc_age_min] [int] NULL,
	[oa_drc_age_max] [int] NULL,
	[oa_drc_ald_id] [bigint] NULL,
	[oa_drc_ald_code] [nvarchar](50) NULL,
	[oa_drc_code_cim_defaut] [nvarchar](50) NULL,
	[oa_drc_code_cisp_defaut] [nvarchar](50) NULL,
	[oa_drc_date_creation] [date] NULL,
	[oa_drc_utilisateur_creation] [bigint] NULL,
	[oa_drc_date_modification] [date] NULL,
	[oa_drc_utilisateur_modification] [bigint] NULL,
	[oa_drc_typ_epi] [nvarchar](max) NULL,
	[oa_drc_version] [int] NULL,
	[oa_drc_etat] [int] NULL,
	[oa_drc_pa] [bit] NULL,
	[oa_drc_pb] [bit] NULL,
	[oa_drc_pc] [bit] NULL,
	[oa_drc_pd] [bit] NULL,
	[oa_drc_pz] [bit] NULL,
	[oa_drc_nature] [int] NULL,
	[oa_drc_dur_prob_epis] [nvarchar](max) NULL,
	[oa_drc_url] [varchar](max) NULL,
 CONSTRAINT [PK_oa_drc_oa_drc_id] PRIMARY KEY CLUSTERED ([oa_drc_id] ASC),
 CONSTRAINT [oa_drc$ref_rc_seq_UNIQUE] UNIQUE NONCLUSTERED ([oa_drc_id] ASC)
)
GO
/****** Object:  View [oasis].[v_drc] ******/
CREATE   VIEW [oasis].[v_drc]
AS
SELECT        oasis.oa_drc.oa_drc_id, oasis.oa_drc.oa_drc_libelle, oasis.oa_drc.oa_drc_categorie_majeure_id,
			  cast(coalesce(oasis.oa_drc.oa_drc_oasis,0) as int) as oa_drc_oasis, oasis.oa_drc.oa_drc_oasis_categorie,
			  oasis.oa_drc.oa_drc_dur_prob_epis, oasis.oa_drc.oa_drc_typ_epi,
                         CASE
						 WHEN oa_drc_oasis_categorie = 1 THEN 'Contexte'
						 WHEN oa_drc_oasis_categorie = 2 THEN 'Stratégie'
						 WHEN oa_drc_oasis_categorie = 3 THEN 'Prévention'
						 WHEN oa_drc_oasis_categorie = 4 THEN 'Objectif'
						 WHEN oa_drc_oasis_categorie = 5 THEN 'Acte paramédical'
						 WHEN oa_drc_oasis_categorie = 6 THEN 'Groupe de paramètres'
						 WHEN oa_drc_oasis_categorie = 7 THEN 'Protocole collaboratif'
						 WHEN oa_drc_oasis_categorie = 8 THEN 'Protocole pathologie aigüe'
						 END AS drc_oasis_cat_lib,
                          oasis.oa_drc.oa_drc_sexe,
						 CASE
						 WHEN oa_drc_sexe = 1 THEN 'Homme'
						 WHEN oa_drc_sexe = 2 THEN 'Femme'
						 WHEN oa_drc_sexe = 3 THEN 'Homme et Femme'
						 END AS sexe_lib, oasis.oa_drc.oa_drc_age_min,
                         oasis.oa_drc.oa_drc_age_max, oasis.oa_r_categorie_majeure.oa_r_categorie_majeure_description,
                             (SELECT        STRING_AGG(oa_drc_synonyme_libelle, ' |') AS Expr1
                               FROM            oasis.oa_drc_synonyme
                               WHERE        (oasis.oa_drc.oa_drc_id = oa_drc_id)) AS syn_libs,
					    oasis.oa_drc.oa_drc_ald_id, oasis.oa_drc.oa_drc_ald_code
FROM            oasis.oa_drc LEFT OUTER JOIN
                         oasis.oa_r_categorie_majeure ON oasis.oa_drc.oa_drc_categorie_majeure_id = oasis.oa_r_categorie_majeure.oa_r_categorie_majeure_id
WHERE        (oasis.oa_drc.oa_drc_oasis_invalide IS NULL) OR
                         (oasis.oa_drc.oa_drc_oasis_invalide = 0)
GO
/****** Object:  View [oasis].[v_drc_o] ******/
CREATE VIEW [oasis].[v_drc_o]
AS
SELECT        oasis.oa_drc.oa_drc_id, oasis.oa_drc.oa_drc_libelle, oasis.oa_drc.oa_drc_categorie_majeure_id, oasis.oa_drc.oa_drc_oasis, oasis.oa_drc.oa_drc_oasis_categorie,
                         CASE WHEN oa_drc_oasis_categorie = 1 THEN 'Contexte' WHEN oa_drc_oasis_categorie = 2 THEN 'Stratégie' WHEN oa_drc_oasis_categorie = 3 THEN 'Prévention' WHEN oa_drc_oasis_categorie = 4 THEN 'Objectif' END AS drc_oasis_cat_lib,
                          oasis.oa_drc.oa_drc_sexe, CASE WHEN oa_drc_sexe = 1 THEN 'Homme' WHEN oa_drc_sexe = 2 THEN 'Femme' WHEN oa_drc_sexe = 3 THEN 'Homme et Femme' END AS sexe_lib, oasis.oa_drc.oa_drc_age_min,
                         oasis.oa_drc.oa_drc_age_max, oasis.oa_r_categorie_majeure.oa_r_categorie_majeure_description,
                             (SELECT  TOP(1) oa_drc_synonyme_libelle AS Expr1
                               FROM            oasis.oa_drc_synonyme
                               WHERE        (oasis.oa_drc.oa_drc_id = oa_drc_id)) AS syn_libs, oasis.oa_drc.oa_drc_ald_id, oasis.oa_drc.oa_drc_ald_code
FROM            oasis.oa_drc LEFT OUTER JOIN
                         oasis.oa_r_categorie_majeure ON oasis.oa_drc.oa_drc_categorie_majeure_id = oasis.oa_r_categorie_majeure.oa_r_categorie_majeure_id
WHERE        (oasis.oa_drc.oa_drc_oasis_invalide IS NULL) OR
                         (oasis.oa_drc.oa_drc_oasis_invalide = 0)
GO
/****** Object:  Table [oasis].[oa_r_medicament] ******/
CREATE TABLE [oasis].[oa_r_medicament](
	[oa_medicament_cis] [bigint] NOT NULL,
	[oa_medicament_dci] [nvarchar](512) NULL,
	[oa_medicament_forme] [nvarchar](max) NULL,
	[oa_medicament_voie_administration] [nvarchar](max) NULL,
	[oa_medicament_statut_amm] [nvarchar](max) NULL,
	[oa_medicament_type_amm] [nvarchar](max) NULL,
	[oa_medicament_etat_commercialisation] [nvarchar](45) NULL,
	[oa_medicament_date] [nchar](10) NULL,
	[oa_medicament_statut_bdm] [nvarchar](45) NULL,
	[oa_medicament_numero_autorisation] [nvarchar](45) NULL,
	[oa_medicament_titulaire] [nvarchar](100) NULL,
	[oa_medicament_surveillance_renforcee] [nchar](3) NULL,
 CONSTRAINT [PK_oa_r_medicament_oa_medicament_cis] PRIMARY KEY CLUSTERED ([oa_medicament_cis] ASC)
)
GO
/****** Object:  View [oasis].[v_medoc] ******/
create view [oasis].[v_medoc] as
select
oa_medicament_cis,
oa_medicament_dci,
oa_medicament_forme,
oa_medicament_voie_administration,
oa_medicament_titulaire

From oasis.oa_r_medicament

Where

oa_medicament_etat_commercialisation = 'Commercialisee'
GO
/****** Object:  View [oasis].[v_ror] ******/
create view [oasis].[v_ror] As

select
	oa_ror_id, oa_ror_nom, oa_ror_specialite_id, oa_r_specialite_description, oa_ror_Type, oa_ror_Structure_id, oa_ror_adresse1, oa_ror_adresse2
	oa_ror_code_postal, oa_ror_ville

from oasis.oa_ror

left outer join oasis.oa_r_specialite on oa_ror_specialite_id = oa_r_specialite_id

where oa_r_specialite_inactif = 'False' or oa_r_specialite_inactif is NULL
GO
/****** Object:  Table [oasis].[ans_annuaire_professionnel_sante] ******/
CREATE TABLE [oasis].[ans_annuaire_professionnel_sante](
	[Cle_entree] [bigint] IDENTITY(1,1) NOT NULL,
	[type_identifiant_pp] [int] NULL,
	[identifiant_pp] [char](20) NULL,
	[identifiant_national_pp] [char](20) NULL,
	[code_civilite_exercice] [char](2) NULL,
	[libelle_civilite_exercice] [varchar](max) NULL,
	[code_civilite] [char](4) NULL,
	[liblle_civilite] [varchar](max) NULL,
	[nom_exercice] [varchar](60) NULL,
	[prenom_exercice] [varchar](60) NULL,
	[code_profression] [int] NULL,
	[libelle_profession] [varchar](max) NULL,
	[code_categorie_professionnelle] [char](2) NULL,
	[libelle_categorie_professionnelle] [varchar](max) NULL,
	[code_type_savoir_faire] [char](5) NULL,
	[libelle_type_savoir_faire] [varchar](max) NULL,
	[code_savoir_faire] [varchar](5) NULL,
	[libellé_savoir_faire] [varchar](max) NULL,
	[code_mode_exercice] [char](2) NULL,
	[libelle_mode_exercice] [varchar](max) NULL,
	[numero_siret_site] [char](14) NULL,
	[numero_siren_site] [char](9) NULL,
	[numero_finess_site] [char](9) NULL,
	[numero_finess_etablissement_juridique] [char](9) NULL,
	[identifiant_technique_structure] [varchar](30) NULL,
	[raison_sociale_site] [varchar](164) NULL,
	[enseigne_commerciale_site] [varchar](50) NULL,
	[complement_destinataire_coord_structure] [varchar](38) NULL,
	[complement_point_geographique_coord_structure] [varchar](38) NULL,
	[numero_voie_coord_structure] [char](5) NULL,
	[indice_repetition_voie_coord_structure] [char](3) NULL,
	[code_type_voie_coord_structure] [char](4) NULL,
	[libelle_type_voie_coord_structure] [varchar](max) NULL,
	[libelle_voie_coord_structure] [varchar](38) NULL,
	[mention_distribution_coord_structure] [varchar](38) NULL,
	[bureau_cedex_coord_structure] [varchar](38) NULL,
	[code_postal_coord_structure] [char](5) NULL,
	[code_commune_coord_structure] [char](5) NULL,
	[libelle_commune_coord_structure] [varchar](max) NULL,
	[code_pays_coord_structure] [char](5) NULL,
	[libelle_pays_coord_structure] [varchar](max) NULL,
	[telephone_coord_structure] [varchar](15) NULL,
	[telephone2_coord_structure] [varchar](15) NULL,
	[telecopie_coord_structure] [varchar](15) NULL,
	[adresse_email_coord_structure] [varchar](512) NULL,
	[code_departement_structure] [varchar](100) NULL,
	[libelle_departement_structure] [varchar](100) NULL,
	[ancien_identifiant_structure] [varchar](30) NULL,
	[autorite_enregistrement] [varchar](100) NULL,
	[code_secteur_activite] [char](10) NULL,
	[libelle_secteur_activite] [varchar](max) NULL,
	[code_section_tableau_pharmaciens] [char](1) NULL,
	[libelle_section_tableau_pharmaciens] [varchar](max) NULL,
	[complement] [varchar](1000) NULL,
 CONSTRAINT [PK_ans_annuaire_professionnel_sante_1] PRIMARY KEY CLUSTERED ([Cle_entree] ASC)
)
GO
/****** Object:  Table [oasis].[ans_annuaire_professionnel_sante_bal] ******/
CREATE TABLE [oasis].[ans_annuaire_professionnel_sante_bal](
	[Cle_entree] [bigint] IDENTITY(1,1) NOT NULL,
	[type_bal] [char](3) NULL,
	[adresse_bal] [varchar](256) NULL,
	[type_identifiant_pp] [int] NULL,
	[identifiant_pp] [char](20) NULL,
	[identifiant_national_pp] [char](20) NULL,
	[type_identifiant_structure] [int] NULL,
	[identifiant_structure] [char](32) NULL,
	[service_rattachement] [varchar](32) NULL,
	[libelle_civilite_exercice] [varchar](max) NULL,
	[nom_exercice] [varchar](60) NULL,
	[prenom_exercice] [varchar](50) NULL,
	[code_categorie_professionnelle] [char](2) NULL,
	[libelle_categorie_professionnelle] [varchar](max) NULL,
	[code_profression] [int] NULL,
	[libelle_profession] [varchar](max) NULL,
	[code_savoir_faire] [char](5) NULL,
	[libellé_savoir_faire] [varchar](max) NULL,
	[dematerialisation] [char](1) NULL,
	[raison_sociale_structure] [varchar](max) NULL,
	[enseigne_commerciale] [varchar](max) NULL,
	[complementLocalisation] [varchar](max) NULL,
	[complementDistribution] [varchar](max) NULL,
	[numero_voie] [char](5) NULL,
	[complement_numero_voie] [char](3) NULL,
	[code_type_voie] [char](4) NULL,
	[libelle_voie] [varchar](max) NULL,
	[lieu_dit_mention] [varchar](max) NULL,
	[ligne_acheminement] [varchar](max) NULL,
	[code_postal] [char](5) NULL,
	[libelle_departement] [varchar](max) NULL,
	[libelle_pays] [varchar](max) NULL,
 CONSTRAINT [PK_ans_annuaire_professionnel_sante_bal] PRIMARY KEY CLUSTERED ([Cle_entree] ASC)
)
GO
/****** Object:  Table [oasis].[ans_annuaire_professionnel_sante_reference] ******/
CREATE TABLE [oasis].[ans_annuaire_professionnel_sante_reference](
	[Cle_entree] [bigint] IDENTITY(1,1) NOT NULL,
	[type_identifiant_pp] [int] NULL,
	[identifiant_pp] [char](20) NULL,
	[identifiant_national_pp] [char](20) NULL,
	[code_civilite_exercice] [char](2) NULL,
	[libelle_civilite_exercice] [varchar](max) NULL,
	[code_civilite] [char](4) NULL,
	[liblle_civilite] [varchar](max) NULL,
	[nom_exercice] [varchar](60) NULL,
	[prenom_exercice] [varchar](60) NULL,
	[code_profression] [int] NULL,
	[libelle_profession] [varchar](max) NULL,
	[code_categorie_professionnelle] [char](2) NULL,
	[libelle_categorie_professionnelle] [varchar](max) NULL,
	[code_type_savoir_faire] [char](5) NULL,
	[libelle_type_savoir_faire] [varchar](max) NULL,
	[code_savoir_faire] [varchar](5) NULL,
	[libellé_savoir_faire] [varchar](max) NULL,
	[code_mode_exercice] [char](2) NULL,
	[libelle_mode_exercice] [varchar](max) NULL,
	[numero_siret_site] [char](14) NULL,
	[numero_siren_site] [char](9) NULL,
	[numero_finess_site] [char](9) NULL,
	[numero_finess_etablissement_juridique] [char](9) NULL,
	[identifiant_technique_structure] [varchar](30) NULL,
	[raison_sociale_site] [varchar](164) NULL,
	[enseigne_commerciale_site] [varchar](50) NULL,
	[complement_destinataire_coord_structure] [varchar](38) NULL,
	[complement_point_geographique_coord_structure] [varchar](38) NULL,
	[numero_voie_coord_structure] [char](5) NULL,
	[indice_repetition_voie_coord_structure] [char](3) NULL,
	[code_type_voie_coord_structure] [char](4) NULL,
	[libelle_type_voie_coord_structure] [varchar](max) NULL,
	[libelle_voie_coord_structure] [varchar](38) NULL,
	[mention_distribution_coord_structure] [varchar](38) NULL,
	[bureau_cedex_coord_structure] [varchar](38) NULL,
	[code_postal_coord_structure] [char](5) NULL,
	[code_commune_coord_structure] [char](5) NULL,
	[libelle_commune_coord_structure] [varchar](max) NULL,
	[code_pays_coord_structure] [char](5) NULL,
	[libelle_pays_coord_structure] [varchar](max) NULL,
	[telephone_coord_structure] [varchar](15) NULL,
	[telephone2_coord_structure] [varchar](15) NULL,
	[telecopie_coord_structure] [varchar](15) NULL,
	[adresse_email_coord_structure] [varchar](512) NULL,
	[code_departement_structure] [varchar](100) NULL,
	[libelle_departement_structure] [varchar](100) NULL,
	[ancien_identifiant_structure] [varchar](30) NULL,
	[autorite_enregistrement] [varchar](100) NULL,
	[code_secteur_activite] [char](10) NULL,
	[libelle_secteur_activite] [varchar](max) NULL,
	[code_section_tableau_pharmaciens] [char](1) NULL,
	[libelle_section_tableau_pharmaciens] [varchar](max) NULL,
	[complement] [varchar](1000) NULL,
 CONSTRAINT [PK_ans_annuaire_professionnel_sante_reference] PRIMARY KEY CLUSTERED ([Cle_entree] ASC)
)
GO
/****** Object:  Table [oasis].[ans_annuaire_professionnel_sante_reference_complement] ******/
CREATE TABLE [oasis].[ans_annuaire_professionnel_sante_reference_complement](
	[Cle_entree] [bigint] NULL,
	[raison_sociale] [varchar](max) NULL,
	[adresse1] [varchar](max) NULL,
	[adresse2] [varchar](max) NULL,
	[telephone] [varchar](15) NULL,
	[telecopie] [varchar](15) NULL,
	[email_structure] [varchar](max) NULL,
	[date_creation] [datetime] NULL,
	[utilisateur_creation] [bigint] NULL,
	[date_modification] [datetime] NULL,
	[utilisateur_modification] [bigint] NULL
)
GO
/****** Object:  Table [oasis].[ans_nos_g08_type_identifiant_personne] ******/
CREATE TABLE [oasis].[ans_nos_g08_type_identifiant_personne](
	[oid] [varchar](max) NULL,
	[code] [int] NOT NULL,
	[libelle] [varchar](max) NULL,
	[libelle_court] [varchar](max) NULL,
	[libelle_long] [varchar](max) NULL,
	[date_valide] [char](14) NULL,
	[date_fin] [char](14) NULL,
	[date_maj] [char](14) NULL,
 CONSTRAINT [PK_NOS_G08_TypeIdentifiantPersonne] PRIMARY KEY CLUSTERED ([code] ASC)
)
GO
/****** Object:  Table [oasis].[ans_nos_g15_profession_sante] ******/
CREATE TABLE [oasis].[ans_nos_g15_profession_sante](
	[oid] [varchar](max) NULL,
	[code] [int] NOT NULL,
	[libelle] [varchar](max) NULL,
	[libelle_court] [varchar](max) NULL,
	[libelle_long] [varchar](max) NULL,
	[date_valide] [char](14) NULL,
	[date_fin] [char](14) NULL,
	[date_maj] [char](14) NULL,
 CONSTRAINT [PK_ans_nos_r38_specialite_ordinale_1] PRIMARY KEY CLUSTERED ([code] ASC)
)
GO
/****** Object:  Table [oasis].[ans_nos_r11_civilite_exercice] ******/
CREATE TABLE [oasis].[ans_nos_r11_civilite_exercice](
	[oid] [varchar](50) NULL,
	[code] [char](2) NOT NULL,
	[libelle] [varchar](max) NULL,
	[libelle_court] [varchar](max) NULL,
	[libelle_long] [varchar](max) NULL,
	[date_valide] [char](14) NULL,
	[date_fin] [char](14) NULL,
	[date_maj] [char](14) NULL,
 CONSTRAINT [PK_ans_nos_r11_civilite_exercice] PRIMARY KEY CLUSTERED ([code] ASC)
)
GO
/****** Object:  Table [oasis].[ans_nos_r38_specialite_ordinale] ******/
CREATE TABLE [oasis].[ans_nos_r38_specialite_ordinale](
	[oid] [varchar](max) NULL,
	[code] [char](5) NOT NULL,
	[libelle] [varchar](max) NULL,
	[libelle_court] [varchar](max) NULL,
	[libelle_long] [varchar](max) NULL,
	[date_valide] [char](14) NULL,
	[date_fin] [char](14) NULL,
	[date_maj] [char](14) NULL,
 CONSTRAINT [PK_ans_nos_r38_specialite_ordinale] PRIMARY KEY CLUSTERED ([code] ASC)
)
GO
/****** Object:  Table [oasis].[ans_nos_r40_competence_exclusive] ******/
CREATE TABLE [oasis].[ans_nos_r40_competence_exclusive](
	[oid] [varchar](max) NULL,
	[code] [char](5) NULL,
	[libelle] [varchar](max) NULL,
	[libelle_court] [varchar](max) NULL,
	[libelle_long] [varchar](max) NULL,
	[date_valide] [char](14) NULL,
	[date_fin] [char](14) NULL,
	[date_maj] [char](14) NULL
)
GO
/****** Object:  Table [oasis].[oa_acte_pm] ******/
CREATE TABLE [oasis].[oa_acte_pm](
	[oa_actepm_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_actepm_parcours_id] [bigint] NULL,
	[oa_actepm_patient_id] [bigint] NULL,
	[oa_actepm_drc_id] [bigint] NULL,
	[oa_actepm_commentaire] [nvarchar](1024) NULL,
	[oa_actepm_user_creation] [bigint] NULL,
	[oa_actepm_date_creation] [date] NULL,
	[oa_actepm_user_modification] [bigint] NULL,
	[oa_actepm_date_modification] [date] NULL,
	[oa_actepm_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_acte_pm] PRIMARY KEY CLUSTERED ([oa_actepm_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_action] ******/
CREATE TABLE [oasis].[oa_action](
	[action_id] [bigint] IDENTITY(1,1) NOT NULL,
	[utilisateur_id] [bigint] NULL,
	[patient_id] [bigint] NULL,
	[horodatage] [datetime] NULL,
	[action] [nvarchar](max) NULL,
	[fonction] [nvarchar](30) NULL,
	[fonction_id] [bigint] NULL,
 CONSTRAINT [PK_oa_action] PRIMARY KEY CLUSTERED ([action_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_agenda] ******/
CREATE TABLE [oasis].[oa_agenda](
	[oa_agenda_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_agenda_date_debut] [datetime] NOT NULL,
	[oa_agenda_date_fin] [datetime] NULL,
	[oa_agenda_etat] [char](15) NOT NULL,
	[oa_agenda_patient_id] [bigint] NULL,
	[oa_agenda_episode_id] [bigint] NOT NULL,
	[oa_agenda_type_intervention] [char](15) NULL,
	[oa_agenda_specialite_id] [bigint] NOT NULL,
	[oa_agenda_intervenant_oasis] [bit] NULL,
	[oa_agenda_fonction_id] [bigint] NULL,
	[oa_agenda_nom_intervenant] [nvarchar](50) NULL,
	[oa_agenda_nom_structure] [nvarchar](50) NULL,
	[oa_agenda_statut_localisation] [nvarchar](50) NULL,
	[oa_agenda_localisation_id] [bigint] NULL,
	[oa_agenda_adresse1] [nvarchar](50) NULL,
	[oa_agenda_adresse2] [nvarchar](50) NULL,
	[oa_agenda_code_postal] [char](5) NULL,
	[oa_agenda_ville] [nvarchar](50) NULL,
	[oa_agenda_commentaire] [binary](50) NULL,
	[oa_agenda_date_creation] [datetime] NULL,
	[oa_agenda_user_creation] [bigint] NULL,
	[oa_agenda_date_modification] [datetime] NULL,
	[oa_agenda_user_modification] [bigint] NULL,
	[oa_agenda_inactif] [bit] NULL,
	[oa_agenda_visible] [bit] NULL
)
GO
/****** Object:  Table [oasis].[oa_ald] ******/
CREATE TABLE [oasis].[oa_ald](
	[oa_ald_id] [bigint] IDENTITY(32,1) NOT NULL,
	[oa_ald_code] [nvarchar](10) NOT NULL,
	[oa_ald_description] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_oa_ald_oa_ald_id] PRIMARY KEY CLUSTERED ([oa_ald_id] ASC),
 CONSTRAINT [oa_ald$oa_ald_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_ald_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_ald_cim10] ******/
CREATE TABLE [oasis].[oa_ald_cim10](
	[oa_ald_cim10_id] [bigint] IDENTITY(203,1) NOT NULL,
	[oa_ald_cim10_ald_id] [bigint] NOT NULL,
	[oa_ald_cim10_ald_code] [nvarchar](10) NOT NULL,
	[oa_ald_cim10_code] [nvarchar](10) NOT NULL,
	[oa_ald_cim10_description] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_oa_ald_cim10_oa_ald_id] PRIMARY KEY CLUSTERED ([oa_ald_cim10_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_annuaire_national_prof] ******/
CREATE TABLE [oasis].[oa_annuaire_national_prof](
	[type_indentifiant] [int] NOT NULL,
	[identifiant_pp] [bigint] NULL,
	[identifiant_natioanal_pp] [bigint] NOT NULL,
	[code_civilite_exercice] [varchar](50) NULL,
	[libelle_civilite_exercice] [varchar](50) NULL,
	[code_civilite] [varchar](50) NULL,
	[libelle_civilite] [varchar](50) NULL,
	[nom_exercice] [varchar](max) NULL,
	[prenom_exercice] [varchar](max) NULL,
	[code_profession] [int] NULL,
	[libelle_profession] [varchar](max) NULL,
	[code_categorie_professionnelle] [varchar](50) NULL,
	[libelle_categorie_professionnelle] [varchar](max) NULL,
	[code_type_savoir_faire] [varchar](50) NULL,
	[libelle_type_savoir_faire] [varchar](max) NULL,
	[code_savoir_faire] [varchar](50) NULL,
	[libelle_savoir_faire] [varchar](max) NULL,
	[code_mode_exercice] [varchar](50) NULL,
	[libelle_mode_exercice] [varchar](max) NULL,
	[numero_siret_site] [varchar](max) NULL,
	[numero_siren_site] [varchar](max) NULL,
	[numero_finess_site] [varchar](max) NULL,
	[numero_finess_etablissement_juridique] [varchar](max) NULL,
	[identifiant_technique_structure] [varchar](max) NULL,
	[raison_sociale_site] [varchar](max) NULL,
	[enseigne_commerciale_site] [varchar](max) NULL,
	[complement_destinataire] [varchar](max) NULL,
	[complement_point_geographique] [varchar](max) NULL,
	[numero_voie] [varchar](max) NULL,
	[indice_repetition_voie] [varchar](max) NULL,
	[code_type_voie] [varchar](max) NULL,
	[libelle_type_voie] [varchar](max) NULL,
	[libelle_voie] [varchar](max) NULL,
	[mention_distribution] [varchar](max) NULL,
	[bureau_cedex] [varchar](max) NULL,
	[code_postal] [varchar](max) NULL,
	[code_commune] [varchar](max) NULL,
	[libelle_commune] [varchar](max) NULL,
	[code_pays] [varchar](max) NULL,
	[libelle_pays] [varchar](max) NULL,
	[telephone] [varchar](max) NULL,
	[telephone_2] [varchar](max) NULL,
	[telecopie] [varchar](max) NULL,
	[email] [varchar](max) NULL,
	[code_departement] [varchar](max) NULL,
	[libelle_departement] [varchar](max) NULL,
	[ancien_identifiant_structure] [varchar](max) NULL,
 CONSTRAINT [PK_oa_annuaire_national_prof] PRIMARY KEY CLUSTERED ([identifiant_natioanal_pp] ASC)
)
GO
/****** Object:  Table [oasis].[oa_antecedent] ******/
CREATE TABLE [oasis].[oa_antecedent](
	[oa_antecedent_id] [bigint] IDENTITY(31,1) NOT NULL,
	[oa_antecedent_patient_id] [bigint] NOT NULL,
	[oa_antecedent_type] [nchar](1) NOT NULL,
	[oa_antecedent_drc_id] [bigint] NOT NULL,
	[oa_antecedent_description] [nvarchar](256) NULL,
	[oa_antecedent_date_creation] [date] NULL,
	[oa_antecedent_utilisateur_creation] [bigint] NULL,
	[oa_antecedent_date_modification] [date] NULL,
	[oa_antecedent_utilisateur_modification] [bigint] NULL,
	[oa_antecedent_diagnostic] [int] NULL,
	[oa_antecedent_date_debut] [date] NULL,
	[oa_antecedent_date_fin] [date] NULL,
	[oa_antecedent_ald_id] [bigint] NULL,
	[oa_antecedent_ald_cim_10_id] [bigint] NULL,
	[oa_antecedent_ald_valide] [bit] NULL,
	[oa_antecedent_ald_date_debut] [date] NULL,
	[oa_antecedent_ald_date_fin] [date] NULL,
	[oa_antecedent_ald_demande_en_cours] [bit] NULL,
	[oa_antecedent_ald_demande_date] [date] NULL,
	[oa_antecedent_arret] [bit] NULL,
	[oa_antecedent_arret_commentaire] [nvarchar](256) NULL,
	[oa_antecedent_nature] [nvarchar](50) NULL,
	[oa_antecedent_priorite] [int] NULL,
	[oa_antecedent_niveau] [int] NULL,
	[oa_antecedent_id_niveau1] [int] NULL,
	[oa_antecedent_id_niveau2] [int] NULL,
	[oa_antecedent_ordre_affichage1] [int] NULL,
	[oa_antecedent_ordre_affichage2] [int] NULL,
	[oa_antecedent_ordre_affichage3] [int] NULL,
	[oa_antecedent_statut_affichage] [nchar](1) NULL,
	[oa_antecedent_statut_affichage_transformation] [nchar](1) NULL,
	[oa_antecedent_categorie_contexte] [nchar](1) NULL,
	[oa_episode_id] [bigint] NULL,
	[oa_antecedent_inactif] [bit] NULL,
	[oa_chaine_episode_date_fin] [date] NULL,
 CONSTRAINT [PK_oa_antecedent_oa_antecedent_id] PRIMARY KEY CLUSTERED ([oa_antecedent_id] ASC),
 CONSTRAINT [oa_antecedent$oa_antecedent_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_antecedent_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_antecedent_histo] ******/
CREATE TABLE [oasis].[oa_antecedent_histo](
	[oa_antecedent_histo_id] [bigint] IDENTITY(92,1) NOT NULL,
	[oa_antecedent_histo_date_historisation] [datetime2](0) NULL,
	[oa_antecedent_histo_utilisateur_historisation] [bigint] NULL,
	[oa_antecedent_histo_etat_historisation] [int] NULL,
	[oa_antecedent_id] [bigint] NULL,
	[oa_antecedent_patient_id] [bigint] NULL,
	[oa_antecedent_type] [nchar](1) NULL,
	[oa_antecedent_drc_id] [bigint] NULL,
	[oa_antecedent_description] [nvarchar](256) NULL,
	[oa_antecedent_date_creation] [date] NULL,
	[oa_antecedent_utilisateur_creation] [bigint] NULL,
	[oa_antecedent_date_modification] [date] NULL,
	[oa_antecedent_utilisateur_modification] [bigint] NULL,
	[oa_antecedent_diagnostic] [int] NULL,
	[oa_antecedent_date_debut] [date] NULL,
	[oa_antecedent_date_fin] [date] NULL,
	[oa_antecedent_ald_id] [bigint] NULL,
	[oa_antecedent_ald_cim_10_id] [bigint] NULL,
	[oa_antecedent_ald_valide] [bit] NULL,
	[oa_antecedent_ald_date_debut] [date] NULL,
	[oa_antecedent_ald_date_fin] [date] NULL,
	[oa_antecedent_ald_demande_en_cours] [bit] NULL,
	[oa_antecedent_ald_demande_date] [date] NULL,
	[oa_antecedent_arret] [bit] NULL,
	[oa_antecedent_arret_commentaire] [nvarchar](256) NULL,
	[oa_antecedent_nature] [nvarchar](50) NULL,
	[oa_antecedent_priorite] [int] NULL,
	[oa_antecedent_niveau] [int] NULL,
	[oa_antecedent_id_niveau1] [int] NULL,
	[oa_antecedent_id_niveau2] [int] NULL,
	[oa_antecedent_ordre_affichage1] [int] NULL,
	[oa_antecedent_ordre_affichage2] [int] NULL,
	[oa_antecedent_ordre_affichage3] [int] NULL,
	[oa_antecedent_statut_affichage] [nchar](1) NULL,
	[oa_antecedent_categorie_contexte] [nchar](1) NULL,
	[oa_antecedent_inactif] [bit] NULL,
	[oa_chaine_episode_date_fin] [date] NULL,
 CONSTRAINT [PK_oa_antecedent_histo_oa_antecedent_histo_id] PRIMARY KEY CLUSTERED ([oa_antecedent_histo_id] ASC),
 CONSTRAINT [oa_antecedent_histo$oa_antecedent_histo_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_antecedent_histo_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_asso_profil_fonction] ******/
CREATE TABLE [oasis].[oa_asso_profil_fonction](
	[profil_fonction_id] [bigint] IDENTITY(1,1) NOT NULL,
	[profil_fonction_id_profil] [nvarchar](50) NOT NULL,
	[profil_fonction_id_fonction] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_asso_profil_fonction] PRIMARY KEY CLUSTERED ([profil_fonction_id] ASC),
 CONSTRAINT [IX_oa_asso_profil_fonction] UNIQUE NONCLUSTERED ([profil_fonction_id_profil] ASC, [profil_fonction_id_fonction] ASC)
)
GO
/****** Object:  Table [oasis].[oa_chaine_episode] ******/
CREATE TABLE [oasis].[oa_chaine_episode](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[antecedent_id] [bigint] NOT NULL,
	[chaine_id] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_chaine_episode] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_acte_paramedical] ******/
CREATE TABLE [oasis].[oa_drc_acte_paramedical](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[drc_protocole_collaboratif_id] [bigint] NULL,
	[drc_acte_paramedical_id] [bigint] NULL,
 CONSTRAINT [PK_oa_drc_acte_paramedical] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_cim10] ******/
CREATE TABLE [oasis].[oa_drc_cim10](
	[oa_drc_cim10_id] [bigint] NOT NULL,
	[oa_drc_cim10_drc_id] [bigint] NULL,
	[oa_drc_cim10_code_cim10] [nchar](10) NULL,
	[oa_drc_cim10_Libelle1] [nvarchar](max) NULL,
	[oa_drc_cim10_Libelle2] [nvarchar](max) NULL,
	[oa_drc_cim10_Libelle3] [nvarchar](max) NULL,
	[oa_drc_cim10_Code_cisp] [nvarchar](max) NULL,
	[oa_drc_cim10_Libelle_Cisp] [nvarchar](max) NULL,
	[oa_drc_cim10_soustitre] [nvarchar](255) NULL,
	[oa_drc_cim10_complement1] [nvarchar](max) NULL,
	[oa_drc_cim10_complement2] [nvarchar](max) NULL,
	[oa_drc_cim10_complement3] [nvarchar](max) NULL,
	[oa_drc_cim10_complement4] [nvarchar](max) NULL,
 CONSTRAINT [PK_oa_drc_cim10_oa_drc_cim10_id] PRIMARY KEY CLUSTERED ([oa_drc_cim10_id] ASC),
 CONSTRAINT [oa_drc_cim10$ref_lrccim_seq_UNIQUE] UNIQUE NONCLUSTERED ([oa_drc_cim10_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_classe] ******/
CREATE TABLE [oasis].[oa_drc_classe](
	[oa_drc_classe_id] [bigint] NOT NULL,
	[oa_drc_classe_libelle] [nvarchar](max) NULL,
	[oa_drc_classe_libelle_court] [nvarchar](max) NULL,
	[oa_drc_classe_chapitre] [nvarchar](max) NULL,
	[oa_drc_classe_chapitre_debut] [nvarchar](max) NULL,
	[oa_drc_classe_chapitre_fin] [nvarchar](max) NULL,
 CONSTRAINT [PK_oa_drc_classe_oa_drc_classe_id] PRIMARY KEY CLUSTERED ([oa_drc_classe_id] ASC),
 CONSTRAINT [oa_drc_classe$ref_classrc_seq_UNIQUE] UNIQUE NONCLUSTERED ([oa_drc_classe_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_classe_lien] ******/
CREATE TABLE [oasis].[oa_drc_classe_lien](
	[oa_drc_classe_lien_rc_id] [bigint] NOT NULL,
	[oa_drc_classe_lien_classe_id] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_drc_classe_lien_oa_drc_classe_lien_rc_id] PRIMARY KEY CLUSTERED ([oa_drc_classe_lien_rc_id] ASC, [oa_drc_classe_lien_classe_id] ASC),
 CONSTRAINT [oa_drc_classe_lien$oa_drc_classe_lien_unique] UNIQUE NONCLUSTERED ([oa_drc_classe_lien_rc_id] ASC, [oa_drc_classe_lien_classe_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_definition] ******/
CREATE TABLE [oasis].[oa_drc_definition](
	[oa_drc_def_id] [bigint] NOT NULL,
	[oa_drc_def_drc_id] [bigint] NULL,
	[oa_drc_def_version] [int] NULL,
	[oa_drc_ordre_affichage] [int] NULL,
	[oa_drc_rcitem_id] [int] NULL,
	[oa_drc_retrait_id] [int] NULL,
	[oa_drc_ponder_id] [int] NULL,
	[oa_drc_criteres] [nvarchar](max) NULL,
	[oa_drc_pere] [int] NULL,
	[oa_drc_validite] [int] NULL,
 CONSTRAINT [PK_oa_drc_definition_oa_drc_def_id] PRIMARY KEY CLUSTERED ([oa_drc_def_id] ASC),
 CONSTRAINT [oa_drc_definition$ref_definition_seq_UNIQUE] UNIQUE NONCLUSTERED ([oa_drc_def_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_dic] ******/
CREATE TABLE [oasis].[oa_drc_dic](
	[oa_drc_dic_id] [bigint] NOT NULL,
	[oa_drc_dic_libelle] [nvarchar](max) NULL,
	[oa_drc_dic_ordre_affichage] [int] NULL,
	[oa_drc_dic_criticite] [int] NULL,
 CONSTRAINT [PK_oa_drc_dic_oa_drc_dic_id] PRIMARY KEY CLUSTERED ([oa_drc_dic_id] ASC),
 CONSTRAINT [oa_drc_dic$id_UNIQUE] UNIQUE NONCLUSTERED ([oa_drc_dic_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_dic_lien] ******/
CREATE TABLE [oasis].[oa_drc_dic_lien](
	[oa_drc_dic_liendrc_id] [bigint] NOT NULL,
	[oa_drc_dic_liendic_id] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_drc_dic_lien_oa_drc_dic_liendrc_id] PRIMARY KEY CLUSTERED ([oa_drc_dic_liendrc_id] ASC, [oa_drc_dic_liendic_id] ASC),
 CONSTRAINT [oa_drc_dic_lien$oa_drc_dic_lien_unique] UNIQUE NONCLUSTERED ([oa_drc_dic_liendrc_id] ASC, [oa_drc_dic_liendic_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_parametre] ******/
CREATE TABLE [oasis].[oa_drc_parametre](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[drc_id] [bigint] NULL,
	[parametre_id] [bigint] NULL,
 CONSTRAINT [PK_oa_drc_parametre] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_similaire_lien] ******/
CREATE TABLE [oasis].[oa_drc_similaire_lien](
	[oa_drc_similaire_ref_drc_id] [bigint] NOT NULL,
	[oa_drc_similaire_drc_id] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_drc_similaire_lien_oa_drc_similaire_ref_drc_id] PRIMARY KEY CLUSTERED ([oa_drc_similaire_ref_drc_id] ASC, [oa_drc_similaire_drc_id] ASC),
 CONSTRAINT [oa_drc_similaire_lien$oa_drc_similaire_lien_unique] UNIQUE NONCLUSTERED ([oa_drc_similaire_ref_drc_id] ASC, [oa_drc_similaire_drc_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_drc_standard] ******/
CREATE TABLE [oasis].[oa_drc_standard](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[type_activite_episode] [nvarchar](50) NULL,
	[drc_id] [bigint] NULL,
	[categorie_oasis] [int] NULL,
	[age_min] [int] NULL,
	[age_max] [int] NULL,
	[date_modification] [datetime] NULL,
	[inactif] [bit] NULL,
 CONSTRAINT [PK_oasis.oa_drc_episode_standard] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_episode] ******/
CREATE TABLE [oasis].[oa_episode](
	[episode_id] [bigint] IDENTITY(1,1) NOT NULL,
	[patient_id] [bigint] NULL,
	[Type] [nvarchar](20) NULL,
	[type_activite] [nvarchar](50) NULL,
	[type_profil] [nvarchar](50) NULL,
	[description_activite] [nvarchar](max) NULL,
	[commentaire] [nvarchar](max) NULL,
	[observation_medical] [nvarchar](max) NULL,
	[observation_paramedical] [nvarchar](max) NULL,
	[conclusion_ide_type] [nvarchar](30) NULL,
	[conclusion_med_consigne_drc_id] [bigint] NULL,
	[conclusion_med_consigne_denomination] [nvarchar](max) NULL,
	[conclusion_med_contexte1_drc_id] [bigint] NULL,
	[conclusion_med_contexte1_antecedent_id] [bigint] NULL,
	[conclusion_med_contexte2_drc_id] [bigint] NULL,
	[conclusion_med_contexte2_antecedent_id] [bigint] NULL,
	[conclusion_med_contexte3_drc_id] [bigint] NULL,
	[conclusion_med_contexte3_antecedent_id] [bigint] NULL,
	[decision] [nvarchar](max) NULL,
	[user_creation] [bigint] NULL,
	[date_creation] [datetime] NULL,
	[user_modification] [bigint] NULL,
	[date_modification] [datetime] NULL,
	[etat] [nvarchar](20) NULL,
	[inactif] [bit] NULL,
 CONSTRAINT [PK_oa_episode] PRIMARY KEY CLUSTERED ([episode_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_episode_acte_paramedical] ******/
CREATE TABLE [oasis].[oa_episode_acte_paramedical](
	[oa_episode_acte_paramedical_id] [bigint] IDENTITY(1,1) NOT NULL,
	[episode_id] [bigint] NULL,
	[patient_id] [bigint] NULL,
	[drc_id] [bigint] NULL,
	[observation] [nvarchar](max) NULL,
	[type_observation] [nvarchar](15) NULL,
	[user_id] [bigint] NULL,
	[date_saisie_observation] [date] NULL,
	[date_modification_observation] [date] NULL,
	[inactif] [bit] NULL,
 CONSTRAINT [PK_oa_episode_acte_paramedical] PRIMARY KEY CLUSTERED ([oa_episode_acte_paramedical_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_episode_conclusion] ******/
CREATE TABLE [oasis].[oa_episode_conclusion](
	[episode_conclusion_id] [bigint] NULL,
	[episode_id] [bigint] NULL,
	[ordre] [int] NULL,
	[conclusion] [nvarchar](max) NULL,
	[mode_realisation_ide] [nvarchar](50) NULL,
	[user_creation] [bigint] NULL,
	[date_creation] [datetime] NULL,
	[date_cloture] [datetime] NULL
)
GO
/****** Object:  Table [oasis].[oa_episode_contexte] ******/
CREATE TABLE [oasis].[oa_episode_contexte](
	[episode_contexte_id] [bigint] IDENTITY(1,1) NOT NULL,
	[episode_id] [bigint] NULL,
	[patient_id] [bigint] NULL,
	[contexte_id] [bigint] NULL,
	[date_creation] [date] NULL,
	[user_creation] [bigint] NULL,
 CONSTRAINT [PK_oa_episode_contexte] PRIMARY KEY CLUSTERED ([episode_contexte_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_episode_observation] ******/
CREATE TABLE [oasis].[oa_episode_observation](
	[episode_observation_id] [bigint] IDENTITY(1,1) NOT NULL,
	[episode_id] [bigint] NULL,
	[patient_id] [bigint] NULL,
	[type_observation] [nvarchar](15) NULL,
	[nature_observation] [nvarchar](15) NULL,
	[Nature_presence] [nvarchar](15) NULL,
	[observation] [nvarchar](max) NULL,
	[user_id] [bigint] NULL,
	[date_creation] [datetime] NULL,
	[date_modification] [datetime] NULL,
	[inactif] [bit] NULL,
 CONSTRAINT [PK_oa_episode_observation] PRIMARY KEY CLUSTERED ([episode_observation_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_episode_parametre] ******/
CREATE TABLE [oasis].[oa_episode_parametre](
	[episode_parametre_id] [bigint] IDENTITY(1,1) NOT NULL,
	[parametre_id] [bigint] NULL,
	[episode_id] [bigint] NULL,
	[patient_id] [bigint] NULL,
	[valeur] [decimal](8, 3) NULL,
	[description] [nvarchar](max) NULL,
	[entier] [int] NULL,
	[decimal] [int] NULL,
	[unite] [nvarchar](20) NULL,
	[parametre_ajoute] [bit] NULL,
	[ordre] [int] NULL,
	[inactif] [bit] NULL,
 CONSTRAINT [PK_oa_episode_parametre] PRIMARY KEY CLUSTERED ([episode_parametre_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_internaute] ******/
CREATE TABLE [oasis].[oa_internaute](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[username] [varchar](max) NOT NULL,
	[password] [varchar](max) NULL,
	[email] [nvarchar](max) NOT NULL,
	[recovery] [nvarchar](max) NULL,
	[code] [nvarchar](max) NULL,
	[recovery_expiration] [datetime2](7) NULL,
	[tentatives] [int] NOT NULL,
	[verrou_jusqua] [datetime2](7) NULL
)
GO
/****** Object:  Table [oasis].[oa_internaute_connection] ******/
CREATE TABLE [oasis].[oa_internaute_connection](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[internaute] [bigint] NOT NULL,
	[datetime] [datetime] NOT NULL,
	[ip] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_oa_internaute_connection] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_internaute_permission] ******/
CREATE TABLE [oasis].[oa_internaute_permission](
	[internaute] [bigint] NOT NULL,
	[patient] [bigint] NOT NULL,
	[permission] [bigint] NOT NULL,
	[id] [bigint] IDENTITY(1,1) NOT NULL,
 CONSTRAINT [PK_oa_internaute_permission] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_log] ******/
CREATE TABLE [oasis].[oa_log](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[description] [nvarchar](max) NULL,
	[type_log] [nvarchar](50) NULL,
	[origine] [nvarchar](50) NULL,
	[date_creation] [datetime] NULL,
	[user_creation] [bigint] NULL,
 CONSTRAINT [PK_oa_log] PRIMARY KEY CLUSTERED ([Id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_medicament_gener] ******/
CREATE TABLE [oasis].[oa_medicament_gener](
	[oa_medicament_gener_Id] [bigint] NOT NULL,
	[oa_medicament_gener_libelle] [nvarchar](max) NULL,
	[oa_medicament_gener_cis] [bigint] NOT NULL,
	[oa_medicament_gener_type] [int] NULL,
	[oa_medicament_gener_ordre] [int] NULL,
 CONSTRAINT [PK_oa_medicament_gener_oa_medicament_gener_Id] PRIMARY KEY CLUSTERED ([oa_medicament_gener_Id] ASC, [oa_medicament_gener_cis] ASC),
 CONSTRAINT [oa_medicament_gener$oa_medicament_gener_unique] UNIQUE NONCLUSTERED ([oa_medicament_gener_Id] ASC, [oa_medicament_gener_ordre] ASC)
)
GO
/****** Object:  Table [oasis].[oa_parametre_oasis] ******/
CREATE TABLE [oasis].[oa_parametre_oasis](
	[oa_parametre_oasis_id] [bigint] IDENTITY(4,1) NOT NULL,
	[oa_parametre_oasis_code] [nchar](30) NULL,
	[oa_parametre_oasis_description] [nvarchar](256) NULL,
	[oa_parametre_oasis_valeur_numerique] [int] NULL,
	[oa_parametre_oasis_valeur_alpha] [nvarchar](45) NULL,
	[oa_parametre_oasis_date] [date] NULL,
 CONSTRAINT [PK_oa_parametre_oasis_oa_parametre_oasis_id] PRIMARY KEY CLUSTERED ([oa_parametre_oasis_id] ASC),
 CONSTRAINT [oa_parametre_oasis$Code] UNIQUE NONCLUSTERED ([oa_parametre_oasis_code] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_allergie] ******/
CREATE TABLE [oasis].[oa_patient_allergie](
	[allergie_id] [bigint] IDENTITY(1,1) NOT NULL,
	[patient_id] [bigint] NULL,
	[substance_id] [bigint] NULL,
	[substance_pere_id] [bigint] NULL,
	[denomination_substance] [nvarchar](max) NULL,
	[denomination_substance_pere] [nvarchar](max) NULL,
	[creation_user_id] [bigint] NULL,
	[creation_date] [datetime] NULL,
	[annulation_user_id] [bigint] NULL,
	[annulation_date] [datetime] NULL,
	[inactif] [bit] NULL,
 CONSTRAINT [PK_oa_patient_patient_allergie] PRIMARY KEY CLUSTERED ([allergie_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_contre_indication_atc] ******/
CREATE TABLE [oasis].[oa_patient_contre_indication_atc](
	[contre_indication_id] [bigint] IDENTITY(1,1) NOT NULL,
	[patient_id] [bigint] NULL,
	[code_atc] [varchar](10) NULL,
	[denomination_atc] [varchar](max) NULL,
	[creation_user_id] [bigint] NULL,
	[creation_date] [datetime] NULL,
	[annulation_user_id] [bigint] NULL,
	[annulation_date] [datetime] NULL,
	[inactif] [bit] NULL,
 CONSTRAINT [PK_oa_patient_contre_indication] PRIMARY KEY CLUSTERED ([contre_indication_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_contre_indication_substance] ******/
CREATE TABLE [oasis].[oa_patient_contre_indication_substance](
	[contre_indication_id] [bigint] IDENTITY(1,1) NOT NULL,
	[patient_id] [bigint] NULL,
	[substance_id] [bigint] NULL,
	[substance_pere_id] [bigint] NULL,
	[denomination_substance] [nvarchar](max) NULL,
	[denomination_substance_pere] [nvarchar](max) NULL,
	[creation_user_id] [bigint] NULL,
	[creation_date] [datetime] NULL,
	[annulation_user_id] [bigint] NULL,
	[annulation_date] [datetime] NULL,
	[inactif] [bit] NULL,
 CONSTRAINT [PK_oa_patient_contre_indication_substance] PRIMARY KEY CLUSTERED ([contre_indication_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_note] ******/
CREATE TABLE [oasis].[oa_patient_note](
	[oa_patient_note_id] [bigint] IDENTITY(8,1) NOT NULL,
	[oa_patient_id] [bigint] NULL,
	[oa_patient_note] [nvarchar](max) NULL,
	[oa_patient_note_utilisateur_creation] [bigint] NULL,
	[oa_patient_note_date_creation] [datetime2](0) NULL,
	[oa_patient_note_utilisateur_modification] [bigint] NULL,
	[oa_patient_note_date_modification] [datetime2](0) NULL,
	[oa_patient_note_invalide] [bit] NULL,
 CONSTRAINT [PK_oa_patient_note_oa_patient_note_id] PRIMARY KEY CLUSTERED ([oa_patient_note_id] ASC),
 CONSTRAINT [oa_patient_note$oa_patient_note_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_patient_note_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_note_directive] ******/
CREATE TABLE [oasis].[oa_patient_note_directive](
	[oa_patient_note_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_patient_id] [bigint] NULL,
	[oa_patient_note] [nvarchar](max) NULL,
	[oa_patient_note_utilisateur_creation] [bigint] NULL,
	[oa_patient_note_date_creation] [datetime2](0) NULL,
	[oa_patient_note_utilisateur_modification] [bigint] NULL,
	[oa_patient_note_date_modification] [datetime2](0) NULL,
	[oa_patient_note_invalide] [bit] NULL,
 CONSTRAINT [PK_oa_patient_note_directive] PRIMARY KEY CLUSTERED ([oa_patient_note_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_note_medicale] ******/
CREATE TABLE [oasis].[oa_patient_note_medicale](
	[oa_patient_note_id] [bigint] IDENTITY(2,1) NOT NULL,
	[oa_patient_id] [bigint] NULL,
	[oa_patient_note] [nvarchar](max) NULL,
	[oa_patient_note_utilisateur_creation] [bigint] NULL,
	[oa_patient_note_date_creation] [datetime2](0) NULL,
	[oa_patient_note_utilisateur_modification] [bigint] NULL,
	[oa_patient_note_date_modification] [datetime2](0) NULL,
	[oa_patient_note_invalide] [bit] NULL,
 CONSTRAINT [PK_oa_patient_note_medicale_oa_patient_note_id] PRIMARY KEY CLUSTERED ([oa_patient_note_id] ASC),
 CONSTRAINT [oa_patient_note_medicale$oa_patient_note_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_patient_note_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_note_social] ******/
CREATE TABLE [oasis].[oa_patient_note_social](
	[oa_patient_note_id] [bigint] IDENTITY(2,1) NOT NULL,
	[oa_patient_id] [bigint] NULL,
	[oa_patient_note] [nvarchar](max) NULL,
	[oa_patient_note_utilisateur_creation] [bigint] NULL,
	[oa_patient_note_date_creation] [datetime2](0) NULL,
	[oa_patient_note_utilisateur_modification] [bigint] NULL,
	[oa_patient_note_date_modification] [datetime2](0) NULL,
	[oa_patient_note_invalide] [bit] NULL,
 CONSTRAINT [PK_oa_patient_note_social_oa_patient_note_id] PRIMARY KEY CLUSTERED ([oa_patient_note_id] ASC),
 CONSTRAINT [oa_patient_note_social$oa_patient_note_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_patient_note_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_note_vaccin] ******/
CREATE TABLE [oasis].[oa_patient_note_vaccin](
	[oa_patient_note_id] [bigint] IDENTITY(2,1) NOT NULL,
	[oa_patient_id] [bigint] NULL,
	[oa_patient_note] [nvarchar](max) NULL,
	[oa_patient_note_utilisateur_creation] [bigint] NULL,
	[oa_patient_note_date_creation] [datetime2](0) NULL,
	[oa_patient_note_utilisateur_modification] [bigint] NULL,
	[oa_patient_note_date_modification] [datetime2](0) NULL,
	[oa_patient_note_invalide] [bit] NULL,
 CONSTRAINT [PK_oa_patient_note_vaccin_oa_patient_note_id] PRIMARY KEY CLUSTERED ([oa_patient_note_id] ASC),
 CONSTRAINT [oa_patient_note_vaccin$oa_patient_note_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_patient_note_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_ordonnance] ******/
CREATE TABLE [oasis].[oa_patient_ordonnance](
	[oa_ordonnance_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_ordonnance_patient_id] [bigint] NOT NULL,
	[oa_ordonnance_utilisateur_creation] [bigint] NOT NULL,
	[oa_ordonnance_date_creation] [datetime] NOT NULL,
	[oa_ordonnance_date_validation] [datetime] NULL,
	[oa_ordonnance_user_validation] [bigint] NULL,
	[oa_ordonnance_signature] [varchar](max) NULL,
	[oa_ordonnance_date_edition] [datetime] NULL,
	[oa_ordonnance_episode_id] [bigint] NULL,
	[oa_ordonnance_commentaire] [nvarchar](max) NULL,
	[oa_ordonnance_renouvellement] [int] NULL,
	[oa_ordonnance_inactif] [bit] NULL,
	[oa_ordonnance_signature_payload] [varbinary](max) NULL,
	[oa_ordonnance_signature_adresse] [nvarchar](42) NULL,
 CONSTRAINT [PK_oa_patient_ordonnance] PRIMARY KEY CLUSTERED ([oa_ordonnance_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_ordonnance_detail] ******/
CREATE TABLE [oasis].[oa_patient_ordonnance_detail](
	[oa_ordonnance_ligne_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_ordonnance_id] [bigint] NULL,
	[oa_ordonnance_traitement] [bit] NULL,
	[oa_traitement_id] [bigint] NULL,
	[oa_traitement_ordre_affichage] [int] NULL,
	[oa_traitement_ald] [bit] NULL,
	[oa_traitement_a_delivrer] [bit] NULL,
	[oa_traitement_medicament_cis] [bigint] NULL,
	[oa_traitement_medicament_dci] [nvarchar](max) NULL,
	[oa_traitement_date_debut] [date] NULL,
	[oa_traitement_date_fin] [date] NULL,
	[oa_traitement_duree] [int] NULL,
	[oa_traitement_posologie] [nvarchar](max) NULL,
	[oa_traitement_posologie_base] [nchar](1) NULL,
	[oa_traitement_posologie_rythme] [int] NULL,
	[oa_traitement_posologie_matin] [int] NULL,
	[oa_traitement_posologie_midi] [int] NULL,
	[oa_traitement_posologie_apres_midi] [int] NULL,
	[oa_traitement_posologie_soir] [int] NULL,
	[oa_traitement_fraction_matin] [nvarchar](10) NULL,
	[oa_traitement_fraction_midi] [nvarchar](10) NULL,
	[oa_traitement_fraction_apres_midi] [nvarchar](10) NULL,
	[oa_traitement_fraction_soir] [nvarchar](10) NULL,
	[oa_traitement_posologie_commentaire] [nvarchar](max) NULL,
	[oa_traitement_commentaire] [nvarchar](max) NULL,
	[oa_traitement_fenetre] [bit] NULL,
	[oa_traitement_fenetre_date_debut] [date] NULL,
	[oa_traitement_fenetre_date_fin] [date] NULL,
	[oa_traitement_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_patient_ordonnance_detail] PRIMARY KEY CLUSTERED ([oa_ordonnance_ligne_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_parametre_ldv] ******/
CREATE TABLE [oasis].[oa_patient_parametre_ldv](
	[patient_id] [bigint] NOT NULL,
	[activite_pathologie_aigue] [bit] NULL,
	[activite_prevention_autre] [bit] NULL,
	[activite_prevention_enfant_pre_scolaire] [bit] NULL,
	[activite_prevention_enfant_scolaire] [bit] NULL,
	[activite_suivi_grossesse] [bit] NULL,
	[activite_suivi_gynecologique] [bit] NULL,
	[activite_social] [bit] NULL,
	[activite_suivi_chronique] [bit] NULL,
	[type_consultation] [bit] NULL,
	[type_virtuel] [bit] NULL,
	[type_parametre] [bit] NULL,
	[profil_medical] [bit] NULL,
	[profil_paramedical] [bit] NULL,
	[profil_patient] [bit] NULL,
	[parametre1] [bigint] NULL,
	[parametre2] [bigint] NULL,
	[parametre3] [bigint] NULL,
	[parametre4] [bigint] NULL,
	[parametre5] [bigint] NULL,
	[user_modification] [bigint] NULL,
	[date_modification] [date] NULL,
 CONSTRAINT [PK_oa_patient_parametre_ldv] PRIMARY KEY CLUSTERED ([patient_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_parcours_consigne] ******/
CREATE TABLE [oasis].[oa_patient_parcours_consigne](
	[oa_parcours_consigne_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_parcours_id] [bigint] NOT NULL,
	[oa_parcours_consigne_patient_id] [bigint] NULL,
	[oa_parcours_consigne_drc_id] [bigint] NULL,
	[activite_type_episode] [nvarchar](50) NULL,
	[oa_parcours_consigne_commentaire] [nvarchar](max) NULL,
	[oa_parcours_consigne_ordre] [int] NULL,
	[oa_parcours_age_min] [int] NULL,
	[oa_parcours_age_max] [int] NULL,
	[oa_parcours_age_unite] [nvarchar](50) NULL,
	[oa_parcours_consigne_date_debut] [date] NULL,
	[oa_parcours_consigne_date_fin] [date] NULL,
	[oa_parcours_consigne_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_patient_parcours_consigne] PRIMARY KEY CLUSTERED ([oa_parcours_consigne_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_parcours_histo] ******/
CREATE TABLE [oasis].[oa_patient_parcours_histo](
	[oa_parcours_histo_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_parcours_histo_date_historisation] [datetime] NULL,
	[oa_parcours_histo_user_historisation] [bigint] NULL,
	[oa_parcours_histo_etat] [int] NULL,
	[oa_parcours_id] [bigint] NULL,
	[oa_parcours_patient_id] [bigint] NULL,
	[oa_parcours_specialite] [bigint] NULL,
	[oa_parcours_categorie_id] [bigint] NULL,
	[oa_parcours_sous_categorie_id] [bigint] NULL,
	[oa_parcours_intervenant_oasis] [bit] NULL,
	[oa_parcours_ror_id] [bigint] NULL,
	[oa_parcours_commentaire] [nvarchar](max) NULL,
	[oa_parcours_base] [nvarchar](50) NULL,
	[oa_parcours_rythme] [int] NULL,
	[oa_parcours_cacher] [bit] NULL,
	[oa_parcours_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_patient_parcours_histo] PRIMARY KEY CLUSTERED ([oa_parcours_histo_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_pps] ******/
CREATE TABLE [oasis].[oa_patient_pps](
	[oa_pps_id] [bigint] IDENTITY(7,1) NOT NULL,
	[oa_pps_patient_id] [bigint] NOT NULL,
	[oa_pps_categorie] [bigint] NOT NULL,
	[oa_pps_sous_categorie] [bigint] NOT NULL,
	[oa_pps_priorite] [int] NULL,
	[oa_pps_drc_id] [bigint] NULL,
	[oa_pps_affichage_synthese] [bit] NULL,
	[oa_pps_commentaire] [nvarchar](max) NULL,
	[oa_pps_date_debut] [date] NULL,
	[oa_pps_date_fin] [date] NULL,
	[oa_pps_arret] [bit] NULL,
	[oa_pps_commentaire_arret] [nvarchar](max) NULL,
	[oa_pps_date_creation] [date] NULL,
	[oa_pps_utilisateur_creation] [bigint] NULL,
	[oa_pps_date_modification] [date] NULL,
	[oa_pps_utilisateur_modification] [bigint] NULL,
	[oa_pps_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_pps_oa_pps_id] PRIMARY KEY CLUSTERED ([oa_pps_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_patient_pps_histo] ******/
CREATE TABLE [oasis].[oa_patient_pps_histo](
	[oa_pps_histo_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_pps_histo_date_historisation] [datetime2](0) NULL,
	[oa_pps_histo_utilisateur_historisation] [bigint] NULL,
	[oa_pps_histo_etat_historisation] [int] NULL,
	[oa_pps_id] [bigint] NULL,
	[oa_pps_patient_id] [bigint] NULL,
	[oa_pps_categorie] [bigint] NULL,
	[oa_pps_sous_categorie] [bigint] NULL,
	[oa_pps_priorite] [int] NULL,
	[oa_pps_drc_id] [bigint] NULL,
	[oa_pps_affichage_synthese] [bit] NULL,
	[oa_pps_commentaire] [nvarchar](max) NULL,
	[oa_pps_date_debut] [date] NULL,
	[oa_pps_date_fin] [date] NULL,
	[oa_pps_arret] [bit] NULL,
	[oa_pps_commentaire_arret] [nvarchar](max) NULL,
	[oa_pps_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_pps_histo_oa_pps_histo_id] PRIMARY KEY CLUSTERED ([oa_pps_histo_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_activite_acte] ******/
CREATE TABLE [oasis].[oa_r_activite_acte](
	[oa_activite_id] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_activite_nature] [nvarchar](50) NULL,
	[oa_activite_profil] [nvarchar](50) NULL,
	[oa_activite_groupe_acte] [nvarchar](50) NULL,
 CONSTRAINT [PK_oa_r_activite_acte] PRIMARY KEY CLUSTERED ([oa_activite_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_activite_episode] ******/
CREATE TABLE [oasis].[oa_r_activite_episode](
	[oa_activite_type] [nvarchar](50) NOT NULL,
	[oa_activite_nature] [nvarchar](50) NULL,
	[oa_activite_description] [nvarchar](100) NULL,
	[oa_activite_genre] [nvarchar](5) NULL,
	[oa_activite_enfant] [bit] NULL,
	[oa_activite_ordre] [int] NULL,
	[oa_activite_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_r_activite_episode] PRIMARY KEY CLUSTERED ([oa_activite_type] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_activite_episode_parametre] ******/
CREATE TABLE [oasis].[oa_r_activite_episode_parametre](
	[id] [bigint] NULL,
	[oa_activite_type] [nvarchar](50) NULL,
	[parametre_id] [bigint] NULL
)
GO
/****** Object:  Table [oasis].[oa_r_activite_nature] ******/
CREATE TABLE [oasis].[oa_r_activite_nature](
	[oa_nature_activite_code] [nchar](10) NOT NULL,
	[oa_anture_activite_description] [nchar](50) NULL,
 CONSTRAINT [PK_oa_r_nature_activite] PRIMARY KEY CLUSTERED ([oa_nature_activite_code] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_autosuivi] ******/
CREATE TABLE [oasis].[oa_r_autosuivi](
	[patient_id] [bigint] NOT NULL,
	[parametre_id] [bigint] NOT NULL,
UNIQUE NONCLUSTERED ([patient_id] ASC, [parametre_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_file_extension] ******/
CREATE TABLE [oasis].[oa_r_file_extension](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[ext] [varchar](max) NOT NULL,
	[description] [varchar](max) NOT NULL,
 CONSTRAINT [PK_oa_r_file_extension] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_fonction] ******/
CREATE TABLE [oasis].[oa_r_fonction](
	[oa_r_fonction_id] [bigint] IDENTITY(3,1) NOT NULL,
	[oa_r_fonction_designation] [nvarchar](max) NULL,
	[oa_r_fonction_libelle] [nvarchar](max) NULL,
	[oa_r_fonction_type] [nvarchar](50) NULL,
	[oa_r_fonction_ror_id] [bigint] NULL,
	[oa_r_fonction_inactif] [bit] NULL,
	[oa_r_fonction_code_nos_g15_profession] [int] NULL,
 CONSTRAINT [PK_oa_r_fonction_oa_r_fonction_id] PRIMARY KEY CLUSTERED ([oa_r_fonction_id] ASC),
 CONSTRAINT [oa_r_fonction$oa_r_fonction_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_r_fonction_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_genre] ******/
CREATE TABLE [oasis].[oa_r_genre](
	[oa_r_genre_code] [char](1) NOT NULL,
	[oa_r_genre_description] [nvarchar](max) NULL,
	[oa_r_genre_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_r_genre_oa_r_genre_code] PRIMARY KEY CLUSTERED ([oa_r_genre_code] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_mail_parameter] ******/
CREATE TABLE [oasis].[oa_r_mail_parameter](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[siege_id] [bigint] NULL,
	[type_mail_param] [varchar](max) NOT NULL,
	[smtp_params] [nvarchar](max) NOT NULL,
	[objet] [nvarchar](max) NULL,
	[body] [nvarchar](max) NULL,
	[is_body_html] [bit] NOT NULL,
 CONSTRAINT [PK_oasis.oa_r_mail_parameter] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_medicament_compo] ******/
CREATE TABLE [oasis].[oa_r_medicament_compo](
	[oa_r_medicament_compo_cis] [bigint] NULL,
	[oa_r_medicament_compo_designation] [nvarchar](max) NULL,
	[oa_r_medicament_compo_substance_code] [bigint] NULL,
	[oa_r_medicament_compo_denomination] [nvarchar](max) NULL,
	[oa_r_medicament_compo_dosage] [nvarchar](max) NULL,
	[oa_r_medicament_compo_reference_dosage] [nvarchar](max) NULL,
	[oa_r_medicament_compo_nature] [nchar](2) NULL,
	[oa_r_medicament_compo_numero_liaison] [bigint] NULL
)
GO
/****** Object:  Table [oasis].[oa_r_medicament_presentation] ******/
CREATE TABLE [oasis].[oa_r_medicament_presentation](
	[oa_r_medicament_presentation_cis] [bigint] NULL,
	[oa_r_medicament_presentation_cip7] [bigint] NOT NULL,
	[oa_r_medicament_presentation_presentation] [nvarchar](max) NULL,
	[oa_r_medicament_presentation_statut] [nvarchar](max) NULL,
	[oa_r_medicament_presentation_etat_commercialisation] [nvarchar](max) NULL,
	[oa_r_medicament_presentation_date_declaration] [nvarchar](max) NULL,
	[oa_r_medicament_presentation_cip13] [bigint] NULL,
	[oa_r_medicament_presentation_agrement] [nvarchar](max) NULL,
 CONSTRAINT [PK_oa_r_medicament_presentation_oa_r_medicament_presentation_cip7] PRIMARY KEY CLUSTERED ([oa_r_medicament_presentation_cip7] ASC),
 CONSTRAINT [oa_r_medicament_presentation$oa_r_medicament_presentation_cip7_UNIQUE] UNIQUE NONCLUSTERED ([oa_r_medicament_presentation_cip7] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_parametre] ******/
CREATE TABLE [oasis].[oa_r_parametre](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[description] [nvarchar](max) NULL,
	[description_patient] [varchar](max) NULL,
	[entier] [int] NULL,
	[decimal] [int] NULL,
	[unite] [nvarchar](20) NULL,
	[valeur_min] [numeric](6, 3) NULL,
	[valeur_max] [numeric](6, 3) NULL,
	[ordre] [int] NULL,
	[inactif] [bit] NULL,
	[is_composite_fusion_document] [bit] NULL,
	[exclusion_auto_suivi] [bit] NULL,
	[aide_associee] [varchar](max) NULL,
	[wiki] [varchar](max) NULL,
 CONSTRAINT [PK_oa_r_parametre] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_parametre_drc_type_epsiode] ******/
CREATE TABLE [oasis].[oa_r_parametre_drc_type_epsiode](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[activite_episode] [nvarchar](20) NULL,
	[drc_id] [bigint] NULL,
	[inactif] [bit] NULL,
 CONSTRAINT [PK_oa_r_parametre_groupe] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_pps_categorie] ******/
CREATE TABLE [oasis].[oa_r_pps_categorie](
	[oa_r_pps_categorie_id] [bigint] IDENTITY(4,1) NOT NULL,
	[oa_r_pps_categorie_type] [nvarchar](45) NULL,
	[oa_r_pps_categorie_invalide] [bit] NULL,
 CONSTRAINT [PK_oa_r_pps_categorie_oa_r_pps_categorie_id] PRIMARY KEY CLUSTERED ([oa_r_pps_categorie_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_pps_sous_categorie] ******/
CREATE TABLE [oasis].[oa_r_pps_sous_categorie](
	[oa_r_pps_sous_categorie_id] [bigint] IDENTITY(13,1) NOT NULL,
	[oa_r_pps_categorie_id] [bigint] NULL,
	[oa_r_pps_sous_categorie_type] [nvarchar](45) NULL,
	[oa_r_pps_sous_categorie_ordre_affichage] [int] NULL,
	[oa_r_pps_sous_categorie_occurrence_max] [int] NULL,
	[oa_r_pps_sous_categorie_invalide] [bit] NULL,
 CONSTRAINT [PK_oa_r_pps_sous_categorie_oa_r_pps_sous_categorie_id] PRIMARY KEY CLUSTERED ([oa_r_pps_sous_categorie_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_profil] ******/
CREATE TABLE [oasis].[oa_r_profil](
	[oa_r_profil_id] [nvarchar](50) NOT NULL,
	[oa_r_profil_designation] [nvarchar](45) NULL,
	[oa_r_profil_type] [nvarchar](50) NULL,
	[oa_r_profil_fonction_id_defaut] [bigint] NULL,
	[oa_r_profil_niveau_acces] [int] NULL,
	[oa_r_profil_inactif] [bit] NULL,
	[oa_r_profil_code_nos_g15_profession] [int] NULL,
 CONSTRAINT [PK_oa_r_profil_oa_r_profil_id] PRIMARY KEY CLUSTERED ([oa_r_profil_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_sous_episode_sous_sous_type] ******/
CREATE TABLE [oasis].[oa_r_sous_episode_sous_sous_type](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[id_sous_episode_sous_type] [bigint] NOT NULL,
	[horodate_creation] [datetime] NOT NULL,
	[libelle] [nvarchar](128) NOT NULL,
	[commentaire] [varchar](255) NULL,
 CONSTRAINT [PK_oasis.oa_sous_episode_sous_sous_type] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_sous_episode_sous_type] ******/
CREATE TABLE [oasis].[oa_r_sous_episode_sous_type](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[id_sous_episode_type] [bigint] NOT NULL,
	[horodate_creation] [datetime] NOT NULL,
	[libelle] [nvarchar](128) NOT NULL,
	[redaction_profil_types] [nvarchar](max) NOT NULL,
	[validation_profil_types] [nvarchar](max) NOT NULL,
	[is_ald_possible] [bit] NOT NULL,
	[is_reponse_requise] [bit] NULL,
	[delai_reponse] [int] NULL,
	[commentaire] [varchar](255) NULL,
 CONSTRAINT [PK_oasis.oa_sous_episode_sous_type] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_r_sous_episode_type] ******/
CREATE TABLE [oasis].[oa_r_sous_episode_type](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[categorie] [nvarchar](50) NOT NULL,
	[horodate_creation] [datetime] NOT NULL,
	[libelle] [nvarchar](128) NOT NULL,
	[is_with_destinataire] [bit] NULL,
 CONSTRAINT [PK_oasis.oa_sous_episode_type] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_relation_calendrier_valence_date] ******/
CREATE TABLE [oasis].[oa_relation_calendrier_valence_date](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[date] [bigint] NOT NULL,
	[valence] [bigint] NOT NULL,
	[actif] [bit] NOT NULL,
	[ordre] [int] NOT NULL,
 CONSTRAINT [PK_oa_relation_calendrier_valence_date] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_relation_chaine_episode] ******/
CREATE TABLE [oasis].[oa_relation_chaine_episode](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[episode_id] [bigint] NOT NULL,
	[chaine_id] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_relation_chaine_episode] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_relation_vaccin_valence] ******/
CREATE TABLE [oasis].[oa_relation_vaccin_valence](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[vaccin] [bigint] NOT NULL,
	[valence] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_relation_vaccin_valence] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_siege] ******/
CREATE TABLE [oasis].[oa_siege](
	[oa_siege_id] [bigint] NOT NULL,
	[oa_siege_description] [nvarchar](max) NULL,
	[oa_siege_adresse1] [nvarchar](max) NULL,
	[oa_siege_adresse2] [nvarchar](max) NULL,
	[oa_siege_ville] [nvarchar](max) NULL,
	[oa_siege_code_postal] [nchar](5) NULL,
	[oa_siege_statut] [char](1) NULL,
	[oa_siege_telephone] [varchar](max) NULL,
	[oa_siege_fax] [varchar](max) NULL,
	[oa_siege_mail] [varchar](max) NULL,
 CONSTRAINT [PK_oa_siege_oa_siege_id] PRIMARY KEY CLUSTERED ([oa_siege_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_sous_episode] ******/
CREATE TABLE [oasis].[oa_sous_episode](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[episode_id] [bigint] NOT NULL,
	[id_sous_episode_type] [bigint] NOT NULL,
	[id_sous_episode_sous_type] [bigint] NOT NULL,
	[create_user_id] [bigint] NOT NULL,
	[horodate_creation] [datetime] NOT NULL,
	[last_update_user_id] [bigint] NULL,
	[horodate_last_update] [datetime] NULL,
	[validate_user_id] [bigint] NULL,
	[horodate_validate] [datetime] NULL,
	[signature] [varchar](max) NULL,
	[commentaire] [nvarchar](max) NULL,
	[is_ald] [bit] NOT NULL,
	[is_reponse] [bit] NULL,
	[delai_since_validation] [int] NULL,
	[is_reponse_recue] [bit] NULL,
	[horodate_last_recu] [datetime] NULL,
	[id_intervenant] [bigint] NULL,
	[is_inactif] [bit] NOT NULL,
	[reference] [varchar](max) NULL,
 CONSTRAINT [PK_oasis.oa_sous_episode] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_sous_episode_detail] ******/
CREATE TABLE [oasis].[oa_sous_episode_detail](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[id_sous_episode] [bigint] NOT NULL,
	[id_sous_episode_sous_sous_type] [bigint] NOT NULL,
	[is_ald] [bit] NOT NULL,
 CONSTRAINT [PK_oasis.oa_sous_episode_detail] PRIMARY KEY CLUSTERED ([id] ASC),
 CONSTRAINT [UC_oa_sous_episode_detail_oa_sous_episode_sous_sous_type] UNIQUE NONCLUSTERED ([id_sous_episode] ASC, [id_sous_episode_sous_sous_type] ASC)
)
GO
/****** Object:  Table [oasis].[oa_sous_episode_reponse] ******/
CREATE TABLE [oasis].[oa_sous_episode_reponse](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[id_sous_episode] [bigint] NOT NULL,
	[create_user_id] [bigint] NOT NULL,
	[horodate_creation] [datetime] NOT NULL,
	[nom_fichier] [nvarchar](256) NOT NULL,
	[commentaire] [nvarchar](max) NULL,
	[validate_state] [nvarchar](max) NULL,
	[validate_user_id] [bigint] NULL,
	[validate_date] [datetime] NULL,
	[episode_id] [bigint] NULL,
 CONSTRAINT [PK_oasis.oa_sous_episode_reponse] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_sous_episode_reponse_mail] ******/
CREATE TABLE [oasis].[oa_sous_episode_reponse_mail](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[horodate_creation] [datetime] NOT NULL,
	[status] [varchar](max) NOT NULL,
	[auteur] [varchar](max) NOT NULL,
	[patient_id] [bigint] NULL,
	[objet] [varchar](max) NULL,
	[corps] [varchar](max) NULL,
 CONSTRAINT [PK_oa_sous_episode_reponse_mail_1] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_sous_episode_reponse_mail_attachment] ******/
CREATE TABLE [oasis].[oa_sous_episode_reponse_mail_attachment](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[mailId] [bigint] NOT NULL,
	[filename] [varchar](max) NOT NULL,
	[part] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_sous_episode_reponse_mail_attachment] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_structure] ******/
CREATE TABLE [oasis].[oa_structure](
	[oa_structure_id] [bigint] NOT NULL,
	[oa_structure_raison_sociale] [nvarchar](max) NULL,
	[oa_structure_enseigne] [nvarchar](max) NULL,
	[oa_structure_finess] [bigint] NULL,
	[oa_structure_rpps] [bigint] NULL,
	[oa_structure_adeli] [bigint] NULL,
	[oa_structure_adresse1] [nvarchar](max) NULL,
	[oa_structure_adresse2] [nvarchar](max) NULL,
	[oa_structure_code_postal] [nchar](5) NULL,
	[oa_structure_ville] [nvarchar](max) NULL,
 CONSTRAINT [PK_oa_structure] PRIMARY KEY CLUSTERED ([oa_structure_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_territoire] ******/
CREATE TABLE [oasis].[oa_territoire](
	[oa_territoire_id] [bigint] NOT NULL,
	[oa_territoire_description] [nvarchar](max) NULL,
	[oa_territoire_siege_id] [bigint] NULL,
	[oa_territoire_inactif] [bit] NULL,
 CONSTRAINT [PK_oa_territoire_oa_territoire_id] PRIMARY KEY CLUSTERED ([oa_territoire_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_traitement] ******/
CREATE TABLE [oasis].[oa_traitement](
	[oa_traitement_id] [bigint] IDENTITY(71,1) NOT NULL,
	[oa_traitement_patient_id] [bigint] NULL,
	[oa_traitement_medicament_cis] [bigint] NULL,
	[oa_traitement_medicament_monographie] [smallint] NULL,
	[oa_traitement_medicament_dci] [nvarchar](max) NULL,
	[oa_traitement_denomination_longue] [nvarchar](max) NULL,
	[oa_traitement_classe_atc] [nvarchar](max) NULL,
	[oa_traitement_identifiant_creation] [bigint] NULL,
	[oa_traitement_date_creation] [date] NULL,
	[oa_traitement_identifiant_modification] [bigint] NULL,
	[oa_traitement_date_modification] [date] NULL,
	[oa_traitement_date_debut] [date] NULL,
	[oa_traitement_date_fin] [date] NULL,
	[oa_traitement_ordre_affichage] [int] NULL,
	[oa_traitement_posologie_base] [nchar](1) NULL,
	[oa_traitement_posologie_rythme] [int] NULL,
	[oa_traitement_posologie_matin] [int] NULL,
	[oa_traitement_posologie_midi] [int] NULL,
	[oa_traitement_posologie_apres_midi] [int] NULL,
	[oa_traitement_posologie_soir] [int] NULL,
	[oa_traitement_fraction_matin] [nvarchar](10) NULL,
	[oa_traitement_fraction_midi] [nvarchar](10) NULL,
	[oa_traitement_fraction_apres_midi] [nvarchar](10) NULL,
	[oa_traitement_fraction_soir] [nvarchar](10) NULL,
	[oa_traitement_posologie_commentaire] [nvarchar](max) NULL,
	[oa_traitement_fenetre] [bit] NULL,
	[oa_traitement_fenetre_date_debut] [date] NULL,
	[oa_traitement_fenetre_date_fin] [date] NULL,
	[oa_traitement_fenetre_commentaire] [nvarchar](max) NULL,
	[oa_traitement_objectif_id] [int] NULL,
	[oa_traitement_objectif_unite_id] [int] NULL,
	[oa_traitement_objectif_borne_haute_normale] [int] NULL,
	[oa_traitement_objectif_borne_haute_critique] [int] NULL,
	[oa_traitement_objectif_borne_basse_normale] [int] NULL,
	[oa_traitement_objectif_borne_basse_critique] [int] NULL,
	[oa_traitement_observance] [int] NULL,
	[oa_traitement_commentaire] [nvarchar](max) NULL,
	[oa_traitement_arret] [nchar](1) NULL,
	[oa_traitement_arret_commentaire] [nvarchar](max) NULL,
	[oa_traitement_declaratif_hors_traitement] [bit] NULL,
	[oa_traitement_allergie] [bit] NULL,
	[oa_traitement_contre_indication] [bit] NULL,
	[oa_traitement_annulation] [nchar](1) NULL,
	[oa_traitement_annulation_commentaire] [nvarchar](max) NULL,
 CONSTRAINT [PK_oa_traitement_oa_traitement_id] PRIMARY KEY CLUSTERED ([oa_traitement_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_traitement_fenetre_historique] ******/
CREATE TABLE [oasis].[oa_traitement_fenetre_historique](
	[oa_traitement_fenetre_historique_chrono] [bigint] IDENTITY(1,1) NOT NULL,
	[oa_traitement_fenetre_historique_id] [bigint] NULL,
	[oa_traitement_fenetre_historique_date_debut] [date] NULL,
	[oa_traitement_fenetre_historique_date_fin] [date] NULL,
	[oa_traitement_fenetre_historique_date_creation] [date] NULL,
	[oa_traitement_fenetre_historique_utilisateur_id_creation] [bigint] NULL,
	[oa_traitement_fenetre_historique_date_arret] [date] NULL,
	[oa_traitement_fenetre_historique_utilisateur_id_arret] [bigint] NULL,
 CONSTRAINT [PK_oa_traitement_fenetre_historique_oa_traitement_fenetre_historique_chrono] PRIMARY KEY CLUSTERED ([oa_traitement_fenetre_historique_chrono] ASC)
)
GO
/****** Object:  Table [oasis].[oa_traitement_histo] ******/
CREATE TABLE [oasis].[oa_traitement_histo](
	[oa_traitement_histo_id] [bigint] IDENTITY(70,1) NOT NULL,
	[oa_traitement_histo_date_historisation] [datetime2](0) NULL,
	[oa_traitement_histo_utilisateur_historisation] [bigint] NULL,
	[oa_traitement_histo_etat_historisation] [int] NULL,
	[oa_traitement_patient_id] [bigint] NULL,
	[oa_traitement_id] [bigint] NULL,
	[oa_traitement_medicament_cis] [bigint] NULL,
	[oa_traitement_medicament_dci] [nvarchar](max) NULL,
	[oa_traitement_date_debut] [date] NULL,
	[oa_traitement_date_fin] [date] NULL,
	[oa_traitement_ordre_affichage] [int] NULL,
	[oa_traitement_posologie_base] [nchar](1) NULL,
	[oa_traitement_posologie_rythme] [int] NULL,
	[oa_traitement_posologie_matin] [int] NULL,
	[oa_traitement_posologie_midi] [int] NULL,
	[oa_traitement_posologie_apres_midi] [int] NULL,
	[oa_traitement_posologie_soir] [int] NULL,
	[oa_traitement_fraction_matin] [nvarchar](10) NULL,
	[oa_traitement_fraction_midi] [nvarchar](10) NULL,
	[oa_traitement_fraction_apres_midi] [nvarchar](10) NULL,
	[oa_traitement_fraction_soir] [nvarchar](10) NULL,
	[oa_traitement_posologie_commentaire] [nvarchar](max) NULL,
	[oa_traitement_fenetre] [bit] NULL,
	[oa_traitement_fenetre_date_debut] [date] NULL,
	[oa_traitement_fenetre_date_fin] [date] NULL,
	[oa_traitement_fenetre_commentaire] [nvarchar](max) NULL,
	[oa_traitement_observance] [int] NULL,
	[oa_traitement_commentaire] [nvarchar](max) NULL,
	[oa_traitement_arret] [nchar](1) NULL,
	[oa_traitement_arret_commentaire] [nvarchar](max) NULL,
	[oa_traitement_declaratif_hors_traitement] [bit] NULL,
	[oa_traitement_allergie] [bit] NULL,
	[oa_traitement_contre_indication] [bit] NULL,
	[oa_traitement_annulation] [nchar](1) NULL,
	[oa_traitement_annulation_commentaire] [nvarchar](max) NULL,
 CONSTRAINT [PK_oa_traitement_histo_oa_traitement_histo_id] PRIMARY KEY CLUSTERED ([oa_traitement_histo_id] ASC),
 CONSTRAINT [oa_traitement_histo$oa_traitement_histo_id_UNIQUE] UNIQUE NONCLUSTERED ([oa_traitement_histo_id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_vaccin] ******/
CREATE TABLE [oasis].[oa_vaccin](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[code_atc] [varchar](max) NOT NULL,
	[dci] [varchar](max) NOT NULL,
	[dci_longue] [varchar](max) NOT NULL,
	[date_import] [datetime] NOT NULL,
	[utilisateur_import] [bigint] NOT NULL,
	[code] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_vaccin] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_vaccin_cgv_date] ******/
CREATE TABLE [oasis].[oa_vaccin_cgv_date](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[days] [bigint] NOT NULL,
	[patient] [bigint] NOT NULL,
	[operated_by] [bigint] NULL,
	[operated_date] [date] NULL,
	[signed_by] [bigint] NULL,
	[signed_date] [date] NULL,
 CONSTRAINT [PK_oa_cgv_date] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_vaccin_cgv_relation_valence_date] ******/
CREATE TABLE [oasis].[oa_vaccin_cgv_relation_valence_date](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[valence] [bigint] NOT NULL,
	[date] [bigint] NOT NULL,
	[patient] [bigint] NOT NULL,
	[status] [tinyint] NOT NULL,
 CONSTRAINT [PK_oa_cgv_relation_valence_date] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_vaccin_cgv_valence] ******/
CREATE TABLE [oasis].[oa_vaccin_cgv_valence](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[ordre] [int] NOT NULL,
	[patient] [bigint] NOT NULL,
	[valence] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_vaccin_cgv_valence] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_vaccin_program_admin] ******/
CREATE TABLE [oasis].[oa_vaccin_program_admin](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[vaccin_program_relation] [bigint] NOT NULL,
	[lot] [varchar](max) NOT NULL,
	[expiration] [date] NOT NULL,
	[comment] [varchar](max) NOT NULL,
 CONSTRAINT [PK_oa_vaccin_program_admin] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_vaccin_program_relation] ******/
CREATE TABLE [oasis].[oa_vaccin_program_relation](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[date] [bigint] NOT NULL,
	[patient] [bigint] NOT NULL,
	[vaccin] [bigint] NOT NULL,
	[realisation_date] [date] NULL,
	[realisation_operator] [bigint] NULL,
	[realisation_operator_text] [varchar](max) NULL,
	[realisation_operator_ror] [bigint] NULL,
	[relation_vaccin_valence] [bigint] NOT NULL,
 CONSTRAINT [PK_oa_vaccin_program] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[oa_valence] ******/
CREATE TABLE [oasis].[oa_valence](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[code] [nvarchar](max) NOT NULL,
	[description] [nvarchar](max) NOT NULL,
	[precaution] [nvarchar](max) NOT NULL,
	[date_creation] [datetime] NOT NULL,
	[date_modification] [datetime] NOT NULL,
	[utilisateur_creation] [bigint] NOT NULL,
	[utilisateur_modification] [bigint] NOT NULL,
	[actif] [bit] NOT NULL,
	[visible] [bit] NOT NULL,
	[ordre] [int] NOT NULL,
 CONSTRAINT [PK_oa_valence] PRIMARY KEY CLUSTERED ([id] ASC)
)
GO
/****** Object:  Table [oasis].[send_mail_trigger] ******/
CREATE TABLE [oasis].[send_mail_trigger](
	[sendMailKey] [bigint] IDENTITY(1,1) NOT NULL,
	[sendMailTo] [varchar](max) NULL,
	[sendMailCc] [varchar](max) NULL,
	[sendMailBcc] [varchar](max) NULL,
	[sendMailFrom] [varchar](max) NULL,
	[sendMailSender] [varchar](max) NULL,
	[sendMailSubject] [varchar](max) NULL,
	[sendMailMessage] [varchar](max) NULL,
	[sendMailPath] [varchar](max) NULL,
	[date_creation] [datetime] NULL,
	[user_creation] [bigint] NULL,
	[sendMailSent] [char](1) NULL,
 CONSTRAINT [PK_send_mail_trigger] PRIMARY KEY CLUSTERED ([sendMailKey] ASC)
)
GO
-- Default values. In production most columns carry a named DEFAULT (NULL)
-- constraint inherited from the MySQL migration (SSMA); they change nothing
-- (a nullable column already defaults to NULL) and are not reproduced here.
-- Only the defaults with a real value are kept.
ALTER TABLE [oasis].[oa_internaute] ADD  CONSTRAINT [DF_oa_internaute_tentatives]  DEFAULT ((0)) FOR [tentatives]
GO
ALTER TABLE [oasis].[oa_r_mail_parameter] ADD  DEFAULT ('0') FOR [is_body_html]
GO
ALTER TABLE [oasis].[oa_r_sous_episode_sous_sous_type] ADD  CONSTRAINT [DF_oa_r_sous_episode_sous_sous_type_horodate_creation]  DEFAULT (getdate()) FOR [horodate_creation]
GO
ALTER TABLE [oasis].[oa_r_sous_episode_sous_type] ADD  CONSTRAINT [DF_oa_r_sous_episode_sous_type_horodate_creation]  DEFAULT (getdate()) FOR [horodate_creation]
GO
ALTER TABLE [oasis].[oa_r_sous_episode_sous_type] ADD  CONSTRAINT [DF_oa_r_sous_episode_sous_type_redaction_profil_types]  DEFAULT ('MEDICAL, PARAMEDICAL') FOR [redaction_profil_types]
GO
ALTER TABLE [oasis].[oa_r_sous_episode_sous_type] ADD  CONSTRAINT [DF_oa_r_sous_episode_sous_type_validation_profil_types]  DEFAULT ('MEDICAL') FOR [validation_profil_types]
GO
ALTER TABLE [oasis].[oa_r_sous_episode_sous_type] ADD  CONSTRAINT [DF__oa_r_sous__is_al__29971E47]  DEFAULT ((1)) FOR [is_ald_possible]
GO
ALTER TABLE [oasis].[oa_r_sous_episode_type] ADD  DEFAULT (getdate()) FOR [horodate_creation]
GO
ALTER TABLE [oasis].[oa_sous_episode] ADD  CONSTRAINT [DF_oa_sous_episode_horodate_creation]  DEFAULT (getdate()) FOR [horodate_creation]
GO
ALTER TABLE [oasis].[oa_sous_episode] ADD  CONSTRAINT [DF__oa_sous_e__is_al__23DE44F1]  DEFAULT ((0)) FOR [is_ald]
GO
ALTER TABLE [oasis].[oa_sous_episode] ADD  CONSTRAINT [DF_oa_sous_episode_is_reponse]  DEFAULT ((0)) FOR [is_reponse]
GO
ALTER TABLE [oasis].[oa_sous_episode] ADD  CONSTRAINT [DF_oa_sous_episode_is_recu_reponse]  DEFAULT ((0)) FOR [is_reponse_recue]
GO
ALTER TABLE [oasis].[oa_sous_episode] ADD  CONSTRAINT [DF__oa_sous_e__is_in__47E69B3D]  DEFAULT ((0)) FOR [is_inactif]
GO
ALTER TABLE [oasis].[oa_sous_episode_reponse] ADD  CONSTRAINT [DF_oa_sous_episode_reponse_horodate_creation]  DEFAULT (getdate()) FOR [horodate_creation]
GO
ALTER TABLE [oasis].[oa_tache] ADD  CONSTRAINT [DF__oa_tache__priori__060EB63F]  DEFAULT ((10)) FOR [priorite]
GO
ALTER TABLE [oasis].[oa_tache] ADD  CONSTRAINT [DF__oa_tache__ordre___0702DA78]  DEFAULT ((50)) FOR [ordre_affichage]
GO
ALTER TABLE [oasis].[oa_tache] ADD  CONSTRAINT [DF__oa_tache__horoda__07F6FEB1]  DEFAULT (getdate()) FOR [horodate_creation]
GO
ALTER TABLE [oasis].[oa_utilisateur] ADD  DEFAULT ((0)) FOR [oa_utilisateur_password_is_unique_usage]
GO
ALTER TABLE [oasis].[oa_utilisateur] ADD  CONSTRAINT [DF_oa_utilisateur_tentatives]  DEFAULT ((0)) FOR [oa_utilisateur_tentatives]
GO
ALTER TABLE [oasis].[oa_asso_profil_fonction]  WITH CHECK ADD  CONSTRAINT [FK_oa_asso_profil_fonction_oa_r_fonction] FOREIGN KEY([profil_fonction_id_fonction])
REFERENCES [oasis].[oa_r_fonction] ([oa_r_fonction_id])
GO
ALTER TABLE [oasis].[oa_asso_profil_fonction]  WITH CHECK ADD  CONSTRAINT [FK_oa_asso_profil_fonction_oa_r_profil] FOREIGN KEY([profil_fonction_id_profil])
REFERENCES [oasis].[oa_r_profil] ([oa_r_profil_id])
GO
ALTER TABLE [oasis].[oa_chaine_episode]  WITH CHECK ADD  CONSTRAINT [FK_oa_chaine_episode_oa_antecedent] FOREIGN KEY([antecedent_id])
REFERENCES [oasis].[oa_antecedent] ([oa_antecedent_id])
GO
ALTER TABLE [oasis].[oa_chaine_episode]  WITH CHECK ADD  CONSTRAINT [FK_oa_chaine_episode_oa_chaine_episode] FOREIGN KEY([chaine_id])
REFERENCES [oasis].[oa_antecedent] ([oa_antecedent_id])
GO
ALTER TABLE [oasis].[oa_r_autosuivi]  WITH CHECK ADD FOREIGN KEY([parametre_id])
REFERENCES [oasis].[oa_r_parametre] ([id])
GO
ALTER TABLE [oasis].[oa_r_autosuivi]  WITH CHECK ADD FOREIGN KEY([patient_id])
REFERENCES [oasis].[oa_patient] ([oa_patient_id])
GO
ALTER TABLE [oasis].[oa_relation_chaine_episode]  WITH CHECK ADD  CONSTRAINT [FK_oa_relation_chaine_episode_oa_chaine_episode] FOREIGN KEY([chaine_id])
REFERENCES [oasis].[oa_antecedent] ([oa_antecedent_id])
GO
ALTER TABLE [oasis].[oa_relation_chaine_episode]  WITH CHECK ADD  CONSTRAINT [FK_oa_relation_chaine_episode_oa_episode] FOREIGN KEY([episode_id])
REFERENCES [oasis].[oa_episode] ([episode_id])
GO
ALTER TABLE [oasis].[oa_sous_episode_detail]  WITH CHECK ADD  CONSTRAINT [FK_oa_sous_episode_detail_oa_sous_episode] FOREIGN KEY([id_sous_episode])
REFERENCES [oasis].[oa_sous_episode] ([id])
GO
ALTER TABLE [oasis].[oa_sous_episode_detail]  WITH CHECK ADD  CONSTRAINT [FK_oa_sous_episode_detail_oa_sous_episode_sous_sous_type] FOREIGN KEY([id_sous_episode_sous_sous_type])
REFERENCES [oasis].[oa_r_sous_episode_sous_sous_type] ([id])
GO
ALTER TABLE [oasis].[oa_sous_episode_reponse]  WITH CHECK ADD  CONSTRAINT [FK_oa_sous_episode_reponse_oa_sous_episode] FOREIGN KEY([id_sous_episode])
REFERENCES [oasis].[oa_sous_episode] ([id])
GO
ALTER TABLE [oasis].[oa_vaccin_cgv_relation_valence_date]  WITH CHECK ADD  CONSTRAINT [FK_oa_cgv_relation_valence_date_oa_cgv_date] FOREIGN KEY([date])
REFERENCES [oasis].[oa_vaccin_cgv_date] ([id])
GO
ALTER TABLE [oasis].[oa_vaccin_cgv_relation_valence_date]  WITH CHECK ADD  CONSTRAINT [FK_oa_vaccin_cgv_relation_valence_date_oa_vaccin_cgv_valence] FOREIGN KEY([valence])
REFERENCES [oasis].[oa_valence] ([id])
GO
ALTER TABLE [oasis].[oa_vaccin_program_admin]  WITH CHECK ADD  CONSTRAINT [FK_oa_vaccin_program_admin_oa_vaccin_program_relation] FOREIGN KEY([vaccin_program_relation])
REFERENCES [oasis].[oa_vaccin_program_relation] ([id])
GO
ALTER TABLE [oasis].[oa_vaccin_program_relation]  WITH CHECK ADD  CONSTRAINT [FK_oa_vaccin_program_oa_patient] FOREIGN KEY([patient])
REFERENCES [oasis].[oa_patient] ([oa_patient_id])
GO
ALTER TABLE [oasis].[oa_vaccin_program_relation]  WITH CHECK ADD  CONSTRAINT [FK_oa_vaccin_program_oa_vaccin_cgv_date] FOREIGN KEY([date])
REFERENCES [oasis].[oa_vaccin_cgv_date] ([id])
GO
ALTER TABLE [oasis].[oa_valence]  WITH CHECK ADD  CONSTRAINT [FK_oa_valence_oa_utilisateur_creation] FOREIGN KEY([utilisateur_creation])
REFERENCES [oasis].[oa_utilisateur] ([oa_utilisateur_id])
GO
ALTER TABLE [oasis].[oa_valence]  WITH CHECK ADD  CONSTRAINT [FK_oa_valence_oa_utilisateur_modification] FOREIGN KEY([utilisateur_modification])
REFERENCES [oasis].[oa_utilisateur] ([oa_utilisateur_id])
GO
/****** Object:  StoredProcedure [oasis].[GET_PARAMETRE_FUSION_DOC] ******/
CREATE PROCEDURE [oasis].[GET_PARAMETRE_FUSION_DOC]
		@ID_PATIENT bigint,
		@ID_EPISODE bigint
	AS
	BEGIN

		SET NOCOUNT ON;

		SELECT  P.oa_patient_id, PA.description, CASE
							WHEN PA.id=1 THEN 'Patient_Poids'
							WHEN PA.id=5 THEN 'Patient_FC'
							WHEN PA.id=6 THEN 'Patient_PAS'
							WHEN PA.id=7 THEN 'Patient_PAD'
							WHEN PA.id=10 THEN 'Patient_SAT'
							WHEN PA.id=12 THEN 'Patient_Dextro'
						END AS field_fusion_name,
						PA.unite,
						COALESCE(PA.is_composite_fusion_document, 0) AS is_composite_fusion_document,
						COALESCE(EP1.valeur, (	SELECT TOP 1 EP2.valeur
												FROM oasis.oa_episode_parametre EP2
												WHERE EP2.parametre_id= PA.id
												AND EP2.patient_id = P.oa_patient_id
												AND EP2.valeur>0
												ORDER by episode_id DESC)
								) as valeur
		FROM oasis.oa_r_parametre PA
		INNER JOIN oasis.oa_patient P ON P.oa_patient_id = @ID_PATIENT
		LEFT JOIN oasis.oa_episode_parametre EP1 ON
				EP1.patient_id= @ID_PATIENT
                AND EP1.episode_id = @ID_EPISODE
				AND EP1.parametre_id=PA.id
				AND EP1.valeur>0
				AND COALESCE(EP1.inactif,0) = 0
		WHERE PA.id in (1,5,6,7,10,12)   /* POIDS, FC , PAS, PAD, SAT , DEXTRO */
	end
GO
/****** Object:  StoredProcedure [oasis].[INIT_ANNUAIRE_BAL] ******/
-- Empties the ANS mailbox directory before a reload.
CREATE PROCEDURE [oasis].[INIT_ANNUAIRE_BAL]
AS
BEGIN
	SET NOCOUNT ON;
	TRUNCATE table oasis.ans_annuaire_professionnel_sante_bal
	DBCC CHECKIDENT ('oasis.ans_annuaire_professionnel_sante_bal', RESEED, 1)
END
GO
/****** Object:  StoredProcedure [oasis].[INIT_ANNUAIRE_RPPS] ******/
-- Empties the ANS practitioner directory before a reload.
CREATE PROCEDURE [oasis].[INIT_ANNUAIRE_RPPS]
AS
BEGIN
	SET NOCOUNT ON;
	TRUNCATE table oasis.ans_annuaire_professionnel_sante
	DBCC CHECKIDENT ('oasis.ans_annuaire_professionnel_sante', RESEED, 1)
END
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'rendez-vous : Programmé, Prévision, Réalisé' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_etat'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Identifiant du patient pour lequel ce rendez-vous a été créé (fait référence à la table patient)' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_patient_id'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Identifiant de l''épisode auquel est rattaché ce rendez-vous (fait référence à la table épisode)' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_episode_id'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Typologie de la tâche :
(Medical) :Médecin, spécialiste, etc.),
(Para-medical) : IDE, Kiné, etc.
(Administratif) : administratif
(Logistique) : logisticien (à venir en v2)
(Autre) (à déterminer)' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_type_intervention'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Spécialité de l''intervenant : IDE, Généraliste, Kiné, Cardiologue, Oncologue, etc. (fait référence à la table spécialité) et en fonction du type de l''intervention (Medical, Para-medical, etc.)' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_specialite_id'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Intervenant Oasis ou non-Oasis' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_intervenant_oasis'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Identifiant du soignant Oasis, ce champ n''est pas renseigné en cas d''intervenant extérieur à Oasis (fait référence à la table utilisateur)' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_fonction_id'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Nom de l''intervenant si ce n''est pas un intervenant Oasis' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_nom_intervenant'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Nom de la structure de l''intervenant si ce n''est pas un intervenant Oasis' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_nom_structure'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lieu : (Patient) : Site et unité sanitaire, (Unite) : Unité sanitaire, (Structure) : Nom et adresse de la structure' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_statut_localisation'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Identifiant du site du patient, si le rendez-vous est chez le patient (fait référence à la table site)' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_localisation_id'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lieu du rendez_vous si ce n''est pas chez le patient' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_agenda', @level2type=N'COLUMN',@level2name=N'oa_agenda_adresse1'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'V: Virtuel, C: Consultation' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_episode', @level2type=N'COLUMN',@level2name=N'Type'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Suivi pathologie chronique, pathlogie aigue, etc.' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_episode', @level2type=N'COLUMN',@level2name=N'type_activite'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Description de l''activité notamment dans le cas de PREVENTION_AUTRE qui doit être précisée' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_episode', @level2type=N'COLUMN',@level2name=N'description_activite'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Protocole, Rôle propre, Avis' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_episode_conclusion', @level2type=N'COLUMN',@level2name=N'mode_realisation_ide'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'M: Médicale, P: Paramédicale' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_episode_observation', @level2type=N'COLUMN',@level2name=N'type_observation'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'S: Spécifique, L: Libre' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_episode_observation', @level2type=N'COLUMN',@level2name=N'nature_observation'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Présentiel ou Télémédecine' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_episode_observation', @level2type=N'COLUMN',@level2name=N'Nature_presence'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Fait référence à la table oa_professionnel avec pour spécialité : pharmacie' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_patient', @level2type=N'COLUMN',@level2name=N'oa_patient_pharmacie_id'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'True : issu d''un traitement, False : saisie commentaire' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_patient_ordonnance_detail', @level2type=N'COLUMN',@level2name=N'oa_ordonnance_traitement'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'True: la ligne est désactivée' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_patient_ordonnance_detail', @level2type=N'COLUMN',@level2name=N'oa_traitement_inactif'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Fait référence à la table : oa_r_pps_sous_categorie (pour la catégorie 2 correspondant au Suivi)' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_patient_parcours', @level2type=N'COLUMN',@level2name=N'oa_parcours_sous_categorie_id'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'(Medical), (Paramedical), (Autre)' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_r_specialite', @level2type=N'COLUMN',@level2name=N'oa_r_specialite_nature'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Intervenant (Physique) ou Structure (Morale)' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_ror', @level2type=N'COLUMN',@level2name=N'oa_ror_type'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Numéro à 11 chiffres' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_ror', @level2type=N'COLUMN',@level2name=N'oa_ror_rpps'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Numéro à 9 chiffres' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_ror', @level2type=N'COLUMN',@level2name=N'oa_ror_finess'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Numéro à 9 chiffres' , @level0type=N'SCHEMA',@level0name=N'oasis', @level1type=N'TABLE',@level1name=N'oa_ror', @level2type=N'COLUMN',@level2name=N'oa_ror_adeli'
GO
