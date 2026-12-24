Imports System.ComponentModel
Imports System.Configuration
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Threading.Tasks
Imports Oasis_Common
Imports Oasis_WF.My.Resources
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Localization
Imports Telerik.WinForms.RichTextEditor

''' <summary>
''' Écran de connexion d'Oasis, formulaire principal de l'application.
'''
''' L'authentification passe par /api/login (ApiOasis.loginRest), hors du thread
''' de l'interface : la fenêtre reste servie pendant l'appel, une barre d'attente
''' tourne et une seconde demande est ignorée. Les erreurs s'affichent dans le
''' formulaire, sous le titre, plutôt que dans une boîte de dialogue.
'''
''' Inchangé par rapport à l'écran précédent : l'accès à la maintenance (identifiant
''' vide, mot de passe de maintenance, clic sur « Changer mon mot de passe »), le
''' décompte des échecs et le blocage du poste, le changement de mot de passe imposé.
''' </summary>
Public Class FrmLogin

    Private Const MessageEchecIdentifiants As String = "Identifiant et/ou mot de passe erroné !"
    Private Const TexteInvitation As String = "Saisissez votre identifiant et votre mot de passe."
    Private Const TexteBoutonConnexion As String = "&Se connecter"

    Private Shared ReadOnly CouleurBouton As Color = Color.FromArgb(28, 151, 175)
    Private Shared ReadOnly CouleurBoutonAttente As Color = Color.FromArgb(118, 190, 206)
    Private Shared ReadOnly CouleurTexteStatut As Color = Color.FromArgb(94, 100, 110)
    Private Shared ReadOnly CouleurTexteErreur As Color = Color.FromArgb(163, 45, 45)
    Private Shared ReadOnly CouleurFondErreur As Color = Color.FromArgb(252, 235, 235)

    ''' <summary>Vrai entre le clic sur « Se connecter » et l'ouverture de la liste des patients.</summary>
    Private _connexionEnCours As Boolean

    Public Sub New()

        ' Cet appel est requis par le concepteur.
        InitializeComponent()

        '  --- init internationnalisation du richTextBoxEditor ( 1 shot)
        RichTextBoxLocalizationProvider.CurrentProvider = RichTextBoxLocalizationProvider.FromStream(New MemoryStream(New System.Text.UTF8Encoding().GetBytes(FrenchRichTextBoxStrings.RichTextBoxStrings)))
        '  --- init internationnalisation du radgridview
        RadGridLocalizationProvider.CurrentProvider = New FrenchRadGridViewLocalizationProvider()

        Dim contactAdmin = ConfigurationManager.AppSettings("ContactAdministrateur")
        LblContactAdmin.Text = If(contactAdmin, "")
        LblVersion.Text = "Version " & AssemblyVersion

        ' La pause de 2 s qui figurait ici retardait le démarrage sans rien apporter :
        ' le framework VB laisse déjà l'écran d'accueil au moins 2 s à l'écran
        ' (MinimumSplashScreenDisplayTime).
        '
        ' Pas de mémorisation de l'identifiant ni de bouton Quitter : plusieurs
        ' personnes se connectent sur le même poste. On ferme par la croix.
    End Sub

    Private Sub FrmLogin_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        TxtLogin.Select()
    End Sub

#Region "Connexion"

    Private Async Sub BtnConnexion_Click(sender As Object, e As EventArgs) Handles BtnConnexion.Click
        Await ConnecterAsync(changementVolontaire:=False)
    End Sub

    Private Async Sub LnkChangerMotDePasse_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LnkChangerMotDePasse.LinkClicked
        Await ConnecterAsync(changementVolontaire:=True)
    End Sub

    ''' <param name="changementVolontaire">
    ''' Vrai quand la demande vient du lien « Changer mon mot de passe » : après
    ''' l'authentification, l'écran de changement s'ouvre ; identifiant vide, c'est
    ''' l'accès à l'écran de maintenance.
    ''' </param>
    Private Async Function ConnecterAsync(changementVolontaire As Boolean) As Task
        If _connexionEnCours Then Return

        Dim identifiant = TxtLogin.Text
        Dim motDePasse = TxtPassword.Text

        ' -- accès à l'écran de maintenance : login vide et mot de passe de
        '    maintenance. Le mot de passe n'est plus la constante "*" présente dans
        '    le source : il est propre à chaque déploiement et vit en configuration
        '    (empreinte SHA-256 dans MaintenancePasswordSha256). Non renseigné, ou
        '    laissé à sa valeur d'exemple, l'écran est inaccessible.
        If changementVolontaire AndAlso identifiant = "" AndAlso motDePasse <> "" Then
            If EstMotDePasseMaintenance(motDePasse) Then
                EffacerMessage()
                Dim frm As New FAuthentificattion
                frm.ShowDialog()
                TxtPassword.Clear()
            Else
                ' Compté comme un échec d'authentification : l'écran de maintenance
                ' ne doit pas offrir un oracle de test illimité. Le message est celui
                ' d'un échec ordinaire.
                If IsPermission(True) = False Then PasLeDroitLala()
                AfficherEchecIdentifiants()
            End If
            Return
        End If

        If identifiant.Trim() = "" Then
            AfficherErreur("Saisissez votre identifiant.")
            TxtLogin.Select()
            Return
        End If
        If motDePasse = "" Then
            AfficherErreur("Saisissez votre mot de passe.")
            TxtPassword.Select()
            Return
        End If

        If IsPermission() = False Then PasLeDroitLala()

        ' objet global pour APIs
        loginRequestLog = New LoginRequest() With {
                .login = identifiant,
                .password = motDePasse
            }

        ' --- authentification et ouverture de session par l'api rest
        '
        ' L'appel a lieu à chaque connexion, y compris quand la chaîne est déjà
        ' fixée. Le mot de passe n'était sinon vérifié que par le poste lui-même,
        ' contre la base, à partir de la seconde connexion : c'est le serveur qui
        ' compte les échecs et verrouille, et lui seul doit décider qui entre.
        ' Le serveur renvoie l'utilisateur, le poste n'a donc plus à relire
        ' l'empreinte du mot de passe ni la clé de signature.
        DebuterAttente("Connexion en cours…")
        Dim reponse As LoginResponse
        Try
            Dim requete = loginRequestLog
            reponse = Await Task.Run(
                Function()
                    Using apiOasis As New ApiOasis()
                        Return apiOasis.loginRest(requete)
                    End Using
                End Function)
        Catch ex As Exception
            TerminerAttente()
            If IsDisposed Then Return
            Dim cause = CauseReelle(ex)
            If cause.Message = MessageEchecIdentifiants Then
                If IsPermission(True) = False Then PasLeDroitLala()
                AfficherEchecIdentifiants()
            Else
                AfficherErreur(MessageErreurConnexion(cause))
            End If
            Return
        End Try

        ' Fenêtre fermée (croix de la barre de titre) pendant l'appel : rien d'autre à faire.
        If IsDisposed OrElse Not Visible Then
            _connexionEnCours = False
            Return
        End If

        Try
            StandardDao.FixConnectionString(reponse.ChaineConnexion)
            userLog = reponse.Utilisateur
        Catch ex As Exception
            TerminerAttente()
            AfficherErreur(MessageErreurConnexion(ex))
            Return
        End Try

        ResetPermission()

        ' --- test si changement de mot de passe imposé
        If userLog.IsPasswordUniqueUsage OrElse changementVolontaire Then
            TerminerAttente()
            If ChgtPassword() = False Then Return
            DebuterAttente("Ouverture de la liste des patients…")
        Else
            AfficherStatut("Ouverture de la liste des patients…")
        End If

        OuvrirListePatients()
    End Function

    ''' <summary>
    ''' Ouvre la liste des patients, puis revient à l'écran de connexion quand
    ''' l'utilisateur la ferme. L'écran reste visible, avec son message d'attente,
    ''' pendant la construction de la liste : on ne le masque qu'au dernier moment.
    ''' </summary>
    Private Sub OuvrirListePatients()
        Me.Cursor = Cursors.WaitCursor
        LblStatut.Refresh()
        Try
            'Using form As New FrmTacheMain
            Using form As New RadFPatientListe
                form.UtilisateurConnecte = userLog
                Me.Hide()
                form.ShowDialog()
            End Using
        Catch err As Exception
            Dialogue.ErreurEcran(err, GetType(RadFPatientListe))
        Finally
            Me.Cursor = Cursors.Default
        End Try

        TerminerAttente()
        EffacerMessage()
        TxtLogin.Clear()
        TxtPassword.Clear()
        MasquerMotDePasse()
        Me.Show()
        TxtLogin.Select()
    End Sub

    ''' <summary>
    '''
    ''' </summary>
    ''' <returns></returns>
    Private Function ChgtPassword() As Boolean
        Try
            Me.Cursor = Cursors.WaitCursor
            Me.Enabled = False
            Using frm As New FrmChangePassword
                frm.ShowDialog()
                Return frm.Tag
            End Using
        Catch err As Exception
            Dialogue.ErreurEcran(err, GetType(FrmChangePassword))
        Finally
            Me.Enabled = True
            Me.Cursor = Cursors.Default
        End Try
        Return False

    End Function

    ''' <summary>
    ''' Vrai si la saisie correspond au mot de passe de maintenance configuré.
    ''' La configuration porte l'empreinte SHA-256, jamais le mot de passe en clair :
    ''' App.config est distribué à tous les postes par ClickOnce.
    '''
    ''' Générer l'empreinte :
    '''   PowerShell : (Get-FileHash -Algorithm SHA256 -InputStream ([IO.MemoryStream]::new([Text.Encoding]::UTF8.GetBytes('MOT_DE_PASSE')))).Hash
    '''   macOS      : printf %s 'MOT_DE_PASSE' | shasum -a 256
    ''' </summary>
    Private Shared Function EstMotDePasseMaintenance(saisie As String) As Boolean
        Dim empreinteAttendue = ConfigurationManager.AppSettings("MaintenancePasswordSha256")
        If String.IsNullOrWhiteSpace(empreinteAttendue) OrElse
           empreinteAttendue.Trim().StartsWith("CHANGE_ME", StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If
        Return EmpreinteSha256Egale(saisie, empreinteAttendue)
    End Function

    Private Sub PasLeDroitLala()
        Dialogue.Avertir("Ce poste est bloqué par sécurité.", "Contactez votre administrateur.")
        Close()
        End
    End Sub

    ''' <summary>
    ''' Les appels de ApiOasis attendent leurs tâches par .Result : une panne réseau
    ''' arrive enveloppée dans une AggregateException dont le message ne dit rien.
    ''' </summary>
    Private Shared Function CauseReelle(ex As Exception) As Exception
        Dim cause = ex
        While TypeOf cause Is AggregateException AndAlso cause.InnerException IsNot Nothing
            cause = cause.InnerException
        End While
        Return cause
    End Function

    ''' <summary>Message à afficher pour un échec qui n'est pas un refus des identifiants.</summary>
    Private Shared Function MessageErreurConnexion(cause As Exception) As String
        If TypeOf cause Is TaskCanceledException OrElse TypeOf cause Is TimeoutException Then
            Return "Le serveur Oasis n'a pas répondu à temps. Vérifiez la connexion réseau, puis réessayez."
        End If

        If TypeOf cause Is HttpRequestException OrElse TypeOf cause Is WebException Then
            Dim web = TryCast(If(TypeOf cause Is WebException, cause, cause.InnerException), WebException)
            If web IsNot Nothing AndAlso (web.Status = WebExceptionStatus.TrustFailure OrElse
                                          web.Status = WebExceptionStatus.SecureChannelFailure) Then
                Return "La connexion sécurisée au serveur Oasis a échoué (certificat). Contactez votre administrateur."
            End If
            Return "Le serveur Oasis est injoignable. Vérifiez la connexion réseau, puis réessayez."
        End If

        Return "La connexion a échoué : " & cause.Message
    End Function

#End Region

#Region "Affichage de l'état"

    Private Sub DebuterAttente(message As String)
        _connexionEnCours = True
        TxtLogin.Enabled = False
        PnlMotDePasse.Enabled = False
        PnlMotDePasse.BackColor = SystemColors.Control
        LnkChangerMotDePasse.Enabled = False
        ' Le bouton reste actif (un bouton plat désactivé devient illisible) :
        ' _connexionEnCours suffit à ignorer un second clic ou un second Entrée.
        BtnConnexion.Text = "Connexion en cours…"
        BtnConnexion.BackColor = CouleurBoutonAttente
        BtnConnexion.FlatAppearance.MouseOverBackColor = CouleurBoutonAttente
        BtnConnexion.FlatAppearance.MouseDownBackColor = CouleurBoutonAttente
        BtnConnexion.Cursor = Cursors.AppStarting
        LblVerrMaj.Text = ""
        AfficherStatut(message)
        BarreAttente.EnMarche = True
        ' La fenêtre peut toujours être fermée pendant l'attente.
        Me.Cursor = Cursors.AppStarting
    End Sub

    Private Sub TerminerAttente()
        _connexionEnCours = False
        If IsDisposed Then Return
        BarreAttente.EnMarche = False
        TxtLogin.Enabled = True
        PnlMotDePasse.Enabled = True
        PnlMotDePasse.BackColor = SystemColors.Window
        LnkChangerMotDePasse.Enabled = True
        BtnConnexion.Text = TexteBoutonConnexion
        BtnConnexion.BackColor = CouleurBouton
        BtnConnexion.FlatAppearance.MouseOverBackColor = Color.FromArgb(23, 131, 153)
        BtnConnexion.FlatAppearance.MouseDownBackColor = Color.FromArgb(19, 111, 130)
        BtnConnexion.Cursor = Cursors.Hand
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub AfficherStatut(message As String)
        LblStatut.Text = message
        LblStatut.ForeColor = CouleurTexteStatut
        LblStatut.BackColor = Color.Transparent
    End Sub

    Private Sub AfficherErreur(message As String)
        LblStatut.Text = message
        LblStatut.ForeColor = CouleurTexteErreur
        LblStatut.BackColor = CouleurFondErreur
    End Sub

    Private Sub EffacerMessage()
        AfficherStatut(TexteInvitation)
    End Sub

    ''' <summary>
    ''' Refus des identifiants : le message dit combien d'échecs le poste tolère
    ''' encore avant de se bloquer, puis le mot de passe est vidé pour une nouvelle saisie.
    ''' </summary>
    Private Sub AfficherEchecIdentifiants()
        Dim restants = Math.Max(0, MAX_TRY - ReadPermTry())
        Dim message = "Identifiant ou mot de passe incorrect. "
        Select Case restants
            Case 0
                message &= "Un nouvel échec bloquera ce poste."
            Case 1
                message &= "Encore 1 essai avant le blocage du poste."
            Case Else
                message &= "Encore " & restants & " essais avant le blocage du poste."
        End Select
        AfficherErreur(message)
        TxtPassword.Clear()
        If TxtLogin.Text = "" Then TxtLogin.Select() Else TxtPassword.Select()
    End Sub

    Private Sub Saisie_TextChanged(sender As Object, e As EventArgs) Handles TxtLogin.TextChanged, TxtPassword.TextChanged
        ' Une erreur affichée disparaît dès que l'utilisateur corrige sa saisie.
        If Not _connexionEnCours AndAlso LblStatut.ForeColor = CouleurTexteErreur Then EffacerMessage()
    End Sub

#End Region

#Region "Mot de passe : affichage et Verr. Maj"

    Private Sub BtnAfficherMotDePasse_Click(sender As Object, e As EventArgs) Handles BtnAfficherMotDePasse.Click
        If TxtPassword.UseSystemPasswordChar Then
            TxtPassword.UseSystemPasswordChar = False
            BtnAfficherMotDePasse.Text = "Masquer"
        Else
            MasquerMotDePasse()
        End If
        TxtPassword.Select()
        TxtPassword.SelectionStart = TxtPassword.TextLength
    End Sub

    Private Sub MasquerMotDePasse()
        TxtPassword.UseSystemPasswordChar = True
        BtnAfficherMotDePasse.Text = "Afficher"
    End Sub

    Private Sub ActualiserVerrMaj(sender As Object, e As EventArgs) Handles TxtPassword.Enter, TxtPassword.Leave, TxtPassword.KeyUp, Me.Activated
        Dim alerte = TxtPassword.Focused AndAlso Control.IsKeyLocked(Keys.CapsLock)
        LblVerrMaj.Text = If(alerte, "Verr. Maj est activé.", "")
    End Sub

#End Region

End Class

''' <summary>
''' Fine barre d'attente indéterminée : un segment aux couleurs d'Oasis qui
''' parcourt la largeur tant que EnMarche est vrai. Invisible à l'arrêt.
''' </summary>
<ToolboxItem(False)>
Public Class BarreAttente
    Inherits Control

    Private ReadOnly _minuterie As New System.Windows.Forms.Timer With {.Interval = 20}
    Private _position As Single
    Private _enMarche As Boolean

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        SetStyle(ControlStyles.Selectable, False)
        BackColor = Color.Transparent
        AddHandler _minuterie.Tick, AddressOf Avancer
    End Sub

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property EnMarche As Boolean
        Get
            Return _enMarche
        End Get
        Set(value As Boolean)
            If value = _enMarche Then Return
            _enMarche = value
            _position = 0
            _minuterie.Enabled = value
            Invalidate()
        End Set
    End Property

    Private Sub Avancer(sender As Object, e As EventArgs)
        _position += 0.012F
        If _position > 1.0F Then _position = 0
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If Not _enMarche OrElse Width <= 0 Then Return
        Using fond As New SolidBrush(Color.FromArgb(220, 238, 242))
            e.Graphics.FillRectangle(fond, ClientRectangle)
        End Using
        Dim largeurSegment = Math.Max(24, CInt(Width * 0.3))
        Dim x = CInt((Width + largeurSegment) * _position) - largeurSegment
        Using segment As New SolidBrush(Color.FromArgb(28, 151, 175))
            e.Graphics.FillRectangle(segment, New Rectangle(x, 0, largeurSegment, Height))
        End Using
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _minuterie.Dispose()
        MyBase.Dispose(disposing)
    End Sub

End Class
