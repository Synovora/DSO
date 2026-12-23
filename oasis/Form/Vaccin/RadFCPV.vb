Imports System.Collections.Specialized
Imports Telerik.WinControls.UI
Imports Oasis_Common
Imports System.Text.RegularExpressions

Public Class RadFCPV
    Property Patient As Patient

    ReadOnly cgvValenceDao As New CGVValenceDao
    ReadOnly cgvDateDao As New CGVDateDao
    ReadOnly userDao As New UserDao
    ReadOnly vaccinDao As New VaccinDao
    ReadOnly rorDao As RorDao = New RorDao

    Dim valences As List(Of CGVValence)
    Dim relations As New List(Of RelationValenceDate)
    Dim cgvDates As List(Of CGVDate)
    'Le filtre initial ne recharge pas la grille : Load le fait juste après
    Private enOuverture As Boolean

    Private Sub RadFATCListe_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AfficheTitleForm(Me, "Vaccin - Calendrier Personnalise", userLog)
        enOuverture = True
        RBDateAll.CheckState = True
        enOuverture = False

        ChargementEtatCivil()
        enOuverture = True
        ChargementValence() 'charge aussi les dates
        enOuverture = False
    End Sub

    Private Sub ChargementEtatCivil()
        LblPatientNIR.Text = Patient.PatientNir.ToString
        LblPatientPrenom.Text = Patient.PatientPrenom
        LblPatientNom.Text = Patient.PatientNom
        LblPatientAge.Text = Patient.PatientAge
        LblDateNaissance.Text = Patient.PatientDateNaissance.ToString("dd.MM.yyyy")
        LblPatientGenre.Text = Patient.PatientGenre
        LblPatientSite.Text = Environnement.Table_site.GetSiteDescription(Patient.PatientSiteId)
        LblPatientDateMaj.Text = Patient.PatientSyntheseDateMaj.ToString("dd.MM.yyyy")

        DTPStart.Format = DateTimePickerFormat.Custom
        DTPStart.CustomFormat = "dd/MM/yyyy"
        DTPStart.Value = Patient.PatientDateNaissance
        DTPStart.MinDate = Patient.PatientDateNaissance
        DTPStart.MaxDate = DateAndTime.Now()

        DTPEnd.Format = DateTimePickerFormat.Custom
        DTPEnd.CustomFormat = "dd/MM/yyyy"
        DTPEnd.Value = DateAndTime.Now()
        DTPEnd.MaxDate = DateAndTime.Now()
        DTPEnd.MinDate = Patient.PatientDateNaissance

        LblALD.Hide()
        Dim StringTooltip As String
        Dim aldDao As New AldDao
        StringTooltip = aldDao.DateFinALD(Patient.PatientId)
        If StringTooltip <> "" Then
            LblALD.Show()
            ToolTip.SetToolTip(LblALD, StringTooltip)
        End If
    End Sub

    Private Sub ChargementValence()
        Grid.Columns.Clear()
        'À l'ouverture, griser puis rétablir chaque contrôle coûtait plus que le chargement
        If Not enOuverture Then Me.Enabled = False
        Cursor.Current = Cursors.WaitCursor
        Dim iGrid As Integer = 2
        Grid.Columns.Add("id")
        Grid.Columns(0).IsVisible = False
        Grid.Columns.Add("Date operateur")
        Grid.Columns(1).Width = 220
        Grid.Columns(1).TextAlignment = DataGridViewContentAlignment.MiddleCenter
        Grid.Columns.Add("Realise le/par")
        Grid.Columns(2).Width = 220
        Grid.Columns(2).TextAlignment = DataGridViewContentAlignment.MiddleCenter
        Grid.Columns.Add("Age")
        Grid.Columns(3).Width = 100
        Grid.Columns(3).TextAlignment = DataGridViewContentAlignment.MiddleCenter

        valences = cgvValenceDao.GetListFromPatient(Patient.PatientId)
        If (valences.Count = 0) Then
            BtnImport.Visible = True
        Else
            BtnImport.Visible = False
        End If
        For Each valence As CGVValence In valences
            iGrid += 1
            Grid.Columns.Add(valence.Code)
            Grid.Columns(iGrid).Width = 60
            Grid.Columns(iGrid).TextAlignment = ContentAlignment.MiddleCenter
        Next
        Grid.Enabled = True
        ChargementDate()
        Cursor.Current = Cursors.Default
        Me.Enabled = True
    End Sub

    Private Sub ChargementDate()
        If Not enOuverture Then Me.Enabled = False
        Cursor.Current = Cursors.WaitCursor
        Grid.Rows.Clear()
        TextDay.Text = ""
        TextMonth.Text = ""
        TextYear.Text = ""
        Dim iGrid As Integer = 0

        cgvDates = cgvDateDao.GetListFromPatient(Patient.PatientId)
        relations = cgvDateDao.GetRelationListFromPatient(Patient.PatientId)
        cgvDates.Sort(Function(x, y) x.Days - y.Days)
        'Réalisations de tout le calendrier en une requête, au lieu d'une par date
        Dim realisationsParDate = vaccinDao.GetVaccinProgramRelationsParDate(Patient.PatientId)
        'Vaccinateurs de tout le calendrier, en une requête chacun
        Dim realisationsLues = realisationsParDate.Values.SelectMany(Function(liste) liste).ToList()
        CacheUtilisateur.Precharger(cgvDates.Select(Function(d) d.OperatedBy).Concat(realisationsLues.Select(Function(r) r.RealisationOperator)))
        Dim rors = rorDao.GetRorsByIds(realisationsLues.Where(Function(r) r.RealisationOperatorRor <> 0).Select(Function(r) r.RealisationOperatorRor))
        Using New RemplissageGrille(Grid)
            For Each cgvDate As CGVDate In cgvDates
                Dim actualRelations = relations.FindAll(Function(myObject) myObject.Date = cgvDate.Id)
                If (RBDateActif.CheckState AndAlso actualRelations.Count = 0) OrElse (RBDateInactif.CheckState AndAlso actualRelations.Count > 0) Then
                    Continue For
                End If
                Grid.Rows.Add(iGrid)
                Grid.Rows(iGrid).Cells(0).Value = cgvDate.Id
                Grid.Rows(iGrid).Cells(1).Value = If(cgvDate.OperatedDate <> Nothing AndAlso cgvDate.OperatedBy <> Nothing, String.Format("{0} - {1}", cgvDate.OperatedDate.ToShortDateString(), GetProfilUserString(CacheUtilisateur.Lire(cgvDate.OperatedBy))), "+")

                Dim realisations As List(Of VaccinProgramRelation) = Nothing
                Dim VaccinProgram = If(realisationsParDate.TryGetValue(cgvDate.Id, realisations), realisations(0), Nothing)
                Dim Text = ""
                If (VaccinProgram IsNot Nothing AndAlso VaccinProgram.RealisationDate <> Nothing) Then
                    If (VaccinProgram.RealisationOperator <> Nothing) Then
                        Text = GetProfilUserString(CacheUtilisateur.Lire(VaccinProgram.RealisationOperator))
                    ElseIf (VaccinProgram.RealisationOperatorRor <> Nothing) Then
                        Text = GetProfilUserString(RorLu(rors, VaccinProgram.RealisationOperatorRor))
                    ElseIf (VaccinProgram.RealisationOperatorText <> Nothing) Then
                        Text = VaccinProgram.RealisationOperatorText
                    End If
                    Grid.Rows(iGrid).Cells(2).Value = String.Format("{0} - {1}", VaccinProgram.RealisationDate.ToShortDateString(), Text)
                End If

                Grid.Rows(iGrid).Cells(3).Value = CGVDate.DaysToDate(cgvDate.Days)
                For Each actualRelation As RelationValenceDate In actualRelations
                    Dim valence = valences.Find(Function(myObject) myObject.Valence = actualRelation.Valence)
                    If actualRelation.Status = 0 Then
                        Grid.Rows(iGrid).Cells(Grid.Columns.IndexOf(valence.Code)).Value = "○"
                    ElseIf actualRelation.Status = 1 Then
                        Grid.Rows(iGrid).Cells(Grid.Columns.IndexOf(valence.Code)).Value = "✓"
                        Grid.Rows(iGrid).Cells(Grid.Columns.IndexOf(valence.Code)).Style.ForeColor = Color.Green
                    ElseIf actualRelation.Status = 2 Then
                        Grid.Rows(iGrid).Cells(Grid.Columns.IndexOf(valence.Code)).Value = "✗"
                        Grid.Rows(iGrid).Cells(Grid.Columns.IndexOf(valence.Code)).Style.ForeColor = Color.Red
                    End If
                Next
                iGrid += 1
            Next
        End Using
        Grid.Enabled = True
        Cursor.Current = Cursors.Default
        Me.Enabled = True
    End Sub

    Private Sub Grid_ToolTipTextNeeded(ByVal sender As Object, ByVal e As Telerik.WinControls.ToolTipTextNeededEventArgs) Handles Grid.ToolTipTextNeeded
        Dim dataCell As GridDataCellElement = TryCast(sender, GridDataCellElement)
        If TryCast(sender, GridHeaderCellElement) IsNot Nothing AndAlso sender.ColumnIndex - 4 >= 0 Then
            e.ToolTipText = valences(sender.ColumnIndex - 4).Description
        ElseIf dataCell IsNot Nothing Then
            Dim textPart As New TextPart(dataCell)
            Dim size As SizeF = textPart.Measure(New SizeF(Single.PositiveInfinity, Single.PositiveInfinity))
            Dim sizeInCell As SizeF = textPart.Measure(New SizeF(dataCell.ColumnInfo.Width, Single.PositiveInfinity))
            Dim toolTipText As String = Nothing
            Dim cellWidth As Single = dataCell.ColumnInfo.Width

            If TypeOf dataCell.MasterTemplate.ViewDefinition Is HtmlViewDefinition Then
                cellWidth = (CType(dataCell.TableElement.ViewElement.RowLayout, HtmlViewRowLayout)).GetArrangeInfo(dataCell.ColumnInfo).Bounds.Width - dataCell.BorderWidth * 2
            End If

            Dim cellHeight As Single = dataCell.Size.Height - dataCell.BorderWidth * 2

            If size.Width > cellWidth OrElse cellHeight < sizeInCell.Height Then
                toolTipText = dataCell.Text
            End If

            e.ToolTipText = toolTipText
        End If
    End Sub

    Public Shared Function IsNumeric(input As String) As Boolean
        Return Regex.IsMatch(input.Trim, "^\d+$")
    End Function

    Shared Function IsValid(ByVal value As String, min As Long, max As Long) As Long
        Dim inputAsInteger As Integer = 0
        If Integer.TryParse(value, inputAsInteger) Then
            Return Math.Min(Math.Max(inputAsInteger, min), max)
        End If
        Return 0
    End Function

    Private Sub BtnDateAdd_Click(sender As Object, e As EventArgs) Handles BtnDateAdd.Click
        Dim d, m, y
        Integer.TryParse(TextDay.Text, d)
        Integer.TryParse(TextMonth.Text, m)
        Integer.TryParse(TextYear.Text, y)

        Dim days = Oasis_Common.CGVDate.DateToDays(d, m, y)
        If days = 0 Then
            MessageBox.Show("Veuillez rentrer une date", "Calendrier", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return
        End If

        Dim cgvDate = New CGVDate With {
        .Days = days,
        .Patient = Patient.PatientId
        }

        If cgvDateDao.GetByDaysPatient(cgvDate) Is Nothing AndAlso cgvDateDao.Create(cgvDate) Then
            ChargementDate()
        Else
            MessageBox.Show("Cette date est deja existante", "Calendrier", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub BtnDateDelete_Click(sender As Object, e As EventArgs) Handles BtnDateDelete.Click
        Dim aRow As Integer = Grid.Rows.IndexOf(Grid.CurrentRow)
        If aRow >= 0 Then
            Dim cgvDateId As String = Grid.Rows(aRow).Cells(0).Value
            Dim actualRelations = relations.FindAll(Function(myObject) myObject.Date = cgvDateId)
            Dim index = 1
            For Each Col In Grid.Columns
                If Grid.CurrentRow.Cells(index).Value IsNot Nothing Then
                    Dim result As DialogResult = MessageBox.Show("Pour cette date des valences ont été programmées, etes-vous sure de vouloir supprimer cette date", "Calendrier", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If result = DialogResult.Yes Then
                        Exit For
                    ElseIf result = DialogResult.No Then
                        Return
                    End If
                End If
                index += 1
            Next

            cgvDateDao.Delete(New CGVDate() With {.Id = cgvDateId})
            ChargementValence()
        End If
    End Sub

    Private Sub RadButtonEditValence_Click(sender As Object, e As EventArgs) Handles RadButtonEditValence.Click
        Using form As New RadFValenceSelecteur
            form.Patient = Patient
            form.ShowDialog()
            If form.IsUpdated Then
                ChargementValence()
            End If
        End Using
    End Sub

    Private Sub Grid_Click(sender As Object, ByVal e As GridViewCellEventArgs) Handles Grid.CellClick
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim dateRow As Integer = e.RowIndex
            Dim valenceCol As Integer = e.ColumnIndex

            If dateRow >= 0 AndAlso valenceCol >= 4 Then
                Dim mydate = cgvDates(dateRow)
                Dim valence = valences(valenceCol - 4)

                If e.Row.Cells(2).Value = "" Then
                    If (cgvDateDao.GetRelationIfExist(New RelationValenceDate() With {.Date = mydate.Id, .Valence = valence.Valence, .Patient = Patient.PatientId}) IsNot Nothing) Then
                        cgvDateDao.DeleteRelation(New RelationValenceDate() With {.Date = mydate.Id, .Valence = valence.Valence, .Patient = Patient.PatientId})
                    Else
                        cgvDateDao.CreateRelation(New RelationValenceDate() With {.Date = mydate.Id, .Valence = valence.Valence, .Patient = Patient.PatientId})
                    End If
                    ChargementValence()
                Else
                    MessageBox.Show("Vaccin(s) administré(s), modification impossible.", "Modification Impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            ElseIf dateRow >= 0 AndAlso valenceCol <= 1 Then
                Me.Enabled = False
                Cursor.Current = Cursors.WaitCursor

                Dim aRow As Integer = Grid.Rows.IndexOf(Grid.CurrentRow)
                If aRow >= 0 Then
                    Dim enableValence = New List(Of CGVValence)
                    For Each valence As CGVValence In valences
                        If relations.Any(Function(myObject) myObject.Valence = valence.Valence AndAlso myObject.Date = Convert.ToInt64(Grid.Rows(aRow).Cells(0).Value)) Then
                            enableValence.Add(valence)
                        End If
                    Next

                    Using radFCPV As New RadFVaccinInfo
                        radFCPV.SelectedPatient = Patient
                        radFCPV.SelectedCGVDate = cgvDates.Find(Function(x) x.Id = Convert.ToInt64(Grid.Rows(aRow).Cells(0).Value))
                        radFCPV.SelectedValences = enableValence
                        radFCPV.ShowDialog()
                        If radFCPV.CodeRetour Then
                            ChargementDate()
                        End If
                    End Using
                End If

                Me.Enabled = True
                Cursor.Current = Cursors.Default
            End If
        End If
    End Sub

    Private Sub RadChkPatientTous_ToggleStateChanged(sender As Object, args As Telerik.WinControls.UI.StateChangedEventArgs) Handles RBDateAll.ToggleStateChanged, RBDateActif.ToggleStateChanged, RBDateInactif.ToggleStateChanged
        If enOuverture Then Return

        If RBDateAll.CheckState = CheckState.Checked OrElse RBDateActif.CheckState = CheckState.Checked OrElse RBDateInactif.CheckState = CheckState.Checked Then
            Application.DoEvents()
            ChargementValence()
        End If

    End Sub

    Private Sub BtnImport_Click(sender As Object, e As EventArgs) Handles BtnImport.Click
        Me.Enabled = False
        Cursor.Current = Cursors.WaitCursor
        'If (valences.Count = 0) Then
        valences = cgvValenceDao.GetListFromPatient(0)
        For Each valence As CGVValence In valences
            Dim newValence = valence
            newValence.Patient = Patient.PatientId
            cgvValenceDao.Create(newValence)
        Next
        valences = cgvValenceDao.GetListFromPatient(Patient.PatientId)
        'End If
        'If (cgvDates.Count = 0) Then
        cgvDates = cgvDateDao.GetListFromPatient(0)
        relations = cgvDateDao.GetRelationListFromPatient(0)
        Dim joursDesDates As New Dictionary(Of Long, Long)
        For Each cgvDate As CGVDate In cgvDates
            joursDesDates(cgvDate.Id) = cgvDate.Days
            If relations.Any(Function(x) x.Date = cgvDate.Id) Then
                Dim newDate = cgvDate
                newDate.Patient = Patient.PatientId
                cgvDateDao.Create(newDate)
            End If
        Next
        cgvDates = cgvDateDao.GetListFromPatient(Patient.PatientId)
        'End If
        'Correspondance date générale -> date du patient (même nombre de jours), établie sur
        'les listes déjà lues au lieu de deux lectures par relation
        Dim datesDuPatient As New Dictionary(Of Long, Long)
        For Each cgvDate As CGVDate In cgvDates
            If Not datesDuPatient.ContainsKey(cgvDate.Days) Then datesDuPatient(cgvDate.Days) = cgvDate.Id
        Next
        For Each relation As RelationValenceDate In relations
            cgvDateDao.CreateRelation(New RelationValenceDate With {
                    .Date = datesDuPatient(joursDesDates(relation.Date)),
                    .Valence = relation.Valence,
                    .Patient = Patient.PatientId
                 })
        Next
        MessageBox.Show("Importation des donnees depuis le calendrier general", "Calendrier", MessageBoxButtons.OK, MessageBoxIcon.Information)
        BtnImport.Visible = False
        Me.Enabled = True
        Cursor.Current = Cursors.Default
        ChargementValence()
    End Sub

    Private Sub BtnCarnet_Click(sender As Object, e As EventArgs) Handles BtnCarnet.Click
        Cursor.Current = Cursors.WaitCursor
        Try
            Dim printPdf As New PrtCarnetVaccinal
            printPdf.startDate = DTPStart.Value
            printPdf.endDate = DTPEnd.Value
            printPdf.SelectedPatient = Patient
            printPdf.PrintDocument()
        Catch ex As Exception
            MessageBox.Show(ex.Message())
        End Try
        Cursor.Current = Cursors.Default
    End Sub

    Private Sub BtnSendMail_Click(sender As Object, e As EventArgs) Handles BtnSendMail.Click
        ' -- 1) creation du tableau de byte représentant l'ordonnance en pdf
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False
        Dim tblByte As Byte()
        Try
            Dim printPdf As New PrtCarnetVaccinal
            printPdf.startDate = DTPStart.Value
            printPdf.endDate = DTPEnd.Value
            printPdf.SelectedPatient = Patient
            tblByte = printPdf.ExportDocumenttoPdfBytes()
        Catch ex As Exception
            MessageBox.Show(ex.Message())
            Me.Enabled = True
            Return
        Finally
            Cursor.Current = Cursors.Default
        End Try

        Dim mailOasis As New MailOasis(ParametreMail.TypeMailParams.CARNET_VACCINAL, Patient)
        mailOasis.Contenu = tblByte
        mailOasis.Filename = "CarnetVaccinalPatient.pdf"

        Try
            Cursor.Current = Cursors.WaitCursor
            Using frm = New FrmMailSousEpisodeOuSynthese(Patient, Nothing, mailOasis)
                frm.ShowDialog()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            Cursor.Current = Cursors.Default
            Me.Enabled = True
        End Try
    End Sub

End Class
