Imports System.Data.SqlClient

Public Class AnnuaireReferenceDao
    Inherits StandardDao

    Public Enum EnumSourceAnnuaire
        ANNUAIRE_REFERENCE = 0
        ANNUAIRE_NATIONAL = 1
    End Enum

    ''' <summary>
    ''' Lit une ligne telle quelle, sans toucher à la base. IDataRecord plutôt que
    ''' SqlDataReader pour qu'un test puisse fournir la ligne.
    ''' </summary>
    Public Shared Function BuildBean(record As System.Data.IDataRecord) As AnnuaireProfessionnel
        Dim AnnuaireProfessionnel As New AnnuaireProfessionnel With {
            .Cle_entree = record("Cle_entree"),
            .Typeidentifiant = Coalesce(record("type_identifiant_pp"), 0),
            .Identifiant = TexteColonneFixe(record("identifiant_pp")),
            .IdentifiantNational = TexteColonneFixe(record("identifiant_national_pp")),
            .CodeCiviliteExercice = TexteColonneFixe(record("code_civilite_exercice")),
            .LibelleCiviliteExercice = Coalesce(record("libelle_civilite_exercice"), ""),
            .CodeCivilite = TexteColonneFixe(record("code_civilite")),
            .LibelleCivilite = Coalesce(record("liblle_civilite"), ""),
            .NomExercice = Coalesce(record("nom_exercice"), ""),
            .PrenomExercice = Coalesce(record("prenom_exercice"), ""),
            .CodeProfession = Coalesce(record("code_profression"), 0),
            .LibelleProfession = Coalesce(record("libelle_profession"), ""),
            .CodeCategorieProfessionnelle = TexteColonneFixe(record("code_categorie_professionnelle")),
            .LibelleCategorieProfessionnelle = Coalesce(record("libelle_categorie_professionnelle"), ""),
            .CodeTypeSavoirFaire = TexteColonneFixe(record("code_type_savoir_faire")),
            .LibelleTypeSavoirFaire = Coalesce(record("libelle_type_savoir_faire"), ""),
            .CodeSavoirFaire = TexteColonneFixe(record("code_savoir_faire")),
            .LibelleSavoirFaire = Coalesce(record("libellé_savoir_faire"), ""),
            .CodeModeExercice = TexteColonneFixe(record("code_mode_exercice")),
            .LibelleModeExercice = Coalesce(record("libelle_mode_exercice"), ""),
            .NumeroSiretSite = TexteColonneFixe(record("numero_siret_site")),
            .NumeroSirenSite = TexteColonneFixe(record("numero_siren_site")),
            .NumeroFinessSite = TexteColonneFixe(record("numero_finess_site")),
            .NumeroFinessEtablissementJuridique = TexteColonneFixe(record("numero_finess_etablissement_juridique")),
            .IdentifiantTechniqueStructure = Coalesce(record("identifiant_technique_structure"), ""),
            .RaisonSocialeSite = Coalesce(record("raison_sociale_site"), ""),
            .EnseigneCommercialeSite = Coalesce(record("enseigne_commerciale_site"), ""),
            .ComplementDestinataireCoordonneeStructure = Coalesce(record("complement_destinataire_coord_structure"), ""),
            .ComplementPointGeographiqueCoordonneeStructure = Coalesce(record("complement_point_geographique_coord_structure"), ""),
            .NumeroVoieCoordonneeStructure = TexteColonneFixe(record("numero_voie_coord_structure")),
            .IndiceRepetitionVoieCoordonneeStructure = TexteColonneFixe(record("indice_repetition_voie_coord_structure")),
            .CodeTypeVoieCoordonneeStructure = TexteColonneFixe(record("code_type_voie_coord_structure")),
            .LibelleTypeVoieCoordonneeStructure = Coalesce(record("libelle_type_voie_coord_structure"), ""),
            .LibelleVoieCoordonneeStructure = Coalesce(record("libelle_voie_coord_structure"), ""),
            .MentionDistributionCoordonneeStructure = Coalesce(record("mention_distribution_coord_structure"), ""),
            .BureauCedexCoordonneeStructure = Coalesce(record("bureau_cedex_coord_structure"), ""),
            .CodePostalCoordonneeStructure = TexteColonneFixe(record("code_postal_coord_structure")),
            .CodeCommuneCoordonneeStructure = TexteColonneFixe(record("code_commune_coord_structure")),
            .LibelleCommuneCoordonneeStructure = Coalesce(record("libelle_commune_coord_structure"), ""),
            .CodePaysCoordonneeStructure = TexteColonneFixe(record("code_pays_coord_structure")),
            .LibellePaysCoordonneeStructure = Coalesce(record("libelle_pays_coord_structure"), ""),
            .TelephoneCoordonneeStructure = Coalesce(record("telephone_coord_structure"), ""),
            .Telephone2CoordonneeStructure = Coalesce(record("telephone2_coord_structure"), ""),
            .TelepcopieCoordonneeStructure = Coalesce(record("telecopie_coord_structure"), ""),
            .emailCoordonneeStructure = Coalesce(record("adresse_email_coord_structure"), ""),
            .CodeDepartementStructure = Coalesce(record("code_departement_structure"), ""),
            .LibelleDepartementStructure = Coalesce(record("libelle_departement_structure"), ""),
            .AncienIdentifiantStructure = Coalesce(record("ancien_identifiant_structure"), ""),
            .AutoriteEnregistrement = Coalesce(record("autorite_enregistrement"), ""),
            .CodeSecteurActivite = TexteColonneFixe(record("code_secteur_activite")),
            .LibelleSecteurActivite = Coalesce(record("libelle_secteur_activite"), ""),
            .CodeSectionTableauPharmacien = TexteColonneFixe(record("code_section_tableau_pharmaciens")),
            .LibelleSectionTableauPharmacien = Coalesce(record("libelle_section_tableau_pharmaciens"), "")
        }
        Return AnnuaireProfessionnel
    End Function

    Public Function GetAnnuaireReferenceById(annuaireProfessionneld As Integer) As AnnuaireProfessionnel
        Dim annuaireProfessionnel As AnnuaireProfessionnel
        Dim con As SqlConnection = GetConnection()
        Try
            Dim command As SqlCommand = con.CreateCommand()
            command.CommandText = "SELECT * FROM oasis.ans_annuaire_professionnel_sante_reference WHERE Cle_entree = @id"
            command.Parameters.AddWithValue("@id", annuaireProfessionneld)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    annuaireProfessionnel = BuildBean(reader)
                Else
                    Throw New ArgumentException("Professionnel de santé inexistant !")
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
        Return annuaireProfessionnel
    End Function

    Public Function ChargementEtatCivil(annuaireProfession As AnnuaireProfessionnel) As AnnuaireEtatCivil
        Dim annuaireEtatCivil As New AnnuaireEtatCivil
        annuaireEtatCivil.Nom = annuaireProfession.LibelleCiviliteExercice.Trim() & " " & annuaireProfession.PrenomExercice.Trim() & " " & annuaireProfession.NomExercice
        annuaireEtatCivil.Profession = annuaireProfession.LibelleProfession.Trim() & " " & annuaireProfession.LibelleSavoirFaire
        annuaireEtatCivil.RaisonSociale = annuaireProfession.RaisonSocialeSite.Trim()
        Dim adresse1 As String = annuaireProfession.ComplementPointGeographiqueCoordonneeStructure.Trim() & " " &
            annuaireProfession.NumeroVoieCoordonneeStructure.Trim() & " " &
            annuaireProfession.IndiceRepetitionVoieCoordonneeStructure.Trim() & " " &
            annuaireProfession.LibelleTypeVoieCoordonneeStructure.Trim() & " " &
            annuaireProfession.LibelleVoieCoordonneeStructure
        annuaireEtatCivil.Adresse1 = adresse1.Trim()
        annuaireEtatCivil.Adresse2 = annuaireProfession.BureauCedexCoordonneeStructure.Trim()

        Return annuaireEtatCivil
    End Function

    Public Function CreationAnnuaireReference(annuaireReference As AnnuaireProfessionnel, userLog As Utilisateur) As Long
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim codeRetour As Boolean = True
        Dim cleReferenceId As Long

        Dim dateCreation As Date = Date.Now.Date

        Dim SQLstring As String = "insert into oasis.ans_annuaire_professionnel_sante_reference" &
        " (type_identifiant_pp, identifiant_pp, identifiant_national_pp, code_civilite_exercice," &
        " libelle_civilite_exercice, code_civilite, liblle_civilite, nom_exercice, prenom_exercice," &
        " code_profression, libelle_profession, code_categorie_professionnelle, libelle_categorie_professionnelle, code_type_savoir_faire," &
        " libelle_type_savoir_faire, code_savoir_faire," &
        " libellé_savoir_faire, code_mode_exercice, libelle_mode_exercice, numero_siret_site," &
        " numero_siren_site, numero_finess_site, numero_finess_etablissement_juridique, identifiant_technique_structure," &
        " raison_sociale_site, enseigne_commerciale_site, complement_destinataire_coord_structure, complement_point_geographique_coord_structure," &
        " numero_voie_coord_structure, indice_repetition_voie_coord_structure, code_type_voie_coord_structure, libelle_type_voie_coord_structure," &
        " libelle_voie_coord_structure, mention_distribution_coord_structure, bureau_cedex_coord_structure, code_postal_coord_structure," &
        " code_commune_coord_structure, libelle_commune_coord_structure, code_pays_coord_structure, libelle_pays_coord_structure," &
        " telephone_coord_structure, telephone2_coord_structure, telecopie_coord_structure, adresse_email_coord_structure," &
        " code_departement_structure, libelle_departement_structure, ancien_identifiant_structure, autorite_enregistrement," &
        " code_secteur_activite, libelle_secteur_activite, code_section_tableau_pharmaciens, libelle_section_tableau_pharmaciens)" &
        " VALUES (@type_identifiant_pp, @identifiant_pp, @identifiant_national_pp, @code_civilite_exercice," &
        " @libelle_civilite_exercice, @code_civilite, @liblle_civilite, @nom_exercice, @prenom_exercice," &
        " @code_profression, @libelle_profession, @code_categorie_professionnelle, @libelle_categorie_professionnelle, @code_type_savoir_faire," &
        " @libelle_type_savoir_faire, @code_savoir_faire," &
        " @libellé_savoir_faire, @code_mode_exercice, @libelle_mode_exercice, @numero_siret_site," &
        " @numero_siren_site, @numero_finess_site, @numero_finess_etablissement_juridique, @identifiant_technique_structure," &
        " @raison_sociale_site, @enseigne_commerciale_site, @complement_destinataire_coord_structure, @complement_point_geographique_coord_structure," &
        " @numero_voie_coord_structure, @indice_repetition_voie_coord_structure, @code_type_voie_coord_structure, @libelle_type_voie_coord_structure," &
        " @libelle_voie_coord_structure, @mention_distribution_coord_structure, @bureau_cedex_coord_structure, @code_postal_coord_structure," &
        " @code_commune_coord_structure, @libelle_commune_coord_structure, @code_pays_coord_structure, @libelle_pays_coord_structure," &
        " @telephone_coord_structure, @telephone2_coord_structure, @telecopie_coord_structure, @adresse_email_coord_structure," &
        " @code_departement_structure, @libelle_departement_structure, @ancien_identifiant_structure, @autorite_enregistrement," &
        " @code_secteur_activite, @libelle_secteur_activite, @code_section_tableau_pharmaciens, @libelle_section_tableau_pharmaciens); SELECT SCOPE_IDENTITY()"

        Dim con As SqlConnection = GetConnection()
        Dim cmd As New SqlCommand(SQLstring, con)

        With cmd.Parameters
            .AddWithValue("@type_identifiant_pp", annuaireReference.Typeidentifiant)
            .AddWithValue("@identifiant_pp", annuaireReference.Identifiant)
            .AddWithValue("@identifiant_national_pp", annuaireReference.IdentifiantNational)
            .AddWithValue("@code_civilite_exercice", annuaireReference.CodeCiviliteExercice)
            .AddWithValue("@libelle_civilite_exercice", annuaireReference.LibelleCiviliteExercice)
            .AddWithValue("@code_civilite", annuaireReference.CodeCivilite)
            .AddWithValue("@liblle_civilite", annuaireReference.LibelleCivilite)
            .AddWithValue("@nom_exercice", annuaireReference.NomExercice)
            .AddWithValue("@prenom_exercice", annuaireReference.PrenomExercice)
            .AddWithValue("@code_profression", annuaireReference.CodeProfession)
            .AddWithValue("@libelle_profession", annuaireReference.LibelleProfession)
            .AddWithValue("@code_categorie_professionnelle", annuaireReference.CodeCategorieProfessionnelle)
            .AddWithValue("@libelle_categorie_professionnelle", annuaireReference.LibelleCategorieProfessionnelle)
            .AddWithValue("@code_type_savoir_faire", annuaireReference.CodeTypeSavoirFaire)
            .AddWithValue("@libelle_type_savoir_faire", annuaireReference.LibelleTypeSavoirFaire)
            .AddWithValue("@code_savoir_faire", annuaireReference.CodeSavoirFaire)
            .AddWithValue("@libellé_savoir_faire", annuaireReference.LibelleSavoirFaire)
            .AddWithValue("@code_mode_exercice", annuaireReference.CodeModeExercice)
            .AddWithValue("@libelle_mode_exercice", annuaireReference.LibelleModeExercice)
            .AddWithValue("@numero_siret_site", annuaireReference.NumeroSiretSite)
            .AddWithValue("@numero_siren_site", annuaireReference.NumeroSirenSite)
            .AddWithValue("@numero_finess_site", annuaireReference.NumeroFinessSite)
            .AddWithValue("@numero_finess_etablissement_juridique", annuaireReference.NumeroFinessEtablissementJuridique)
            .AddWithValue("@identifiant_technique_structure", annuaireReference.IdentifiantTechniqueStructure)
            .AddWithValue("@raison_sociale_site", annuaireReference.RaisonSocialeSite)
            .AddWithValue("@enseigne_commerciale_site", annuaireReference.EnseigneCommercialeSite)
            .AddWithValue("@complement_destinataire_coord_structure", annuaireReference.ComplementDestinataireCoordonneeStructure)
            .AddWithValue("@complement_point_geographique_coord_structure", annuaireReference.ComplementPointGeographiqueCoordonneeStructure)
            .AddWithValue("@numero_voie_coord_structure", annuaireReference.NumeroVoieCoordonneeStructure)
            .AddWithValue("@indice_repetition_voie_coord_structure", annuaireReference.IndiceRepetitionVoieCoordonneeStructure)
            .AddWithValue("@code_type_voie_coord_structure", annuaireReference.CodeTypeVoieCoordonneeStructure)
            .AddWithValue("@libelle_type_voie_coord_structure", annuaireReference.LibelleTypeVoieCoordonneeStructure)
            .AddWithValue("@libelle_voie_coord_structure", annuaireReference.LibelleVoieCoordonneeStructure)
            .AddWithValue("@mention_distribution_coord_structure", annuaireReference.MentionDistributionCoordonneeStructure)
            .AddWithValue("@bureau_cedex_coord_structure", annuaireReference.BureauCedexCoordonneeStructure)
            .AddWithValue("@code_postal_coord_structure", annuaireReference.CodePostalCoordonneeStructure)
            .AddWithValue("@code_commune_coord_structure", annuaireReference.CodeCommuneCoordonneeStructure)
            .AddWithValue("@libelle_commune_coord_structure", annuaireReference.LibelleCommuneCoordonneeStructure)
            .AddWithValue("@code_pays_coord_structure", annuaireReference.CodePaysCoordonneeStructure)
            .AddWithValue("@libelle_pays_coord_structure", annuaireReference.LibellePaysCoordonneeStructure)
            .AddWithValue("@telephone_coord_structure", annuaireReference.TelephoneCoordonneeStructure)
            .AddWithValue("@telephone2_coord_structure", annuaireReference.Telephone2CoordonneeStructure)
            .AddWithValue("@telecopie_coord_structure", annuaireReference.TelepcopieCoordonneeStructure)
            .AddWithValue("@adresse_email_coord_structure", annuaireReference.emailCoordonneeStructure)
            .AddWithValue("@code_departement_structure", annuaireReference.CodeDepartementStructure)
            .AddWithValue("@libelle_departement_structure", annuaireReference.LibelleDepartementStructure)
            .AddWithValue("@ancien_identifiant_structure", annuaireReference.AncienIdentifiantStructure)
            .AddWithValue("@autorite_enregistrement", annuaireReference.AutoriteEnregistrement)
            .AddWithValue("@code_secteur_activite", annuaireReference.CodeSecteurActivite)
            .AddWithValue("@libelle_secteur_activite", annuaireReference.LibelleSecteurActivite)
            .AddWithValue("@code_section_tableau_pharmaciens", annuaireReference.CodeSectionTableauPharmacien)
            .AddWithValue("@libelle_section_tableau_pharmaciens", annuaireReference.LibelleSectionTableauPharmacien)
        End With

        Try
            da.InsertCommand = cmd
            cleReferenceId = da.InsertCommand.ExecuteScalar()
        Catch ex As Exception
            Throw New Exception(ex.Message)
            codeRetour = False
        Finally
            con.Close()
        End Try

        If codeRetour = True Then
            Return cleReferenceId
        Else
            cleReferenceId = 0
        End If

        Return codeRetour
    End Function
End Class
