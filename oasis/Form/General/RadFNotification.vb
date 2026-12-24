Imports System.Diagnostics

''' <summary>
''' Notification en bas à droite de l'écran, qui disparaît seule. Elle ne prend pas le
''' clavier : on continue à saisir pendant qu'elle s'affiche. Un clic la ferme, la
''' souris posée dessus la retient. Plusieurs notifications s'empilent.
''' </summary>
<System.ComponentModel.DesignerCategory("Code")>
Public Class RadFNotification
    Inherits Form

    ''' <summary>Facultatif : sur quoi porte le message. Un « Notification » en tête est retiré.</summary>
    Public Property Titre As String
    Public Property Message As String
    ''' <summary>En secondes. Allongée si le message demande plus de temps à lire.</summary>
    Public Property Duree As Integer

    Private Const DureeMinimale As Integer = 4000
    Private Const DureeParCaractere As Integer = 60
    Private Const LargeurFenetre As Integer = 360
    Private Const Marge As Integer = 16

    Private Shared ReadOnly _affichees As New List(Of RadFNotification)

    Private ReadOnly _echelle As Single
    Private ReadOnly _policeTitre As New Font("Segoe UI", 8.25F)
    Private ReadOnly _policeMessage As New Font("Segoe UI Semibold", 9.75F)
    Private ReadOnly _horloge As New Timer With {.Interval = 40}
    Private ReadOnly _depuis As New Stopwatch
    Private _dureeAffichage As Integer
    Private _couleur As Color = Palette.Accent
    Private _titreAffiche As String = ""

    Public Sub New()
        Using g = Graphics.FromHwnd(IntPtr.Zero)
            _echelle = g.DpiX / 96.0F
        End Using
        FormBorderStyle = FormBorderStyle.None
        ShowInTaskbar = False
        BackColor = Palette.Surface
        DoubleBuffered = True
        AddHandler _horloge.Tick, AddressOf Avancer
    End Sub

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean = True

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim p = MyBase.CreateParams
            p.ExStyle = p.ExStyle Or &H8000000 Or &H80 Or &H8   ' NOACTIVATE, TOOLWINDOW, TOPMOST
            p.ClassStyle = p.ClassStyle Or &H20000              ' ombre portée
            Return p
        End Get
    End Property

    Private Function E(valeur As Integer) As Integer
        Return CInt(valeur * _echelle)
    End Function

    Protected Overrides Sub OnLoad(args As EventArgs)
        MyBase.OnLoad(args)
        Message = If(Message, "").Trim()
        _titreAffiche = SansPrefixe(Titre)
        If Message.StartsWith("Attention", StringComparison.CurrentCultureIgnoreCase) Then _couleur = Palette.Alerte

        Dim largeurTexte = E(LargeurFenetre - 2 * Marge)
        Dim hauteur = TextRenderer.MeasureText(Message, _policeMessage, New Size(largeurTexte, 0), MiseEnForme).Height
        If _titreAffiche <> "" Then hauteur += E(18)
        Size = New Size(E(LargeurFenetre), hauteur + E(2 * Marge))

        Dim zone = Screen.FromPoint(Cursor.Position).WorkingArea
        Dim bas = zone.Bottom - E(16)
        If _affichees.Count > 0 Then bas = _affichees.Min(Function(n) n.Top) - E(8)
        If bas - Height < zone.Top Then bas = zone.Bottom - E(16)
        Location = New Point(zone.Right - Width - E(16), bas - Height)
        _affichees.Add(Me)

        _dureeAffichage = Math.Max(Math.Max(DureeMinimale, Duree * 1000), Message.Length * DureeParCaractere)
        _depuis.Start()
        _horloge.Start()
    End Sub

    ''' <summary>Dessinée tout de suite : l'action qui suit peut occuper l'interface.</summary>
    Protected Overrides Sub OnShown(args As EventArgs)
        MyBase.OnShown(args)
        Update()
    End Sub

    Private Shared Function SansPrefixe(titre As String) As String
        Dim texte = If(titre, "").Trim()
        If texte.StartsWith("Notification", StringComparison.OrdinalIgnoreCase) Then texte = texte.Substring("Notification".Length).Trim(" "c, ":"c)
        If texte = "" Then Return ""
        Return Char.ToUpper(texte(0)) & texte.Substring(1)
    End Function

    Private Sub Avancer(sender As Object, args As EventArgs)
        If Bounds.Contains(Cursor.Position) Then
            Opacity = 1
            _depuis.Restart()
            Return
        End If
        If _depuis.ElapsedMilliseconds < _dureeAffichage Then Return
        If Opacity > 0.1 Then
            Opacity -= 0.1
        Else
            Close()
        End If
    End Sub

    Protected Overrides Sub OnClick(args As EventArgs)
        MyBase.OnClick(args)
        Close()
    End Sub

    Private Const MiseEnForme As TextFormatFlags = TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix Or TextFormatFlags.Left

    Protected Overrides Sub OnPaint(args As PaintEventArgs)
        Dim zone As New Rectangle(E(Marge), E(Marge), E(LargeurFenetre - 2 * Marge), Height - E(2 * Marge))
        If _titreAffiche <> "" Then
            TextRenderer.DrawText(args.Graphics, _titreAffiche, _policeTitre, New Rectangle(zone.Left, zone.Top, zone.Width, E(18)),
                                  Palette.TexteSecondaire, TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
            zone.Y += E(18)
        End If
        TextRenderer.DrawText(args.Graphics, Message, _policeMessage, zone, Palette.Texte, MiseEnForme)
        Using bord As New Pen(Palette.Bordure), accent As New SolidBrush(_couleur)
            args.Graphics.DrawRectangle(bord, 0, 0, Width - 1, Height - 1)
            args.Graphics.FillRectangle(accent, 0, 0, E(4), Height)
        End Using
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        _affichees.Remove(Me)
        If disposing Then
            _horloge.Dispose()
            _policeTitre.Dispose()
            _policeMessage.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
