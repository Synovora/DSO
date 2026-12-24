Imports Oasis_Common

''' <summary>
''' Écran de chargement posé sur un formulaire pendant qu'il se remplit : un titre,
''' le libellé de l'étape en cours et une barre de progression, par-dessus le
''' contenu, qui n'apparaît qu'une fois tout chargé.
'''
''' Le chargement reste sur le thread de l'interface. Entre deux étapes, Etape
''' redessine l'écran de chargement ; Windows traite ses messages pendant l'attente
''' des lectures parallèles (LectureParallele). Pendant ce temps, les clics et les touches
''' destinés au formulaire sont ignorés : rien ne peut être déclenché sur un écran
''' à moitié chargé. Les boîtes de dialogue ouvertes pendant le chargement
''' (MsgBox) et les autres fenêtres ne sont pas concernées. Le formulaire doit
''' refuser sa fermeture tant que EnCours est vrai (voir RadFEpisodeDetail).
'''
''' Usage :
'''     ecran = New EcranChargement(Me, "Chargement de l'épisode", nombreEtapes)   ' dans Load
'''     ecran.Etape("Informations patient") ... ecran.Dispose()                    ' dans Shown
''' </summary>
Public NotInheritable Class EcranChargement
    Implements IDisposable, IMessageFilter

    Private Const WM_KEYFIRST As Integer = &H100
    Private Const WM_KEYLAST As Integer = &H109
    Private Const WM_LBUTTONDOWN As Integer = &H201
    Private Const WM_MOUSEHWHEEL As Integer = &H20E

    Private ReadOnly _form As Form
    Private ReadOnly _panneau As TableLayoutPanel
    Private ReadOnly _libelle As Label
    Private ReadOnly _barre As ProgressBar
    Private _nombreEtapes As Integer
    Private ReadOnly _policeTitre As Font
    Private ReadOnly _policeLibelle As Font
    Private _etapesFaites As Integer
    Private _termine As Boolean
    Private ReadOnly _sansIndicateur As IDisposable = Attente.Suspendre()   ' cet écran montre déjà la progression

    Public Sub New(form As Form, titre As String, nombreEtapes As Integer)
        If form Is Nothing Then Throw New ArgumentNullException(NameOf(form))
        _form = form
        _nombreEtapes = Math.Max(1, nombreEtapes)
        _policeTitre = New Font("Segoe UI Semibold", 13.0F)
        _policeLibelle = New Font("Segoe UI", 10.0F)

        Dim lblTitre As New Label With {
            .Text = titre,
            .AutoSize = False,
            .Dock = DockStyle.Top,
            .Height = 34,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = _policeTitre,
            .ForeColor = Palette.AccentTexte
        }
        _libelle = New Label With {
            .Text = "",
            .AutoSize = False,
            .Dock = DockStyle.Top,
            .Height = 26,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = _policeLibelle,
            .ForeColor = Palette.TexteSecondaire
        }
        _barre = New ProgressBar With {
            .Dock = DockStyle.Top,
            .Height = 8,
            .Minimum = 0,
            .Maximum = _nombreEtapes,
            .Value = 0,
            .Style = ProgressBarStyle.Continuous
        }

        ' Bloc centré : titre, étape, barre (ajoutés à l'envers, Dock Top empile vers le bas)
        Dim bloc As New Panel With {.Size = New Size(460, 96), .Anchor = AnchorStyles.None}
        bloc.Controls.Add(_barre)
        bloc.Controls.Add(_libelle)
        bloc.Controls.Add(lblTitre)

        _panneau = New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 1,
            .BackColor = Palette.Surface
        }
        _panneau.Controls.Add(bloc, 0, 0)

        _form.UseWaitCursor = True
        _form.Controls.Add(_panneau)
        _panneau.BringToFront()
        Application.AddMessageFilter(Me)
    End Sub

    Public ReadOnly Property EnCours As Boolean
        Get
            Return Not _termine
        End Get
    End Property

    ''' <summary>
    ''' Annonce l'étape qui commence et avance la barre de l'étape précédente.
    ''' Seul l'écran de chargement est redessiné, sans traiter les autres messages :
    ''' un DoEvents ici faisait refaire, à chaque étape, la mise en page et le dessin
    ''' de tout le formulaire placé dessous (plusieurs secondes sur la synthèse). La
    ''' fenêtre reste servie pendant l'attente des lectures parallèles (Await).
    ''' </summary>
    Public Sub Etape(libelle As String)
        If _termine Then Return
        Using MesureChargement.Demarrer("EcranChargement.Etape")
            _barre.Value = Math.Min(_etapesFaites, _nombreEtapes)
            _etapesFaites += 1
            _libelle.Text = libelle & "…"
            _panneau.Refresh()
        End Using
    End Sub

    ''' <summary>
    ''' Ajoute des crans à la barre, pour des lectures lancées en parallèle dont le
    ''' nombre n'est connu qu'au lancement. Chacune avance ensuite la barre par Avancer.
    ''' </summary>
    Public Sub AjouterEtapes(nombre As Integer)
        If _termine OrElse nombre <= 0 Then Return
        _nombreEtapes += nombre
        _barre.Maximum = _nombreEtapes
    End Sub

    ''' <summary>
    ''' Avance la barre d'un cran et change le libellé. Sans DoEvents : à appeler
    ''' après un Await, quand la boucle de messages tourne déjà.
    ''' </summary>
    Public Sub Avancer(libelle As String)
        If _termine Then Return
        _etapesFaites += 1
        _barre.Value = Math.Min(_etapesFaites, _nombreEtapes)
        _libelle.Text = libelle & "…"
    End Sub

    ''' <summary>Retire l'écran : le contenu, désormais chargé, apparaît d'un coup.</summary>
    Public Sub Dispose() Implements IDisposable.Dispose
        If _termine Then Return
        _termine = True
        Application.RemoveMessageFilter(Me)
        _barre.Value = _nombreEtapes
        _form.Controls.Remove(_panneau)
        _panneau.Dispose()   ' libère aussi le titre, le libellé et la barre
        _policeTitre.Dispose()
        _policeLibelle.Dispose()
        _form.UseWaitCursor = False
        _sansIndicateur.Dispose()
    End Sub

    ''' <summary>Ignore clavier et clics de souris adressés au formulaire en cours de chargement.</summary>
    Private Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
        Dim estClavier = m.Msg >= WM_KEYFIRST AndAlso m.Msg <= WM_KEYLAST
        Dim estClic = m.Msg >= WM_LBUTTONDOWN AndAlso m.Msg <= WM_MOUSEHWHEEL
        If Not estClavier AndAlso Not estClic Then Return False
        Dim cible = Control.FromChildHandle(m.HWnd)
        Return cible IsNot Nothing AndAlso cible.FindForm() Is _form
    End Function

End Class
