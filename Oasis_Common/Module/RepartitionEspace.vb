''' <summary>
''' Répartit une longueur (largeur ou hauteur) entre des éléments posés à des positions
''' fixes quand la place disponible change. Les éléments rigides (boutons, libellés)
''' gardent leur taille ; seuls les éléments souples (grilles) absorbent la différence.
''' Sans élément souple, ce sont les espaces vides qui l'absorbent.
'''
''' Ne dépend d'aucun contrôle : voir AjustementEcran (Oasis_WF) pour l'application
''' aux fenêtres.
''' </summary>
Public NotInheritable Class RepartitionEspace

    ''' <summary>En dessous, une grille n'est plus lisible : la fenêtre défile.</summary>
    Private Const PartMinimaleSouple As Double = 0.35
    Private Const PartMinimaleVide As Double = 0.2

    Public Structure Element
        Public ReadOnly Debut As Integer
        Public ReadOnly Fin As Integer
        Public ReadOnly Souple As Boolean
        ''' <summary>Longueur sous laquelle un élément souple coupe son contenu. 0 : pas de limite propre.</summary>
        Public ReadOnly Minimum As Integer

        Public Sub New(debut As Integer, fin As Integer, souple As Boolean, Optional minimum As Integer = 0)
            Me.Debut = debut
            Me.Fin = Math.Max(debut, fin)
            Me.Souple = souple
            Me.Minimum = minimum
        End Sub
    End Structure

    Private Enum Nature
        VIDE
        SOUPLE
        RIGIDE
    End Enum

    Private ReadOnly _bornes As New List(Of Integer)
    Private ReadOnly _positions As New List(Of Double)

    ''' <param name="elements">positions d'origine</param>
    ''' <param name="origine">longueur d'origine</param>
    ''' <param name="cible">longueur disponible</param>
    ''' <param name="ajoutEnFin">la place gagnée va au dernier élément souple : les précédents ne bougent pas</param>
    Public Sub New(elements As IEnumerable(Of Element), origine As Integer, cible As Integer, Optional ajoutEnFin As Boolean = False)
        Dim liste = If(elements, Enumerable.Empty(Of Element)()).ToList()
        Dim points As New SortedSet(Of Integer) From {0, Math.Max(0, origine)}
        For Each element In liste
            points.Add(element.Debut)
            points.Add(element.Fin)
        Next
        _bornes.AddRange(points)

        Dim nombre = _bornes.Count - 1
        Dim natures(Math.Max(0, nombre - 1)) As Nature
        Dim longueurs(Math.Max(0, nombre - 1)) As Double
        For i = 0 To nombre - 1
            Dim debut = _bornes(i)
            Dim fin = _bornes(i + 1)
            Dim couvrants = liste.Where(Function(e) e.Debut < fin AndAlso e.Fin > debut).ToList()
            longueurs(i) = fin - debut
            natures(i) = If(couvrants.Count = 0, Nature.VIDE,
                            If(couvrants.All(Function(e) e.Souple), Nature.SOUPLE, Nature.RIGIDE))
        Next

        Dim ecart As Double = cible - longueurs.Sum()
        If ecart > 0 Then
            Agrandir(natures, longueurs, ecart, ajoutEnFin)
        ElseIf ecart < 0 Then
            Dim planchers = PlanchersSouples(liste, natures, longueurs)
            ecart += Reduire(natures, longueurs, Nature.SOUPLE, planchers, -ecart)
            If ecart < 0 Then
                For i = 0 To nombre - 1
                    planchers(i) = longueurs(i) * PartMinimaleVide
                Next
                Reduire(natures, longueurs, Nature.VIDE, planchers, -ecart)
            End If
        End If
        Dim position As Double = _bornes(0)
        _positions.Add(position)
        For i = 0 To nombre - 1
            position += longueurs(i)
            _positions.Add(position)
        Next
    End Sub

    ''' <summary>Longueur obtenue. Plus grande que la cible si la place manque vraiment.</summary>
    Public ReadOnly Property Longueur As Integer
        Get
            Return CInt(Math.Round(_positions(_positions.Count - 1)))
        End Get
    End Property

    ''' <summary>Nouvelle position d'un bord d'élément donné par sa position d'origine.</summary>
    Public Function Position(origine As Integer) As Integer
        Dim i = _bornes.BinarySearch(origine)
        If i >= 0 Then Return CInt(Math.Round(_positions(i)))
        i = Not i
        If i = 0 Then Return CInt(Math.Round(_positions(0) + origine - _bornes(0)))
        If i = _bornes.Count Then Return CInt(Math.Round(_positions(i - 1) + origine - _bornes(i - 1)))
        Dim part = (origine - _bornes(i - 1)) / CDbl(_bornes(i) - _bornes(i - 1))
        Return CInt(Math.Round(_positions(i - 1) + part * (_positions(i) - _positions(i - 1))))
    End Function

    Private Shared Sub Agrandir(natures As Nature(), longueurs As Double(), ajout As Double, enFin As Boolean)
        For Each voulue In {Nature.SOUPLE, Nature.VIDE}
            If enFin Then
                Dim dernier = Array.LastIndexOf(natures, voulue)
                If dernier >= 0 Then
                    longueurs(dernier) += ajout
                    Return
                End If
            Else
                Dim somme As Double = 0
                For i = 0 To longueurs.Length - 1
                    If natures(i) = voulue Then somme += longueurs(i)
                Next
                If somme > 0 Then
                    For i = 0 To longueurs.Length - 1
                        If natures(i) = voulue Then longueurs(i) += ajout * longueurs(i) / somme
                    Next
                    Return
                End If
            End If
        Next
    End Sub

    ''' <summary>Longueur sous laquelle chaque segment souple ne descend pas, selon le minimum des éléments qui le couvrent.</summary>
    Private Function PlanchersSouples(liste As List(Of Element), natures As Nature(), longueurs As Double()) As Double()
        Dim planchers = longueurs.Select(Function(l) l * PartMinimaleSouple).ToArray()
        For Each element In liste.Where(Function(e) e.Souple AndAlso e.Minimum > 0)
            Dim couverts = Enumerable.Range(0, longueurs.Length).Where(
                Function(i) _bornes(i) >= element.Debut AndAlso _bornes(i + 1) <= element.Fin).ToList()
            Dim souple = couverts.Where(Function(i) natures(i) = Nature.SOUPLE).Sum(Function(i) longueurs(i))
            If souple <= 0 Then Continue For
            Dim rigide = couverts.Where(Function(i) natures(i) <> Nature.SOUPLE).Sum(Function(i) longueurs(i))
            Dim part = Math.Min(1, (element.Minimum - rigide) / souple)
            For Each i In couverts
                planchers(i) = Math.Max(planchers(i), longueurs(i) * part)
            Next
        Next
        Return planchers
    End Function

    ''' <summary>Réduit les segments voulus sans descendre sous leur plancher. Renvoie la longueur gagnée.</summary>
    Private Shared Function Reduire(natures As Nature(), longueurs As Double(), voulue As Nature,
                                    planchers As Double(), retrait As Double) As Double
        Dim marge As Double = 0
        For i = 0 To longueurs.Length - 1
            If natures(i) = voulue Then marge += longueurs(i) - planchers(i)
        Next
        If marge <= 0 Then Return 0
        Dim gagne = Math.Min(retrait, marge)
        For i = 0 To longueurs.Length - 1
            If natures(i) = voulue Then longueurs(i) -= gagne * (longueurs(i) - planchers(i)) / marge
        Next
        Return gagne
    End Function
End Class