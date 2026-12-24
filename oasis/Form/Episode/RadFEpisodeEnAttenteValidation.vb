Imports System.Threading.Tasks
Imports Oasis_Common
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class RadFEpisodeEnAttenteValidation
    'Attente ressentie : part avec la construction de la fenêtre
    Private ReadOnly attente As New ChronoAttente("Validation médicale")
    Dim cgvDateDao As New CGVDateDao
    Dim cgvValenceDao As New CGVValenceDao

    'Numéro de la dernière lecture demandée : une réponse dépassée est ignorée
    Private derniereDemande As Integer

    Private Sub RadFEpisodeEnAttenteValidation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AfficheTitleForm(Me, "Episodes avec document(s) en attente de validation médicale", userLog)
    End Sub

    'La fenêtre s'affiche d'abord, la liste se remplit ensuite
    Private Sub RadFEpisodeEnAttenteValidation_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        ChargementEpisode()
    End Sub

    ''' <summary>Relit les deux listes en parallèle, hors du thread de l'interface, puis les affiche.</summary>
    Private Async Sub ChargementEpisode()
        derniereDemande += 1
        Dim demande = derniereDemande
        Dim lireEpisodes As Func(Of DataTable) = Function() New EpisodeDao().GetAllEpisodeEnAttenteValidation()
        Dim lireVaccins As Func(Of DataTable) = Function() New CGVDateDao().GetListToSign()
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim episodes = LectureParallele.Demarrer(lireEpisodes)
            Dim vaccins = LectureParallele.Demarrer(lireVaccins)
            Await Task.WhenAny(Task.WhenAll(episodes, vaccins))
            If IsDisposed OrElse demande <> derniereDemande Then Return
            AfficherEpisodes(LectureParallele.Prendre(episodes, lireEpisodes), LectureParallele.Prendre(vaccins, lireVaccins))
            attente.Terminer()
        Catch ex As Exception
            attente.Abandonner()
            If Not IsDisposed Then MessageBox.Show(ex.Message)
        Finally
            If Not IsDisposed AndAlso demande = derniereDemande Then Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub AfficherEpisodes(episodeDataTable As DataTable, cgvDates As DataTable)
        'Une ordonnance vaccinale et un épisode peuvent porter le même numéro
        Dim position As New PositionGrille(RadGridViewEpisode, "episode_id", "type_activite")
        RadGridViewEpisode.Rows.Clear()

        Dim iGrid As Integer = -1
        Dim rowCount As Integer = episodeDataTable.Rows.Count - 1
        Using New RemplissageGrille(RadGridViewEpisode)
            For i = 0 To rowCount Step 1
                iGrid += 1
                'Ajout d'une ligne au DataGridView
                RadGridViewEpisode.Rows.Add(iGrid)
                'Alimentation du DataGridView
                RadGridViewEpisode.Rows(iGrid).Cells("episode_id").Value = episodeDataTable.Rows(i)("episode_id")
                RadGridViewEpisode.Rows(iGrid).Cells("patient_id").Value = episodeDataTable.Rows(i)("patient_id")
                RadGridViewEpisode.Rows(iGrid).Cells("type_activite").Value = Coalesce(episodeDataTable.Rows(i)("type_activite"), "")
                If RadGridViewEpisode.Rows(iGrid).Cells("type_activite").Value = "" Then
                    RadGridViewEpisode.Rows(iGrid).Cells("type_activite").Value = Coalesce(episodeDataTable.Rows(i)("type"), "")
                End If

                Dim dateCreation As Date = Coalesce(episodeDataTable.Rows(i)("date_creation"), Nothing)
                If dateCreation <> Nothing Then
                    RadGridViewEpisode.Rows(iGrid).Cells("dateCreation").Value = dateCreation.ToString("dd/MM/yyyy")
                    RadGridViewEpisode.Rows(iGrid).Cells("heureCreation").Value = dateCreation.ToString("HH:mm")
                Else
                    RadGridViewEpisode.Rows(iGrid).Cells("dateCreation").Value = ""
                    RadGridViewEpisode.Rows(iGrid).Cells("heureCreation").Value = ""
                End If

                RadGridViewEpisode.Rows(iGrid).Cells("site").Value = Coalesce(episodeDataTable.Rows(i)("oa_site_description"), "")
                Dim patientDateNaissance As Date = Coalesce(episodeDataTable.Rows(i)("oa_patient_date_naissance"), Nothing)
                RadGridViewEpisode.Rows(iGrid).Cells("dateNaissance").Value = Coalesce(patientDateNaissance.ToString("dd.MM.yyyy"), Nothing)
                Dim patientNom As String = Coalesce(episodeDataTable.Rows(i)("oa_patient_nom"), "")
                Dim patientPrenom As String = Coalesce(episodeDataTable.Rows(i)("oa_patient_prenom"), "")
                RadGridViewEpisode.Rows(iGrid).Cells("patient").Value = patientPrenom & " " & patientNom

                Dim ordonnanceId As Long = Coalesce(episodeDataTable.Rows(i)("oa_ordonnance_id"), 0)
                If ordonnanceId <> 0 Then
                    RadGridViewEpisode.Rows(iGrid).Cells("ordonnance").Value = True
                Else
                    RadGridViewEpisode.Rows(iGrid).Cells("ordonnance").Value = False
                End If
                RadGridViewEpisode.Rows(iGrid).Cells("nombreSousEpisode").Value = Coalesce(episodeDataTable.Rows(i)("TotalSSP"), 0)
                RadGridViewEpisode.Rows(iGrid).Cells("nombreSousEpisodeReponse").Value = Coalesce(episodeDataTable.Rows(i)("TotalSER"), 0)
            Next
        End Using

        Dim rowCount2 As Integer = cgvDates.Rows.Count - 1
        Using New RemplissageGrille(RadGridViewEpisode)
            For i = 0 To rowCount2 Step 1
                iGrid += 1
                RadGridViewEpisode.Rows.Add(iGrid)
                RadGridViewEpisode.Rows(iGrid).Cells("episode_id").Value = cgvDates.Rows(i)("id")
                RadGridViewEpisode.Rows(iGrid).Cells("patient_id").Value = cgvDates.Rows(i)("patient")
                RadGridViewEpisode.Rows(iGrid).Cells("type_activite").Value = "ORDONNANCE_VACCINAL"
                RadGridViewEpisode.Rows(iGrid).Cells("patient").Value = cgvDates.Rows(i)("oa_patient_prenom") & " " & cgvDates.Rows(i)("oa_patient_nom")
                Dim patientDateNaissance As Date = Coalesce(cgvDates.Rows(i)("oa_patient_date_naissance"), Nothing)
                RadGridViewEpisode.Rows(iGrid).Cells("dateNaissance").Value = Coalesce(patientDateNaissance.ToString("dd.MM.yyyy"), Nothing)
                RadGridViewEpisode.Rows(iGrid).Cells("ordonnance").Value = True
                RadGridViewEpisode.Rows(iGrid).Cells("nombreSousEpisode").Value = "0"
                RadGridViewEpisode.Rows(iGrid).Cells("nombreSousEpisodeReponse").Value = "0"
            Next
        End Using
        position.Restaurer()
    End Sub

    Private Sub RadBtnAbandon_Click(sender As Object, e As EventArgs) Handles RadBtnAbandon.Click
        Close()
    End Sub

    Private Sub MasterTemplate_CellDoubleClick(sender As Object, e As Telerik.WinControls.UI.GridViewCellEventArgs) Handles RadGridViewEpisode.CellDoubleClick
        Dim patientDao As New PatientDao
        If RadGridViewEpisode.CurrentRow IsNot Nothing Then
            Dim aRow As Integer = Me.RadGridViewEpisode.Rows.IndexOf(Me.RadGridViewEpisode.CurrentRow)
            If aRow >= 0 Then
                Me.Enabled = False
                Cursor.Current = Cursors.WaitCursor
                Dim episodeId As Integer = RadGridViewEpisode.Rows(aRow).Cells("episode_id").Value
                Dim patientId As Integer = RadGridViewEpisode.Rows(aRow).Cells("patient_id").Value
                Dim patient As Patient
                patient = patientDao.GetPatient(patientId)
                If RadGridViewEpisode.Rows(aRow).Cells("type_activite").Value = "ORDONNANCE_VACCINAL" Then
                    Dim valences = cgvValenceDao.GetListFromPatient(patientId)
                    Dim relations = cgvDateDao.GetRelationListFromPatient(patientId)
                    Dim enableValence = New List(Of CGVValence)
                    For Each valence As CGVValence In valences
                        If relations.Any(Function(myObject) myObject.Valence = valence.Valence AndAlso myObject.Date = episodeId) Then
                            enableValence.Add(valence)
                        End If
                    Next
                    Using radFCPV As New RadFVaccinInfo
                        radFCPV.SelectedPatient = patient
                        radFCPV.SelectedCGVDate = cgvDateDao.GetById(episodeId)
                        radFCPV.SelectedValences = enableValence
                        radFCPV.ShowDialog()
                    End Using
                Else
                    Using vRadFEpisodeDetail As New RadFEpisodeDetail
                        vRadFEpisodeDetail.SelectedEpisodeId = episodeId
                        vRadFEpisodeDetail.SelectedPatient = Patient
                        vRadFEpisodeDetail.RendezVousId = 0
                        vRadFEpisodeDetail.UtilisateurConnecte = userLog
                        vRadFEpisodeDetail.ShowDialog()
                    End Using
                End If
                Me.Enabled = True
                ChargementEpisode()
            End If
        End If
    End Sub

    Private Sub MasterTemplate_CellFormatting(sender As Object, e As Telerik.WinControls.UI.CellFormattingEventArgs) Handles RadGridViewEpisode.CellFormatting
        If TypeOf e.Row Is GridViewDataRowInfo Then
            Try
                e.CellElement.ToolTipText = e.CellElement.Text
            Catch ex As Exception

            End Try
        End If
        ' --- on enleve le carre des checkbox
        Dim checkBoxCell As GridCheckBoxCellElement = TryCast(e.CellElement, GridCheckBoxCellElement)
        If checkBoxCell IsNot Nothing Then
            Dim editor As RadCheckBoxEditor = TryCast(checkBoxCell.Editor, RadCheckBoxEditor)
            Dim element As RadCheckBoxEditorElement = TryCast(editor.EditorElement, RadCheckBoxEditorElement)
            element.Checkmark.Border.Visibility = ElementVisibility.Collapsed
            element.Checkmark.Fill.Visibility = ElementVisibility.Collapsed
            element.Checkmark.CheckElement.ForeColor = Color.Red
        End If
    End Sub

    Private Sub RadBtnRefresh_Click(sender As Object, e As EventArgs) Handles RadBtnRefresh.Click
        ChargementEpisode()
    End Sub
End Class
