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
