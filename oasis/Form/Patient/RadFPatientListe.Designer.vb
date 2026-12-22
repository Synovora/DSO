<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RadFPatientListe
    Inherits Telerik.WinControls.UI.RadForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim GridViewTextBoxColumn1 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn2 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewDateTimeColumn1 As Telerik.WinControls.UI.GridViewDateTimeColumn = New Telerik.WinControls.UI.GridViewDateTimeColumn()
        Dim GridViewTextBoxColumn3 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn4 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn5 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewTextBoxColumn6 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim GridViewDateTimeColumn2 As Telerik.WinControls.UI.GridViewDateTimeColumn = New Telerik.WinControls.UI.GridViewDateTimeColumn()
        Dim GridViewDateTimeColumn3 As Telerik.WinControls.UI.GridViewDateTimeColumn = New Telerik.WinControls.UI.GridViewDateTimeColumn()
        Dim GridViewTextBoxColumn7 As Telerik.WinControls.UI.GridViewTextBoxColumn = New Telerik.WinControls.UI.GridViewTextBoxColumn()
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(RadFPatientListe))
        Me.PnlNavigation = New System.Windows.Forms.Panel()
        Me.FlpNavigation = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnNavPatients = New Oasis_WF.BoutonNavigation()
        Me.LblSectionTravail = New System.Windows.Forms.Label()
        Me.BtnNavEpisodesEnCours = New Oasis_WF.BoutonNavigation()
        Me.BtnNavAValider = New Oasis_WF.BoutonNavigation()
        Me.BtnNavTaches = New Oasis_WF.BoutonNavigation()
        Me.BtnNavActivite = New Oasis_WF.BoutonNavigation()
        Me.LblSectionSuivi = New System.Windows.Forms.Label()
        Me.BtnNavRdvEnCours = New Oasis_WF.BoutonNavigation()
        Me.BtnNavSansRdv = New Oasis_WF.BoutonNavigation()
        Me.LblSectionOutils = New System.Windows.Forms.Label()
        Me.BtnNavResultats = New Oasis_WF.BoutonNavigation()
        Me.BtnNavRequetes = New Oasis_WF.BoutonNavigation()
        Me.BtnNavWiki = New Oasis_WF.BoutonNavigation()
        Me.BtnNavAdministration = New Oasis_WF.BoutonNavigation()
        Me.PicLogo = New System.Windows.Forms.PictureBox()
        Me.PnlUtilisateur = New System.Windows.Forms.Panel()
        Me.BtnDeconnexion = New Oasis_WF.BoutonNavigation()
        Me.LblVersion = New System.Windows.Forms.Label()
        Me.LblProfil = New System.Windows.Forms.Label()
        Me.LblUtilisateur = New System.Windows.Forms.Label()
        Me.PnlSeparateurNav = New System.Windows.Forms.Panel()
        Me.PnlRecherche = New System.Windows.Forms.Panel()
        Me.TlpRecherche = New System.Windows.Forms.TableLayoutPanel()
        Me.LblNom = New System.Windows.Forms.Label()
        Me.LblPrenom = New System.Windows.Forms.Label()
        Me.LblDdn = New System.Windows.Forms.Label()
        Me.LblPopulation = New System.Windows.Forms.Label()
        Me.InputNom = New System.Windows.Forms.TextBox()
        Me.InputPrenom = New System.Windows.Forms.TextBox()
        Me.InputDdn = New System.Windows.Forms.MaskedTextBox()
        Me.CbxPopulation = New System.Windows.Forms.ComboBox()
        Me.FlpSites = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnSites = New System.Windows.Forms.Button()
        Me.BtnEffacerSites = New System.Windows.Forms.Button()
        Me.BtnRechercher = New System.Windows.Forms.Button()
        Me.BtnNouveauPatient = New System.Windows.Forms.Button()
        Me.LblMessage = New System.Windows.Forms.Label()
        Me.BarreRecherche = New Oasis_WF.BarreActivite()
        Me.PnlSeparateurHaut = New System.Windows.Forms.Panel()
        Me.PnlContenu = New System.Windows.Forms.Panel()
        Me.RadPatientGridView = New Telerik.WinControls.UI.RadGridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.CréerLesIntervenantsOasisParDéfautToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PnlGrilleEntete = New System.Windows.Forms.Panel()
        Me.LnkFiltresColonnes = New System.Windows.Forms.LinkLabel()
        Me.LblResultats = New System.Windows.Forms.Label()
        Me.PnlSeparateurFiche = New System.Windows.Forms.Panel()
        Me.PnlFiche = New System.Windows.Forms.Panel()
        Me.TlpFiche = New System.Windows.Forms.TableLayoutPanel()
        Me.LblFicheNom = New System.Windows.Forms.Label()
        Me.LblFicheIdentite = New System.Windows.Forms.Label()
        Me.LblFicheNir = New System.Windows.Forms.Label()
        Me.LblFicheSite = New System.Windows.Forms.Label()
        Me.FlpBadges = New System.Windows.Forms.FlowLayoutPanel()
        Me.LblBadgeAld = New System.Windows.Forms.Label()
        Me.LblBadgeEpisode = New System.Windows.Forms.Label()
        Me.LblFicheChargement = New System.Windows.Forms.Label()
        Me.LblFicheAvertissement = New System.Windows.Forms.Label()
        Me.FlpActions = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnSynthese = New System.Windows.Forms.Button()
        Me.BtnEpisode = New System.Windows.Forms.Button()
        Me.BtnLigneDeVie = New System.Windows.Forms.Button()
        Me.BtnRendezVous = New System.Windows.Forms.Button()
        Me.BtnVaccin = New System.Windows.Forms.Button()
        Me.BtnDetailPatient = New System.Windows.Forms.Button()
        Me.LblFicheAide = New System.Windows.Forms.Label()
        Me.PnlFicheVide = New System.Windows.Forms.Panel()
        Me.LblFicheVideAide = New System.Windows.Forms.Label()
        Me.LblFicheVideTitre = New System.Windows.Forms.Label()
        Me.ToolTip = New System.Windows.Forms.ToolTip(Me.components)
        Me.TimerRecherche = New System.Windows.Forms.Timer(Me.components)
        Me.TimerFiche = New System.Windows.Forms.Timer(Me.components)
        Me.PnlNavigation.SuspendLayout()
        Me.FlpNavigation.SuspendLayout()
        CType(Me.PicLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PnlUtilisateur.SuspendLayout()
        Me.PnlRecherche.SuspendLayout()
        Me.TlpRecherche.SuspendLayout()
        Me.FlpSites.SuspendLayout()
        Me.PnlContenu.SuspendLayout()
        CType(Me.RadPatientGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPatientGridView.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.PnlGrilleEntete.SuspendLayout()
        Me.PnlFiche.SuspendLayout()
        Me.TlpFiche.SuspendLayout()
        Me.FlpBadges.SuspendLayout()
        Me.FlpActions.SuspendLayout()
        Me.PnlFicheVide.SuspendLayout()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PnlNavigation
        '
        Me.PnlNavigation.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.PnlNavigation.Controls.Add(Me.FlpNavigation)
        Me.PnlNavigation.Controls.Add(Me.PicLogo)
        Me.PnlNavigation.Controls.Add(Me.PnlUtilisateur)
        Me.PnlNavigation.Dock = System.Windows.Forms.DockStyle.Left
        Me.PnlNavigation.Location = New System.Drawing.Point(0, 0)
        Me.PnlNavigation.Name = "PnlNavigation"
        Me.PnlNavigation.Size = New System.Drawing.Size(232, 780)
        Me.PnlNavigation.TabIndex = 3
        '
        'FlpNavigation
        '
        Me.FlpNavigation.AutoScroll = True
        Me.FlpNavigation.Controls.Add(Me.BtnNavPatients)
        Me.FlpNavigation.Controls.Add(Me.LblSectionTravail)
        Me.FlpNavigation.Controls.Add(Me.BtnNavEpisodesEnCours)
        Me.FlpNavigation.Controls.Add(Me.BtnNavAValider)
        Me.FlpNavigation.Controls.Add(Me.BtnNavTaches)
        Me.FlpNavigation.Controls.Add(Me.BtnNavActivite)
        Me.FlpNavigation.Controls.Add(Me.LblSectionSuivi)
        Me.FlpNavigation.Controls.Add(Me.BtnNavRdvEnCours)
        Me.FlpNavigation.Controls.Add(Me.BtnNavSansRdv)
        Me.FlpNavigation.Controls.Add(Me.LblSectionOutils)
        Me.FlpNavigation.Controls.Add(Me.BtnNavResultats)
        Me.FlpNavigation.Controls.Add(Me.BtnNavRequetes)
        Me.FlpNavigation.Controls.Add(Me.BtnNavWiki)
        Me.FlpNavigation.Controls.Add(Me.BtnNavAdministration)
        Me.FlpNavigation.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlpNavigation.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.FlpNavigation.Location = New System.Drawing.Point(0, 84)
        Me.FlpNavigation.Name = "FlpNavigation"
        Me.FlpNavigation.Padding = New System.Windows.Forms.Padding(8, 4, 0, 8)
        Me.FlpNavigation.Size = New System.Drawing.Size(232, 586)
        Me.FlpNavigation.TabIndex = 1
        Me.FlpNavigation.WrapContents = False
        '
        'BtnNavPatients
        '
        Me.BtnNavPatients.Glyphe = ChrW(&HE716)
        Me.BtnNavPatients.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavPatients.Name = "BtnNavPatients"
        Me.BtnNavPatients.Selectionne = True
        Me.BtnNavPatients.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavPatients.TabIndex = 0
        Me.BtnNavPatients.Text = "Patients"
        '
        'LblSectionTravail
        '
        Me.LblSectionTravail.AutoSize = True
        Me.LblSectionTravail.Font = New System.Drawing.Font("Segoe UI Semibold", 8.25!)
        Me.LblSectionTravail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.LblSectionTravail.Margin = New System.Windows.Forms.Padding(12, 16, 0, 4)
        Me.LblSectionTravail.Name = "LblSectionTravail"
        Me.LblSectionTravail.TabIndex = 1
        Me.LblSectionTravail.Text = "Mon travail"
        '
        'BtnNavEpisodesEnCours
        '
        Me.BtnNavEpisodesEnCours.Glyphe = ChrW(&HE95E)
        Me.BtnNavEpisodesEnCours.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavEpisodesEnCours.Name = "BtnNavEpisodesEnCours"
        Me.BtnNavEpisodesEnCours.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavEpisodesEnCours.TabIndex = 2
        Me.BtnNavEpisodesEnCours.Text = "Épisodes en cours"
        '
        'BtnNavAValider
        '
        Me.BtnNavAValider.Glyphe = ChrW(&HE73E)
        Me.BtnNavAValider.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavAValider.Name = "BtnNavAValider"
        Me.BtnNavAValider.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavAValider.TabIndex = 3
        Me.BtnNavAValider.Text = "À valider"
        Me.ToolTip.SetToolTip(Me.BtnNavAValider, "Épisodes en attente de validation médicale")
        '
        'BtnNavTaches
        '
        Me.BtnNavTaches.Glyphe = ChrW(&HE8FD)
        Me.BtnNavTaches.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavTaches.Name = "BtnNavTaches"
        Me.BtnNavTaches.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavTaches.TabIndex = 4
        Me.BtnNavTaches.Text = "Tâches"
        Me.ToolTip.SetToolTip(Me.BtnNavTaches, "Liste des tâches (le nombre est celui des tâches à traiter)")
        '
        'BtnNavActivite
        '
        Me.BtnNavActivite.Glyphe = ChrW(&HE9D9)
        Me.BtnNavActivite.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavActivite.Name = "BtnNavActivite"
        Me.BtnNavActivite.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavActivite.TabIndex = 5
        Me.BtnNavActivite.Text = "Activité"
        '
        'LblSectionSuivi
        '
        Me.LblSectionSuivi.AutoSize = True
        Me.LblSectionSuivi.Font = New System.Drawing.Font("Segoe UI Semibold", 8.25!)
        Me.LblSectionSuivi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.LblSectionSuivi.Margin = New System.Windows.Forms.Padding(12, 16, 0, 4)
        Me.LblSectionSuivi.Name = "LblSectionSuivi"
        Me.LblSectionSuivi.TabIndex = 6
        Me.LblSectionSuivi.Text = "Suivi"
        '
        'BtnNavRdvEnCours
        '
        Me.BtnNavRdvEnCours.Glyphe = ChrW(&HE787)
        Me.BtnNavRdvEnCours.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavRdvEnCours.Name = "BtnNavRdvEnCours"
        Me.BtnNavRdvEnCours.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavRdvEnCours.TabIndex = 7
        Me.BtnNavRdvEnCours.Text = "Rendez-vous en cours"
        '
        'BtnNavSansRdv
        '
        Me.BtnNavSansRdv.Glyphe = ChrW(&HE77B)
        Me.BtnNavSansRdv.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavSansRdv.Name = "BtnNavSansRdv"
        Me.BtnNavSansRdv.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavSansRdv.TabIndex = 8
        Me.BtnNavSansRdv.Text = "Intervenants sans RDV"
        Me.ToolTip.SetToolTip(Me.BtnNavSansRdv, "Intervenants sans rendez-vous")
        '
        'LblSectionOutils
        '
        Me.LblSectionOutils.AutoSize = True
        Me.LblSectionOutils.Font = New System.Drawing.Font("Segoe UI Semibold", 8.25!)
        Me.LblSectionOutils.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.LblSectionOutils.Margin = New System.Windows.Forms.Padding(12, 16, 0, 4)
        Me.LblSectionOutils.Name = "LblSectionOutils"
        Me.LblSectionOutils.TabIndex = 9
        Me.LblSectionOutils.Text = "Outils"
        '
        'BtnNavResultats
        '
        Me.BtnNavResultats.Glyphe = ChrW(&HE8A5)
        Me.BtnNavResultats.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavResultats.Name = "BtnNavResultats"
        Me.BtnNavResultats.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavResultats.TabIndex = 10
        Me.BtnNavResultats.Text = "Résultats non attribués"
        '
        'BtnNavRequetes
        '
        Me.BtnNavRequetes.Glyphe = ChrW(&HE721)
        Me.BtnNavRequetes.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavRequetes.Name = "BtnNavRequetes"
        Me.BtnNavRequetes.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavRequetes.TabIndex = 11
        Me.BtnNavRequetes.Text = "Requêtes"
        '
        'BtnNavWiki
        '
        Me.BtnNavWiki.Glyphe = ChrW(&HE897)
        Me.BtnNavWiki.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavWiki.Name = "BtnNavWiki"
        Me.BtnNavWiki.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavWiki.TabIndex = 12
        Me.BtnNavWiki.Text = "Wiki tutoriel"
        '
        'BtnNavAdministration
        '
        Me.BtnNavAdministration.Glyphe = ChrW(&HE713)
        Me.BtnNavAdministration.Margin = New System.Windows.Forms.Padding(0, 1, 0, 1)
        Me.BtnNavAdministration.Name = "BtnNavAdministration"
        Me.BtnNavAdministration.Size = New System.Drawing.Size(216, 34)
        Me.BtnNavAdministration.TabIndex = 13
        Me.BtnNavAdministration.Text = "Administration DPI"
        '
        'PicLogo
        '
        Me.PicLogo.Dock = System.Windows.Forms.DockStyle.Top
        Me.PicLogo.Image = CType(resources.GetObject("PicLogo.Image"), System.Drawing.Image)
        Me.PicLogo.Location = New System.Drawing.Point(0, 0)
        Me.PicLogo.Name = "PicLogo"
        Me.PicLogo.Padding = New System.Windows.Forms.Padding(0, 16, 0, 8)
        Me.PicLogo.Size = New System.Drawing.Size(232, 84)
        Me.PicLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PicLogo.TabIndex = 0
        Me.PicLogo.TabStop = False
        '
        'PnlUtilisateur
        '
        Me.PnlUtilisateur.Controls.Add(Me.BtnDeconnexion)
        Me.PnlUtilisateur.Controls.Add(Me.LblVersion)
        Me.PnlUtilisateur.Controls.Add(Me.LblProfil)
        Me.PnlUtilisateur.Controls.Add(Me.LblUtilisateur)
        Me.PnlUtilisateur.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PnlUtilisateur.Location = New System.Drawing.Point(0, 670)
        Me.PnlUtilisateur.Name = "PnlUtilisateur"
        Me.PnlUtilisateur.Padding = New System.Windows.Forms.Padding(8, 8, 8, 8)
        Me.PnlUtilisateur.Size = New System.Drawing.Size(232, 110)
        Me.PnlUtilisateur.TabIndex = 2
        '
        'BtnDeconnexion
        '
        Me.BtnDeconnexion.Dock = System.Windows.Forms.DockStyle.Top
        Me.BtnDeconnexion.Glyphe = ChrW(&HE7E8)
        Me.BtnDeconnexion.Location = New System.Drawing.Point(8, 48)
        Me.BtnDeconnexion.Name = "BtnDeconnexion"
        Me.BtnDeconnexion.Size = New System.Drawing.Size(216, 34)
        Me.BtnDeconnexion.TabIndex = 2
        Me.BtnDeconnexion.Text = "Se déconnecter"
        Me.ToolTip.SetToolTip(Me.BtnDeconnexion, "Fermer la liste des patients et revenir à l'écran de connexion")
        '
        'LblVersion
        '
        Me.LblVersion.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblVersion.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.LblVersion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.LblVersion.Location = New System.Drawing.Point(8, 84)
        Me.LblVersion.Name = "LblVersion"
        Me.LblVersion.Padding = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.LblVersion.Size = New System.Drawing.Size(216, 18)
        Me.LblVersion.TabIndex = 3
        Me.LblVersion.Text = "Version"
        '
        'LblProfil
        '
        Me.LblProfil.AutoEllipsis = True
        Me.LblProfil.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblProfil.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.LblProfil.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.LblProfil.Location = New System.Drawing.Point(8, 28)
        Me.LblProfil.Name = "LblProfil"
        Me.LblProfil.Padding = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.LblProfil.Size = New System.Drawing.Size(216, 20)
        Me.LblProfil.TabIndex = 1
        Me.LblProfil.Text = "Profil"
        '
        'LblUtilisateur
        '
        Me.LblUtilisateur.AutoEllipsis = True
        Me.LblUtilisateur.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblUtilisateur.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!)
        Me.LblUtilisateur.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.LblUtilisateur.Location = New System.Drawing.Point(8, 8)
        Me.LblUtilisateur.Name = "LblUtilisateur"
        Me.LblUtilisateur.Padding = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.LblUtilisateur.Size = New System.Drawing.Size(216, 20)
        Me.LblUtilisateur.TabIndex = 0
        Me.LblUtilisateur.Text = "Utilisateur"
        '
        'PnlSeparateurNav
        '
        Me.PnlSeparateurNav.BackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.PnlSeparateurNav.Dock = System.Windows.Forms.DockStyle.Left
        Me.PnlSeparateurNav.Location = New System.Drawing.Point(232, 0)
        Me.PnlSeparateurNav.Name = "PnlSeparateurNav"
        Me.PnlSeparateurNav.Size = New System.Drawing.Size(1, 780)
        Me.PnlSeparateurNav.TabIndex = 2
        '
        'PnlRecherche
        '
        Me.PnlRecherche.BackColor = System.Drawing.Color.White
        Me.PnlRecherche.Controls.Add(Me.TlpRecherche)
        Me.PnlRecherche.Controls.Add(Me.LblMessage)
        Me.PnlRecherche.Controls.Add(Me.BarreRecherche)
        Me.PnlRecherche.Controls.Add(Me.PnlSeparateurHaut)
        Me.PnlRecherche.Dock = System.Windows.Forms.DockStyle.Top
        Me.PnlRecherche.Location = New System.Drawing.Point(233, 0)
        Me.PnlRecherche.Name = "PnlRecherche"
        Me.PnlRecherche.Size = New System.Drawing.Size(1207, 94)
        Me.PnlRecherche.TabIndex = 0
        '
        'TlpRecherche
        '
        Me.TlpRecherche.ColumnCount = 8
        Me.TlpRecherche.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
        Me.TlpRecherche.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.TlpRecherche.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 124.0!))
        Me.TlpRecherche.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 172.0!))
        Me.TlpRecherche.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TlpRecherche.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TlpRecherche.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16.0!))
        Me.TlpRecherche.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TlpRecherche.Controls.Add(Me.LblNom, 0, 0)
        Me.TlpRecherche.Controls.Add(Me.LblPrenom, 1, 0)
        Me.TlpRecherche.Controls.Add(Me.LblDdn, 2, 0)
        Me.TlpRecherche.Controls.Add(Me.LblPopulation, 3, 0)
        Me.TlpRecherche.Controls.Add(Me.InputNom, 0, 1)
        Me.TlpRecherche.Controls.Add(Me.InputPrenom, 1, 1)
        Me.TlpRecherche.Controls.Add(Me.InputDdn, 2, 1)
        Me.TlpRecherche.Controls.Add(Me.CbxPopulation, 3, 1)
        Me.TlpRecherche.Controls.Add(Me.FlpSites, 4, 1)
        Me.TlpRecherche.Controls.Add(Me.BtnRechercher, 5, 1)
        Me.TlpRecherche.Controls.Add(Me.BtnNouveauPatient, 7, 1)
        Me.TlpRecherche.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TlpRecherche.Location = New System.Drawing.Point(0, 0)
        Me.TlpRecherche.Name = "TlpRecherche"
        Me.TlpRecherche.Padding = New System.Windows.Forms.Padding(16, 10, 16, 0)
        Me.TlpRecherche.RowCount = 2
        Me.TlpRecherche.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TlpRecherche.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TlpRecherche.Size = New System.Drawing.Size(1207, 68)
        Me.TlpRecherche.TabIndex = 0
        '
        'LblNom
        '
        Me.LblNom.AutoSize = True
        Me.LblNom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblNom.Margin = New System.Windows.Forms.Padding(0, 0, 8, 2)
        Me.LblNom.Name = "LblNom"
        Me.LblNom.TabIndex = 0
        Me.LblNom.Text = "&Nom"
        '
        'LblPrenom
        '
        Me.LblPrenom.AutoSize = True
        Me.LblPrenom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblPrenom.Margin = New System.Windows.Forms.Padding(0, 0, 8, 2)
        Me.LblPrenom.Name = "LblPrenom"
        Me.LblPrenom.TabIndex = 2
        Me.LblPrenom.Text = "&Prénom"
        '
        'LblDdn
        '
        Me.LblDdn.AutoSize = True
        Me.LblDdn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblDdn.Margin = New System.Windows.Forms.Padding(0, 0, 8, 2)
        Me.LblDdn.Name = "LblDdn"
        Me.LblDdn.TabIndex = 4
        Me.LblDdn.Text = "Né(e) le"
        '
        'LblPopulation
        '
        Me.LblPopulation.AutoSize = True
        Me.LblPopulation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblPopulation.Margin = New System.Windows.Forms.Padding(0, 0, 8, 2)
        Me.LblPopulation.Name = "LblPopulation"
        Me.LblPopulation.TabIndex = 6
        Me.LblPopulation.Text = "Patients"
        '
        'InputNom
        '
        Me.InputNom.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.InputNom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.InputNom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.InputNom.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.InputNom.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
        Me.InputNom.Name = "InputNom"
        Me.InputNom.Size = New System.Drawing.Size(300, 25)
        Me.InputNom.TabIndex = 1
        '
        'InputPrenom
        '
        Me.InputPrenom.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.InputPrenom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.InputPrenom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.InputPrenom.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.InputPrenom.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
        Me.InputPrenom.Name = "InputPrenom"
        Me.InputPrenom.Size = New System.Drawing.Size(240, 25)
        Me.InputPrenom.TabIndex = 3
        '
        'InputDdn
        '
        Me.InputDdn.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.InputDdn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.InputDdn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.InputDdn.HidePromptOnLeave = True
        Me.InputDdn.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
        Me.InputDdn.Mask = "00/00/0000"
        Me.InputDdn.Name = "InputDdn"
        Me.InputDdn.Size = New System.Drawing.Size(116, 25)
        Me.InputDdn.TabIndex = 5
        Me.ToolTip.SetToolTip(Me.InputDdn, "Date de naissance, au clavier : jj/mm/aaaa")
        '
        'CbxPopulation
        '
        Me.CbxPopulation.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CbxPopulation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbxPopulation.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CbxPopulation.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.CbxPopulation.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
        Me.CbxPopulation.Name = "CbxPopulation"
        Me.CbxPopulation.Size = New System.Drawing.Size(164, 25)
        Me.CbxPopulation.TabIndex = 7
        '
        'FlpSites
        '
        Me.FlpSites.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.FlpSites.AutoSize = True
        Me.FlpSites.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.FlpSites.Controls.Add(Me.BtnSites)
        Me.FlpSites.Controls.Add(Me.BtnEffacerSites)
        Me.FlpSites.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
        Me.FlpSites.Name = "FlpSites"
        Me.FlpSites.Size = New System.Drawing.Size(150, 28)
        Me.FlpSites.TabIndex = 8
        Me.FlpSites.WrapContents = False
        '
        'BtnSites
        '
        Me.BtnSites.AutoSize = True
        Me.BtnSites.BackColor = System.Drawing.Color.White
        Me.BtnSites.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnSites.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.BtnSites.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.BtnSites.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.BtnSites.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSites.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.BtnSites.Margin = New System.Windows.Forms.Padding(0)
        Me.BtnSites.MinimumSize = New System.Drawing.Size(0, 27)
        Me.BtnSites.Name = "BtnSites"
        Me.BtnSites.Padding = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.BtnSites.Size = New System.Drawing.Size(116, 27)
        Me.BtnSites.TabIndex = 0
        Me.BtnSites.Text = "Tous les sites ▾"
        Me.BtnSites.UseVisualStyleBackColor = False
        '
        'BtnEffacerSites
        '
        Me.BtnEffacerSites.BackColor = System.Drawing.Color.White
        Me.BtnEffacerSites.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnEffacerSites.FlatAppearance.BorderSize = 0
        Me.BtnEffacerSites.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.BtnEffacerSites.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnEffacerSites.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.BtnEffacerSites.Margin = New System.Windows.Forms.Padding(2, 0, 0, 0)
        Me.BtnEffacerSites.Name = "BtnEffacerSites"
        Me.BtnEffacerSites.Size = New System.Drawing.Size(27, 27)
        Me.BtnEffacerSites.TabIndex = 1
        Me.BtnEffacerSites.Text = "✕"
        Me.ToolTip.SetToolTip(Me.BtnEffacerSites, "Retirer le filtre des sites")
        Me.BtnEffacerSites.UseVisualStyleBackColor = False
        Me.BtnEffacerSites.Visible = False
        '
        'BtnRechercher
        '
        Me.BtnRechercher.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.BtnRechercher.AutoSize = True
        Me.BtnRechercher.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(151, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.BtnRechercher.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnRechercher.FlatAppearance.BorderSize = 0
        Me.BtnRechercher.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(19, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.BtnRechercher.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.BtnRechercher.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnRechercher.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!)
        Me.BtnRechercher.ForeColor = System.Drawing.Color.White
        Me.BtnRechercher.Margin = New System.Windows.Forms.Padding(0)
        Me.BtnRechercher.MinimumSize = New System.Drawing.Size(0, 27)
        Me.BtnRechercher.Name = "BtnRechercher"
        Me.BtnRechercher.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.BtnRechercher.Size = New System.Drawing.Size(98, 27)
        Me.BtnRechercher.TabIndex = 9
        Me.BtnRechercher.Text = "Rechercher"
        Me.ToolTip.SetToolTip(Me.BtnRechercher, "Relancer la recherche (F5)")
        Me.BtnRechercher.UseVisualStyleBackColor = False
        '
        'BtnNouveauPatient
        '
        Me.BtnNouveauPatient.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.BtnNouveauPatient.AutoSize = True
        Me.BtnNouveauPatient.BackColor = System.Drawing.Color.White
        Me.BtnNouveauPatient.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnNouveauPatient.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(151, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.BtnNouveauPatient.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(228, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.BtnNouveauPatient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.BtnNouveauPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnNouveauPatient.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!)
        Me.BtnNouveauPatient.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.BtnNouveauPatient.Margin = New System.Windows.Forms.Padding(0)
        Me.BtnNouveauPatient.MinimumSize = New System.Drawing.Size(0, 27)
        Me.BtnNouveauPatient.Name = "BtnNouveauPatient"
        Me.BtnNouveauPatient.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.BtnNouveauPatient.Size = New System.Drawing.Size(130, 27)
        Me.BtnNouveauPatient.TabIndex = 10
        Me.BtnNouveauPatient.Text = "+ Nouveau patient"
        Me.BtnNouveauPatient.UseVisualStyleBackColor = False
        '
        'LblMessage
        '
        Me.LblMessage.AutoEllipsis = True
        Me.LblMessage.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblMessage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.LblMessage.Location = New System.Drawing.Point(0, 68)
        Me.LblMessage.Name = "LblMessage"
        Me.LblMessage.Padding = New System.Windows.Forms.Padding(16, 0, 16, 0)
        Me.LblMessage.Size = New System.Drawing.Size(1207, 22)
        Me.LblMessage.TabIndex = 1
        Me.LblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'BarreRecherche
        '
        Me.BarreRecherche.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BarreRecherche.Location = New System.Drawing.Point(0, 90)
        Me.BarreRecherche.Name = "BarreRecherche"
        Me.BarreRecherche.Size = New System.Drawing.Size(1207, 3)
        Me.BarreRecherche.TabIndex = 2
        '
        'PnlSeparateurHaut
        '
        Me.PnlSeparateurHaut.BackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.PnlSeparateurHaut.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PnlSeparateurHaut.Location = New System.Drawing.Point(0, 93)
        Me.PnlSeparateurHaut.Name = "PnlSeparateurHaut"
        Me.PnlSeparateurHaut.Size = New System.Drawing.Size(1207, 1)
        Me.PnlSeparateurHaut.TabIndex = 3
        '
        'PnlContenu
        '
        Me.PnlContenu.BackColor = System.Drawing.Color.White
        Me.PnlContenu.Controls.Add(Me.RadPatientGridView)
        Me.PnlContenu.Controls.Add(Me.PnlGrilleEntete)
        Me.PnlContenu.Controls.Add(Me.PnlSeparateurFiche)
        Me.PnlContenu.Controls.Add(Me.PnlFiche)
        Me.PnlContenu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PnlContenu.Location = New System.Drawing.Point(233, 94)
        Me.PnlContenu.Name = "PnlContenu"
        Me.PnlContenu.Size = New System.Drawing.Size(1207, 686)
        Me.PnlContenu.TabIndex = 1
        '
        'RadPatientGridView
        '
        Me.RadPatientGridView.BackColor = System.Drawing.Color.White
        Me.RadPatientGridView.ContextMenuStrip = Me.ContextMenuStrip1
        Me.RadPatientGridView.Cursor = System.Windows.Forms.Cursors.Default
        Me.RadPatientGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadPatientGridView.EnableHotTracking = False
        Me.RadPatientGridView.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.RadPatientGridView.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.RadPatientGridView.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.RadPatientGridView.Location = New System.Drawing.Point(0, 34)
        '
        '
        '
        Me.RadPatientGridView.MasterTemplate.AllowAddNewRow = False
        Me.RadPatientGridView.MasterTemplate.AllowCellContextMenu = False
        Me.RadPatientGridView.MasterTemplate.AllowDeleteRow = False
        Me.RadPatientGridView.MasterTemplate.AllowEditRow = False
        Me.RadPatientGridView.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        GridViewTextBoxColumn1.EnableExpressionEditor = False
        GridViewTextBoxColumn1.HeaderText = "Nom"
        GridViewTextBoxColumn1.HeaderTextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        GridViewTextBoxColumn1.Name = "Nom"
        GridViewTextBoxColumn1.Width = 150
        GridViewTextBoxColumn2.EnableExpressionEditor = False
        GridViewTextBoxColumn2.HeaderText = "Prénom"
        GridViewTextBoxColumn2.HeaderTextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        GridViewTextBoxColumn2.Name = "Prenom"
        GridViewTextBoxColumn2.Width = 120
        GridViewDateTimeColumn1.EnableExpressionEditor = False
        GridViewDateTimeColumn1.FormatString = "{0:dd/MM/yyyy}"
        GridViewDateTimeColumn1.HeaderText = "Naissance"
        GridViewDateTimeColumn1.Name = "Naissance"
        GridViewDateTimeColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        GridViewDateTimeColumn1.Width = 90
        GridViewTextBoxColumn3.AllowSort = False
        GridViewTextBoxColumn3.EnableExpressionEditor = False
        GridViewTextBoxColumn3.HeaderText = "Âge"
        GridViewTextBoxColumn3.HeaderTextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        GridViewTextBoxColumn3.Name = "Age"
        GridViewTextBoxColumn3.Width = 75
        GridViewTextBoxColumn4.EnableExpressionEditor = False
        GridViewTextBoxColumn4.HeaderText = "Site"
        GridViewTextBoxColumn4.HeaderTextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        GridViewTextBoxColumn4.Name = "Site"
        GridViewTextBoxColumn4.Width = 110
        GridViewTextBoxColumn5.EnableExpressionEditor = False
        GridViewTextBoxColumn5.HeaderText = "NIR"
        GridViewTextBoxColumn5.HeaderTextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        GridViewTextBoxColumn5.Name = "Nir"
        GridViewTextBoxColumn5.Width = 195
        GridViewTextBoxColumn6.EnableExpressionEditor = False
        GridViewTextBoxColumn6.HeaderText = "Lieu de naissance"
        GridViewTextBoxColumn6.HeaderTextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        GridViewTextBoxColumn6.Name = "LieuNaissance"
        GridViewTextBoxColumn6.Width = 125
        GridViewDateTimeColumn2.EnableExpressionEditor = False
        GridViewDateTimeColumn2.FormatString = "{0:dd/MM/yyyy}"
        GridViewDateTimeColumn2.HeaderText = "Entrée"
        GridViewDateTimeColumn2.Name = "Entree"
        GridViewDateTimeColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        GridViewDateTimeColumn2.Width = 85
        GridViewDateTimeColumn3.EnableExpressionEditor = False
        GridViewDateTimeColumn3.FormatString = "{0:dd/MM/yyyy}"
        GridViewDateTimeColumn3.HeaderText = "Sortie"
        GridViewDateTimeColumn3.Name = "Sortie"
        GridViewDateTimeColumn3.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        GridViewDateTimeColumn3.Width = 85
        GridViewTextBoxColumn7.EnableExpressionEditor = False
        GridViewTextBoxColumn7.HeaderText = "N°"
        GridViewTextBoxColumn7.HeaderTextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        GridViewTextBoxColumn7.Name = "Id"
        GridViewTextBoxColumn7.Width = 60
        Me.RadPatientGridView.MasterTemplate.Columns.AddRange(New Telerik.WinControls.UI.GridViewDataColumn() {GridViewTextBoxColumn1, GridViewTextBoxColumn2, GridViewDateTimeColumn1, GridViewTextBoxColumn3, GridViewTextBoxColumn4, GridViewTextBoxColumn5, GridViewTextBoxColumn6, GridViewDateTimeColumn2, GridViewDateTimeColumn3, GridViewTextBoxColumn7})
        Me.RadPatientGridView.MasterTemplate.EnableFiltering = True
        Me.RadPatientGridView.MasterTemplate.EnableGrouping = False
        Me.RadPatientGridView.MasterTemplate.ShowFilteringRow = False
        Me.RadPatientGridView.MasterTemplate.ShowRowHeaderColumn = False
        Me.RadPatientGridView.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.RadPatientGridView.Name = "RadPatientGridView"
        Me.RadPatientGridView.ReadOnly = True
        Me.RadPatientGridView.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.RadPatientGridView.ShowGroupPanel = False
        Me.RadPatientGridView.Size = New System.Drawing.Size(906, 652)
        Me.RadPatientGridView.TabIndex = 1
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CréerLesIntervenantsOasisParDéfautToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(276, 26)
        '
        'CréerLesIntervenantsOasisParDéfautToolStripMenuItem
        '
        Me.CréerLesIntervenantsOasisParDéfautToolStripMenuItem.Name = "CréerLesIntervenantsOasisParDéfautToolStripMenuItem"
        Me.CréerLesIntervenantsOasisParDéfautToolStripMenuItem.Size = New System.Drawing.Size(275, 22)
        Me.CréerLesIntervenantsOasisParDéfautToolStripMenuItem.Text = "Créer les intervenants Oasis par défaut"
        '
        'PnlGrilleEntete
        '
        Me.PnlGrilleEntete.Controls.Add(Me.LnkFiltresColonnes)
        Me.PnlGrilleEntete.Controls.Add(Me.LblResultats)
        Me.PnlGrilleEntete.Dock = System.Windows.Forms.DockStyle.Top
        Me.PnlGrilleEntete.Location = New System.Drawing.Point(0, 0)
        Me.PnlGrilleEntete.Name = "PnlGrilleEntete"
        Me.PnlGrilleEntete.Padding = New System.Windows.Forms.Padding(16, 0, 12, 0)
        Me.PnlGrilleEntete.Size = New System.Drawing.Size(906, 34)
        Me.PnlGrilleEntete.TabIndex = 0
        '
        'LnkFiltresColonnes
        '
        Me.LnkFiltresColonnes.ActiveLinkColor = System.Drawing.Color.FromArgb(CType(CType(19, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.LnkFiltresColonnes.Dock = System.Windows.Forms.DockStyle.Right
        Me.LnkFiltresColonnes.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.LnkFiltresColonnes.LinkColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.LnkFiltresColonnes.Location = New System.Drawing.Point(654, 0)
        Me.LnkFiltresColonnes.Name = "LnkFiltresColonnes"
        Me.LnkFiltresColonnes.Size = New System.Drawing.Size(240, 34)
        Me.LnkFiltresColonnes.TabIndex = 1
        Me.LnkFiltresColonnes.TabStop = True
        Me.LnkFiltresColonnes.Text = "Filtrer dans la liste"
        Me.LnkFiltresColonnes.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.ToolTip.SetToolTip(Me.LnkFiltresColonnes, "Affiche une ligne de filtres sous les en-têtes : elle filtre les patients déjà trouvés, sans nouvelle lecture en base")
        '
        'LblResultats
        '
        Me.LblResultats.AutoEllipsis = True
        Me.LblResultats.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblResultats.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!)
        Me.LblResultats.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblResultats.Location = New System.Drawing.Point(16, 0)
        Me.LblResultats.Name = "LblResultats"
        Me.LblResultats.Size = New System.Drawing.Size(638, 34)
        Me.LblResultats.TabIndex = 0
        Me.LblResultats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PnlSeparateurFiche
        '
        Me.PnlSeparateurFiche.BackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.PnlSeparateurFiche.Dock = System.Windows.Forms.DockStyle.Right
        Me.PnlSeparateurFiche.Location = New System.Drawing.Point(906, 0)
        Me.PnlSeparateurFiche.Name = "PnlSeparateurFiche"
        Me.PnlSeparateurFiche.Size = New System.Drawing.Size(1, 686)
        Me.PnlSeparateurFiche.TabIndex = 2
        '
        'PnlFiche
        '
        Me.PnlFiche.Controls.Add(Me.TlpFiche)
        Me.PnlFiche.Controls.Add(Me.PnlFicheVide)
        Me.PnlFiche.Dock = System.Windows.Forms.DockStyle.Right
        Me.PnlFiche.Location = New System.Drawing.Point(907, 0)
        Me.PnlFiche.Name = "PnlFiche"
        Me.PnlFiche.Padding = New System.Windows.Forms.Padding(16, 14, 16, 12)
        Me.PnlFiche.Size = New System.Drawing.Size(300, 686)
        Me.PnlFiche.TabIndex = 3
        '
        'TlpFiche
        '
        Me.TlpFiche.ColumnCount = 1
        Me.TlpFiche.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TlpFiche.Controls.Add(Me.LblFicheNom, 0, 0)
        Me.TlpFiche.Controls.Add(Me.LblFicheIdentite, 0, 1)
        Me.TlpFiche.Controls.Add(Me.LblFicheNir, 0, 2)
        Me.TlpFiche.Controls.Add(Me.LblFicheSite, 0, 3)
        Me.TlpFiche.Controls.Add(Me.FlpBadges, 0, 4)
        Me.TlpFiche.Controls.Add(Me.LblFicheAvertissement, 0, 5)
        Me.TlpFiche.Controls.Add(Me.FlpActions, 0, 6)
        Me.TlpFiche.Controls.Add(Me.LblFicheAide, 0, 7)
        Me.TlpFiche.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TlpFiche.Location = New System.Drawing.Point(16, 14)
        Me.TlpFiche.Name = "TlpFiche"
        Me.TlpFiche.RowCount = 9
        Me.TlpFiche.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TlpFiche.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TlpFiche.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TlpFiche.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TlpFiche.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TlpFiche.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TlpFiche.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TlpFiche.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TlpFiche.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TlpFiche.Size = New System.Drawing.Size(268, 660)
        Me.TlpFiche.TabIndex = 0
        Me.TlpFiche.Visible = False
        '
        'LblFicheNom
        '
        Me.LblFicheNom.AutoSize = True
        Me.LblFicheNom.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!)
        Me.LblFicheNom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.LblFicheNom.Margin = New System.Windows.Forms.Padding(0, 0, 0, 2)
        Me.LblFicheNom.MaximumSize = New System.Drawing.Size(268, 0)
        Me.LblFicheNom.Name = "LblFicheNom"
        Me.LblFicheNom.TabIndex = 0
        Me.LblFicheNom.Text = "NOM Prénom"
        '
        'LblFicheIdentite
        '
        Me.LblFicheIdentite.AutoSize = True
        Me.LblFicheIdentite.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblFicheIdentite.Margin = New System.Windows.Forms.Padding(0, 0, 0, 2)
        Me.LblFicheIdentite.MaximumSize = New System.Drawing.Size(268, 0)
        Me.LblFicheIdentite.Name = "LblFicheIdentite"
        Me.LblFicheIdentite.TabIndex = 1
        Me.LblFicheIdentite.Text = "Né(e) le"
        '
        'LblFicheNir
        '
        Me.LblFicheNir.AutoSize = True
        Me.LblFicheNir.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblFicheNir.Margin = New System.Windows.Forms.Padding(0, 0, 0, 2)
        Me.LblFicheNir.MaximumSize = New System.Drawing.Size(268, 0)
        Me.LblFicheNir.Name = "LblFicheNir"
        Me.LblFicheNir.TabIndex = 2
        Me.LblFicheNir.Text = "NIR"
        '
        'LblFicheSite
        '
        Me.LblFicheSite.AutoSize = True
        Me.LblFicheSite.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblFicheSite.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.LblFicheSite.MaximumSize = New System.Drawing.Size(268, 0)
        Me.LblFicheSite.Name = "LblFicheSite"
        Me.LblFicheSite.TabIndex = 3
        Me.LblFicheSite.Text = "Site"
        '
        'FlpBadges
        '
        Me.FlpBadges.AutoSize = True
        Me.FlpBadges.Controls.Add(Me.LblBadgeAld)
        Me.FlpBadges.Controls.Add(Me.LblBadgeEpisode)
        Me.FlpBadges.Controls.Add(Me.LblFicheChargement)
        Me.FlpBadges.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
        Me.FlpBadges.MinimumSize = New System.Drawing.Size(0, 22)
        Me.FlpBadges.Name = "FlpBadges"
        Me.FlpBadges.Size = New System.Drawing.Size(268, 22)
        Me.FlpBadges.TabIndex = 4
        '
        'LblBadgeAld
        '
        Me.LblBadgeAld.AutoSize = True
        Me.LblBadgeAld.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.LblBadgeAld.Font = New System.Drawing.Font("Segoe UI Semibold", 8.25!)
        Me.LblBadgeAld.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.LblBadgeAld.Margin = New System.Windows.Forms.Padding(0, 0, 6, 4)
        Me.LblBadgeAld.Name = "LblBadgeAld"
        Me.LblBadgeAld.Padding = New System.Windows.Forms.Padding(6, 2, 6, 2)
        Me.LblBadgeAld.TabIndex = 0
        Me.LblBadgeAld.Text = "ALD"
        Me.LblBadgeAld.Visible = False
        '
        'LblBadgeEpisode
        '
        Me.LblBadgeEpisode.AutoSize = True
        Me.LblBadgeEpisode.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.LblBadgeEpisode.Font = New System.Drawing.Font("Segoe UI Semibold", 8.25!)
        Me.LblBadgeEpisode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(133, Byte), Integer), CType(CType(79, Byte), Integer), CType(CType(11, Byte), Integer))
        Me.LblBadgeEpisode.Margin = New System.Windows.Forms.Padding(0, 0, 6, 4)
        Me.LblBadgeEpisode.Name = "LblBadgeEpisode"
        Me.LblBadgeEpisode.Padding = New System.Windows.Forms.Padding(6, 2, 6, 2)
        Me.LblBadgeEpisode.TabIndex = 1
        Me.LblBadgeEpisode.Text = "Épisode en cours"
        Me.LblBadgeEpisode.Visible = False
        '
        'LblFicheChargement
        '
        Me.LblFicheChargement.AutoSize = True
        Me.LblFicheChargement.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.LblFicheChargement.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.LblFicheChargement.Margin = New System.Windows.Forms.Padding(0, 2, 0, 4)
        Me.LblFicheChargement.MaximumSize = New System.Drawing.Size(268, 0)
        Me.LblFicheChargement.Name = "LblFicheChargement"
        Me.LblFicheChargement.TabIndex = 2
        Me.LblFicheChargement.Text = "Lecture du dossier…"
        Me.LblFicheChargement.Visible = False
        '
        'LblFicheAvertissement
        '
        Me.LblFicheAvertissement.AutoSize = True
        Me.LblFicheAvertissement.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.LblFicheAvertissement.ForeColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.LblFicheAvertissement.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.LblFicheAvertissement.MaximumSize = New System.Drawing.Size(268, 0)
        Me.LblFicheAvertissement.MinimumSize = New System.Drawing.Size(268, 0)
        Me.LblFicheAvertissement.Name = "LblFicheAvertissement"
        Me.LblFicheAvertissement.Padding = New System.Windows.Forms.Padding(8, 6, 8, 6)
        Me.LblFicheAvertissement.TabIndex = 5
        Me.LblFicheAvertissement.Text = "Avertissement"
        Me.LblFicheAvertissement.Visible = False
        '
        'FlpActions
        '
        Me.FlpActions.AutoSize = True
        Me.FlpActions.Controls.Add(Me.BtnSynthese)
        Me.FlpActions.Controls.Add(Me.BtnEpisode)
        Me.FlpActions.Controls.Add(Me.BtnLigneDeVie)
        Me.FlpActions.Controls.Add(Me.BtnRendezVous)
        Me.FlpActions.Controls.Add(Me.BtnVaccin)
        Me.FlpActions.Controls.Add(Me.BtnDetailPatient)
        Me.FlpActions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.FlpActions.Margin = New System.Windows.Forms.Padding(0)
        Me.FlpActions.Name = "FlpActions"
        Me.FlpActions.Size = New System.Drawing.Size(268, 216)
        Me.FlpActions.TabIndex = 6
        Me.FlpActions.WrapContents = False
        '
        'BtnSynthese
        '
        Me.BtnSynthese.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(151, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.BtnSynthese.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnSynthese.FlatAppearance.BorderSize = 0
        Me.BtnSynthese.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(19, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.BtnSynthese.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.BtnSynthese.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSynthese.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!)
        Me.BtnSynthese.ForeColor = System.Drawing.Color.White
        Me.BtnSynthese.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
        Me.BtnSynthese.Name = "BtnSynthese"
        Me.BtnSynthese.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.BtnSynthese.Size = New System.Drawing.Size(268, 34)
        Me.BtnSynthese.TabIndex = 0
        Me.BtnSynthese.Text = "Outil de synthèse"
        Me.BtnSynthese.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnSynthese.UseVisualStyleBackColor = False
        '
        'BtnEpisode
        '
        Me.BtnEpisode.BackColor = System.Drawing.Color.White
        Me.BtnEpisode.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnEpisode.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.BtnEpisode.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.BtnEpisode.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.BtnEpisode.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnEpisode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.BtnEpisode.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
        Me.BtnEpisode.Name = "BtnEpisode"
        Me.BtnEpisode.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.BtnEpisode.Size = New System.Drawing.Size(268, 32)
        Me.BtnEpisode.TabIndex = 1
        Me.BtnEpisode.Text = "Épisode"
        Me.BtnEpisode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnEpisode.UseVisualStyleBackColor = False
        '
        'BtnLigneDeVie
        '
        Me.BtnLigneDeVie.BackColor = System.Drawing.Color.White
        Me.BtnLigneDeVie.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnLigneDeVie.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.BtnLigneDeVie.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.BtnLigneDeVie.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.BtnLigneDeVie.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnLigneDeVie.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.BtnLigneDeVie.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
        Me.BtnLigneDeVie.Name = "BtnLigneDeVie"
        Me.BtnLigneDeVie.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.BtnLigneDeVie.Size = New System.Drawing.Size(268, 32)
        Me.BtnLigneDeVie.TabIndex = 2
        Me.BtnLigneDeVie.Text = "Ligne de vie"
        Me.BtnLigneDeVie.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnLigneDeVie.UseVisualStyleBackColor = False
        '
        'BtnRendezVous
        '
        Me.BtnRendezVous.BackColor = System.Drawing.Color.White
        Me.BtnRendezVous.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnRendezVous.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.BtnRendezVous.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.BtnRendezVous.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.BtnRendezVous.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnRendezVous.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.BtnRendezVous.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
        Me.BtnRendezVous.Name = "BtnRendezVous"
        Me.BtnRendezVous.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.BtnRendezVous.Size = New System.Drawing.Size(268, 32)
        Me.BtnRendezVous.TabIndex = 3
        Me.BtnRendezVous.Text = "Rendez-vous"
        Me.BtnRendezVous.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnRendezVous.UseVisualStyleBackColor = False
        '
        'BtnVaccin
        '
        Me.BtnVaccin.BackColor = System.Drawing.Color.White
        Me.BtnVaccin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnVaccin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.BtnVaccin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.BtnVaccin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.BtnVaccin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnVaccin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.BtnVaccin.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
        Me.BtnVaccin.Name = "BtnVaccin"
        Me.BtnVaccin.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.BtnVaccin.Size = New System.Drawing.Size(268, 32)
        Me.BtnVaccin.TabIndex = 4
        Me.BtnVaccin.Text = "Vaccins"
        Me.BtnVaccin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnVaccin.UseVisualStyleBackColor = False
        '
        'BtnDetailPatient
        '
        Me.BtnDetailPatient.BackColor = System.Drawing.Color.White
        Me.BtnDetailPatient.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnDetailPatient.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.BtnDetailPatient.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.BtnDetailPatient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.BtnDetailPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnDetailPatient.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.BtnDetailPatient.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
        Me.BtnDetailPatient.Name = "BtnDetailPatient"
        Me.BtnDetailPatient.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.BtnDetailPatient.Size = New System.Drawing.Size(268, 32)
        Me.BtnDetailPatient.TabIndex = 5
        Me.BtnDetailPatient.Text = "Détail du patient"
        Me.BtnDetailPatient.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnDetailPatient.UseVisualStyleBackColor = False
        '
        'LblFicheAide
        '
        Me.LblFicheAide.AutoSize = True
        Me.LblFicheAide.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.LblFicheAide.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.LblFicheAide.Margin = New System.Windows.Forms.Padding(0, 8, 0, 0)
        Me.LblFicheAide.MaximumSize = New System.Drawing.Size(268, 0)
        Me.LblFicheAide.Name = "LblFicheAide"
        Me.LblFicheAide.TabIndex = 7
        Me.LblFicheAide.Text = "Entrée ou double clic : outil de synthèse"
        '
        'PnlFicheVide
        '
        Me.PnlFicheVide.Controls.Add(Me.LblFicheVideAide)
        Me.PnlFicheVide.Controls.Add(Me.LblFicheVideTitre)
        Me.PnlFicheVide.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PnlFicheVide.Location = New System.Drawing.Point(16, 14)
        Me.PnlFicheVide.Name = "PnlFicheVide"
        Me.PnlFicheVide.Padding = New System.Windows.Forms.Padding(0, 120, 0, 0)
        Me.PnlFicheVide.Size = New System.Drawing.Size(268, 660)
        Me.PnlFicheVide.TabIndex = 1
        '
        'LblFicheVideAide
        '
        Me.LblFicheVideAide.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblFicheVideAide.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.LblFicheVideAide.Location = New System.Drawing.Point(0, 146)
        Me.LblFicheVideAide.Name = "LblFicheVideAide"
        Me.LblFicheVideAide.Size = New System.Drawing.Size(268, 60)
        Me.LblFicheVideAide.TabIndex = 1
        Me.LblFicheVideAide.Text = "Sa fiche s'affiche ici, avec ses alertes et les actions possibles."
        Me.LblFicheVideAide.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'LblFicheVideTitre
        '
        Me.LblFicheVideTitre.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblFicheVideTitre.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.LblFicheVideTitre.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblFicheVideTitre.Location = New System.Drawing.Point(0, 120)
        Me.LblFicheVideTitre.Name = "LblFicheVideTitre"
        Me.LblFicheVideTitre.Size = New System.Drawing.Size(268, 26)
        Me.LblFicheVideTitre.TabIndex = 0
        Me.LblFicheVideTitre.Text = "Sélectionnez un patient"
        Me.LblFicheVideTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TimerRecherche
        '
        Me.TimerRecherche.Interval = 500
        '
        'TimerFiche
        '
        Me.TimerFiche.Interval = 250
        '
        'RadFPatientListe
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1440, 780)
        Me.Controls.Add(Me.PnlContenu)
        Me.Controls.Add(Me.PnlRecherche)
        Me.Controls.Add(Me.PnlSeparateurNav)
        Me.Controls.Add(Me.PnlNavigation)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(1100, 620)
        Me.Name = "RadFPatientListe"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Liste des patients"
        Me.PnlNavigation.ResumeLayout(False)
        Me.FlpNavigation.ResumeLayout(False)
        Me.FlpNavigation.PerformLayout()
        CType(Me.PicLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PnlUtilisateur.ResumeLayout(False)
        Me.PnlRecherche.ResumeLayout(False)
        Me.TlpRecherche.ResumeLayout(False)
        Me.TlpRecherche.PerformLayout()
        Me.FlpSites.ResumeLayout(False)
        Me.FlpSites.PerformLayout()
        CType(Me.RadPatientGridView.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPatientGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PnlContenu.ResumeLayout(False)
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.PnlGrilleEntete.ResumeLayout(False)
        Me.PnlFiche.ResumeLayout(False)
        Me.TlpFiche.ResumeLayout(False)
        Me.TlpFiche.PerformLayout()
        Me.FlpBadges.ResumeLayout(False)
        Me.FlpBadges.PerformLayout()
        Me.FlpActions.ResumeLayout(False)
        Me.PnlFicheVide.ResumeLayout(False)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PnlNavigation As Panel
    Friend WithEvents FlpNavigation As FlowLayoutPanel
    Friend WithEvents BtnNavPatients As BoutonNavigation
    Friend WithEvents LblSectionTravail As Label
    Friend WithEvents BtnNavEpisodesEnCours As BoutonNavigation
    Friend WithEvents BtnNavAValider As BoutonNavigation
    Friend WithEvents BtnNavTaches As BoutonNavigation
    Friend WithEvents BtnNavActivite As BoutonNavigation
    Friend WithEvents LblSectionSuivi As Label
    Friend WithEvents BtnNavRdvEnCours As BoutonNavigation
    Friend WithEvents BtnNavSansRdv As BoutonNavigation
    Friend WithEvents LblSectionOutils As Label
    Friend WithEvents BtnNavResultats As BoutonNavigation
    Friend WithEvents BtnNavRequetes As BoutonNavigation
    Friend WithEvents BtnNavWiki As BoutonNavigation
    Friend WithEvents BtnNavAdministration As BoutonNavigation
    Friend WithEvents PicLogo As PictureBox
    Friend WithEvents PnlUtilisateur As Panel
    Friend WithEvents BtnDeconnexion As BoutonNavigation
    Friend WithEvents LblVersion As Label
    Friend WithEvents LblProfil As Label
    Friend WithEvents LblUtilisateur As Label
    Friend WithEvents PnlSeparateurNav As Panel
    Friend WithEvents PnlRecherche As Panel
    Friend WithEvents TlpRecherche As TableLayoutPanel
    Friend WithEvents LblNom As Label
    Friend WithEvents LblPrenom As Label
    Friend WithEvents LblDdn As Label
    Friend WithEvents LblPopulation As Label
    Friend WithEvents InputNom As TextBox
    Friend WithEvents InputPrenom As TextBox
    Friend WithEvents InputDdn As MaskedTextBox
    Friend WithEvents CbxPopulation As ComboBox
    Friend WithEvents FlpSites As FlowLayoutPanel
    Friend WithEvents BtnSites As Button
    Friend WithEvents BtnEffacerSites As Button
    Friend WithEvents BtnRechercher As Button
    Friend WithEvents BtnNouveauPatient As Button
    Friend WithEvents LblMessage As Label
    Friend WithEvents BarreRecherche As BarreActivite
    Friend WithEvents PnlSeparateurHaut As Panel
    Friend WithEvents PnlContenu As Panel
    Friend WithEvents RadPatientGridView As Telerik.WinControls.UI.RadGridView
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents CréerLesIntervenantsOasisParDéfautToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PnlGrilleEntete As Panel
    Friend WithEvents LnkFiltresColonnes As LinkLabel
    Friend WithEvents LblResultats As Label
    Friend WithEvents PnlSeparateurFiche As Panel
    Friend WithEvents PnlFiche As Panel
    Friend WithEvents TlpFiche As TableLayoutPanel
    Friend WithEvents LblFicheNom As Label
    Friend WithEvents LblFicheIdentite As Label
    Friend WithEvents LblFicheNir As Label
    Friend WithEvents LblFicheSite As Label
    Friend WithEvents FlpBadges As FlowLayoutPanel
    Friend WithEvents LblBadgeAld As Label
    Friend WithEvents LblBadgeEpisode As Label
    Friend WithEvents LblFicheChargement As Label
    Friend WithEvents LblFicheAvertissement As Label
    Friend WithEvents FlpActions As FlowLayoutPanel
    Friend WithEvents BtnSynthese As Button
    Friend WithEvents BtnEpisode As Button
    Friend WithEvents BtnLigneDeVie As Button
    Friend WithEvents BtnRendezVous As Button
    Friend WithEvents BtnVaccin As Button
    Friend WithEvents BtnDetailPatient As Button
    Friend WithEvents LblFicheAide As Label
    Friend WithEvents PnlFicheVide As Panel
    Friend WithEvents LblFicheVideAide As Label
    Friend WithEvents LblFicheVideTitre As Label
    Friend WithEvents ToolTip As ToolTip
    Friend WithEvents TimerRecherche As System.Windows.Forms.Timer
    Friend WithEvents TimerFiche As System.Windows.Forms.Timer
End Class
