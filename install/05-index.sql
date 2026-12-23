-- 05 : index des colonnes de recherche.
--
-- 01-schema.sql ne porte que les clés primaires : toute lecture par patient,
-- épisode ou sous-épisode parcourait la table entière. Chaque écran lit ces
-- tables plusieurs fois, et la base est distante des postes : le coût de ces
-- parcours s'ajoute à chaque aller-retour.
--
-- Rejouable : un index déjà présent (même nom) est laissé tel quel.
-- Sur une base en service, la création verrouille chaque table le temps de
-- construire son index : à passer en heure creuse, après une sauvegarde.
-- (ONLINE = ON l'éviterait, mais n'existe qu'en édition Enterprise.)
--
-- A exécuter sur la base oasis, connecté en administrateur.

USE oasis;
SET NOCOUNT ON;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_antecedent_oa_antecedent_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_antecedent'))
    CREATE NONCLUSTERED INDEX [IX_oa_antecedent_oa_antecedent_patient_id] ON [oasis].[oa_antecedent] ([oa_antecedent_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_antecedent_oa_episode_id' AND object_id = OBJECT_ID(N'oasis.oa_antecedent'))
    CREATE NONCLUSTERED INDEX [IX_oa_antecedent_oa_episode_id] ON [oasis].[oa_antecedent] ([oa_episode_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_antecedent_histo_oa_antecedent_id' AND object_id = OBJECT_ID(N'oasis.oa_antecedent_histo'))
    CREATE NONCLUSTERED INDEX [IX_oa_antecedent_histo_oa_antecedent_id] ON [oasis].[oa_antecedent_histo] ([oa_antecedent_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_traitement_oa_traitement_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_traitement'))
    CREATE NONCLUSTERED INDEX [IX_oa_traitement_oa_traitement_patient_id] ON [oasis].[oa_traitement] ([oa_traitement_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_traitement_histo_oa_traitement_id' AND object_id = OBJECT_ID(N'oasis.oa_traitement_histo'))
    CREATE NONCLUSTERED INDEX [IX_oa_traitement_histo_oa_traitement_id] ON [oasis].[oa_traitement_histo] ([oa_traitement_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_episode_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_episode'))
    CREATE NONCLUSTERED INDEX [IX_oa_episode_patient_id] ON [oasis].[oa_episode] ([patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_episode_observation_episode_id' AND object_id = OBJECT_ID(N'oasis.oa_episode_observation'))
    CREATE NONCLUSTERED INDEX [IX_oa_episode_observation_episode_id] ON [oasis].[oa_episode_observation] ([episode_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_episode_parametre_episode_id' AND object_id = OBJECT_ID(N'oasis.oa_episode_parametre'))
    CREATE NONCLUSTERED INDEX [IX_oa_episode_parametre_episode_id] ON [oasis].[oa_episode_parametre] ([episode_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_episode_contexte_episode_id' AND object_id = OBJECT_ID(N'oasis.oa_episode_contexte'))
    CREATE NONCLUSTERED INDEX [IX_oa_episode_contexte_episode_id] ON [oasis].[oa_episode_contexte] ([episode_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_episode_conclusion_episode_id' AND object_id = OBJECT_ID(N'oasis.oa_episode_conclusion'))
    CREATE NONCLUSTERED INDEX [IX_oa_episode_conclusion_episode_id] ON [oasis].[oa_episode_conclusion] ([episode_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_episode_acte_paramedical_episode_id' AND object_id = OBJECT_ID(N'oasis.oa_episode_acte_paramedical'))
    CREATE NONCLUSTERED INDEX [IX_oa_episode_acte_paramedical_episode_id] ON [oasis].[oa_episode_acte_paramedical] ([episode_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_sous_episode_episode_id' AND object_id = OBJECT_ID(N'oasis.oa_sous_episode'))
    CREATE NONCLUSTERED INDEX [IX_oa_sous_episode_episode_id] ON [oasis].[oa_sous_episode] ([episode_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_sous_episode_detail_id_sous_episode' AND object_id = OBJECT_ID(N'oasis.oa_sous_episode_detail'))
    CREATE NONCLUSTERED INDEX [IX_oa_sous_episode_detail_id_sous_episode] ON [oasis].[oa_sous_episode_detail] ([id_sous_episode]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_sous_episode_reponse_id_sous_episode' AND object_id = OBJECT_ID(N'oasis.oa_sous_episode_reponse'))
    CREATE NONCLUSTERED INDEX [IX_oa_sous_episode_reponse_id_sous_episode] ON [oasis].[oa_sous_episode_reponse] ([id_sous_episode]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_parcours_oa_parcours_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_parcours'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_parcours_oa_parcours_patient_id] ON [oasis].[oa_patient_parcours] ([oa_parcours_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_parcours_consigne_oa_parcours_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_parcours_consigne'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_parcours_consigne_oa_parcours_id] ON [oasis].[oa_patient_parcours_consigne] ([oa_parcours_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_parcours_histo_oa_parcours_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_parcours_histo'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_parcours_histo_oa_parcours_id] ON [oasis].[oa_patient_parcours_histo] ([oa_parcours_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_pps_oa_pps_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_pps'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_pps_oa_pps_patient_id] ON [oasis].[oa_patient_pps] ([oa_pps_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_ordonnance_oa_ordonnance_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_ordonnance'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_ordonnance_oa_ordonnance_patient_id] ON [oasis].[oa_patient_ordonnance] ([oa_ordonnance_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_ordonnance_detail_oa_ordonnance_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_ordonnance_detail'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_ordonnance_detail_oa_ordonnance_id] ON [oasis].[oa_patient_ordonnance_detail] ([oa_ordonnance_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_allergie_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_allergie'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_allergie_patient_id] ON [oasis].[oa_patient_allergie] ([patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_contre_indication_atc_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_contre_indication_atc'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_contre_indication_atc_patient_id] ON [oasis].[oa_patient_contre_indication_atc] ([patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_contre_indication_substance_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_contre_indication_substance'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_contre_indication_substance_patient_id] ON [oasis].[oa_patient_contre_indication_substance] ([patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_note_oa_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_note'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_note_oa_patient_id] ON [oasis].[oa_patient_note] ([oa_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_note_directive_oa_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_note_directive'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_note_directive_oa_patient_id] ON [oasis].[oa_patient_note_directive] ([oa_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_note_medicale_oa_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_note_medicale'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_note_medicale_oa_patient_id] ON [oasis].[oa_patient_note_medicale] ([oa_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_note_social_oa_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_note_social'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_note_social_oa_patient_id] ON [oasis].[oa_patient_note_social] ([oa_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_note_vaccin_oa_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_note_vaccin'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_note_vaccin_oa_patient_id] ON [oasis].[oa_patient_note_vaccin] ([oa_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_agenda_oa_agenda_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_agenda'))
    CREATE NONCLUSTERED INDEX [IX_oa_agenda_oa_agenda_patient_id] ON [oasis].[oa_agenda] ([oa_agenda_patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_tache_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_tache'))
    CREATE NONCLUSTERED INDEX [IX_oa_tache_patient_id] ON [oasis].[oa_tache] ([patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_tache_episode_id' AND object_id = OBJECT_ID(N'oasis.oa_tache'))
    CREATE NONCLUSTERED INDEX [IX_oa_tache_episode_id] ON [oasis].[oa_tache] ([episode_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_chaine_episode_antecedent_id' AND object_id = OBJECT_ID(N'oasis.oa_chaine_episode'))
    CREATE NONCLUSTERED INDEX [IX_oa_chaine_episode_antecedent_id] ON [oasis].[oa_chaine_episode] ([antecedent_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_relation_chaine_episode_episode_id' AND object_id = OBJECT_ID(N'oasis.oa_relation_chaine_episode'))
    CREATE NONCLUSTERED INDEX [IX_oa_relation_chaine_episode_episode_id] ON [oasis].[oa_relation_chaine_episode] ([episode_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_parametre_ldv_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_parametre_ldv'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_parametre_ldv_patient_id] ON [oasis].[oa_patient_parametre_ldv] ([patient_id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_vaccin_program_relation_patient' AND object_id = OBJECT_ID(N'oasis.oa_vaccin_program_relation'))
    CREATE NONCLUSTERED INDEX [IX_oa_vaccin_program_relation_patient] ON [oasis].[oa_vaccin_program_relation] ([patient]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_vaccin_cgv_date_patient' AND object_id = OBJECT_ID(N'oasis.oa_vaccin_cgv_date'))
    CREATE NONCLUSTERED INDEX [IX_oa_vaccin_cgv_date_patient] ON [oasis].[oa_vaccin_cgv_date] ([patient]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_vaccin_cgv_valence_patient' AND object_id = OBJECT_ID(N'oasis.oa_vaccin_cgv_valence'))
    CREATE NONCLUSTERED INDEX [IX_oa_vaccin_cgv_valence_patient] ON [oasis].[oa_vaccin_cgv_valence] ([patient]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_vaccin_cgv_relation_valence_date_patient' AND object_id = OBJECT_ID(N'oasis.oa_vaccin_cgv_relation_valence_date'))
    CREATE NONCLUSTERED INDEX [IX_oa_vaccin_cgv_relation_valence_date_patient] ON [oasis].[oa_vaccin_cgv_relation_valence_date] ([patient]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_patient_ordonnance_oa_ordonnance_episode_id' AND object_id = OBJECT_ID(N'oasis.oa_patient_ordonnance'))
    CREATE NONCLUSTERED INDEX [IX_oa_patient_ordonnance_oa_ordonnance_episode_id] ON [oasis].[oa_patient_ordonnance] ([oa_ordonnance_episode_id]);

-- Dernière valeur connue d'un paramètre du patient (poids sur les ordonnances et
-- les documents : GetPoidsByEpisodeIdOrLastKnow, GET_PARAMETRE_FUSION_DOC).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_episode_parametre_patient_id' AND object_id = OBJECT_ID(N'oasis.oa_episode_parametre'))
    CREATE NONCLUSTERED INDEX [IX_oa_episode_parametre_patient_id] ON [oasis].[oa_episode_parametre] ([patient_id], [parametre_id], [episode_id]) INCLUDE ([valeur], [inactif]);

-- Liste des épisodes en cours, tous patients (EpisodeDao).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_episode_etat_type' AND object_id = OBJECT_ID(N'oasis.oa_episode'))
    CREATE NONCLUSTERED INDEX [IX_oa_episode_etat_type] ON [oasis].[oa_episode] ([etat], [type]) INCLUDE ([patient_id], [date_creation], [inactif]);

-- Liste des tâches à traiter, relue toutes les 30 secondes par chaque poste
-- ouvert sur l'écran des tâches (TacheDao.GetAllTacheATraiterChk).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_oa_tache_etat_type' AND object_id = OBJECT_ID(N'oasis.oa_tache'))
    CREATE NONCLUSTERED INDEX [IX_oa_tache_etat_type] ON [oasis].[oa_tache] ([etat], [type]) INCLUDE ([date_rendez_vous]);

PRINT N'Index des colonnes de recherche en place.';
