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

''' <summary>
''' Temps d'attente réels des utilisateurs, gardés en mémoire puis envoyés par lots
''' dans oa_log (origine « Temps - ... »). Ni patient, ni document, ni utilisateur, ni
''' poste. install/Lire-Temps-Attente.sql les résume.
'''
''' Inactif par défaut : seul le client lourd l'active. Le portail web partage cette
''' bibliothèque et accumulerait des relevés que personne n'envoie.
''' </summary>
Public NotInheritable Class TempsReleves

    Private Structure Releve
        Public Nom As String
        Public Millisecondes As Long
        Public Lectures As Integer
    End Structure

    Private Shared ReadOnly verrou As New Object
    Private Shared releves As New List(Of Releve)
    Private Shared _interruptions As Integer

    Private Sub New()
    End Sub

    Public Shared Property Actif As Boolean = False

    ''' <summary>Version du client, écrite avec chaque lot.</summary>
    Public Shared Property Version As String = ""

    Friend Shared ReadOnly Property Interruptions As Integer
        Get
            Return Volatile.Read(_interruptions)
        End Get
    End Property

    ''' <summary>
    ''' Une question vient d'être posée à l'utilisateur : les mesures en cours
    ''' compteraient son temps de réponse et sont abandonnées.
    ''' </summary>
    Public Shared Sub Interrompre()
        Interlocked.Increment(_interruptions)
    End Sub

    Public Shared Sub Noter(nom As String, millisecondes As Long, lectures As Integer)
        If Not Actif Then Return
        SyncLock verrou
            releves.Add(New Releve With {.Nom = nom, .Millisecondes = millisecondes, .Lectures = lectures})
        End SyncLock
    End Sub

    ''' <summary>
    ''' Exécute un appel au serveur et note sa durée. Un échec est noté à part : une
    ''' attente de 30 secondes sans réponse est justement ce qu'on cherche.
    ''' </summary>
    Friend Shared Function Executer(Of T)(nom As String, appel As Func(Of T)) As T
        Dim chrono = Stopwatch.StartNew()
        Dim reussi = False
        Try
            Executer = appel()
            reussi = True
        Finally
            Noter(If(reussi, nom, nom & " (échec)"), chrono.ElapsedMilliseconds, 0)
        End Try
    End Function

    ''' <summary>Retire les relevés en attente et les rend, une ligne par écran ou action.</summary>
    Public Shared Function Vider() As List(Of Log)
        Dim lot As List(Of Releve)
        SyncLock verrou
            lot = releves
            releves = New List(Of Releve)
        End SyncLock
        Return lot.GroupBy(Function(r) r.Nom).Select(
            Function(g) New Log With {
                .TypeLog = Log.EnumTypeLog.INFO.ToString,
                .Origine = "Temps - " & g.Key,
                .Description = String.Format("version={0}; nombre={1}; lectures={2}; ms={3}",
                                             Version, g.Count(), g.Sum(Function(r) r.Lectures),
                                             String.Join(",", g.Select(Function(r) r.Millisecondes))),
                .UserLog = New Utilisateur With {.UtilisateurId = 0}
            }).ToList()
    End Function

    ''' <summary>
    ''' Envoie les relevés en attente. Appelé hors du thread de l'interface ; si la base
    ''' ne répond pas, ils sont perdus sans message.
    ''' </summary>
    Public Shared Sub Envoyer()
        Try
            Dim lignes = Vider()
            If lignes.Count = 0 Then Return
            StandardDao.SansNouvelEssai(
                Function()
                    Call New LogDao().CreateLogs(lignes)
                    Return True
                End Function)
        Catch
        End Try
    End Sub

End Class

''' <summary>
''' Attente d'un écran, de la création de l'objet jusqu'à Terminer. En champ d'un
''' formulaire, elle part avec la construction de la fenêtre. Seul le premier Terminer
''' compte : les actualisations suivantes ne sont pas des ouvertures.
''' </summary>
Public NotInheritable Class ChronoAttente

    Private ReadOnly _nom As String
    Private ReadOnly _chrono As Stopwatch = Stopwatch.StartNew()
    Private ReadOnly _connexionsInitiales As Integer = StandardDao.NombreConnexions
    Private ReadOnly _interruptionsInitiales As Integer = TempsReleves.Interruptions
    Private _fini As Boolean

    Public Sub New(nom As String)
        _nom = nom
    End Sub

    Public Sub Terminer()
        If _fini Then Return
        _fini = True
        If TempsReleves.Interruptions <> _interruptionsInitiales Then Return
        TempsReleves.Noter(_nom, _chrono.ElapsedMilliseconds, StandardDao.NombreConnexions - _connexionsInitiales)
    End Sub

    ''' <summary>L'écran n'a pas pu se charger : rien n'est noté.</summary>
    Public Sub Abandonner()
        _fini = True
    End Sub

End Class
