Imports System.Media
Imports Oasis_Common

''' <summary>
''' Tous les messages d'Oasis passent par ici, plutôt que par MsgBox ou MessageBox :
''' - Erreur / ErreurEcran : une exception, traduite (voir ExplicationErreur) ;
''' - Avertir : l'utilisateur doit corriger quelque chose ou ne peut pas continuer ;
''' - Informer : à lire avant de poursuivre ;
''' - Succes : l'action a réussi, sans clic à faire ;
''' - Confirmer : une question, dont le bouton nomme l'action.
''' </summary>
Public NotInheritable Class Dialogue

    Private Sub New()
    End Sub

    ''' <summary>Annonce un échec. constat dit ce qui n'a pas abouti ; la cause et le conseil viennent de l'exception.</summary>
    Public Shared Sub Erreur(ex As Exception, constat As String)
        Dim explication = ExplicationErreur.Expliquer(ex)
        If explication.Technique Then
            Afficher(GenreMessage.Erreur, constat, explication.Texte, DetailsPourSupport(ex, constat))
        Else
            Afficher(GenreMessage.Avertissement, constat, explication.Texte)
        End If
    End Sub

    ''' <summary>Échec à l'ouverture, ou au retour, d'un autre écran.</summary>
    Public Shared Sub ErreurEcran(ex As Exception, ecran As Type)
        Erreur(ex, "L'écran « " & AideEcran.Pour(ecran).Titre & " » a rencontré un problème.")
    End Sub

    Public Shared Sub Avertir(titre As String, Optional texte As String = "")
        Afficher(GenreMessage.Avertissement, titre, texte)
    End Sub

    ''' <summary>
    ''' Champs à corriger avant de valider. constats : une anomalie par ligne ; la ligne
    ''' « /!\ » que certains écrans ajoutent à la fin fait double emploi avec le titre.
    ''' </summary>
    Public Shared Sub SaisieIncorrecte(constats As String)
        Dim lignes = If(constats, "").Split({vbCr(0), vbLf(0)}, StringSplitOptions.RemoveEmptyEntries).
            Select(Function(l) l.Trim()).Where(Function(l) l <> "" AndAlso Not l.StartsWith("/!\")).ToList()
        If lignes.Count > 1 Then lignes = lignes.Select(Function(l) "•  " & l.TrimStart("-"c, "•"c, " "c)).ToList()
        Avertir(If(lignes.Count > 1, "Des informations sont à corriger.", "Une information est à corriger."), String.Join(vbCrLf, lignes))
    End Sub

    Public Shared Sub Informer(titre As String, Optional texte As String = "")
        Afficher(GenreMessage.Information, titre, texte)
    End Sub

    ''' <summary>Notification discrète, qui disparaît seule et ne prend pas le clavier.</summary>
    Public Shared Sub Succes(message As String)
        Dim notification As New RadFNotification With {.Message = message}
        notification.Show()
    End Sub

    ''' <summary>
    ''' Pose une question et renvoie True si l'utilisateur choisit l'action. L'autre
    ''' bouton est « Retour » et non « Annuler », qui est ici le nom de beaucoup
    ''' d'actions. Avec danger, l'action est en rouge et Entrée choisit « Retour ».
    ''' entreeValide:=False garde « Retour » par défaut sans parler de danger (envoi, signature).
    ''' </summary>
    Public Shared Function Confirmer(question As String, action As String,
                                     Optional texte As String = "", Optional danger As Boolean = False,
                                     Optional entreeValide As Boolean = True) As Boolean
        Using fenetre As New FenetreMessage(If(danger, GenreMessage.Danger, GenreMessage.Question),
                                            question, texte, "", action, "Retour",
                                            retourParDefaut:=danger OrElse Not entreeValide)
            Return fenetre.Montrer() = DialogResult.OK
        End Using
    End Function

    ''' <summary>Erreur que rien n'a interceptée. Renvoie True si l'utilisateur veut continuer.</summary>
    Public Shared Function ErreurInattendue(ex As Exception) As Boolean
        Dim constat = "La dernière action n'a pas abouti."
        Dim explication = ExplicationErreur.Expliquer(ex)
        Using fenetre As New FenetreMessage(GenreMessage.Erreur, constat,
                                            explication.Texte & vbCrLf & vbCrLf &
                                            "Si l'écran se comporte anormalement, fermez Oasis et relancez-le.",
                                            DetailsPourSupport(ex, constat), "Continuer", "Fermer Oasis")
            Return fenetre.Montrer() = DialogResult.OK
        End Using
    End Function

    Private Shared Sub Afficher(genre As GenreMessage, titre As String, texte As String, Optional details As String = "")
        Using fenetre As New FenetreMessage(genre, titre, texte, details, "OK", "")
            fenetre.Montrer()
        End Using
    End Sub

    Private Shared Function DetailsPourSupport(ex As Exception, constat As String) As String
        Return "Date : " & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & vbCrLf &
               "Version : " & AssemblyVersion & vbCrLf &
               "Action : " & constat & vbCrLf & vbCrLf & ex.ToString()
    End Function

End Class

Public Enum GenreMessage
    Information
    Avertissement
    Erreur
    Question
    Danger
End Enum

''' <summary>
''' Fenêtre des messages. Contrôles Windows Forms standard, sans Telerik : elle doit
''' pouvoir s'ouvrir même quand c'est l'interface qui est en défaut.
''' </summary>
Friend NotInheritable Class FenetreMessage
    Inherits Form

    Private Const LargeurFenetre As Integer = 500
    Private Const Marge As Integer = 24
    Private Const TaillePastille As Integer = 36
    Private Const HauteurPied As Integer = 60
    Private Const HauteurDetails As Integer = 170

    Private ReadOnly _genre As GenreMessage
    Private ReadOnly _aCopier As String
    Private ReadOnly _echelle As Single
    Private ReadOnly _policeTitre As New Font("Segoe UI Semibold", 11.25F)
    Private ReadOnly _policeTexte As New Font("Segoe UI", 9.75F)
    Private ReadOnly _policeBouton As New Font("Segoe UI", 9.0F)
    Private ReadOnly _policePastille As New Font("Segoe UI Semibold", 15.0F)
    Private ReadOnly _zoneDetails As TextBox
    Private ReadOnly _lienDetails As LinkLabel
    Private ReadOnly _pied As Panel

    Public Sub New(genre As GenreMessage, titre As String, texte As String, details As String,
                   libelleAction As String, libelleRetour As String, Optional retourParDefaut As Boolean = False)
        _genre = genre
        _aCopier = titre & If(texte = "", "", vbCrLf & vbCrLf & texte) & If(details = "", "", vbCrLf & vbCrLf & details)
        Using g = Graphics.FromHwnd(IntPtr.Zero)
            _echelle = g.DpiX / 96.0F
        End Using

        Text = "Oasis"
        BackColor = Palette.Surface
        ForeColor = Palette.Texte
        Font = _policeTexte
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        ShowIcon = False
        ShowInTaskbar = False
        DoubleBuffered = True
        KeyPreview = True

        ' Titre et texte, dans une zone qui défile si le message est très long
        Dim gauche = E(Marge + TaillePastille + 16)
        Dim largeurTexte = E(LargeurFenetre) - gauche - E(Marge)
        Dim zone As New Panel With {.Left = gauche, .Top = E(Marge), .Width = largeurTexte, .AutoScroll = True}
        Dim largeurUtile = largeurTexte - SystemInformation.VerticalScrollBarWidth
        Dim lblTitre = NouveauLibelle(titre, _policeTitre, Palette.Texte, largeurUtile)
        zone.Controls.Add(lblTitre)
        Dim bas = lblTitre.Bottom
        If texte <> "" Then
            Dim lblTexte = NouveauLibelle(texte, _policeTexte, Palette.TexteSecondaire, largeurUtile)
            lblTexte.Top = bas + E(8)
            zone.Controls.Add(lblTexte)
            bas = lblTexte.Bottom
        End If
        ' Un titre seul est centré sur la pastille
        If bas < E(TaillePastille) Then
            lblTitre.Top += (E(TaillePastille) - bas) \ 2
            bas = E(TaillePastille)
        End If
        zone.Height = Math.Min(bas, Screen.PrimaryScreen.WorkingArea.Height \ 2)
        Controls.Add(zone)

        ' Pied : détails à gauche, boutons à droite
        _pied = New Panel With {.Dock = DockStyle.Bottom, .Height = E(HauteurPied), .BackColor = Palette.Fond}
        Dim btnAction = NouveauBouton(libelleAction, principal:=True)
        btnAction.DialogResult = DialogResult.OK
        btnAction.Left = E(LargeurFenetre) - E(Marge) - btnAction.Width
        Dim parDefaut = btnAction
        If libelleRetour = "" Then
            CancelButton = btnAction
        Else
            Dim btnRetour = NouveauBouton(libelleRetour, principal:=False)
            btnRetour.DialogResult = DialogResult.Cancel
            btnRetour.Left = btnAction.Left - E(8) - btnRetour.Width
            _pied.Controls.Add(btnRetour)
            CancelButton = btnRetour
            If retourParDefaut Then parDefaut = btnRetour
        End If
        _pied.Controls.Add(btnAction)
        AcceptButton = parDefaut

        If details <> "" Then
            _lienDetails = New LinkLabel With {
                .Text = "Afficher les détails",
                .AutoSize = True,
                .Font = _policeBouton,
                .LinkColor = Palette.AccentTexte,
                .ActiveLinkColor = Palette.AccentFonce,
                .LinkBehavior = LinkBehavior.HoverUnderline,
                .BackColor = Color.Transparent,
                .Left = E(Marge)
            }
            _pied.Controls.Add(_lienDetails)
            _lienDetails.Top = (_pied.Height - _lienDetails.PreferredHeight) \ 2
            AddHandler _lienDetails.LinkClicked, AddressOf BasculerDetails
            _zoneDetails = New TextBox With {
                .Multiline = True, .ReadOnly = True, .ScrollBars = ScrollBars.Both, .WordWrap = False,
                .Text = details, .BorderStyle = BorderStyle.FixedSingle, .BackColor = Palette.Fond,
                .ForeColor = Palette.TexteSecondaire, .Font = _policeBouton, .Visible = False,
                .Left = E(Marge), .Top = zone.Bottom + E(16),
                .Width = E(LargeurFenetre - 2 * Marge), .Height = E(HauteurDetails)
            }
            Controls.Add(_zoneDetails)
        End If
        Controls.Add(_pied)
        ActiveControl = parDefaut   ' après l'ajout du pied : refusé tant que le bouton est hors de la fenêtre
        ClientSize = New Size(E(LargeurFenetre), zone.Bottom + E(Marge) + _pied.Height)
    End Sub

    ''' <summary>Ouvre la fenêtre, centrée sur celle d'où vient le message.</summary>
    Public Function Montrer() As DialogResult
        Dim proprietaire = FenetreAppelante()
        Select Case _genre
            Case GenreMessage.Erreur : SystemSounds.Hand.Play()
            Case GenreMessage.Avertissement, GenreMessage.Danger : SystemSounds.Exclamation.Play()
        End Select
        If proprietaire Is Nothing Then
            StartPosition = FormStartPosition.CenterScreen
            TopMost = True
            Return ShowDialog()
        End If
        StartPosition = FormStartPosition.CenterParent
        Return ShowDialog(proprietaire)
    End Function

    ''' <summary>
    ''' Beaucoup d'écrans se désactivent (Me.Enabled = False) pendant une action : il n'y a
    ''' alors plus de fenêtre active, et le message s'ouvrirait derrière l'écran.
    ''' </summary>
    Private Shared Function FenetreAppelante() As Form
        Dim active = Form.ActiveForm
        If EstUtilisable(active) Then Return active
        Return Application.OpenForms.Cast(Of Form)().ToList().LastOrDefault(AddressOf EstUtilisable)
    End Function

    Private Shared Function EstUtilisable(f As Form) As Boolean
        Return f IsNot Nothing AndAlso Not f.IsDisposed AndAlso f.IsHandleCreated AndAlso Not f.InvokeRequired AndAlso
               f.Visible AndAlso f.WindowState <> FormWindowState.Minimized AndAlso Not TypeOf f Is RadFNotification
    End Function

    Private Function E(valeur As Integer) As Integer
        Return CInt(valeur * _echelle)
    End Function

    Private Shared Function NouveauLibelle(texte As String, police As Font, couleur As Color, largeur As Integer) As Label
        Dim libelle As New Label With {
            .Text = AideEcran.Insecable(texte), .Font = police, .ForeColor = couleur, .UseMnemonic = False, .MaximumSize = New Size(largeur, 0)
        }
        libelle.Size = libelle.GetPreferredSize(New Size(largeur, 0))
        Return libelle
    End Function

    Private Function NouveauBouton(libelle As String, principal As Boolean) As Button
        Dim bouton As New Button With {
            .Text = libelle, .Font = _policeBouton, .FlatStyle = FlatStyle.Flat, .UseMnemonic = False,
            .Height = E(32), .Top = E((HauteurPied - 32) \ 2)
        }
        bouton.Width = Math.Max(E(88), TextRenderer.MeasureText(libelle, _policeBouton).Width + E(28))
        If principal Then
            Dim fond = If(_genre = GenreMessage.Danger, Palette.Alerte, Palette.Accent)
            bouton.BackColor = fond
            bouton.ForeColor = Color.White
            bouton.FlatAppearance.BorderColor = fond
            bouton.FlatAppearance.MouseOverBackColor = If(_genre = GenreMessage.Danger, ControlPaint.Dark(fond, 0.02F), Palette.AccentFonce)
        Else
            bouton.BackColor = Palette.Surface
            bouton.ForeColor = Palette.Texte
            bouton.FlatAppearance.BorderColor = Palette.BordureBouton
            bouton.FlatAppearance.MouseOverBackColor = Palette.Survol
        End If
        Return bouton
    End Function

    ''' <summary>Premier clic : affiche les détails. Ensuite, le lien les copie.</summary>
    Private Sub BasculerDetails(sender As Object, e As LinkLabelLinkClickedEventArgs)
        If Not _zoneDetails.Visible Then
            ClientSize = New Size(ClientSize.Width, _zoneDetails.Bottom + Me.E(16) + _pied.Height)
            _zoneDetails.Visible = True
            _lienDetails.Text = "Copier les détails"
            Dim ecran = Screen.FromControl(Me).WorkingArea
            If Bottom > ecran.Bottom Then Top = Math.Max(ecran.Top, ecran.Bottom - Height)
        ElseIf Copier() Then
            _lienDetails.Text = "Détails copiés"
        End If
    End Sub

    Private Function Copier() As Boolean
        Try
            Clipboard.SetText(_aCopier)
            Return True
        Catch ex As System.Runtime.InteropServices.ExternalException
            Return False   ' presse-papiers tenu par une autre application
        End Try
    End Function

    ''' <summary>Ctrl+C copie le message, comme dans une boîte de message Windows.</summary>
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = (Keys.Control Or Keys.C) AndAlso (_zoneDetails Is Nothing OrElse Not _zoneDetails.Focused) Then
            Copier()
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim couleur = Palette.Accent
        Dim signe = "i"
        Select Case _genre
            Case GenreMessage.Erreur : couleur = Palette.Alerte : signe = "×"
            Case GenreMessage.Danger : couleur = Palette.Alerte : signe = "!"
            Case GenreMessage.Avertissement : couleur = Color.FromArgb(180, 95, 6) : signe = "!"
            Case GenreMessage.Question : signe = "?"
        End Select
        Dim cadre As New Rectangle(Me.E(Marge), Me.E(Marge), Me.E(TaillePastille), Me.E(TaillePastille))
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        Using pinceau As New SolidBrush(couleur)
            e.Graphics.FillEllipse(pinceau, cadre)
        End Using
        TextRenderer.DrawText(e.Graphics, signe, _policePastille, cadre, Color.White,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        MyBase.Dispose(disposing)
        If disposing Then
            For Each police In {_policeTitre, _policeTexte, _policeBouton, _policePastille}
                police.Dispose()
            Next
        End If
    End Sub

End Class
