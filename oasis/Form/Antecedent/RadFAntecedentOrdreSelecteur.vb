Imports System.Data.SqlClient
Imports Oasis_Common
Public Class RadFAntecedentOrdreSelecteur
    Private privateSelectedPatient As Patient
    Private privateUtilisateurConnecte As Utilisateur
    Private privateAntecedentIdaOrdonner As Integer
    Private privateAntecedentDescriptionAOrdonner As String
    Private privateNiveauAntecedentAOrdonner As Integer
    Private privateAntecedentIdPere As Integer
    Private privateCodeRetour As Boolean
    Private _positionGaucheDroite As Integer

    Public Property SelectedPatient As Patient
        Get
            Return privateSelectedPatient
        End Get
        Set(value As Patient)
            privateSelectedPatient = value
        End Set
    End Property

    Public Property UtilisateurConnecte As Utilisateur
        Get
            Return privateUtilisateurConnecte
        End Get
        Set(value As Utilisateur)
            privateUtilisateurConnecte = value
        End Set
    End Property

    Public Property AntecedentIdaOrdonner As Integer
        Get
            Return privateAntecedentIdaOrdonner
        End Get
        Set(value As Integer)
            privateAntecedentIdaOrdonner = value
        End Set
    End Property

    Public Property NiveauAntecedentAOrdonner As Integer
        Get
            Return privateNiveauAntecedentAOrdonner
        End Get
        Set(value As Integer)
            privateNiveauAntecedentAOrdonner = value
        End Set
    End Property

    Public Property AntecedentIdPere As Integer
        Get
            Return privateAntecedentIdPere
        End Get
        Set(value As Integer)
            privateAntecedentIdPere = value
        End Set
    End Property

    Public Property CodeRetour As Boolean
        Get
            Return privateCodeRetour
        End Get
        Set(value As Boolean)
            privateCodeRetour = value
        End Set
    End Property

    Public Property AntecedentDescriptionAOrdonner As String
        Get
            Return privateAntecedentDescriptionAOrdonner
        End Get
        Set(value As String)
            privateAntecedentDescriptionAOrdonner = value
        End Set
    End Property

    Public Property PositionGaucheDroite As Integer
        Get
            Return _positionGaucheDroite
        End Get
        Set(value As Integer)
            _positionGaucheDroite = value
        End Set
    End Property

    Dim conxn As New SqlConnection(getConnectionString())
    Dim NouveauOrdreAffichage As Integer
    Dim Traitement As Integer
    Dim iGridMax As Integer
    Private Enum EnumTraitement
        AOrdonner = 1
        MiseAJour = 2
    End Enum

    Private Sub RadFAntecedentOrdreSelecteur_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If PositionGaucheDroite = EnumPosition.Droite Then
            Me.Location = New Point(Screen.PrimaryScreen.WorkingArea.Width - Me.Width - 10, Screen.PrimaryScreen.WorkingArea.Height - Me.Height - 10)
        Else
            Me.Location = New Point(10, Screen.PrimaryScreen.WorkingArea.Height - Me.Height - 10)
        End If
        Me.Traitement = EnumTraitement.AOrdonner
        RadBtnConfirmerApres.Hide()
        RadBtnConfirmerAvant.Hide()
        ChargementPatient()
        ChargementAntecedent()
    End Sub

    Private Sub ChargementPatient()
        LblPatientNIR.Text = SelectedPatient.PatientNir
        LblPatientPrenom.Text = SelectedPatient.PatientPrenom
        LblPatientNom.Text = SelectedPatient.PatientNom
        LblPatientAge.Text = SelectedPatient.PatientAge
        LblPatientGenre.Text = SelectedPatient.PatientGenre
        LblPatientAdresse1.Text = SelectedPatient.PatientAdresse1
        LblPatientAdresse2.Text = SelectedPatient.PatientAdresse2
        LblPatientCodePostal.Text = SelectedPatient.PatientCodePostal
        LblPatientVille.Text = SelectedPatient.PatientVille
        LblPatientTel1.Text = SelectedPatient.PatientTel1
        LblPatientTel2.Text = SelectedPatient.PatientTel2
        LblPatientSite.Text = Environnement.Table_site.GetSiteDescription(SelectedPatient.PatientSiteId)
        LblPatientUniteSanitaire.Text = Environnement.Table_unite_sanitaire.GetUniteSanitaireDescription(SelectedPatient.PatientUniteSanitaireId)
        LblPatientDateMaj.Text = SelectedPatient.PatientSyntheseDateMaj.ToString("dd/MM/yyyy")
    End Sub

    'Chargement des données dans les labels dédiés
    Private Sub ChargementEtatCivil()
        LblPatientNIR.Text = SelectedPatient.PatientNir
        LblPatientPrenom.Text = SelectedPatient.PatientPrenom
        LblPatientNom.Text = SelectedPatient.PatientNom
        LblPatientAge.Text = SelectedPatient.PatientAge
        LblPatientGenre.Text = SelectedPatient.PatientGenre
        LblPatientAdresse1.Text = SelectedPatient.PatientAdresse1
        LblPatientAdresse2.Text = SelectedPatient.PatientAdresse2
        LblPatientCodePostal.Text = SelectedPatient.PatientCodePostal
        LblPatientVille.Text = SelectedPatient.PatientVille
        LblPatientTel1.Text = SelectedPatient.PatientTel1
        LblPatientTel2.Text = SelectedPatient.PatientTel2
        LblPatientSite.Text = Environnement.Table_site.GetSiteDescription(SelectedPatient.PatientSiteId)
        LblPatientUniteSanitaire.Text = Environnement.Table_unite_sanitaire.GetUniteSanitaireDescription(SelectedPatient.PatientUniteSanitaireId)
        LblPatientDateMaj.Text = SelectedPatient.PatientSyntheseDateMaj.ToString("dd/MM/yyyy")
    End Sub

    'Chargement de la Grid
    Private Sub ChargementAntecedent()
        'Alimentation des données pour l'affichage en en-tête de l'antécédent à ordonner
        TxtAntecedentAOrdonner.Text = AntecedentDescriptionAOrdonner

        'Déclaration des données de connexion
        Dim antecedentDataAdapter As SqlDataAdapter = New SqlDataAdapter()
        Dim antecedentDataTable As DataTable = New DataTable()
        Dim SQLString As String

        SQLString = "SELECT * FROM oasis.oa_antecedent" &
        " WHERE oa_antecedent_type = 'A'" &
        " AND oa_antecedent_statut_affichage = 'P'" &
        " AND (oa_antecedent_inactif = '0' or oa_antecedent_inactif is Null)" &
        " AND oa_antecedent_patient_id = " + SelectedPatient.patientId.ToString &
        " AND oa_antecedent_niveau = " + NiveauAntecedentAOrdonner.ToString &
        " ORDER BY oa_antecedent_ordre_affichage1, oa_antecedent_ordre_affichage2, oa_antecedent_ordre_affichage3;"

        'Lecture des données en base
        antecedentDataAdapter.SelectCommand = New SqlCommand(SQLString, conxn)
        antecedentDataAdapter.Fill(antecedentDataTable)
        conxn.Open()

        'Déclaration des variables pour réaliser le parcours du DataTable pour alimenter le DataGridView
        Dim i As Integer
        Dim rowCount As Integer = antecedentDataTable.Rows.Count - 1
        Dim iGrid As Integer = -1 'Indice pour alimenter la Grid qui peut comporter moins d'occurrences que le DataTable
        Dim dateDateModification As Date
        Dim AfficheDateModification As String
        Dim ordreAffichage As Integer = 0

        'Parcours du DataTable pour alimenter le DataGridView
        Using New RemplissageGrille(RadAntecedentDataGridView)
            For i = 0 To rowCount Step 1
                'Recherche si le contexte médical a été modifié
                AfficheDateModification = ""
                If antecedentDataTable.Rows(i)("oa_antecedent_date_modification") IsNot DBNull.Value Then
                    dateDateModification = antecedentDataTable.Rows(i)("oa_antecedent_date_modification")
                    AfficheDateModification = " (" + dateDateModification.ToString("MM.yyyy") + ")"
                Else
                    If antecedentDataTable.Rows(i)("oa_antecedent_date_creation") IsNot DBNull.Value Then
                        dateDateModification = antecedentDataTable.Rows(i)("oa_antecedent_date_creation")
                        AfficheDateModification = " (" + dateDateModification.ToString("MM.yyyy") + ")"
                    End If
                End If

                'Sélection des antécédents du même groupe (pour les niveau 2 et 3)
                Select Case NiveauAntecedentAOrdonner
                    Case 2
                        If antecedentDataTable.Rows(i)("oa_antecedent_id_niveau1") IsNot DBNull.Value Then
                            If antecedentDataTable.Rows(i)("oa_antecedent_id_niveau1") <> AntecedentIdPere Then
                                Continue For
                            End If
                        End If
                    Case 3
                        If antecedentDataTable.Rows(i)("oa_antecedent_id_niveau2") IsNot DBNull.Value Then
                            If antecedentDataTable.Rows(i)("oa_antecedent_id_niveau2") <> AntecedentIdPere Then
                                Continue For
                            End If
                        End If
                End Select

                'Ne pas afficher l'antécédent à réordonner
                If Traitement = EnumTraitement.AOrdonner Then
                    If AntecedentIdaOrdonner = antecedentDataTable.Rows(i)("oa_antecedent_id") Then
                        Continue For
                    End If
                End If

                'Ajout d'une ligne au DataGridView
                iGrid += 1
                ordreAffichage += 20
                RadAntecedentDataGridView.Rows.Add(iGrid)

                'Alimentation du DataGridView
                If antecedentDataTable.Rows(i)("oa_antecedent_description") Is DBNull.Value Or antecedentDataTable.Rows(i)("oa_antecedent_description") = "" Then
                    'Récupération du libellé de la DRC/ORC
                    Dim Drc As Drc = New Drc(antecedentDataTable.Rows(i)("oa_antecedent_drc_id"))
                    RadAntecedentDataGridView.Rows(iGrid).Cells("antecedent").Value = Drc.DrcLibelle + AfficheDateModification + " "

                Else
                    RadAntecedentDataGridView.Rows(iGrid).Cells("antecedent").Value = antecedentDataTable.Rows(i)("oa_antecedent_description") + AfficheDateModification + " "
                End If

                'Alimentation ordre affichage
                If antecedentDataTable.Rows(i)("oa_antecedent_ordre_affichage1") IsNot DBNull.Value Then
                    RadAntecedentDataGridView.Rows(iGrid).Cells("ordreAffichage").Value = antecedentDataTable.Rows(i)("oa_antecedent_ordre_affichage1")
                Else
                    RadAntecedentDataGridView.Rows(iGrid).Cells("ordreAffichage").Value = 0
                End If
                RadAntecedentDataGridView.Rows(iGrid).Cells("ordreAffichage").Value = ordreAffichage.ToString("0000")

                RadAntecedentDataGridView.Rows(iGrid).Cells("antecedentId").Value = antecedentDataTable.Rows(i)("oa_antecedent_id")
            Next
        End Using

        'Récupération du nombre de lignes stockées dans la Grid
        iGridMax = iGrid

        'Positionnement du grid sur la première occurrence
        If RadAntecedentDataGridView.Rows.Count > 0 Then
            Me.RadAntecedentDataGridView.CurrentRow = RadAntecedentDataGridView.ChildRows(0)
        End If

        'Libération des ressources
        conxn.Close()
        antecedentDataAdapter.Dispose()
    End Sub

    'Mise à jour de l'ordre des antécédents en réorganisant l'ordre sur un pas de 20 ; les
    'antécédents fils prennent l'ordre de leur père
    Private Sub AntecedentReorganisationOrdre(niveau As Integer)
        Const Selection As String =
            "SELECT * FROM oasis.oa_antecedent WHERE oa_antecedent_type = 'A' AND oa_antecedent_statut_affichage = 'P'" &
            " AND (oa_antecedent_inactif = '0' OR oa_antecedent_inactif IS NULL) AND oa_antecedent_patient_id = @patientId"

        Dim filtre As String
        Dim filtreFils As String = ""
        Dim colonnePere As String = ""
        Select Case niveau
            Case 1
                filtre = " AND oa_antecedent_niveau = 1 ORDER BY oa_antecedent_ordre_affichage1"
                filtreFils = " AND (oa_antecedent_niveau = 2 OR oa_antecedent_niveau = 3)"
                colonnePere = "oa_antecedent_id_niveau1"
            Case 2
                filtre = " AND oa_antecedent_id_niveau1 = @pereId AND oa_antecedent_niveau = 2 ORDER BY oa_antecedent_ordre_affichage2"
                filtreFils = " AND oa_antecedent_niveau = 3"
                colonnePere = "oa_antecedent_id_niveau2"
            Case 3
                filtre = " AND oa_antecedent_id_niveau2 = @pereId AND oa_antecedent_niveau = 3 ORDER BY oa_antecedent_ordre_affichage3"
            Case Else
                Return
        End Select

        'Les antécédents du niveau et tous leurs fils, en une seule lecture
        Dim lus As New DataSet()
        Using con As New SqlConnection(GetConnectionString())
            Dim sql As String = Selection & filtre & ";"
            If filtreFils <> "" Then sql &= Selection & filtreFils & ";"
            Using da As New SqlDataAdapter(New SqlCommand(sql, con))
                da.SelectCommand.Parameters.AddWithValue("@patientId", SelectedPatient.PatientId)
                da.SelectCommand.Parameters.AddWithValue("@pereId", AntecedentIdPere)
                da.Fill(lus)
            End Using
        End Using

        Dim ordres As New List(Of KeyValuePair(Of Integer, Integer))
        Dim ordreAffichage As Integer = 0
        For Each antecedent As DataRow In lus.Tables(0).Rows
            ordreAffichage += 20
            Dim antecedentId As Integer = CInt(antecedent("oa_antecedent_id"))
            ordres.Add(New KeyValuePair(Of Integer, Integer)(antecedentId, ordreAffichage))
            If filtreFils = "" Then Continue For
            For Each fils As DataRow In lus.Tables(1).Rows
                If CInt(Coalesce(fils(colonnePere), 0)) = antecedentId Then
                    ordres.Add(New KeyValuePair(Of Integer, Integer)(CInt(fils("oa_antecedent_id")), ordreAffichage))
                End If
            Next
        Next
        UpdateAntecedents(ordres)
    End Sub

    'Enregistre ces ordres d'affichage (antécédent -> ordre) en un seul envoi : tous ou aucun
    Private Sub UpdateAntecedents(ordres As List(Of KeyValuePair(Of Integer, Integer)))
        CodeRetour = True
        If NiveauAntecedentAOrdonner < 1 OrElse NiveauAntecedentAOrdonner > 3 OrElse ordres.Count = 0 Then Return

        'Valeurs entières, donc sûres dans le texte de la requête
        Dim sql As New System.Text.StringBuilder()
        For Each ordre In ordres
            sql.AppendLine("UPDATE oasis.oa_antecedent SET oa_antecedent_ordre_affichage" & NiveauAntecedentAOrdonner.ToString &
                           " = " & ordre.Value.ToString & " WHERE oa_antecedent_id = " & ordre.Key.ToString & ";")
        Next

        Try
            Using con As New SqlConnection(GetConnectionString())
                con.Open()
                Using transaction = con.BeginTransaction()
                    Using cmd As New SqlCommand(sql.ToString(), con, transaction)
                        cmd.ExecuteNonQuery()
                    End Using
                    transaction.Commit()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            CodeRetour = False
        End Try
    End Sub

    Private Sub RadAntecedentDataGridView_CellClick(sender As Object, e As Telerik.WinControls.UI.GridViewCellEventArgs) Handles RadAntecedentDataGridView.CellClick
        RadBtnConfirmerApres.Show()
        RadBtnConfirmerAvant.Show()
    End Sub

    Private Sub RadBtnAbandonner_Click(sender As Object, e As EventArgs) Handles RadBtnAbandonner.Click
        Me.CodeRetour = False
        Close()
    End Sub

    'Mise à jour de l'ordre des antécédents en base de données à partir de la valeur attribuée dans la DataGrid
    Private Sub AntecedentModificationOrdre()
        Dim ordres As New List(Of KeyValuePair(Of Integer, Integer))
        For i = 0 To iGridMax Step 1
            Dim ordreAffichage As Integer = RadAntecedentDataGridView.Rows(i).Cells("ordreAffichage").Value
            Dim AntecedentId As Integer = CInt(RadAntecedentDataGridView.Rows(i).Cells("antecedentId").Value)
            ordres.Add(New KeyValuePair(Of Integer, Integer)(AntecedentId, ordreAffichage))
        Next
        UpdateAntecedents(ordres)
    End Sub

    Private Sub RadBtnConfirmerApres_Click(sender As Object, e As EventArgs) Handles RadBtnConfirmerApres.Click
        Dim antecedentId As Integer
        Dim aRow As Integer = Me.RadAntecedentDataGridView.Rows.IndexOf(Me.RadAntecedentDataGridView.CurrentRow)
        If aRow >= 0 Then
            antecedentId = RadAntecedentDataGridView.Rows(aRow).Cells("antecedentId").Value
            NouveauOrdreAffichage = CInt(RadAntecedentDataGridView.Rows(aRow).Cells("ordreAffichage").Value) + 10
            'Ajout ligne présente dans l'entête
            RadAntecedentDataGridView.Rows.Add(TxtAntecedentAOrdonner.Text, NouveauOrdreAffichage.ToString, AntecedentIdaOrdonner.ToString)
            iGridMax += 1

            AntecedentModificationOrdre()
            If CodeRetour Then AntecedentReorganisationOrdre(NiveauAntecedentAOrdonner)
            If CodeRetour = True Then
                Close()
            End If
        End If
    End Sub

    Private Sub RadBtnConfirmerAvant_Click(sender As Object, e As EventArgs) Handles RadBtnConfirmerAvant.Click
        Dim antecedentId As Integer
        Dim aRow As Integer = Me.RadAntecedentDataGridView.Rows.IndexOf(Me.RadAntecedentDataGridView.CurrentRow)
        If aRow >= 0 Then
            antecedentId = RadAntecedentDataGridView.Rows(aRow).Cells("antecedentId").Value
            NouveauOrdreAffichage = CInt(RadAntecedentDataGridView.Rows(aRow).Cells("ordreAffichage").Value) - 10
            'Ajout ligne présente dans l'entête
            RadAntecedentDataGridView.Rows.Add(TxtAntecedentAOrdonner.Text, NouveauOrdreAffichage.ToString, AntecedentIdaOrdonner.ToString)
            iGridMax += 1

            AntecedentModificationOrdre()
            If CodeRetour Then AntecedentReorganisationOrdre(NiveauAntecedentAOrdonner)
            If CodeRetour = True Then
                Close()
            End If
        End If
    End Sub
End Class
