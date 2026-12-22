<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLogin
    Inherits Telerik.WinControls.UI.RadForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLogin))
        Me.TlpContenu = New System.Windows.Forms.TableLayoutPanel()
        Me.PicLogo = New System.Windows.Forms.PictureBox()
        Me.LblTitre = New System.Windows.Forms.Label()
        Me.LblStatut = New System.Windows.Forms.Label()
        Me.LblIdentifiant = New System.Windows.Forms.Label()
        Me.TxtLogin = New System.Windows.Forms.TextBox()
        Me.LblMotDePasse = New System.Windows.Forms.Label()
        Me.PnlMotDePasse = New System.Windows.Forms.Panel()
        Me.TxtPassword = New System.Windows.Forms.TextBox()
        Me.BtnAfficherMotDePasse = New System.Windows.Forms.Button()
        Me.LblVerrMaj = New System.Windows.Forms.Label()
        Me.BtnConnexion = New System.Windows.Forms.Button()
        Me.BarreAttente = New Global.Oasis_WF.BarreAttente()
        Me.LnkChangerMotDePasse = New System.Windows.Forms.LinkLabel()
        Me.PnlPied = New System.Windows.Forms.Panel()
        Me.LblContactAdmin = New System.Windows.Forms.Label()
        Me.LblVersion = New System.Windows.Forms.Label()
        Me.PnlSeparateur = New System.Windows.Forms.Panel()
        Me.TlpContenu.SuspendLayout()
        CType(Me.PicLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PnlMotDePasse.SuspendLayout()
        Me.PnlPied.SuspendLayout()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TlpContenu
        '
        Me.TlpContenu.BackColor = System.Drawing.Color.White
        Me.TlpContenu.ColumnCount = 1
        Me.TlpContenu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TlpContenu.Controls.Add(Me.PicLogo, 0, 0)
        Me.TlpContenu.Controls.Add(Me.LblTitre, 0, 1)
        Me.TlpContenu.Controls.Add(Me.LblStatut, 0, 2)
        Me.TlpContenu.Controls.Add(Me.LblIdentifiant, 0, 3)
        Me.TlpContenu.Controls.Add(Me.TxtLogin, 0, 4)
        Me.TlpContenu.Controls.Add(Me.LblMotDePasse, 0, 5)
        Me.TlpContenu.Controls.Add(Me.PnlMotDePasse, 0, 6)
        Me.TlpContenu.Controls.Add(Me.LblVerrMaj, 0, 7)
        Me.TlpContenu.Controls.Add(Me.BtnConnexion, 0, 8)
        Me.TlpContenu.Controls.Add(Me.BarreAttente, 0, 9)
        Me.TlpContenu.Controls.Add(Me.LnkChangerMotDePasse, 0, 10)
        Me.TlpContenu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TlpContenu.Location = New System.Drawing.Point(0, 0)
        Me.TlpContenu.Name = "TlpContenu"
        Me.TlpContenu.Padding = New System.Windows.Forms.Padding(28, 22, 28, 14)
        Me.TlpContenu.RowCount = 11
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70.0!))
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28.0!))
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46.0!))
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37.0!))
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10.0!))
        Me.TlpContenu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.TlpContenu.Size = New System.Drawing.Size(380, 407)
        Me.TlpContenu.TabIndex = 0
        '
        'PicLogo
        '
        Me.PicLogo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PicLogo.Image = CType(resources.GetObject("PicLogo.Image"), System.Drawing.Image)
        Me.PicLogo.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.PicLogo.Name = "PicLogo"
        Me.PicLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PicLogo.TabStop = False
        '
        'LblTitre
        '
        Me.LblTitre.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblTitre.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!)
        Me.LblTitre.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.LblTitre.Margin = New System.Windows.Forms.Padding(0)
        Me.LblTitre.Name = "LblTitre"
        Me.LblTitre.Text = "Connexion à Oasis"
        Me.LblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblStatut
        '
        Me.LblStatut.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblStatut.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.LblStatut.Margin = New System.Windows.Forms.Padding(0, 2, 0, 8)
        Me.LblStatut.Name = "LblStatut"
        Me.LblStatut.Padding = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.LblStatut.Text = "Saisissez votre identifiant et votre mot de passe."
        Me.LblStatut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblIdentifiant
        '
        Me.LblIdentifiant.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblIdentifiant.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblIdentifiant.Margin = New System.Windows.Forms.Padding(0)
        Me.LblIdentifiant.Name = "LblIdentifiant"
        Me.LblIdentifiant.TabIndex = 0
        Me.LblIdentifiant.Text = "&Identifiant"
        Me.LblIdentifiant.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtLogin
        '
        Me.TxtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtLogin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtLogin.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TxtLogin.Margin = New System.Windows.Forms.Padding(0, 3, 0, 9)
        Me.TxtLogin.MaxLength = 45
        Me.TxtLogin.Name = "TxtLogin"
        Me.TxtLogin.TabIndex = 1
        '
        'LblMotDePasse
        '
        Me.LblMotDePasse.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblMotDePasse.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.LblMotDePasse.Margin = New System.Windows.Forms.Padding(0)
        Me.LblMotDePasse.Name = "LblMotDePasse"
        Me.LblMotDePasse.TabIndex = 2
        Me.LblMotDePasse.Text = "&Mot de passe"
        Me.LblMotDePasse.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PnlMotDePasse
        '
        Me.PnlMotDePasse.BackColor = System.Drawing.SystemColors.Window
        Me.PnlMotDePasse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PnlMotDePasse.Controls.Add(Me.TxtPassword)
        Me.PnlMotDePasse.Controls.Add(Me.BtnAfficherMotDePasse)
        Me.PnlMotDePasse.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PnlMotDePasse.Margin = New System.Windows.Forms.Padding(0, 3, 0, 0)
        Me.PnlMotDePasse.Name = "PnlMotDePasse"
        Me.PnlMotDePasse.Size = New System.Drawing.Size(324, 27)
        Me.PnlMotDePasse.TabIndex = 3
        '
        'TxtPassword
        '
        Me.TxtPassword.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TxtPassword.Location = New System.Drawing.Point(4, 3)
        Me.TxtPassword.MaxLength = 45
        Me.TxtPassword.Name = "TxtPassword"
        Me.TxtPassword.Size = New System.Drawing.Size(244, 18)
        Me.TxtPassword.TabIndex = 0
        Me.TxtPassword.UseSystemPasswordChar = True
        '
        'BtnAfficherMotDePasse
        '
        Me.BtnAfficherMotDePasse.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnAfficherMotDePasse.Dock = System.Windows.Forms.DockStyle.Right
        Me.BtnAfficherMotDePasse.FlatAppearance.BorderSize = 0
        Me.BtnAfficherMotDePasse.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.BtnAfficherMotDePasse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.BtnAfficherMotDePasse.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnAfficherMotDePasse.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.BtnAfficherMotDePasse.ForeColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.BtnAfficherMotDePasse.Location = New System.Drawing.Point(252, 0)
        Me.BtnAfficherMotDePasse.Name = "BtnAfficherMotDePasse"
        Me.BtnAfficherMotDePasse.Size = New System.Drawing.Size(70, 25)
        Me.BtnAfficherMotDePasse.TabIndex = 1
        Me.BtnAfficherMotDePasse.TabStop = False
        Me.BtnAfficherMotDePasse.Text = "Afficher"
        Me.BtnAfficherMotDePasse.UseVisualStyleBackColor = False
        '
        'LblVerrMaj
        '
        Me.LblVerrMaj.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblVerrMaj.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LblVerrMaj.Margin = New System.Windows.Forms.Padding(0, 2, 0, 0)
        Me.LblVerrMaj.Name = "LblVerrMaj"
        Me.LblVerrMaj.TextAlign = System.Drawing.ContentAlignment.TopLeft
        '
        'BtnConnexion
        '
        Me.BtnConnexion.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(151, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.BtnConnexion.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnConnexion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.BtnConnexion.FlatAppearance.BorderSize = 0
        Me.BtnConnexion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(19, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.BtnConnexion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(131, Byte), Integer), CType(CType(153, Byte), Integer))
        Me.BtnConnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnConnexion.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.BtnConnexion.ForeColor = System.Drawing.Color.White
        Me.BtnConnexion.Margin = New System.Windows.Forms.Padding(0)
        Me.BtnConnexion.Name = "BtnConnexion"
        Me.BtnConnexion.TabIndex = 4
        Me.BtnConnexion.Text = "&Se connecter"
        Me.BtnConnexion.UseVisualStyleBackColor = False
        '
        'BarreAttente
        '
        Me.BarreAttente.Dock = System.Windows.Forms.DockStyle.Fill
        Me.BarreAttente.Margin = New System.Windows.Forms.Padding(0, 4, 0, 2)
        Me.BarreAttente.Name = "BarreAttente"
        Me.BarreAttente.TabStop = False
        '
        'LnkChangerMotDePasse
        '
        Me.LnkChangerMotDePasse.ActiveLinkColor = System.Drawing.Color.FromArgb(CType(CType(19, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.LnkChangerMotDePasse.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LnkChangerMotDePasse.AutoSize = True
        Me.LnkChangerMotDePasse.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.LnkChangerMotDePasse.LinkColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.LnkChangerMotDePasse.Margin = New System.Windows.Forms.Padding(0, 8, 0, 0)
        Me.LnkChangerMotDePasse.Name = "LnkChangerMotDePasse"
        Me.LnkChangerMotDePasse.TabIndex = 5
        Me.LnkChangerMotDePasse.TabStop = True
        Me.LnkChangerMotDePasse.Text = "Changer mon mot de passe"
        '
        'PnlPied
        '
        Me.PnlPied.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.PnlPied.Controls.Add(Me.LblContactAdmin)
        Me.PnlPied.Controls.Add(Me.LblVersion)
        Me.PnlPied.Controls.Add(Me.PnlSeparateur)
        Me.PnlPied.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PnlPied.Location = New System.Drawing.Point(0, 407)
        Me.PnlPied.Name = "PnlPied"
        Me.PnlPied.Padding = New System.Windows.Forms.Padding(12, 0, 12, 4)
        Me.PnlPied.Size = New System.Drawing.Size(380, 54)
        Me.PnlPied.TabIndex = 1
        '
        'LblContactAdmin
        '
        Me.LblContactAdmin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblContactAdmin.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.LblContactAdmin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.LblContactAdmin.Name = "LblContactAdmin"
        Me.LblContactAdmin.Text = "En cas de problème, contactez l'administrateur (ContactAdministrateur dans App.config)."
        Me.LblContactAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblVersion
        '
        Me.LblVersion.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblVersion.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.LblVersion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.LblVersion.Name = "LblVersion"
        Me.LblVersion.Size = New System.Drawing.Size(356, 16)
        Me.LblVersion.Text = "Version"
        Me.LblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PnlSeparateur
        '
        Me.PnlSeparateur.BackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.PnlSeparateur.Dock = System.Windows.Forms.DockStyle.Top
        Me.PnlSeparateur.Name = "PnlSeparateur"
        Me.PnlSeparateur.Size = New System.Drawing.Size(356, 1)
        '
        'FrmLogin
        '
        Me.AcceptButton = Me.BtnConnexion
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(380, 461)
        Me.Controls.Add(Me.TlpContenu)
        Me.Controls.Add(Me.PnlPied)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmLogin"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Oasis — Connexion"
        Me.TlpContenu.ResumeLayout(False)
        Me.TlpContenu.PerformLayout()
        CType(Me.PicLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PnlMotDePasse.ResumeLayout(False)
        Me.PnlMotDePasse.PerformLayout()
        Me.PnlPied.ResumeLayout(False)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TlpContenu As TableLayoutPanel
    Friend WithEvents PicLogo As PictureBox
    Friend WithEvents LblTitre As Label
    Friend WithEvents LblStatut As Label
    Friend WithEvents LblIdentifiant As Label
    Friend WithEvents TxtLogin As TextBox
    Friend WithEvents LblMotDePasse As Label
    Friend WithEvents PnlMotDePasse As Panel
    Friend WithEvents TxtPassword As TextBox
    Friend WithEvents BtnAfficherMotDePasse As Button
    Friend WithEvents LblVerrMaj As Label
    Friend WithEvents BtnConnexion As Button
    Friend WithEvents BarreAttente As BarreAttente
    Friend WithEvents LnkChangerMotDePasse As LinkLabel
    Friend WithEvents PnlPied As Panel
    Friend WithEvents LblContactAdmin As Label
    Friend WithEvents LblVersion As Label
    Friend WithEvents PnlSeparateur As Panel
End Class
