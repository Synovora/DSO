Imports System.Runtime.CompilerServices
Imports Oasis_Common
Imports Telerik.WinControls.UI

''' <summary>
''' Fait tenir les fenêtres dans l'écran de l'utilisateur. Les fenêtres sont dessinées à
''' une taille fixe, sans ancrage : sur un petit écran, ou avec un affichage Windows à
''' 125 %, le bas et la droite étaient hors d'atteinte.
'''
''' Les grilles se réduisent ou s'étirent, les boutons et les libellés gardent leur taille
''' (voir RepartitionEspace). Une fenêtre qui tient déjà n'est pas modifiée. Si la place
''' manque malgré tout, la fenêtre défile au lieu d'être coupée.
''' </summary>
Public NotInheritable Class AjustementEcran

    Private Sub New()
    End Sub

    ''' <summary>Fenêtres déjà traitées : AfficheTitleForm peut être appelé plusieurs fois.</summary>
    Private Shared ReadOnly Traitees As New ConditionalWeakTable(Of Form, Object)

    ''' <summary>
    ''' Ramène dans l'écran une fenêtre trop grande, une fois, à son ouverture.
    ''' </summary>
    ''' <param name="largeurVariable">
    ''' True pour une fenêtre qui change elle-même de largeur afin de montrer ou de cacher
    ''' une partie de son contenu : ses contrôles ne bougent pas, elle défile si besoin.
    ''' </param>
    Public Shared Sub Adapter(form As Form, Optional largeurVariable As Boolean = False)
        If form Is Nothing OrElse form.WindowState <> FormWindowState.Normal OrElse Not form.TopLevel Then Return
        If Not Marquer(form) Then Return

        Dim zone = Screen.FromControl(form).WorkingArea
        If largeurVariable Then
            form.MaximumSize = zone.Size
            Dim regler = Sub() form.AutoScroll = form.Width >= zone.Width OrElse form.Height >= zone.Height
            regler()
            AddHandler form.SizeChanged, Sub(sender, e) regler()
            Recadrer(form, zone)
            Return
        End If

        If form.Width <= zone.Width AndAlso form.Height <= zone.Height Then Return
        Dim plan As New Plan(form)
        form.Size = New Size(Math.Min(form.Width, zone.Width), Math.Min(form.Height, zone.Height))
        plan.Appliquer()
        Recadrer(form, zone)
    End Sub

    ''' <summary>
    ''' Ouvre la fenêtre en plein écran, son contenu suivant ensuite toute taille. À appeler
    ''' dans le constructeur, après InitializeComponent, et avant l'ajout d'un EcranChargement :
    ''' agrandie plus tard, la fenêtre s'affiche d'abord à sa taille d'origine.
    ''' </summary>
    Public Shared Sub PleinEcran(form As Form)
        If form Is Nothing OrElse Not Marquer(form) Then Return
        If Not form.IsHandleCreated Then
            'Windows agrandit la fenêtre sur l'écran où elle se trouve : celui de la fenêtre appelante
            Dim appelante = Form.ActiveForm
            If appelante IsNot Nothing Then
                form.StartPosition = FormStartPosition.Manual
                Recadrer(form, Screen.FromControl(appelante).WorkingArea)
            End If
        End If
        Dim plan As New Plan(form)
        AddHandler form.SizeChanged,
            Sub(sender, e)
                If form.WindowState <> FormWindowState.Minimized Then plan.Appliquer()
            End Sub
        form.WindowState = FormWindowState.Maximized
        plan.Appliquer()
    End Sub

    Private Shared Function Marquer(form As Form) As Boolean
        Dim deja As Object = Nothing
        If Traitees.TryGetValue(form, deja) Then Return False
        Traitees.Add(form, New Object)
        Return True
    End Function

    Private Shared Sub Recadrer(form As Form, zone As Rectangle)
        form.Location = New Point(Math.Max(zone.Left, Math.Min(form.Left, zone.Right - form.Width)),
                                  Math.Max(zone.Top, Math.Min(form.Top, zone.Bottom - form.Height)))
    End Sub

    ''' <summary>Disposition d'origine d'un conteneur et de ses sous-conteneurs.</summary>
    Private NotInheritable Class Plan
        Private ReadOnly _conteneur As Control
        Private ReadOnly _taille As Size
        Private ReadOnly _places As New List(Of Place)
        Private ReadOnly _enfants As New List(Of Plan)
        Private _enCours As Boolean

        Private NotInheritable Class Place
            Public Controle As Control
            Public Origine As Rectangle
            Public SoupleEnLargeur As Boolean
            Public SoupleEnHauteur As Boolean
            Public LargeurMinimale As Integer
            Public HauteurMinimale As Integer
        End Class

        Public Sub New(conteneur As Control)
            _conteneur = conteneur
            _taille = conteneur.ClientSize
            For Each controle As Control In conteneur.Controls
                Dim sousPlan As Plan = Nothing
                If EstConteneur(controle) Then
                    sousPlan = New Plan(controle)
                    _enfants.Add(sousPlan)
                End If
                'Les contrôles ancrés ou accolés suivent déjà leur conteneur
                If controle.Dock <> DockStyle.None OrElse controle.Anchor <> (AnchorStyles.Top Or AnchorStyles.Left) Then Continue For
                _places.Add(New Place With {
                    .Controle = controle,
                    .Origine = controle.Bounds,
                    .SoupleEnLargeur = If(sousPlan Is Nothing, EstEtirable(controle), sousPlan.ContientEtirable() OrElse controle.Width * 3 >= _taille.Width),
                    .SoupleEnHauteur = If(sousPlan Is Nothing, EstEtirable(controle), sousPlan.ContientEtirable()),
                    .LargeurMinimale = If(sousPlan Is Nothing, 0, controle.Width - sousPlan._taille.Width + sousPlan.LargeurMinimale()),
                    .HauteurMinimale = If(sousPlan Is Nothing, 0, controle.Height - sousPlan._taille.Height + sousPlan.HauteurMinimale())
                })
            Next
        End Sub

        Private Shared Function EstConteneur(controle As Control) As Boolean
            Return TypeOf controle Is RadGroupBox OrElse TypeOf controle Is RadPanel OrElse
                TypeOf controle Is GroupBox OrElse controle.GetType() Is GetType(Panel) OrElse
                TypeOf controle Is RadPageView OrElse TypeOf controle Is RadPageViewPage
        End Function

        Private Shared Function EstEtirable(controle As Control) As Boolean
            If TypeOf controle Is RadGridView OrElse TypeOf controle Is DataGridView OrElse
                TypeOf controle Is WebBrowser OrElse TypeOf controle Is RichTextBox Then Return True
            Dim texte = TryCast(controle, TextBox)
            If texte IsNot Nothing Then Return texte.Multiline AndAlso texte.Height > 60
            Dim texteRad = TryCast(controle, RadTextBox)
            Return texteRad IsNot Nothing AndAlso texteRad.Multiline AndAlso texteRad.Height > 60
        End Function

        Private Function ContientEtirable() As Boolean
            Return _conteneur.Controls.Cast(Of Control)().Any(AddressOf EstEtirable) OrElse
                _enfants.Any(Function(p) p.ContientEtirable())
        End Function

        Private Function EnHauteur(disponible As Integer) As RepartitionEspace
            Return New RepartitionEspace(_places.Select(Function(p) New RepartitionEspace.Element(
                p.Origine.Top, p.Origine.Bottom, p.SoupleEnHauteur, p.HauteurMinimale)), _taille.Height, disponible)
        End Function

        ''' <summary>Hauteur sous laquelle le contenu serait coupé.</summary>
        Private Function HauteurMinimale() As Integer
            Return If(_places.Count = 0, 0, EnHauteur(0).Longueur)
        End Function

        Private Function LargeurMinimale() As Integer
            Dim minimum = 0
            For Each ligne In Lignes()
                Dim longueur = 0
                PlacerLigne(ligne, EnHauteur(_taille.Height), 0, New HashSet(Of Place), longueur)
                minimum = Math.Max(minimum, longueur)
            Next
            Return minimum
        End Function

        Public Sub Appliquer()
            If _enCours OrElse _conteneur.IsDisposed OrElse _conteneur.ClientSize.IsEmpty Then Return
            _enCours = True
            _conteneur.SuspendLayout()
            Try
                If _places.Count > 0 Then Placer()
            Finally
                _conteneur.ResumeLayout(True)
                _enCours = False
            End Try
            For Each enfant In _enfants
                enfant.Appliquer()
            Next
        End Sub

        Private Sub Placer()
            Dim disponible = _conteneur.ClientSize
            Dim vertical = EnHauteur(disponible.Height)

            'La largeur se répartit ligne par ligne : une rangée de boutons ne doit pas
            'empêcher la grille placée au-dessus de changer de largeur
            Dim largeur = disponible.Width
            Dim bornes As New List(Of KeyValuePair(Of Place, Rectangle))
            For Each ligne In Lignes()
                Dim longueur = 0
                Dim zones = PlacerLigne(ligne, vertical, disponible.Width, New HashSet(Of Place), longueur)
                If longueur > disponible.Width Then
                    'Un libellé ou un bouton posé au-dessus ou au-dessous d'une grille l'empêche de
                    'rétrécir : on le libère, si cela ne fait se chevaucher aucun contrôle
                    Dim longueurLibre = 0
                    Dim zonesLibres = PlacerLigne(ligne, vertical, disponible.Width, SuperposesAUneGrille(ligne), longueurLibre)
                    If longueurLibre < longueur AndAlso Not CreeUnChevauchement(ligne, zonesLibres) Then
                        zones = zonesLibres
                        longueur = longueurLibre
                    End If
                End If
                largeur = Math.Max(largeur, longueur)
                For i = 0 To ligne.Count - 1
                    bornes.Add(New KeyValuePair(Of Place, Rectangle)(ligne(i), zones(i)))
                Next
            Next

            Dim decalage = Point.Empty
            Dim defilant = TryCast(_conteneur, Form)
            If defilant IsNot Nothing Then
                Dim deborde = largeur > disponible.Width OrElse vertical.Longueur > disponible.Height
                defilant.AutoScroll = deborde
                defilant.AutoScrollMinSize = If(deborde, New Size(largeur, vertical.Longueur), Size.Empty)
                decalage = defilant.AutoScrollPosition
            End If
            For Each paire In bornes
                Dim zone = paire.Value
                zone.Offset(decalage)
                paire.Key.Controle.Bounds = zone
            Next
        End Sub

        ''' <summary>Places d'une ligne. Les contrôles libres gardent leur largeur sans figer ce qui est dessous.</summary>
        Private Function PlacerLigne(ligne As List(Of Place), vertical As RepartitionEspace, disponible As Integer,
                                     libres As HashSet(Of Place), ByRef longueur As Integer) As List(Of Rectangle)
            Dim horizontal As New RepartitionEspace(
                ligne.Where(Function(p) Not libres.Contains(p)).Select(
                    Function(p) New RepartitionEspace.Element(p.Origine.Left, p.Origine.Right, p.SoupleEnLargeur, p.LargeurMinimale)),
                _taille.Width, disponible, ajoutEnFin:=True)
            longueur = horizontal.Longueur
            Dim zones As New List(Of Rectangle)
            For Each place In ligne
                Dim gauche = horizontal.Position(place.Origine.Left)
                Dim droite = horizontal.Position(place.Origine.Right)
                If libres.Contains(place) Then droite = gauche + place.Origine.Width
                zones.Add(Rectangle.FromLTRB(gauche, vertical.Position(place.Origine.Top), droite, vertical.Position(place.Origine.Bottom)))
            Next
            Return zones
        End Function

        Private Shared Function SuperposesAUneGrille(ligne As List(Of Place)) As HashSet(Of Place)
            Return New HashSet(Of Place)(ligne.Where(
                Function(p) Not p.SoupleEnLargeur AndAlso ligne.Any(
                    Function(g) g.SoupleEnLargeur AndAlso g.Origine.Left < p.Origine.Right AndAlso g.Origine.Right > p.Origine.Left AndAlso
                        Not g.Origine.IntersectsWith(p.Origine))))
        End Function

        Private Shared Function CreeUnChevauchement(ligne As List(Of Place), zones As List(Of Rectangle)) As Boolean
            For i = 0 To ligne.Count - 2
                For j = i + 1 To ligne.Count - 1
                    If zones(i).IntersectsWith(zones(j)) AndAlso Not ligne(i).Origine.IntersectsWith(ligne(j).Origine) Then Return True
                Next
            Next
            Return False
        End Function
        ''' <summary>Regroupe les contrôles qui se chevauchent en hauteur.</summary>
        Private Function Lignes() As List(Of List(Of Place))
            Dim resultat As New List(Of List(Of Place))
            Dim bas = Integer.MinValue
            For Each place In _places.OrderBy(Function(p) p.Origine.Top)
                If place.Origine.Top >= bas Then resultat.Add(New List(Of Place))
                resultat(resultat.Count - 1).Add(place)
                bas = Math.Max(bas, place.Origine.Bottom)
            Next
            Return resultat
        End Function
    End Class
End Class
