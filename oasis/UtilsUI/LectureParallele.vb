Imports System.Threading
Imports System.Threading.Tasks
Imports Oasis_Common

''' <summary>
''' Lectures en base lancées en parallèle pendant le chargement d'un écran (voir
''' PrechargementEpisode dans RadFEpisodeDetail, PrechargementSynthese dans
''' RadFSynthese). La base étant distante, une lecture coûte surtout un aller-retour
''' réseau : en parallèle, plusieurs lectures coûtent à peu près le temps de la plus
''' longue, au lieu de la somme.
'''
''' Une lecture tourne sur un thread qui lui est propre, avec des DAO neufs, et sans
''' boîte de dialogue : si la connexion échoue, Prendre refait la lecture sur le
''' thread de l'interface, qui peut proposer de réessayer.
''' </summary>
Public NotInheritable Class LectureParallele

    Private Sub New()
    End Sub

    ''' <summary>Lance lecture sur un thread dédié.</summary>
    Public Shared Function Demarrer(Of T)(lecture As Func(Of T)) As Task(Of T)
        'Un thread par lecture : elles attendent le réseau, pas le processeur, et le pool
        'de threads n'en ajoute qu'un par demi-seconde au-delà du nombre de cœurs.
        Return Task.Factory.StartNew(Function() StandardDao.SansNouvelEssai(lecture),
                                     CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default)
    End Function

    ''' <summary>
    ''' Attend la fin des lectures en bloquant l'appelant. Un échec n'est pas levé ici :
    ''' Prendre refait la lecture sur le thread de l'interface.
    ''' </summary>
    Public Shared Sub Attendre(ParamArray lectures As Task())
        If lectures Is Nothing Then Throw New ArgumentNullException(NameOf(lectures))
        Try
            Task.WaitAll(lectures)
        Catch ex As AggregateException
        End Try
    End Sub

    ''' <summary>
    ''' Résultat de la lecture préchargée, qui est ensuite oubliée : un Chargement*
    ''' rappelé plus tard relit la base. Sans lecture préchargée, ou si elle a
    ''' échoué, lectureDirecte est exécutée ici.
    ''' </summary>
    Public Shared Function Prendre(Of T)(ByRef lecture As Task(Of T), lectureDirecte As Func(Of T)) As T
        If lectureDirecte Is Nothing Then Throw New ArgumentNullException(NameOf(lectureDirecte))
        Dim tache = lecture
        lecture = Nothing
        If tache IsNot Nothing AndAlso tache.Status = TaskStatus.RanToCompletion Then Return tache.Result
        Return lectureDirecte()
    End Function

    ''' <summary>
    ''' Attend la fin des lectures sans bloquer la fenêtre ; la barre de l'écran de
    ''' chargement avance à chaque lecture finie. À appeler depuis le thread de l'interface.
    ''' </summary>
    Public Shared Async Function AttendreAsync(lectures As IEnumerable(Of Task), ecran As EcranChargement, libelle As String) As Task
        If lectures Is Nothing Then Throw New ArgumentNullException(NameOf(lectures))
        If ecran Is Nothing Then Throw New ArgumentNullException(NameOf(ecran))
        Dim enAttente = lectures.Where(Function(t) t IsNot Nothing).ToList()
        Dim total = enAttente.Count
        ecran.AjouterEtapes(total + 1)
        ecran.Avancer(libelle & " (0/" & total & ")")
        While enAttente.Count > 0
            'Reprise sur le thread de l'interface : la suite met à jour l'écran
            Dim finie = Await Task.WhenAny(enAttente).ConfigureAwait(True)
            enAttente.Remove(finie)
            ecran.Avancer(libelle & " (" & (total - enAttente.Count) & "/" & total & ")")
        End While
    End Function

End Class

''' <summary>
''' Ouvre une fenêtre et dit si l'écran appelant doit relire ses données.
''' </summary>
Public NotInheritable Class FenetreEnfant

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Affiche la fenêtre et renvoie False si, une fois chargée, elle n'a accédé ni à
    ''' la base ni à l'API : elle n'a alors rien pu enregistrer. Tout accès, même une
    ''' simple lecture, renvoie True : dans le doute, l'appelant relit.
    ''' </summary>
    Public Shared Function AfficherEtDetecterAcces(fenetre As Form) As Boolean
        If fenetre Is Nothing Then Throw New ArgumentNullException(NameOf(fenetre))
        Dim accesApresChargement As Integer? = Nothing
        'Ajouté après le Load de la fenêtre elle-même, donc appelé après lui
        AddHandler fenetre.Load, Sub() accesApresChargement = StandardDao.NombreAcces
        fenetre.ShowDialog()
        Return Not accesApresChargement.HasValue OrElse StandardDao.NombreAcces <> accesApresChargement.Value
    End Function

End Class
