
Imports System.ComponentModel
Imports System.Threading.Tasks
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Localization
Imports Oasis_Common
Public Class FrmTacheMain
    'Attente ressentie : part avec la construction de la fenêtre
    Private ReadOnly attente As New ChronoAttente("Tâches")

    ' -- liste des RDV bindée
    Private lstAppointments As New BindingList(Of AppointmentOasis)()
    Private dateRefDeb As Date, dateRefFin As Date
    Private filterTache As FiltreTache = New FiltreTache()
    Private lstFonctionChoisie As List(Of Fonction) = New List(Of Fonction)

    Private tacheDao As TacheDao = New TacheDao
    Private chkATraite As Integer = 0        ' --  chk pour rafraichissement 
    Private ReadOnly pictos As New Dictionary(Of String, Image)

#Region "RAFRAICHISSEMENT"

    ''' <summary>Parties de l'écran lues en base.</summary>
    <Flags>
    Private Enum Volet
        ATraiter = 1
        EnCours = 2
        Emises = 4
        Agenda = 8
    End Enum

    ' -- vrai une fois le filtre par défaut lu : les événements levés avant, pendant la
    '    construction de l'écran, ne lisent rien
    Private chargementPret As Boolean = False
    Private rafraichissementsEnCours As Integer = 0
    ' -- numéro de la dernière demande par volet : une réponse arrivée après une demande
    '    plus récente (filtre ou date changés entre-temps) est ignorée
    Private ReadOnly demandes As New Dictionary(Of Volet, Integer)

    Private Function NouvelleDemande(volet As Volet) As Integer
        Dim numero As Integer = 0
        demandes.TryGetValue(volet, numero)
        demandes(volet) = numero + 1
        Return numero + 1
    End Function

    ''' <summary>Lance lecture une fois precedente finie, réussie ou non.</summary>
    Private Shared Async Function LireApres(precedente As Task, lecture As Func(Of DataTable)) As Task(Of DataTable)
        Await Task.WhenAny(precedente).ConfigureAwait(False)
        Return Await LectureParallele.Demarrer(lecture).ConfigureAwait(False)
    End Function

    ''' <summary>
    ''' Relit les volets demandés en parallèle, hors du thread de l'interface, puis les
    ''' affiche : la base est distante, et la fenêtre se figeait le temps de chaque
    ''' lecture. Chaque volet n'est lu qu'une fois par appel.
    ''' </summary>
    ''' <param name="chk">somme de contrôle des tâches à traiter si elle vient d'être lue, sinon -1</param>
    Private Async Sub Rafraichir(volets As Volet, Optional chk As Integer = -1)
        If Not chargementPret Then Return

        ' -- les tâches en cours de mes fonctions dépendent du même filtre que les tâches
        '    à traiter, et l'agenda de celui des tâches en cours
        If volets.HasFlag(Volet.ATraiter) AndAlso RadioTachesFonctionEnCours.IsChecked Then volets = volets Or Volet.EnCours
        If volets.HasFlag(Volet.EnCours) Then
            volets = volets Or Volet.Agenda
            dateRefDeb = RadScheduler1.ActiveView.StartDate
            dateRefFin = RadScheduler1.ActiveView.EndDate
        End If

        ' -- critères figés ici : l'utilisateur peut les changer pendant la lecture
        Dim fonctions As New List(Of Fonction)(lstFonctionChoisie)
        Dim filtre = filterTache
        Dim utilisateur = userLog
        Dim mesTaches As Boolean = RadioMesTachesEnCours.IsChecked
        Dim nonAttribuees As Boolean = RadChkNonAttribuee.Checked
        Dim emisesNonFinies As Boolean = RadioTacheEmiseEnCours.IsChecked
        Dim debut = dateRefDeb, fin = dateRefFin

        Dim lireATraiter As Func(Of DataTable) = Function() New TacheDao().GetAllTacheATraiter(fonctions, filtre)
        Dim lireChk As Func(Of Integer) = Function() New TacheDao().GetAllTacheATraiterChk(fonctions, filtre)
        Dim lireEnCours As Func(Of DataTable) = Function() New TacheDao().GetAllTacheEnCours(mesTaches, fonctions, filtre, nonAttribuees, utilisateur)
        Dim lireEmises As Func(Of DataTable) = Function() New TacheDao().GetAllTacheEmise(emisesNonFinies, utilisateur)
        Dim lireAgenda As Func(Of DataTable) = Function() New TacheDao().GetAgendaMyRDV(debut, fin, mesTaches, fonctions, filtre, nonAttribuees, utilisateur)

        Dim aTraiter, enCours, emises, agenda As Task(Of DataTable)
        Dim chkLu As Task(Of Integer) = Nothing
        Dim noATraiter, noEnCours, noEmises, noAgenda As Integer
        aTraiter = Nothing : enCours = Nothing : emises = Nothing : agenda = Nothing

        rafraichissementsEnCours += 1
        Me.Cursor = Cursors.WaitCursor
        Try
            If volets.HasFlag(Volet.ATraiter) Then
                noATraiter = NouvelleDemande(Volet.ATraiter)
                ' -- somme de contrôle lue avant la liste : une tâche arrivée entre les deux
                '    est alors vue au prochain passage du timer, jamais manquée
                If chk = -1 Then chkLu = LectureParallele.Demarrer(lireChk)
                aTraiter = If(chkLu Is Nothing, LectureParallele.Demarrer(lireATraiter), LireApres(chkLu, lireATraiter))
            End If
            If volets.HasFlag(Volet.EnCours) Then
                noEnCours = NouvelleDemande(Volet.EnCours)
                enCours = LectureParallele.Demarrer(lireEnCours)
            End If
            If volets.HasFlag(Volet.Emises) Then
                noEmises = NouvelleDemande(Volet.Emises)
                emises = LectureParallele.Demarrer(lireEmises)
            End If
            If volets.HasFlag(Volet.Agenda) Then
                noAgenda = NouvelleDemande(Volet.Agenda)
                agenda = LectureParallele.Demarrer(lireAgenda)
            End If

            ' -- une lecture en échec est refaite par Prendre, qui peut proposer de réessayer
            Dim enAttente = New Task() {aTraiter, enCours, emises, agenda}.Where(Function(t) t IsNot Nothing).ToList()
            While enAttente.Count > 0
                Dim finie = Await Task.WhenAny(enAttente)
                enAttente.Remove(finie)
                If IsDisposed Then Return
                If finie Is aTraiter Then
                    If demandes(Volet.ATraiter) = noATraiter Then
                        Dim nouveauChk = If(chk <> -1, chk, LectureParallele.Prendre(chkLu, lireChk))
                        AfficherTachesATraiter(LectureParallele.Prendre(aTraiter, lireATraiter))
                        chkATraite = nouveauChk
                    End If
                ElseIf finie Is enCours Then
                    If demandes(Volet.EnCours) = noEnCours Then AfficherTachesEnCours(LectureParallele.Prendre(enCours, lireEnCours))
                ElseIf finie Is emises Then
                    If demandes(Volet.Emises) = noEmises Then AfficherTachesEmises(LectureParallele.Prendre(emises, lireEmises))
                ElseIf finie Is agenda Then
                    If demandes(Volet.Agenda) = noAgenda Then AfficherAgenda(LectureParallele.Prendre(agenda, lireAgenda))
                End If
            End While
            attente.Terminer()
        Catch err As Exception
            attente.Abandonner()
            If Not IsDisposed Then MsgBox(err.Message)
        Finally
            rafraichissementsEnCours -= 1
            If rafraichissementsEnCours = 0 AndAlso Not IsDisposed Then Me.Cursor = Cursors.Default
        End Try
    End Sub

