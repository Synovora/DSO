''' <summary>
''' Lance une recherche quand la frappe s'arrête, au lieu d'une par caractère : la base
''' étant distante, chaque recherche bloquait la saisie le temps d'un aller-retour.
''' La fermeture de l'écran annule la recherche en attente.
''' </summary>
Public NotInheritable Class RechercheDifferee

    Private Const DelaiMs As Integer = 300

    Private ReadOnly minuterie As New Timer With {.Interval = DelaiMs}
    Private ReadOnly recherche As System.Action

    Public Sub New(ecran As Form, recherche As System.Action)
        If ecran Is Nothing Then Throw New ArgumentNullException(NameOf(ecran))
        If recherche Is Nothing Then Throw New ArgumentNullException(NameOf(recherche))
        Me.recherche = recherche
        AddHandler minuterie.Tick, AddressOf Minuterie_Tick
        AddHandler ecran.FormClosed, Sub() Annuler()
        AddHandler ecran.Disposed, Sub() minuterie.Dispose()
    End Sub

    ''' <summary>Programme la recherche ; une frappe de plus la repousse.</summary>
    Public Sub Programmer()
        minuterie.Stop()
        minuterie.Start()
    End Sub

    Public Sub Annuler()
        minuterie.Stop()
    End Sub

    Private Sub Minuterie_Tick(sender As Object, e As EventArgs)
        minuterie.Stop()
        recherche()
    End Sub

End Class
