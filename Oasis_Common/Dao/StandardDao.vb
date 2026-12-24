Imports System.Configuration
Imports System.Reflection
Imports System.Data.SqlClient
Imports System.Threading

Public MustInherit Class StandardDao

    ''' <summary>
    ''' Proposé par le client lourd uniquement (voir Oasis_WF), pour reproposer une
    ''' tentative de connexion à l'utilisateur. Renvoie True pour réessayer.
    '''
    ''' Cette classe est partagée avec Oasis_Web : appeler MsgBox directement ici
    ''' bloquait le thread IIS et transformait une coupure de base de données en
    ''' boucle infinie consommant un worker par requête. Sans crochet défini,
    ''' l'exception remonte immédiatement.
    ''' </summary>
    Public Shared Property DemanderNouvelEssaiConnexion As Func(Of String, Boolean) = Nothing

    Private Shared _nombreConnexions As Integer

    ''' <summary>
    ''' Nombre de connexions ouvertes par GetConnection depuis le démarrage du
    ''' processus. Sert aux mesures de MesureChargement (instrumentation des
    ''' performances) : seule la différence entre deux lectures a un sens.
    ''' </summary>
    Public Shared ReadOnly Property NombreConnexions As Integer
        Get
            Return Volatile.Read(_nombreConnexions)
        End Get
    End Property

    Private Shared _nombreAcces As Integer

    ''' <summary>
    ''' Nombre d'accès à la base ou à l'API depuis le démarrage, y compris les
    ''' connexions ouvertes sans GetConnection : si deux lectures sont égales, rien
    ''' n'a pu être enregistré par ce poste entre les deux.
    ''' </summary>
    Public Shared ReadOnly Property NombreAcces As Integer
        Get
            Return Volatile.Read(_nombreAcces)
        End Get
    End Property

    Friend Shared Sub NoterAcces()
        Interlocked.Increment(_nombreAcces)
    End Sub

    <ThreadStatic>
    Private Shared _sansNouvelEssai As Boolean

    ''' <summary>
    ''' Exécute lecture sans proposer de nouvel essai si la connexion échoue :
    ''' l'exception remonte aussitôt. Pour les lectures faites hors du thread de
    ''' l'interface, qui ne doivent pas ouvrir de boîte de dialogue (plusieurs
    ''' lectures parallèles en ouvriraient une chacune) ; l'appelant relit alors
    ''' lui-même depuis le thread de l'interface.
    ''' </summary>
    Public Shared Function SansNouvelEssai(Of T)(lecture As Func(Of T)) As T
        Dim precedent = _sansNouvelEssai
        _sansNouvelEssai = True
        Try
            Return lecture()
        Finally
            _sansNouvelEssai = precedent
        End Try
    End Function

    Protected Function GetConnection() As SqlConnection
        Do
            Dim conn As SqlConnection = New SqlConnection(GetConnectionStringOasis())
            Try
                conn.Open()
                Interlocked.Increment(_nombreConnexions)
                Return conn
            Catch e As Exception
                conn.Dispose()
                Dim crochet = DemanderNouvelEssaiConnexion
                If _sansNouvelEssai OrElse crochet Is Nothing OrElse Not crochet(e.Message) Then
                    Throw
                End If
            End Try
        Loop
    End Function

    Public Shared Sub FixConnectionString(newConnectionStringIfEmpty As String)
        Dim DBCS = ConfigurationManager.ConnectionStrings("Oasis_WF.My.MySettings.oasisConnection")
        If DBCS.ConnectionString = "" Then
            Dim writable = GetType(ConfigurationElement).GetField("_bReadOnly", BindingFlags.Instance Or BindingFlags.NonPublic)
            writable.SetValue(DBCS, False)
            DBCS.ConnectionString = AvecConnexionsPretes(newConnectionStringIfEmpty)
        End If
    End Sub

    ''' <summary>
    ''' Connexions gardées ouvertes par le client lourd. Un épisode lance une
    ''' vingtaine de lectures en parallèle : dix connexions les servent en deux vagues.
    ''' </summary>
    Private Const ConnexionsPretes As Integer = 10

    ''' <summary>
    ''' Ajoute à la chaîne du client lourd un nombre minimal de connexions gardées
    ''' ouvertes (Min Pool Size), sauf si le serveur en a déjà fixé un.
    '''
    ''' Ouvrir une connexion chiffrée coûte plusieurs allers-retours (TCP, TLS,
    ''' authentification), et le pool de SqlClient n'en ouvre qu'une à la fois : des
    ''' lectures lancées en parallèle sur un pool vide attendaient donc l'une derrière
    ''' l'autre, au premier écran et après quelques minutes d'inactivité. Avec un
    ''' minimum, le pool se remplit en arrière-plan dès la première connexion et ne se
    ''' vide plus.
    ''' </summary>
    Public Shared Function AvecConnexionsPretes(chaineConnexion As String) As String
        Dim chaine As New SqlConnectionStringBuilder(chaineConnexion)
        If Not chaine.Pooling OrElse chaine.MinPoolSize > 0 Then Return chaineConnexion
        chaine.MinPoolSize = Math.Min(ConnexionsPretes, chaine.MaxPoolSize)
        Return chaine.ConnectionString
    End Function

    Public Shared Function IsConnectionStringFixed() As Boolean
        Dim DBCS = ConfigurationManager.ConnectionStrings("Oasis_WF.My.MySettings.oasisConnection")
        Return DBCS.ConnectionString.Length <> 0
    End Function

End Class
