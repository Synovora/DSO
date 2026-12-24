Imports System.IO
Imports Oasis_Common
Imports Oasis_Common.ParametreMail
Imports Telerik.WinControls.Enumerations
Imports Telerik.WinControls.UI
Imports Telerik.WinForms.Documents.FormatProviders.OpenXml.Docx
Imports Telerik.WinForms.Documents.FormatProviders.Pdf

Public Class FrmMailSousEpisodeOuSynthese

    Dim mailOasis As MailOasis
    Dim patient As Patient
    Dim sousEpisode As SousEpisode

    Dim adrSiege As String = ""

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="patient"></param>
    ''' <param name="mailOasis"></param>
    Sub New(patient As Patient, objet As Object, mailOasis As MailOasis)

        ' Cet appel est requis par le concepteur.
        InitializeComponent()

        Select Case mailOasis.Type
            Case ParametreMail.TypeMailParams.CARNET_VACCINAL
                Me.Text = "Envoi d'un carnet vaccinal par email"
            Case ParametreMail.TypeMailParams.SYNTHESE
                Me.Text = "Envoi d'une synthèse en email"
            Case ParametreMail.TypeMailParams.SOUS_EPISODE
                Me.Text = "Envoi d'un sous-épisode en email"
                Me.sousEpisode = TryCast(objet, SousEpisode)
        End Select

        ' -- Ajoutez une initialisation quelconque après l'appel InitializeComponent().
        AfficheTitleForm(Me, Me.Text, userLog)

        Me.mailOasis = mailOasis
        Me.patient = patient

        ' Ajoutez une initialisation quelconque après l'appel InitializeComponent().
        initFormulaire()


    End Sub

    Private Sub initFormulaire()
        refreshGrid()

        Me.TxtObjet.Text = Me.mailOasis.Subject
        Me.TxtBody.Text = Me.mailOasis.Body

        ' --------------------------------------------- patient
        If IsValidEmail(patient.PatientEmail) Then
            rbPatient.Text += " : " & patient.PatientEmail
            rbPatient.Tag = patient.PatientEmail
        Else
            rbPatient.Text += " : " & "Pas d'email paramétré !"
            rbPatient.Enabled = False
        End If

    End Sub

    Public Sub BtnValider_Click(sender As Object, e As EventArgs) Handles BtnValider.Click
        Dim isDejaOk As Boolean = False
        Dim tbl As String() = TxtTo.Text.Split(",")
        If tbl.Length > 1 Then
            If Not Dialogue.Confirmer("Envoyer à toutes ces adresses ?", "Envoyer à tous", String.Join(vbCrLf, tbl), entreeValide:=False) Then
                Return
            End If
            isDejaOk = True
        End If
        For Each adr In tbl
            If IsValidEmail(adr) = False Then
                Dialogue.Avertir("Une adresse n'est pas valide.", "Corrigez « " & adr.Trim() & " », puis réessayez.")
                Return
            End If
        Next

        If Trim(TxtObjet.Text) = "" Then
            Dialogue.Avertir("L'objet de l'email est vide.", "Ajoutez un objet avant d'envoyer.")
            Return
        End If

        If isDejaOk = False Then
            If Not Dialogue.Confirmer("Envoyer cet email ?", "Envoyer", "Destinataire : " & TxtTo.Text, entreeValide:=False) Then
                Return
            End If
        End If

        ' En cas d'échec, l'écran reste ouvert : le message saisi n'est pas perdu.
        If Me.Send() Then Me.Close()

    End Sub

    ''' <summary>Envoie l'email. Renvoie False si l'envoi a échoué, après l'avoir signalé.</summary>
    Public Function Send() As Boolean
        Try
            Me.Cursor = Cursors.WaitCursor
            Me.Enabled = False
            If mailOasis.Type = ParametreMail.TypeMailParams.SYNTHESE OrElse mailOasis.Type = ParametreMail.TypeMailParams.CARNET_VACCINAL Then
                Using Attente.Operation("Création du PDF")
                    mailOasis.ConvertToPdf()
                End Using
            End If
            With mailOasis
                .AliasFrom = ""
                .Body = TxtBody.Text
                .Subject = TxtObjet.Text
                .AddressTo = TxtTo.Text
            End With
            ' Le dossier concerné accompagne l'envoi : le serveur s'en sert pour
            ' reconnaître les destinataires légitimes et pour tracer.
            Using Attente.Operation("Envoi de l'email")
                mailOasis.Send(loginRequestLog, If(mailOasis.Patient Is Nothing, 0L, mailOasis.Patient.PatientId))
            End Using
            Notification.show("Email", "Email envoyé")
            Return True
        Catch ex As Exception
            Dialogue.Erreur(ex, "L'email n'a pas été envoyé.")
            Return False
        Finally
            Me.Enabled = True
            Me.Cursor = Cursors.Default
        End Try
    End Function

    Private Sub refreshGrid()
        Dim exId As Long, index As Integer = -1, exPosit = 0
        Dim parcourdDao = New ParcoursDao
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim data As DataTable = parcourdDao.GetAllEmailParcoursbyPatient(patient.PatientId)
            Dim numRowGrid As Integer = 0

            ' -- recup eventuelle precedente selectionnée
            If RadParcoursGrid.Rows.Count > 0 AndAlso Not IsNothing(Me.RadParcoursGrid.CurrentRow) Then
                exId = Me.RadParcoursGrid.CurrentRow.Cells("IdRor").Value
                exPosit = Me.RadParcoursGrid.CurrentRow.Index
            End If
            RadParcoursGrid.Rows.Clear()

            For Each row In data.Rows
                Dim newRow As GridViewRowInfo = RadParcoursGrid.Rows.NewRow()
                '------------------- Alimentation du DataGridView
                With newRow
                    .Cells("IdRor").Value = row("oa_ror_id")
                    If .Cells("idRor").Value = exId Then index = numRowGrid   ' position exact
                    If numRowGrid <= exPosit Then exPosit = numRowGrid     ' position approchée 
                    .Cells("specialite").Value = row("oa_r_specialite_description")
                    .Cells("nomIntervenant").Value = row("oa_ror_nom")
                    .Cells("email").Value = row("email")

                    ' -- on garnit le tag pour affichage tooltip
                    newRow.Tag = Coalesce(row("oa_r_specialite_description"), "") & vbCrLf &
                                 Coalesce(row("oa_ror_nom"), "") & vbCrLf &
                                 Coalesce(row("email"), "") & vbCrLf

                End With
                RadParcoursGrid.Rows.Add(newRow)
                numRowGrid += 1

            Next
            ' -- positionnement a la ligne la plus proche de la precedente
            If data.Rows.Count > 0 Then
                Me.RadParcoursGrid.CurrentRow = Nothing 'RadParcoursGrid.Rows(If(index >= 0, index, exPosit))
            End If
            Me.Cursor = Cursors.Default


        Catch err As Exception
            Dialogue.Erreur(err, "Les adresses des intervenants n'ont pas pu être chargées.")
        Finally
            Me.Cursor = Cursors.Default
        End Try


    End Sub

    Private Sub rbPatient_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles rbPatient.ToggleStateChanged
        If args.ToggleState = ToggleState.On Then
            Me.TxtTo.Text = rbPatient.Tag
        End If
    End Sub

    Private Sub MasterTemplate_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub RbParcours_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles RbParcours.ToggleStateChanged
        If args.ToggleState = ToggleState.On AndAlso Not (Me.RadParcoursGrid.CurrentRow Is Nothing _
                OrElse Me.RadParcoursGrid.Rows.Count = 0 _
                OrElse Me.RadParcoursGrid.CurrentRow.IsSelected = False) Then
            Me.TxtTo.Text = Me.RadParcoursGrid.CurrentRow.Cells("email").Value
        End If

    End Sub

    Private Sub RadParcoursGrid_Click(sender As Object, e As EventArgs) Handles RadParcoursGrid.Click
        If Not (Me.RadParcoursGrid.CurrentRow Is Nothing _
                OrElse Me.RadParcoursGrid.Rows.Count = 0 _
                OrElse Me.RadParcoursGrid.CurrentRow.IsSelected = False) Then
            RbParcours.CheckState = ToggleState.Off
            RbParcours.CheckState = ToggleState.On
        End If
    End Sub
End Class
