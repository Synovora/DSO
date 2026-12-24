Imports System.Diagnostics
Imports System.Runtime.InteropServices
Imports System.Threading

''' <summary>
''' Montre à l'utilisateur qu'Oasis travaille.
'''
''' La plupart des lectures et des enregistrements se font sur le thread de l'interface,
''' qui ne peut alors rien dessiner. Un second thread l'interroge donc en continu : sans
''' réponse au bout de DelaiAvantAffichage, il affiche lui-même une petite fenêtre animée,
''' et la retire dès que l'interface répond. Tous les écrans en profitent sans une ligne
''' de code, et une boîte de dialogue ouverte pendant l'action la fait disparaître,
''' puisqu'elle traite les messages.
'''
''' Pour dire ce qui est en cours plutôt que « Veuillez patienter » :
'''     Using Attente.Operation("Envoi de l'email")
'''         ...
'''     End Using
''' </summary>
Public NotInheritable Class Attente

    Private Const DelaiAvantAffichage As Integer = 700
    Private Const DureeMinimale As Integer = 400
    Private Const AttenteLongue As Integer = 10000

    Private Shared ReadOnly _operations As New List(Of Jeton)
    Private Shared _silences As Integer
    Private Shared _sonde As Sonde

    Private Sub New()
    End Sub

    ''' <summary>Lance la surveillance, une fois par session, depuis le thread de l'interface.</summary>
    Public Shared Sub Demarrer()
        If _sonde IsNot Nothing Then Return
        _sonde = New Sonde()
        _sonde.CreateControl()
        Dim cible = _sonde.Handle   ' crée la fenêtre de la sonde sur ce thread
        ' Sans cela, Windows blanchit au bout de cinq secondes une fenêtre occupée et
        ' écrit « Ne répond pas » : l'inverse du message que l'on veut donner.
        DisableProcessWindowsGhosting()
        Dim fil As New Thread(Sub() Application.Run(New FenetreAttente(cible))) With {
            .IsBackground = True, .Name = "Attente"
        }
        fil.SetApartmentState(ApartmentState.STA)
        fil.Start()
    End Sub

    ''' <summary>Nomme l'action en cours, jusqu'au Dispose. La dernière commencée est affichée.</summary>
    Public Shared Function Operation(libelle As String) As IDisposable
        Dim jeton As New Jeton(libelle)
        SyncLock _operations
            _operations.Add(jeton)
        End SyncLock
        Return jeton
    End Function

    ''' <summary>Exécute action en la nommant, et renvoie son résultat.</summary>
    Public Shared Function Pendant(Of T)(libelle As String, action As Func(Of T)) As T
        Using Operation(libelle)
            Return action()
        End Using
    End Function

    ''' <summary>Pas d'indicateur jusqu'au Dispose : l'écran montre déjà sa propre progression.</summary>
    Public Shared Function Suspendre() As IDisposable
        Interlocked.Increment(_silences)
        Return New Jeton(Nothing)
    End Function

    Private Shared Function LibelleCourant() As String
        SyncLock _operations
            If _operations.Count = 0 Then Return "Veuillez patienter"
            Return _operations(_operations.Count - 1).Libelle
        End SyncLock
    End Function

    Private NotInheritable Class Jeton
        Implements IDisposable

        Public ReadOnly Property Libelle As String
        Private _rendu As Boolean

        Public Sub New(libelle As String)
            Me.Libelle = libelle
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            If _rendu Then Return
            _rendu = True
            If Libelle Is Nothing Then
                Interlocked.Decrement(_silences)
            Else
                SyncLock _operations
                    _operations.Remove(Me)
                End SyncLock
            End If
        End Sub
    End Class

    ''' <summary>Contrôle invisible du thread de l'interface : répondre prouve que celui-ci est libre.</summary>
    Private NotInheritable Class Sonde
        Inherits Control

        Public Const MessageSonde As Integer = &H8000 + 77   ' WM_APP + 77
        Private _reponse As Integer = 1

        Public Property ARepondu As Boolean
            Get
                Return Volatile.Read(_reponse) = 1
            End Get
            Set(value As Boolean)
                Volatile.Write(_reponse, If(value, 1, 0))
            End Set
        End Property

        Protected Overrides Sub WndProc(ByRef m As Message)
            If m.Msg = MessageSonde Then
                ARepondu = True
                Return
            End If
            MyBase.WndProc(m)
        End Sub
    End Class

    ''' <summary>La petite fenêtre, sur son propre thread. Elle ne prend jamais le clavier.</summary>
    Private NotInheritable Class FenetreAttente
        Inherits Form

        Private ReadOnly _cible As IntPtr
        Private ReadOnly _horloge As New System.Windows.Forms.Timer With {.Interval = 30}
        Private ReadOnly _depuis As Stopwatch = Stopwatch.StartNew()
        Private ReadOnly _affichee As New Stopwatch
        Private ReadOnly _policeTitre As New Font("Segoe UI Semibold", 10.5F)
        Private ReadOnly _policeTexte As New Font("Segoe UI", 9.0F)
        Private ReadOnly _echelle As Single
        Private _libelle As String = ""
        Private _precision As String = ""

        Public Sub New(cible As IntPtr)
            _cible = cible
            Using g = Graphics.FromHwnd(IntPtr.Zero)
                _echelle = g.DpiX / 96.0F
            End Using
            FormBorderStyle = FormBorderStyle.None
            StartPosition = FormStartPosition.Manual
            ShowInTaskbar = False
            BackColor = Palette.Surface
            DoubleBuffered = True
            Size = New Size(CInt(380 * _echelle), CInt(92 * _echelle))
            AddHandler _horloge.Tick, AddressOf Surveiller
            _horloge.Start()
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

        ''' <summary>Application.Run affiche la fenêtre d'emblée ; elle ne doit l'être qu'en cas d'attente.</summary>
        Protected Overrides Sub SetVisibleCore(value As Boolean)
            If Not IsHandleCreated Then
                CreateHandle()
                value = False
            End If
            MyBase.SetVisibleCore(value)
        End Sub

        Private Sub Surveiller(sender As Object, e As EventArgs)
            If _sonde.ARepondu Then
                If Visible AndAlso _affichee.ElapsedMilliseconds >= DureeMinimale Then Hide()
                If Visible Then
                    Invalidate()
                    Return
                End If
                _sonde.ARepondu = False
                _depuis.Restart()
                PostMessage(_cible, Sonde.MessageSonde, IntPtr.Zero, IntPtr.Zero)
                _horloge.Interval = 100
                Return
            End If

            Dim silencieux = Volatile.Read(_silences) > 0
            If Not Visible Then
                If silencieux OrElse _depuis.ElapsedMilliseconds < DelaiAvantAffichage Then Return
                Dim cadre As Rectangle
                If Not FenetreOasisAuPremierPlan(cadre) Then Return
                Location = New Point(cadre.Left + (cadre.Width - Width) \ 2, cadre.Top + (cadre.Height - Height) \ 2)
                Actualiser()
                _affichee.Restart()
                _horloge.Interval = 30
                Show()
                Return
            End If

            Dim ignore As Rectangle
            If silencieux OrElse Not FenetreOasisAuPremierPlan(ignore) Then
                Hide()
                Return
            End If
            Actualiser()
            Invalidate()
        End Sub

        Private Sub Actualiser()
            _libelle = LibelleCourant() & "…"
            _precision = If(_depuis.ElapsedMilliseconds < AttenteLongue, "Merci de patienter quelques instants.",
                            "C'est plus long que d'habitude. Oasis travaille toujours.")
        End Sub

        ''' <summary>Rien n'est affiché par-dessus une autre application.</summary>
        Private Shared Function FenetreOasisAuPremierPlan(ByRef cadre As Rectangle) As Boolean
            Dim fenetre = GetForegroundWindow()
            Dim processus As Integer
            GetWindowThreadProcessId(fenetre, processus)
            If processus <> GetCurrentProcessId() Then Return False
            Dim r As RECT
            If Not GetWindowRect(fenetre, r) Then Return False
            cadre = Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom)
            Return True
        End Function

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim marge = CInt(20 * _echelle)
            Dim largeur = ClientSize.Width - 2 * marge
            Dim mise = TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
            TextRenderer.DrawText(e.Graphics, _libelle, _policeTitre,
                                  New Rectangle(marge, CInt(16 * _echelle), largeur, CInt(22 * _echelle)), Palette.Texte, mise)
            TextRenderer.DrawText(e.Graphics, _precision, _policeTexte,
                                  New Rectangle(marge, CInt(39 * _echelle), largeur, CInt(20 * _echelle)), Palette.TexteSecondaire, mise)

            ' Barre animée : la durée n'est pas connue, elle ne prétend pas l'être
            Dim piste As New Rectangle(marge, ClientSize.Height - CInt(20 * _echelle), largeur, Math.Max(3, CInt(4 * _echelle)))
            Dim segment = largeur \ 3
            Dim avance = CInt((_affichee.ElapsedMilliseconds Mod 1400) / 1400.0 * (largeur + segment)) - segment
            Using fond As New SolidBrush(Palette.AccentClair), plein As New SolidBrush(Palette.Accent), bord As New Pen(Palette.BordureBouton)
                e.Graphics.FillRectangle(fond, piste)
                e.Graphics.FillRectangle(plein, Rectangle.Intersect(piste, New Rectangle(piste.Left + avance, piste.Top, segment, piste.Height)))
                e.Graphics.DrawRectangle(bord, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1)
            End Using
        End Sub
    End Class

    <StructLayout(LayoutKind.Sequential)>
    Private Structure RECT
        Public Left As Integer
        Public Top As Integer
        Public Right As Integer
        Public Bottom As Integer
    End Structure

    <DllImport("user32.dll")>
    Private Shared Sub DisableProcessWindowsGhosting()
    End Sub

    <DllImport("user32.dll")>
    Private Shared Function PostMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As Boolean
    End Function

    <DllImport("user32.dll")>
    Private Shared Function GetForegroundWindow() As IntPtr
    End Function

    <DllImport("user32.dll")>
    Private Shared Function GetWindowThreadProcessId(hWnd As IntPtr, ByRef processId As Integer) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function GetWindowRect(hWnd As IntPtr, ByRef rect As RECT) As Boolean
    End Function

    <DllImport("kernel32.dll")>
    Private Shared Function GetCurrentProcessId() As Integer
    End Function

End Class
