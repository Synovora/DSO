Imports Telerik.WinControls.UI

''' <summary>
''' Gèle une grille pendant qu'on y ajoute des lignes : sans cela, Telerik refait la mise en
''' page à chaque ligne, soit 55 ms par ligne mesurés sur un poste de développement.
'''
'''     Using New RemplissageGrille(grille)
'''         For ... grille.Rows.Add(...) ... Next
'''     End Using
'''
''' Le dessin est suspendu lui aussi : à la sortie, Telerik redemandait à Windows de redessiner la
''' grille pour chaque propriété de chaque cellule, soit la moitié du temps de remplissage.
'''
''' À la sortie, la dernière ligne ajoutée est courante et sélectionnée, comme lors d'un ajout sans
''' gel. Dans le bloc, ne pas lire ChildRows ni CurrentRow : ils ne sont à jour qu'après.
''' </summary>
Public NotInheritable Class RemplissageGrille
    Implements IDisposable

    Private ReadOnly _grille As RadGridView
    Private ReadOnly _nombreAvant As Integer
    Private _termine As Boolean

    Public Sub New(grille As RadGridView)
        If grille Is Nothing Then Throw New ArgumentNullException(NameOf(grille))
        _grille = grille
        _nombreAvant = grille.Rows.Count
        grille.SuspendUpdate()
        grille.BeginUpdate()
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If _termine Then Return
        _termine = True
        'La fenêtre a pu se fermer pendant le remplissage
        If _grille.IsDisposed Then Return
        Try
            _grille.EndUpdate()
            If _grille.Rows.Count <= _nombreAvant Then Return
            Dim derniere = _grille.Rows(_grille.Rows.Count - 1)
            _grille.CurrentRow = derniere
            'EndUpdate peut l'avoir déjà rendue courante, sans la sélectionner
            If _grille.SelectionMode = GridViewSelectionMode.FullRowSelect AndAlso Not derniere.IsSelected Then derniere.IsSelected = True
        Finally
            'Redessine toute la grille, en une fois
            _grille.ResumeUpdate(True)
        End Try
    End Sub

End Class

''' <summary>
''' Retient la ligne courante d'une grille avant de la remplir à nouveau, puis y revient : sans
''' cela, chaque rechargement ramenait l'utilisateur à la première ligne.
''' </summary>
Public NotInheritable Class PositionGrille

    Private ReadOnly _grille As RadGridView
    Private ReadOnly _colonnes As String()
    Private ReadOnly _cle As String
    Private ReadOnly _index As Integer

    ''' <param name="colonnes">Colonnes qui identifient une ligne.</param>
    Public Sub New(grille As RadGridView, ParamArray colonnes As String())
        If grille Is Nothing Then Throw New ArgumentNullException(NameOf(grille))
        _grille = grille
        _colonnes = colonnes
        Dim ligne = TryCast(grille.CurrentRow, GridViewDataRowInfo)
        If ligne Is Nothing Then Return
        _cle = Cle(ligne)
        _index = Math.Max(0, grille.ChildRows.IndexOf(ligne))
    End Sub

    ''' <summary>
    ''' À appeler une fois la grille remplie. Si la ligne a disparu (épisode clôturé),
    ''' celle qui a pris sa place devient courante.
    ''' </summary>
    Public Sub Restaurer()
        Dim lignes = _grille.ChildRows
        If lignes.Count = 0 Then Return
        Dim cible = lignes(Math.Min(_index, lignes.Count - 1))
        If _cle IsNot Nothing Then
            For Each ligne As GridViewRowInfo In lignes
                If TypeOf ligne Is GridViewDataRowInfo AndAlso Cle(ligne) = _cle Then
                    cible = ligne
                    Exit For
                End If
            Next
        End If
        _grille.CurrentRow = cible
        If _grille.SelectionMode = GridViewSelectionMode.FullRowSelect AndAlso Not cible.IsSelected Then cible.IsSelected = True
        _grille.TableElement.ScrollToRow(cible)
    End Sub

    Private Function Cle(ligne As GridViewRowInfo) As String
        Return String.Join("|", _colonnes.Select(Function(c) Convert.ToString(ligne.Cells(c).Value)))
    End Function

End Class
