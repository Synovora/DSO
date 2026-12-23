Imports System.Threading

''' <summary>
''' Mesure d'un chargement d'écran : durée et nombre de connexions ouvertes par
''' StandardDao.GetConnection pendant ce temps. La base étant distante, ce nombre
''' donne une idée du nombre d'allers-retours réseau.
'''
''' Le résultat est écrit par Debug.WriteLine (fenêtre Sortie de Visual Studio,
''' ou DebugView) et n'apparaît donc qu'en configuration Debug. Les mesures
''' imbriquées sont indentées ; la mesure englobante inclut ses mesures internes.
'''
''' Usage :
'''     Using MesureChargement.Demarrer("RadFSynthese.ChargementTraitement")
'''         ...
'''     End Using
'''
''' Les connexions ouvertes directement (New SqlConnection hors de StandardDao)
''' ne sont pas comptées.
''' </summary>
Public NotInheritable Class MesureChargement
    Implements IDisposable

    <ThreadStatic>
    Private Shared _profondeur As Integer

    Private ReadOnly _nom As String
    Private ReadOnly _profondeurInitiale As Integer
    Private ReadOnly _connexionsInitiales As Integer
    Private ReadOnly _chrono As Stopwatch
    Private _termine As Boolean

    Private Sub New(nom As String)
        _nom = nom
        _profondeurInitiale = _profondeur
        _profondeur += 1
        _connexionsInitiales = StandardDao.NombreConnexions
        _chrono = Stopwatch.StartNew()
    End Sub

    Public Shared Function Demarrer(nom As String) As MesureChargement
        Return New MesureChargement(nom)
    End Function

    ''' <summary>Exécute traitement sous une mesure nommée nom.</summary>
    Public Shared Sub Executer(nom As String, traitement As System.Action)
        Using Demarrer(nom)
            traitement.Invoke()
        End Using
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If _termine Then Return
        _termine = True
        _chrono.Stop()
        ' Repartir de la profondeur d'origine plutôt que de décrémenter : une
        ' mesure qui n'a pas été terminée (exception) ne décale pas les suivantes.
        _profondeur = _profondeurInitiale
        Dim connexions = StandardDao.NombreConnexions - _connexionsInitiales
        Debug.WriteLine(String.Format("[Perf] {0}{1} : {2} ms, {3} connexion(s)",
                                      New String(" "c, 2 * _profondeurInitiale), _nom,
                                      _chrono.ElapsedMilliseconds, connexions))
    End Sub

End Class
