-- Exporter-Referentiels.sql : genere les INSERT des tables de reference d'une base Oasis
-- existante, pour reconstruire install/02-referentiels.sql, 02b-drc.sql et 02c-medicaments.sql.
--
-- Lecture seule. A lancer dans SSMS sur la base de reference, resultats en grille
-- (Ctrl+D). Puis : clic dans la grille, Ctrl+A, Ctrl+C, et dans PowerShell :
--     Get-Clipboard -Raw | Out-File -Encoding utf8 <fichier hors du depot>
--     .\install\Construire-Referentiels.ps1 -Source <ce fichier>
--
-- Une ligne par enregistrement ; les retours a la ligne des textes deviennent NCHAR(13)/NCHAR(10).
-- Le mot de passe SMTP (oa_r_mail_parameter.smtp_params) sort vide.
-- Les 73 000 lignes de medicaments prennent une demi-heure en grille : pour ne
-- regenerer que 02/02b, retirer les quatre dernieres tables de la liste.
SET NOCOUNT ON;
USE [oasis];
DECLARE @t TABLE (ordre int IDENTITY, n sysname);
INSERT @t (n) VALUES
('ans_nos_g08_type_identifiant_personne'),('ans_nos_g15_profession_sante'),('ans_nos_r11_civilite_exercice'),
('ans_nos_r38_specialite_ordinale'),('ans_nos_r40_competence_exclusive'),('oa_ald'),('oa_ald_cim10'),
('oa_asso_profil_fonction'),('oa_r_activite_acte'),('oa_r_activite_episode'),('oa_r_activite_episode_parametre'),
('oa_r_activite_nature'),('oa_r_categorie_majeure'),('oa_r_file_extension'),('oa_r_fonction'),('oa_r_genre'),
('oa_r_mail_parameter'),('oa_r_parametre'),('oa_r_parametre_drc_type_epsiode'),('oa_r_pps_categorie'),
('oa_r_pps_sous_categorie'),('oa_r_profil'),('oa_r_sous_episode_type'),('oa_r_sous_episode_sous_type'),
('oa_r_sous_episode_sous_sous_type'),('oa_r_specialite'),('oa_vaccin'),('oa_valence'),('oa_relation_vaccin_valence'),
('oa_relation_calendrier_valence_date'),
('oa_drc'),('oa_drc_acte_paramedical'),('oa_drc_cim10'),('oa_drc_classe'),('oa_drc_classe_lien'),('oa_drc_definition'),
('oa_drc_dic'),('oa_drc_dic_lien'),('oa_drc_parametre'),('oa_drc_similaire_lien'),('oa_drc_standard'),('oa_drc_synonyme'),
('oa_r_medicament'),('oa_r_medicament_compo'),('oa_r_medicament_presentation'),('oa_medicament_gener');

DECLARE @t_str nvarchar(max) = N'ISNULL(N''N'''''' + REPLACE(REPLACE(REPLACE(CAST(@C AS nvarchar(max)), N'''''''', N''''''''''''), NCHAR(13), N'''''' + NCHAR(13) + N''''''), NCHAR(10), N'''''' + NCHAR(10) + N'''''') + N'''''''', N''NULL'')';
DECLARE @t_date nvarchar(max) = N'ISNULL(N'''''''' + CONVERT(nvarchar(40), @C, 126) + N'''''''', N''NULL'')';
DECLARE @t_flt nvarchar(max) = N'ISNULL(CONVERT(nvarchar(40), @C, 3), N''NULL'')';
DECLARE @t_bin nvarchar(max) = N'ISNULL(CONVERT(nvarchar(max), CAST(@C AS varbinary(max)), 1), N''NULL'')';
DECLARE @t_guid nvarchar(max) = N'ISNULL(N'''''''' + CAST(@C AS nvarchar(36)) + N'''''''', N''NULL'')';
DECLARE @t_num nvarchar(max) = N'ISNULL(CAST(@C AS nvarchar(60)), N''NULL'')';
DECLARE @t_nul nvarchar(max) = N'N''N''''''''''';
CREATE TABLE #out (id bigint IDENTITY PRIMARY KEY, ligne nvarchar(max));
DECLARE @n sysname, @cols nvarchar(max), @vals nvarchar(max), @ident bit, @sql nvarchar(max);
DECLARE cur CURSOR LOCAL FAST_FORWARD FOR SELECT n FROM @t ORDER BY ordre;
OPEN cur; FETCH cur INTO @n;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @ident = CASE WHEN OBJECTPROPERTY(OBJECT_ID(N'oasis.' + QUOTENAME(@n)), 'TableHasIdentity') = 1 THEN 1 ELSE 0 END;
    SELECT @cols = STRING_AGG(CAST(QUOTENAME(c.name) AS nvarchar(max)), N',') WITHIN GROUP (ORDER BY c.column_id),
           @vals = STRING_AGG(CAST(REPLACE(
               CASE
                 WHEN @n = N'oa_r_mail_parameter' AND c.name = N'smtp_params' THEN @t_nul
                 WHEN ty.name IN (N'char',N'varchar',N'nchar',N'nvarchar',N'text',N'ntext',N'xml',N'sysname') THEN @t_str
                 WHEN ty.name IN (N'date',N'datetime',N'datetime2',N'smalldatetime',N'datetimeoffset',N'time') THEN @t_date
                 WHEN ty.name IN (N'float',N'real') THEN @t_flt
                 WHEN ty.name IN (N'binary',N'varbinary',N'image',N'timestamp',N'rowversion') THEN @t_bin
                 WHEN ty.name = N'uniqueidentifier' THEN @t_guid
                 ELSE @t_num
               END, N'@C', QUOTENAME(c.name)) AS nvarchar(max)), N' + N'','' + ') WITHIN GROUP (ORDER BY c.column_id)
    FROM sys.columns c JOIN sys.types ty ON ty.user_type_id = c.user_type_id
    WHERE c.object_id = OBJECT_ID(N'oasis.' + QUOTENAME(@n)) AND c.is_computed = 0;

    INSERT #out (ligne) VALUES (N'--@@TABLE ' + @n);
    IF @ident = 1 INSERT #out (ligne) VALUES (N'SET IDENTITY_INSERT oasis.' + QUOTENAME(@n) + N' ON;');
    SET @sql = N'INSERT #out (ligne) SELECT N''INSERT INTO oasis.' + QUOTENAME(@n) + N' (' + @cols + N') VALUES ('' + ' + @vals + N' + N'');'' FROM oasis.' + QUOTENAME(@n) + N' ORDER BY 1;';
    EXEC (@sql);
    IF @ident = 1 INSERT #out (ligne) VALUES (N'SET IDENTITY_INSERT oasis.' + QUOTENAME(@n) + N' OFF;');
    FETCH cur INTO @n;
END
CLOSE cur; DEALLOCATE cur;
SELECT ligne FROM #out ORDER BY id;
DROP TABLE #out;