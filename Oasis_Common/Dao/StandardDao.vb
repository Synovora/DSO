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
                If crochet Is Nothing OrElse Not crochet(e.Message) Then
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
            DBCS.ConnectionString = newConnectionStringIfEmpty
        End If
    End Sub

    Public Shared Function IsConnectionStringFixed() As Boolean
        Dim DBCS = ConfigurationManager.ConnectionStrings("Oasis_WF.My.MySettings.oasisConnection")
        Return DBCS.ConnectionString.Length <> 0
    End Function

End Class
