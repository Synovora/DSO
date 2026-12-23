<#
.SYNOPSIS
    Construit 02-referentiels.sql, 02b-drc.sql et 02c-medicaments.sql à partir de la
    sortie d'Exporter-Referentiels.sql.

.DESCRIPTION
    Range les INSERT par fichier, dans un ordre compatible avec les clés étrangères,
    et ajoute à 02 ce que l'export ne contient pas : un exemple d'organisation neutre,
    le compte technique « systeme » qui porte les références d'utilisateur de
    oa_valence, et la ligne 1 de oa_parametre_oasis.

    Refuse un export qui contient une table hors liste (donc peut-être des données de
    patients), une adresse mail, ou un mot de passe SMTP non vidé. Un groupe dont une
    table manque n'est pas écrit (cas d'un export interrompu).

.EXAMPLE
    .\install\Construire-Referentiels.ps1 -Source ..\DSO_deploiement\donnees-export.sql
#>
param(
    [Parameter(Mandatory)] [string] $Source,
    [string] $Dossier = $PSScriptRoot
)
$ErrorActionPreference = 'Stop'

# Ordre de chargement : une table avant celles qui la référencent.
$groupes = [ordered]@{
    '02-referentiels.sql' = @(
        'ans_nos_g08_type_identifiant_personne', 'ans_nos_g15_profession_sante',
        'ans_nos_r11_civilite_exercice', 'ans_nos_r38_specialite_ordinale',
        'ans_nos_r40_competence_exclusive', 'oa_ald', 'oa_ald_cim10',
        'oa_r_fonction', 'oa_r_profil', 'oa_asso_profil_fonction',
        'oa_r_activite_acte', 'oa_r_activite_episode', 'oa_r_activite_episode_parametre',
        'oa_r_activite_nature', 'oa_r_categorie_majeure', 'oa_r_file_extension',
        'oa_r_genre', 'oa_r_mail_parameter', 'oa_r_parametre', 'oa_r_parametre_drc_type_epsiode',
        'oa_r_pps_categorie', 'oa_r_pps_sous_categorie', 'oa_r_sous_episode_type',
        'oa_r_sous_episode_sous_type', 'oa_r_sous_episode_sous_sous_type', 'oa_r_specialite',
        'oa_vaccin', 'oa_valence', 'oa_relation_vaccin_valence', 'oa_relation_calendrier_valence_date')
    '02b-drc.sql' = @(
        'oa_drc', 'oa_drc_acte_paramedical', 'oa_drc_cim10', 'oa_drc_classe', 'oa_drc_classe_lien',
        'oa_drc_definition', 'oa_drc_dic', 'oa_drc_dic_lien', 'oa_drc_parametre',
        'oa_drc_similaire_lien', 'oa_drc_standard', 'oa_drc_synonyme')
    '02c-medicaments.sql' = @(
        'oa_r_medicament', 'oa_r_medicament_compo', 'oa_r_medicament_presentation', 'oa_medicament_gener')
}
$connues = @($groupes.Values | ForEach-Object { $_ })

# Lecture et découpage par table.
$lignes = [IO.File]::ReadAllLines((Resolve-Path $Source))
$parTable = @{}
$courante = $null
foreach ($l in $lignes) {
    $l = $l.TrimEnd()
    if ($l -eq '') { continue }
    if ($l -like '--@@TABLE *') {
        $courante = $l.Substring(10).Trim()
        if ($connues -notcontains $courante) { throw "Table hors liste dans l'export : $courante" }
        $parTable[$courante] = New-Object System.Collections.Generic.List[string]
        continue
    }
    if ($null -eq $courante) { continue }
    if ($l -notmatch '^(INSERT INTO oasis\.|SET IDENTITY_INSERT oasis\.)') { throw "Ligne inattendue : $($l.Substring(0, [Math]::Min(80, $l.Length)))" }
    if ($l -match '[\w.+-]+@[\w-]+\.[a-z]{2,}') { throw "Adresse mail dans $courante : $($Matches[0])" }
    if ($courante -eq 'oa_r_mail_parameter' -and $l -match "^INSERT" -and $l -notmatch "\[smtp_params\],.*VALUES \([^,]+,[^,]+,N'[^']*',N''," ) {
        throw 'oa_r_mail_parameter : smtp_params n''est pas vide.'
    }
    if ($courante -eq 'oa_valence' -and $l -like 'INSERT*') {
        # utilisateur_creation, utilisateur_modification -> compte technique 1
        $l = [regex]::Replace($l, ',(\d+|NULL),(\d+|NULL),(\d+|NULL),(\d+|NULL),(\d+|NULL)\);$', ',1,1,$3,$4,$5);')
    }
    $parTable[$courante].Add($l)
}