#End Region

#Region "INITIALISATION"

    Sub New()

        ' Cet appel est requis par le concepteur.
        InitializeComponent()

        AfficheTitleForm(Me, "", userLog)

        ' Ajoutez une initialisation quelconque après l'appel InitializeComponent().
        Me.SplitContainerMain.Dock = DockStyle.Fill

        RadTacheToTreatGrid.Dock = DockStyle.Fill
        RadPanelGridATraiter.Dock = DockStyle.Fill
        RadTacheEmiseGrid.Dock = DockStyle.Fill
        ' -- permet de mettre toutes les popup standard grid en français
        RadGridLocalizationProvider.CurrentProvider = New FrenchRadGridViewLocalizationProvider()

        initScheduler()
        initChkBoxFonction()
        RadioTachesFonctionEnCours.CheckState = CheckState.Checked

        ' -- les données sont lues une fois la fenêtre affichée : voir FrmTacheMain_Shown
    End Sub

    ''' <summary>
    ''' Lit le filtre par défaut puis remplit les grilles et l'agenda. Fait dans le
    ''' constructeur, ce chargement retardait l'apparition de la fenêtre de tous ses
    ''' allers-retours vers la base.
    ''' </summary>
    Private Async Sub FrmTacheMain_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim utilisateur = userLog
            Dim lecture = LectureParallele.Demarrer(Function() LireFiltreInitial(utilisateur))
            Await Task.WhenAny(lecture)
            If IsDisposed Then Return
            filterTache = LectureParallele.Prendre(lecture, Function() LireFiltreInitial(utilisateur))
        Catch err As Exception
            attente.Abandonner()
            MsgBox(err.Message)
        Finally
            If Not IsDisposed Then Me.Cursor = Cursors.Default
        End Try
        If IsDisposed Then Return
        refreshPanelFilter()

        chargementPret = True
        Rafraichir(Volet.ATraiter Or Volet.EnCours)
        TimerRefreshTaches.Enabled = True
    End Sub

    Private Sub initScheduler()
        ' ---------------------------------------------- AGENDA
        ' localisation french
        SchedulerNavigatorLocalizationProvider.CurrentProvider = New FrenchSchedulerNavigatorLocalizationProvider
        RadSchedulerLocalizationProvider.CurrentProvider = New FrenchSchedulerLocalizationProvider
        Me.RadSchedulerNavigator1.SchedulerNavigatorElement.SearchTextBox.Visibility = ElementVisibility.Collapsed
        ' on met en step une journee par defaut
        RadScheduler1.GetDayView.DayCount = 1
        setStepScheduler()

        ' -- fixe les tailles du splitter par defaut
        SplitContainerMain.SplitPanels("SplitPanelGauche").SizeInfo.SizeMode = Telerik.WinControls.UI.Docking.SplitPanelSizeMode.Absolute
        SplitContainerMain.SplitPanels("SplitPanelGauche").SizeInfo.AbsoluteSize = New Size(450, 0)
        RadSplitContainer1.SplitPanels("SplitPanelTaches").SizeInfo.SizeMode = Telerik.WinControls.UI.Docking.SplitPanelSizeMode.Absolute
        RadSplitContainer1.SplitPanels("SplitPanelTaches").SizeInfo.AbsoluteSize = New Size(0, 250)

        ' -- ajout initial du handler de chgt de date debut
        AddHandler Me.RadScheduler1.ActiveView.PropertyChanged, AddressOf ActiveView_PropertyChanged

        ' --- init du binding de l'agenda
        initCustomBindingAgenda()
    End Sub

    Private Sub setStepScheduler()
        ' on met en step d'un quart d'heure la vue jour et semaine
        If RadScheduler1.ActiveViewType = SchedulerViewType.Day Then
            RadScheduler1.GetDayView.RangeFactor = ScaleRange.QuarterHour
            RadScheduler1.GetDayView.RulerStartScale = 7
            RadScheduler1.GetDayView.RulerEndScale = 21
        End If
        If RadScheduler1.ActiveViewType = SchedulerViewType.Week Then
            RadScheduler1.GetWeekView.RangeFactor = ScaleRange.QuarterHour
            RadScheduler1.GetWeekView.RulerStartScale = 7
            RadScheduler1.GetWeekView.RulerEndScale = 21
        End If
        If RadScheduler1.ActiveViewType = SchedulerViewType.Month Then
            RadScheduler1.GetMonthView.ShowFullMonth = True
        End If

    End Sub

    Private Sub initCustomBindingAgenda()
        'create_and_configure_a_scheduler_binding_source
        Dim dataSource As New SchedulerBindingDataSource()

        'mapper les properties au scheduler
        Dim appointmentMappingInfo As New AppointmentMappingInfo()
        appointmentMappingInfo.Start = "Start"
        appointmentMappingInfo.[End] = "End"
        appointmentMappingInfo.Summary = "Subject"
        appointmentMappingInfo.Description = "Description"
        appointmentMappingInfo.Location = "Location"
        appointmentMappingInfo.UniqueId = "Id"
        appointmentMappingInfo.Exceptions = "Exceptions"
        appointmentMappingInfo.BackgroundId = "BackgroundId"

        dataSource.EventProvider.Mapping = appointmentMappingInfo

        'assigne la generic List de CustomAppointment comme EventProvider data source
        dataSource.EventProvider.DataSource = lstAppointments
        Me.RadScheduler1.DataSource = dataSource

    End Sub

    ''' <summary>
    ''' creation dynamique et Initialisation des chkbox fonctions user
    ''' </summary>
    Private Sub initChkBoxFonction()
        ' --- checkboxs fonctions
        Dim x As Integer
        Dim y As Integer = -10
        Dim chkBox As RadCheckBox
        Dim fonction As Fonction

        For i = 0 To userLog.LstFonction.Count - 1

            fonction = userLog.LstFonction(i)
            ' -- creation dynamique et fix emplacement
            chkBox = New RadCheckBox()
            chkBox.Tag = fonction
            chkBox.Name = "CheckFonction_" & i
            chkBox.Text = fonction.Designation
            chkBox.Checked = True
            lstFonctionChoisie.Add(fonction)
            If (i Mod 3) = 0 Then
                If y > 0 AndAlso i > 0 Then
                    RadPanelCheckBoxFonction.Height += 15
                    RadPanelFiltre.Height += 15
                End If
                x = -132
                y = y + 15
            End If
            x += 140
            chkBox.Location = New Point(x, y)
            ' -- fix evenementiel
            RadPanelCheckBoxFonction.Controls.Add(chkBox)
            AddHandler chkBox.PropertyChanged, AddressOf CheckFonction_PropertyChanged

        Next

    End Sub

    ''' <summary>Filtre par défaut : l'unité sanitaire de l'utilisateur, et son site s'il en a un.</summary>
    Private Shared Function LireFiltreInitial(utilisateur As Utilisateur) As FiltreTache
        Dim filtre As New FiltreTache
        If utilisateur.UtilisateurUniteSanitaireId <> 0 Then
            Dim siteDao = New SiteDao
            Dim uniteSanitaire = New UniteSanitaireDao().getUniteSanitaireById(utilisateur.UtilisateurUniteSanitaireId)
            If utilisateur.UtilisateurSiteId <> 0 Then
                uniteSanitaire.AddSite(siteDao.getSiteById(utilisateur.UtilisateurSiteId))
            Else
                uniteSanitaire.LstSite = siteDao.getList(False, utilisateur.UtilisateurUniteSanitaireId)
            End If
            filtre.AddUniteSanitaire(uniteSanitaire)
        End If
        Return filtre
    End Function

#End Region

#Region "Agenda"
    Sub ActiveView_PropertyChanged(ByVal sender As Object, ByVal e As PropertyChangedEventArgs)
        'Console.WriteLine("ActiveView_PropertyChanged => " & e.PropertyName)
        'load the data here
        Select Case e.PropertyName
            Case "StartDate", "DayCount", "EndDate"
                refreshSchedulerVisible()
        End Select
    End Sub

    Private Sub RadScheduler1_ActiveViewChanging(sender As Object, e As SchedulerViewChangingEventArgs) Handles RadScheduler1.ActiveViewChanging
        Console.WriteLine("ActiveViewChanging : " & e.NewView.StartDate & "  - " & e.NewView.EndDate)

        ' -- mise en place du handler de startdate
        RemoveHandler e.OldView.PropertyChanged, AddressOf ActiveView_PropertyChanged
        AddHandler e.NewView.PropertyChanged, AddressOf ActiveView_PropertyChanged

        refreshScheduler(e.NewView.StartDate, e.NewView.EndDate)
    End Sub

    Private Sub RadScheduler1_ActiveViewChanged(sender As Object, e As SchedulerViewChangedEventArgs) Handles RadScheduler1.ActiveViewChanged
        setStepScheduler()  ' pas d'un quart d'heure ...etc
    End Sub

    Private Sub refreshSchedulerVisible()
        refreshScheduler(RadScheduler1.ActiveView.StartDate, RadScheduler1.ActiveView.EndDate)
    End Sub

    ''' <summary>Relit l'agenda si la période affichée a changé.</summary>
    Private Sub refreshScheduler(dateDebut As Date, dateFin As Date)
        If Not chargementPret Then Return
        If dateRefDeb.Equals(dateDebut) AndAlso dateRefFin.Equals(dateFin) Then Return
        dateRefDeb = dateDebut
        dateRefFin = dateFin
        Rafraichir(Volet.Agenda)
    End Sub

    Private Sub AfficherAgenda(data As DataTable)
        ' -- un seul signal à l'agenda, à la fin : il se recalculait à chaque rendez-vous ajouté
        lstAppointments.RaiseListChangedEvents = False
        Try
            lstAppointments.Clear()
            For Each row As DataRow In data.Rows
                lstAppointments.Add(New AppointmentOasis(row))
            Next
        Finally
            lstAppointments.RaiseListChangedEvents = True
            lstAppointments.ResetBindings()
        End Try
    End Sub

#End Region

#Region "Taches à traiter"
    ''' <summary>
    ''' Evenmentiel des Checkbox Fonction (abonnement de l'utilsateur pour filtrer tâches à traiter)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CheckFonction_PropertyChanged(sender As Object, e As PropertyChangedEventArgs)
        Select Case e.PropertyName
            Case "IsChecked"
                Dim chkbox As RadCheckBox
                lstFonctionChoisie.Clear()
                ' -- on refixe la liste des fonctions choisies
                For i = 0 To userLog.LstFonction.Count - 1
                    chkbox = RadPanelCheckBoxFonction.Controls.Item("CheckFonction_" & i)
                    If chkbox.Checked Then lstFonctionChoisie.Add(chkbox.Tag)
                Next

                ' -- refresh du grid
                Rafraichir(Volet.ATraiter)
        End Select
    End Sub

    Private Sub btnFiltre_Click(sender As Object, e As EventArgs) Handles btnFiltreTAT.Click
        ShowFiltre()
    End Sub

    Private Sub RadTextBox1_Click(sender As Object, e As EventArgs) Handles RadTextBox1.Click
        ShowFiltre()
    End Sub

    Private Sub ShowFiltre()
        If Not chargementPret Then Return
        Try
            Me.Enabled = False
            Using frmFiltreTacheATraiter = New FrmFiltreTacheATraiter(filterTache)
                frmFiltreTacheATraiter.Tag = filterTache
                frmFiltreTacheATraiter.ShowDialog()
                If Not frmFiltreTacheATraiter.filtreTacheNouveau Is Nothing Then
                    filterTache = frmFiltreTacheATraiter.filtreTacheNouveau
                    refreshPanelFilter()
                    Rafraichir(Volet.ATraiter)
                End If
            End Using
        Catch err As Exception
            MsgBox(err.Message())
        Finally
            Me.Enabled = True

        End Try
    End Sub

    Private Sub AfficherTachesATraiter(data As DataTable)
        Dim exId As Long, index As Integer = -1, exPosit = 0
        Dim dateRdv As Date, strToolTip As String
        RadTacheToTreatGrid.BeginUpdate()
        Try
            Dim numRowGrid As Integer = 0
            ' -- recup eventuelle precedente selectionnée
            If RadTacheToTreatGrid.Rows.Count > 0 AndAlso Not IsNothing(Me.RadTacheToTreatGrid.CurrentRow) Then
                exId = Me.RadTacheToTreatGrid.CurrentRow.Cells("id").Value
                exPosit = Me.RadTacheToTreatGrid.CurrentRow.Index
            End If
            RadTacheToTreatGrid.Rows.Clear()

            For Each row In data.Rows
                RadTacheToTreatGrid.Rows.Add(numRowGrid)
                '------------------- Alimentation du DataGridView
                With RadTacheToTreatGrid.Rows(numRowGrid)
                    .Cells("id").Value = row("id")
                    If .Cells("id").Value = exId Then index = numRowGrid   ' position exact
                    If numRowGrid <= exPosit Then exPosit = numRowGrid     ' position approchée 
                    .Cells("patient_nom").Value = row("patient_nom") + " " + row("patient_prenom")
                    .Cells("site_description").Value = row("site_description")
                    .Cells("typetache").Value = row("type") & If(row("nature") <> row("type"), "/" + row("nature"), "")
                    .Cells("typePicto").Value = getPictoType(.Cells("typetache").Value, row("priorite"))

                    strToolTip = " << " & Tache.getLibelleTacheNature(row("type"), row("nature")) & " >>" & vbCrLf

                    If row("type") = "RDV" OrElse row("type") = "RDV_MISSION" OrElse row("type") = "REUNION_STAFF" Then
                        Try
                            dateRdv = row("date_rendez_vous")
                            .Cells("heureRdv").Value = dateRdv.ToString("HH:mm")
                            If dateRdv < Now Then
                                .Cells("heureRdv").Style.ForeColor = Color.Red
                            End If
                            strToolTip += dateRdv.ToString("dd/MM/yyyy à HH:mm") & vbCrLf
                        Catch ex As Exception

                        End Try
                    End If
                    .Tag = strToolTip &
                                                        .Cells("patient_nom").Value & vbCrLf &
                                                        "---- Emetteur ----" & vbCrLf &
                                                        row("emetteur_fonction") & vbCrLf &
                                                        If(Coalesce(row("emetteur_commentaire"), "") <> "", " ---- Commentaire ----" & vbCrLf & row("emetteur_commentaire"), "")
                End With

                numRowGrid += 1

            Next
        Finally
            RadTacheToTreatGrid.EndUpdate()
        End Try

        ' -- positionnement a la ligne la plus proche de la precedente
        If data.Rows.Count > 0 Then
            Me.RadTacheToTreatGrid.CurrentRow = RadTacheToTreatGrid.Rows(If(index >= 0, index, exPosit))
        End If
    End Sub

    Private Function getPictoType(typeStr As String, priorite As Integer) As Image
        ' -- ImageList.Images crée une nouvelle image à chaque lecture : une seule par type suffit
        Dim cle As String = typeStr + If(typeStr.StartsWith("AVIS"), "/" & priorite, "")
        Dim picto As Image = Nothing
        If Not pictos.TryGetValue(cle, picto) Then
            picto = ImageList1.Images(cle)
            pictos(cle) = picto
        End If
        Return picto
    End Function

    Private Sub RadTextBox1_ToolTipTextNeeded(sender As Object, e As Telerik.WinControls.ToolTipTextNeededEventArgs) Handles RadTextBox1.ToolTipTextNeeded
        Dim rtbe As RadTextBoxElement = DirectCast(Me.RadTextBox1.RootElement.Children(0), RadTextBoxElement)
        rtbe.TextBoxItem.AutoToolTip = True
        rtbe.TextBoxItem.ToolTipText = filterTache.ResumeFiltre
        Me.RadTextBox1.ShowItemToolTips = True

    End Sub

    Private Sub btnRafraichirTAT_Click(sender As Object, e As EventArgs) Handles btnRafraichirTAT.Click
        refreshAll()
    End Sub

    Private Sub refreshPanelFilter()
        Dim i As Integer, j As Integer
        Me.RadTextBox1.Text = filterTache.ResumeFiltre
        j = Me.RadTextBox1.Lines.Length
        If j <= 0 Then j = 1
        i = 50 + ((j + 1) * 14)
        If i > 138 Then i = 138
        Me.RadPanelFiltre.Height = i
    End Sub

#End Region

#Region "Taches en cours et emises"

    Private Sub PageTache_SelectedPageChanged(sender As Object, e As EventArgs) Handles PageTache.SelectedPageChanged
        refreshGridDroitOngletActif()
    End Sub

    Private Sub refreshGridDroitOngletActif()
        Select Case PageTache.SelectedPage.Name
            Case "PageTachesEnCours"
                Rafraichir(Volet.EnCours)
            Case "PageTachesEmises"
                Rafraichir(Volet.Emises)
        End Select

    End Sub

    Private Sub AfficherTachesEnCours(data As DataTable)
        Dim dateRdv As Date, strToolTip As String
        Dim exId As Long, index As Integer = -1, exPosit = 0
        RadTacheEnCoursGrid.BeginUpdate()
        Try
            Dim numRowGrid As Integer = 0
            Dim typeTache As String
            ' -- recup eventuelle precedente selectionnée
            If RadTacheEnCoursGrid.Rows.Count > 0 AndAlso Not IsNothing(Me.RadTacheEnCoursGrid.CurrentRow) Then
                exId = Me.RadTacheEnCoursGrid.CurrentRow.Cells("id").Value
            End If
            RadTacheEnCoursGrid.Rows.Clear()

            'RadTacheEnCoursGrid.Columns("user_traiteur").IsVisible = Not isMyTache
            'RadTacheEnCoursGrid.Columns("fonction_traiteur").IsVisible = Not isMyTache

            For Each row In data.Rows
                RadTacheEnCoursGrid.Rows.Add(numRowGrid)
                typeTache = row("type")
                '------------------- Alimentation du DataGridView
                With RadTacheEnCoursGrid.Rows(numRowGrid)
                    ' .Cells("categorie").Value = row("categorie")
                    .Cells("id").Value = row("id")
                    If .Cells("id").Value = exId Then index = numRowGrid   ' position exact
                    If numRowGrid <= exPosit Then exPosit = numRowGrid     ' position approchée 
                    .Cells("patient_nom").Value = row("patient_nom") + " " + row("patient_prenom")
                    .Cells("site_description").Value = row("site_description")
                    '.Cells("type").Value = Tache.getLibelleTacheNature(row("type"), row("nature")) +
                    '    If(typeTache = TacheDao.TypeTache.RDV.ToString OrElse typeTache = TacheDao.TypeTache.RDV_MISSION.ToString OrElse typeTache = TacheDao.TypeTache.REUNION_STAFF.ToString OrElse typeTache = TacheDao.TypeTache.RDV_SPECIALISTE.ToString,
                    '    " le " + Strings.Left(row("date_rendez_vous").ToString(), row("date_rendez_vous").ToString().Length() - 3) _
                    '    , " ")
                    .Cells("typetache").Value = row("type") & If(row("nature") <> row("type"), "/" + row("nature"), "")
                    .Cells("typePicto").Value = getPictoType(.Cells("typetache").Value, row("priorite"))
                    .Cells("user_traiteur").Value = row("user_traiteur_nom") + " " + row("user_traiteur_prenom")
                    .Cells("fonction_traiteur").Value = row("traite_fonction")
                    strToolTip = " << " & Tache.getLibelleTacheNature(row("type"), row("nature")) & " >>" & vbCrLf

                    If row("type") = "RDV" OrElse row("type") = "RDV_MISSION" OrElse row("type") = "REUNION_STAFF" Then
                        Try
                            dateRdv = row("date_rendez_vous")
                            .Cells("heureRdv").Value = dateRdv.ToString("HH:mm")
                            If dateRdv < Now Then
                                .Cells("heureRdv").Style.ForeColor = Color.Red
                            End If
                            strToolTip += dateRdv.ToString("dd/MM/yyyy à HH:mm") & vbCrLf
                        Catch ex As Exception

                        End Try
                    End If
                    .Tag = strToolTip &
                                                        .Cells("patient_nom").Value & vbCrLf &
                                                        "---- Emetteur ----" & vbCrLf &
                                                        row("emetteur_fonction") & vbCrLf &
                                                        If(Coalesce(row("emetteur_commentaire"), "") <> "", " ---- Commentaire ----" & vbCrLf & row("emetteur_commentaire"), "")

                End With
                numRowGrid += 1

            Next
        Finally
            RadTacheEnCoursGrid.EndUpdate()
        End Try

        ' -- positionnement a la ligne la plus proche de la precedente
        If data.Rows.Count > 0 Then
            Me.RadTacheEnCoursGrid.CurrentRow = RadTacheEnCoursGrid.Rows(If(index >= 0, index, exPosit))
        End If
    End Sub

    Private Sub RadTacheToTreatGrid_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles RadTacheToTreatGrid.CellFormatting
        If TypeOf e.Row Is GridViewDataRowInfo Then
            ' e.CellElement.Padding = New Padding(5, 0, 0, 0)
            Try
                If e.Row.Tag <> Nothing Then e.CellElement.ToolTipText = e.Row.Tag '.ToString
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub RadTacheEnCoursGrid_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles RadTacheEnCoursGrid.CellFormatting
        If TypeOf e.Row Is GridViewDataRowInfo Then
            ' e.CellElement.Padding = New Padding(5, 0, 0, 0)
            Try
                If e.Row.Tag <> Nothing Then e.CellElement.ToolTipText = e.Row.Tag '.ToString
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub RadTacheEmiseGrid_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles RadTacheEmiseGrid.CellFormatting
        If TypeOf e.Row Is GridViewDataRowInfo Then
            ' e.CellElement.Padding = New Padding(5, 0, 0, 0)
            Try
                If e.Row.Tag <> Nothing Then e.CellElement.ToolTipText = e.Row.Tag '.ToString
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub RadTacheEnCoursGrid_CellPaint(sender As Object, e As GridViewCellPaintEventArgs) Handles RadTacheEnCoursGrid.CellPaint
        traceTriangle(sender, e)
    End Sub

    Private Sub traceTriangle(sender As Object, e As GridViewCellPaintEventArgs)
        If e.Cell IsNot Nothing AndAlso TypeOf e.Cell.RowInfo Is GridViewDataRowInfo AndAlso e.Cell.ColumnInfo.Name.ToLower.StartsWith("type") Then
            Dim brush As Brush
            brush = Brushes.Transparent.Clone()
            Select Case e.Cell.RowElement.RowInfo.Cells("typetache").Value
                Case Tache.TypeTache.RDV.ToString()
                    brush.Dispose()
                    brush = Brushes.LightGreen.Clone()
                Case Tache.TypeTache.RDV_DEMANDE.ToString(), Tache.TypeTache.REUNION_STAFF.ToString
                    brush.Dispose()
                    brush = Brushes.LightGray.Clone()
                Case Tache.TypeTache.RDV_MISSION.ToString()
                    brush.Dispose()
                    brush = Brushes.LightSalmon.Clone()
                Case Tache.TypeTache.RDV_SPECIALISTE.ToString()
                    brush.Dispose()
                    brush = New SolidBrush(Color.FromArgb(180, 160, 223))
            End Select
            e.Graphics.FillPolygon(brush, {New Point(1, 1), New Point(10, 1), New Point(1, 10), New Point(1, 1)})
            brush.Dispose()
        End If

    End Sub

    Private Sub RadTacheToTreatGrid_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles RadTacheToTreatGrid.MouseDoubleClick
        If Me.RadTacheToTreatGrid.Rows.Count = 0 OrElse Me.RadTacheToTreatGrid.CurrentRow.IsSelected = False Then Return
        Dim idTache As Long = Me.RadTacheToTreatGrid.CurrentRow.Cells("id").Value
        prendreTacheATraiter(idTache)
    End Sub

    Private Sub RadTacheToTreatGrid_MouseClick(sender As Object, e As MouseEventArgs) Handles RadTacheToTreatGrid.MouseClick
        If e.Button = MouseButtons.Right Then
            If Me.RadTacheToTreatGrid.Rows.Count = 0 OrElse Me.RadTacheToTreatGrid.CurrentRow.IsSelected = False Then Return
            ' -- menu contextuel
            Dim p As Point = (TryCast(sender, Control)).PointToScreen(e.Location)
            CtxMenuGridTacheATraiter.Show(p.X, p.Y)
        End If
    End Sub

    Private Sub MnuItemPrendreTacheATraiter_Click(sender As Object, e As EventArgs) Handles MnuItemPrendreTacheATraiter.Click
        ' -- on récupère la tache choisie
        Dim idTache As Long = Me.RadTacheToTreatGrid.CurrentRow.Cells("id").Value
        prendreTacheATraiter(idTache)
    End Sub

    Private Sub prendreTacheATraiter(idTache As Long)
        Try
            If tacheDao.AttribueTacheToUserLog(idTache, userLog) Then
                Rafraichir(Volet.ATraiter Or Volet.EnCours)
            End If
        Catch ex As Exception
            Erreurs.Signaler(ex, Me.Name)
            'La tâche prise par un collègue disparaît de la liste
            If Erreurs.EstCollision(ex) Then Rafraichir(Volet.ATraiter Or Volet.EnCours)
            Return
        End Try
        goToDetailTache(idTache)

    End Sub

    Private Sub MnuItemDetailTacheATraiter_Click(sender As Object, e As EventArgs) Handles MnuItemDetailTacheATraiter.Click
        goToDetailTache(RadTacheToTreatGrid)

    End Sub

    Private Sub goToDetailTache(radgrid As RadGridView)

        If radgrid.Rows.Count = 0 OrElse radgrid.CurrentRow.IsSelected = False Then Return
        ' -- on récupère la tache choisie
        Dim idTache As Long = radgrid.CurrentRow.Cells("id").Value
        goToDetailTache(idTache)
    End Sub

    Private Sub goToDetailTache(idTache As Long)
        ' -- on part sur le formulaire detail de tache pour la tache choisie
        Me.Cursor = Cursors.WaitCursor
        Dim isRefreshToDo As Boolean = False
        Try
            Me.Enabled = False
            Using frmTacheDetail = New FrmTacheDetail_vb(idTache)
                frmTacheDetail.ShowDialog()
                isRefreshToDo = frmTacheDetail.isActionEffectuee
            End Using
        Catch err As Exception
            MsgBox(err.Message)
        Finally
            Me.Enabled = True
            Me.Cursor = Cursors.Default
        End Try
        ' -- refresh des grids tache et rdv
        If isRefreshToDo Then refreshAll()

    End Sub

    Private Sub refreshAll()
        ' -- refresh des grids tache et rdv
        Rafraichir(Volet.ATraiter Or If(PageTache.SelectedPage.Name = "PageTachesEmises", Volet.Emises, Volet.EnCours))
    End Sub

    Private Sub RadTacheEnCoursGrid_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles RadTacheEnCoursGrid.MouseDoubleClick
        goToDetailTache(RadTacheEnCoursGrid)
    End Sub

    Private Sub RadTacheEmiseGrid_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles RadTacheEmiseGrid.MouseDoubleClick
        goToDetailTache(RadTacheEmiseGrid)
    End Sub

    Private Sub RadioMesTaches_CheckStateChanged(sender As Object, e As EventArgs) Handles RadioMesTachesEnCours.CheckStateChanged
        If RadioMesTachesEnCours.IsChecked Then refreshGridDroitOngletActif()
    End Sub

    Private Sub RadioTachesFonctionEnCours_CheckStateChanged(sender As Object, e As EventArgs) Handles RadioTachesFonctionEnCours.CheckStateChanged
        If RadioTachesFonctionEnCours.IsChecked Then refreshGridDroitOngletActif()
    End Sub

    Private Sub RadioTacheEmiseEnCours_CheckStateChanged(sender As Object, e As EventArgs) Handles RadioTacheEmiseEnCours.CheckStateChanged
        If RadioTacheEmiseEnCours.IsChecked AndAlso PageTache.SelectedPage.Name = "PageTachesEmises" Then
            refreshGridDroitOngletActif()
        End If
    End Sub

    Private Sub RadioTacheEmiseToute_CheckStateChanged(sender As Object, e As EventArgs) Handles RadioTacheEmiseToute.CheckStateChanged
        If RadioTacheEmiseToute.IsChecked Then refreshGridDroitOngletActif()
    End Sub

    Private Sub RadScheduler1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles RadScheduler1.MouseDoubleClick
        Dim appointmentElement As AppointmentElement = TryCast(Me.RadScheduler1.ElementTree.GetElementAtPoint(e.Location), AppointmentElement)

        If appointmentElement IsNot Nothing Then
            Dim appointment As AppointmentOasis = TryCast(appointmentElement.Appointment.DataItem, AppointmentOasis)
            goToDetailTache(appointment.Id)
        End If
    End Sub

    Private Sub RadScheduler1_ToolTipTextNeeded(sender As Object, e As ToolTipTextNeededEventArgs) Handles RadScheduler1.ToolTipTextNeeded
        Dim AppointmentElement As AppointmentElement = TryCast(sender, AppointmentElement)

        If appointmentElement IsNot Nothing Then
            Dim appointment As AppointmentOasis = TryCast(appointmentElement.Appointment.DataItem, AppointmentOasis)
            e.ToolTipText = appointment.Subject + vbCrLf + "Patient : " + appointment.Description + vbCrLf + "Début : " + appointment.Start + vbCrLf + "Fin    : " + appointment.End
        End If

    End Sub

    Private Sub RadTacheToTreatGrid_CellPaint(sender As Object, e As GridViewCellPaintEventArgs) Handles RadTacheToTreatGrid.CellPaint
        traceTriangle(sender, e)
    End Sub

    Private Sub RadTacheEmiseGrid_CellPaint(sender As Object, e As GridViewCellPaintEventArgs) Handles RadTacheEmiseGrid.CellPaint
        traceTriangle(sender, e)
    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
        Close()
    End Sub

    Private Async Sub TimerRefreshTaches_Tick(sender As Object, e As EventArgs) Handles TimerRefreshTaches.Tick
        If Not (Me.Enabled AndAlso Me.Cursor <> Cursors.WaitCursor) Then Return
        TimerRefreshTaches.Stop()
        Try
            ' -- controle chk tache à traiter, lu hors du thread de l'interface : la base
            '    est distante et la fenêtre se figeait à chaque passage du timer
            Dim fonctions As New List(Of Fonction)(lstFonctionChoisie)
            Dim filtre = filterTache
            Dim chk As Integer = Await Task.Run(Function() StandardDao.SansNouvelEssai(
                Function() New TacheDao().GetAllTacheATraiterChk(fonctions, filtre)))
            If IsDisposed Then Return
            If chk <> chkATraite AndAlso Me.Enabled AndAlso Me.Cursor <> Cursors.WaitCursor Then
                Rafraichir(Volet.ATraiter, chk)
            End If
        Catch err As Exception
        Finally
            If Not IsDisposed Then TimerRefreshTaches.Start()
        End Try
    End Sub

    Private Sub RadChkNonAttribuee_CheckStateChanged(sender As Object, e As EventArgs) Handles RadChkNonAttribuee.CheckStateChanged
        If RadioTachesFonctionEnCours.IsChecked Then
            refreshGridDroitOngletActif()
        End If
    End Sub

    Private Sub AfficherTachesEmises(data As DataTable)
        Dim dateRdv As Date, strToolTip As String
        Dim exId As Long, index As Integer = -1, exPosit = 0
        Dim typeTache As String
        RadTacheEmiseGrid.BeginUpdate()
        Try
            Dim numRowGrid As Integer = 0

            ' -- recup eventuelle precedente selectionnée
            If RadTacheEmiseGrid.Rows.Count > 0 AndAlso Not IsNothing(Me.RadTacheEmiseGrid.CurrentRow) Then
                exId = Me.RadTacheEmiseGrid.CurrentRow.Cells("id").Value
            End If
            RadTacheEmiseGrid.Rows.Clear()

            For Each row In data.Rows
                typeTache = row("Type")
                RadTacheEmiseGrid.Rows.Add(numRowGrid)
                With RadTacheEmiseGrid.Rows(numRowGrid)
                    '------------------- Alimentation du DataGridView
                    ' RadTacheEmiseGrid.Rows(numRowGrid).Cells("categorie").Value = row("categorie")
                    .Cells("id").Value = row("id")
                    If .Cells("id").Value = exId Then index = numRowGrid   ' position exact
                    If numRowGrid <= exPosit Then exPosit = numRowGrid     ' position approchée 
                    .Cells("Etat").Value = row("etat")
                    .Cells("patient_nom").Value = row("patient_nom") + " " + row("patient_prenom")
                    .Cells("site_description").Value = row("site_description")
                    '.Cells("type").Value = Tache.getLibelleTacheNature(row("type"), row("nature")) +
                    '    If(typeTache = TacheDao.TypeTache.RDV.ToString OrElse typeTache = TacheDao.TypeTache.RDV_MISSION.ToString OrElse typeTache = TacheDao.TypeTache.REUNION_STAFF.ToString OrElse typeTache = TacheDao.TypeTache.RDV_SPECIALISTE.ToString,
                    '    " le " + Strings.Left(row("date_rendez_vous").ToString(), row("date_rendez_vous").ToString().Length() - 3) _
                    '    , " ")
                    .Cells("typetache").Value = row("type") & If(row("nature") <> row("type"), "/" + row("nature"), "")
                    .Cells("typePicto").Value = getPictoType(.Cells("typetache").Value, row("priorite"))
                    .Cells("user_traiteur").Value = row("user_traiteur_nom") + " " + row("user_traiteur_prenom")
                    .Cells("fonction_traiteur").Value = row("user_traiteur_fonction")
                    strToolTip = " << " & Tache.getLibelleTacheNature(row("type"), row("nature")) & " >>" & vbCrLf

                    If row("type") <> "RDV_DEMANDE" AndAlso row("type").ToString.StartsWith("RDV") OrElse row("type") = "REUNION_STAFF" Then
                        Try
                            dateRdv = row("date_rendez_vous")
                            .Cells("heureRdv").Value = dateRdv.ToString("HH:mm")
                            If dateRdv < Now Then
                                .Cells("heureRdv").Style.ForeColor = Color.Red
                            End If
                            strToolTip += dateRdv.ToString("dd/MM/yyyy à HH:mm") & vbCrLf
                        Catch ex As Exception

                        End Try
                    End If
                    .Tag = strToolTip &
                                                        .Cells("patient_nom").Value & vbCrLf &
                                                        "---- Emetteur ----" & vbCrLf &
                                                        row("emetteur_fonction") & vbCrLf &
                                                        If(Coalesce(row("emetteur_commentaire"), "") <> "", " ---- Commentaire ----" & vbCrLf & row("emetteur_commentaire"), "")


                End With

                numRowGrid += 1

            Next
        Finally
            RadTacheEmiseGrid.EndUpdate()
        End Try

        ' -- positionnement a la ligne la plus proche de la precedente
        If data.Rows.Count > 0 Then
            Me.RadTacheEmiseGrid.CurrentRow = RadTacheEmiseGrid.Rows(If(index >= 0, index, exPosit))
        End If
    End Sub


#End Region
End Class