$organisation = @'
-- Exemple d'organisation, à renommer ou compléter dans le client (écrans Siège, Unités, Sites).
INSERT INTO oasis.oa_territoire (oa_territoire_id, oa_territoire_description, oa_territoire_siege_id, oa_territoire_inactif)
VALUES (1, N'Territoire', 1, 0);
INSERT INTO oasis.oa_siege (oa_siege_id, oa_siege_description, oa_siege_statut)
VALUES (1, N'Siège', 'A');
SET IDENTITY_INSERT oasis.oa_unite_sanitaire ON;
INSERT INTO oasis.oa_unite_sanitaire (oa_unite_sanitaire_id, oa_unite_sanitaire_description, oa_unite_sanitaire_siege_id, oa_unite_sanitaire_inactif)
VALUES (1, N'Unité sanitaire', 1, 0);
SET IDENTITY_INSERT oasis.oa_unite_sanitaire OFF;
INSERT INTO oasis.oa_site (oa_site_id, oa_site_description, oa_site_territoire_id, oa_site_unite_sanitaire_id, oa_site_inactif)
VALUES (1, 'Site', 1, 1, 0);

-- Compte technique : auteur des lignes de référence (oa_valence l'exige). Inactif,
-- sans mot de passe : il ne peut pas se connecter.
SET IDENTITY_INSERT oasis.oa_utilisateur ON;
INSERT INTO oasis.oa_utilisateur (oa_utilisateur_id, oa_utilisateur_prenom, oa_utilisateur_nom, oa_utilisateur_profil_id,
    oa_utilisateur_login, oa_utilisateur_etat, oa_password, oa_utilisateur_admin,
    oa_utilisateur_password_is_unique_usage, oa_utilisateur_tentatives)
VALUES (1, N'Compte', N'SYSTEME', NULL, N'systeme', 'I', NULL, 0, 0, 0);
SET IDENTITY_INSERT oasis.oa_utilisateur OFF;

-- Ligne 1 : date du dernier traitement journalier (vide : la veille est prise par défaut).
SET IDENTITY_INSERT oasis.oa_parametre_oasis ON;
INSERT INTO oasis.oa_parametre_oasis (oa_parametre_oasis_id, oa_parametre_oasis_description, oa_parametre_oasis_date)
VALUES (1, N'Date du dernier traitement', NULL);
SET IDENTITY_INSERT oasis.oa_parametre_oasis OFF;

'@

$titres = @{
    '02-referentiels.sql' = "02 - Données de paramétrage (profils, fonctions, spécialités, types, nomenclatures NOS,`r`n--      ALD, vaccins et valences, modèles de mails sans paramètres SMTP), plus un exemple`r`n--      d'organisation et le compte technique « systeme »."
    '02b-drc.sql'         = "02b - Dictionnaire des résultats de consultation (DRC), tables oa_drc*."
    '02c-medicaments.sql' = "02c - Référentiel médicaments (oa_r_medicament*, oa_medicament_gener)."
}
$temoin = @{ '02-referentiels.sql' = 'oa_r_profil'; '02b-drc.sql' = 'oa_drc'; '02c-medicaments.sql' = 'oa_r_medicament' }

foreach ($fichier in $groupes.Keys) {
    $tables = $groupes[$fichier]
    $manquantes = @($tables | Where-Object { -not $parTable.ContainsKey($_) })
    if ($manquantes.Count -gt 0) {
        Write-Warning "$fichier non écrit : tables absentes de l'export ($($manquantes -join ', '))."
        continue
    }
    $sb = New-Object System.Text.StringBuilder
    [void]$sb.AppendLine("-- $($titres[$fichier])")
    [void]$sb.AppendLine('--')
    [void]$sb.AppendLine('-- Généré par install/Construire-Referentiels.ps1 depuis install/Exporter-Referentiels.sql.')
    [void]$sb.AppendLine('-- A exécuter une fois, sur la base oasis, après 01-schema.sql. Tout ou rien.')
    [void]$sb.AppendLine('')
    [void]$sb.AppendLine('USE [oasis];')
    [void]$sb.AppendLine('SET NOCOUNT ON;')
    [void]$sb.AppendLine('SET XACT_ABORT ON;')
    [void]$sb.AppendLine("IF EXISTS (SELECT 1 FROM oasis.$($temoin[$fichier]))")
    [void]$sb.AppendLine('BEGIN')
    [void]$sb.AppendLine("    RAISERROR(N'oasis.$($temoin[$fichier]) contient déjà des données : script déjà passé ?', 16, 1);")
    [void]$sb.AppendLine('    SET NOEXEC ON;')
    [void]$sb.AppendLine('END')
    [void]$sb.AppendLine('GO')
    [void]$sb.AppendLine('BEGIN TRANSACTION;')
    [void]$sb.AppendLine('')
    if ($fichier -eq '02-referentiels.sql') { [void]$sb.Append($organisation.Replace("`n", "`r`n").Replace("`r`r", "`r")) }
    $total = 0
    foreach ($t in $tables) {
        $n = @($parTable[$t] | Where-Object { $_ -like 'INSERT*' }).Count
        $total += $n
        [void]$sb.AppendLine("-- $t ($n)")
        foreach ($l in $parTable[$t]) { [void]$sb.AppendLine($l) }
        [void]$sb.AppendLine('')
    }
    [void]$sb.AppendLine('COMMIT;')
    [void]$sb.AppendLine('GO')
    [void]$sb.AppendLine('SET NOEXEC OFF;')
    [void]$sb.AppendLine('GO')
    $sortie = Join-Path $Dossier $fichier
    [IO.File]::WriteAllText($sortie, $sb.ToString(), (New-Object System.Text.UTF8Encoding $true))
    Write-Output ("{0} : {1} tables, {2} lignes" -f $sortie, $tables.Count, $total)
}
