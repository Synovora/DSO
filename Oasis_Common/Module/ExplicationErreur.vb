Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.Sockets
Imports System.Threading.Tasks

''' <summary>
''' Traduit une exception en une cause compréhensible et une marche à suivre.
'''
''' Une exception levée par Oasis avec un texte écrit pour l'utilisateur (« Un épisode
''' en cours existe déjà pour ce patient ») est rendue telle quelle. Toute autre est
''' technique : son texte, souvent en anglais, n'est jamais la réponse principale.
''' </summary>
Public NotInheritable Class ExplicationErreur

    ''' <summary>Ce qui s'est passé, en une phrase.</summary>
    Public ReadOnly Property Cause As String
    ''' <summary>Ce que l'utilisateur peut faire. Vide si la cause se suffit.</summary>
    Public ReadOnly Property Conseil As String
    ''' <summary>Vrai si le détail de l'exception peut servir au support.</summary>
    Public ReadOnly Property Technique As Boolean

    Private Sub New(cause As String, conseil As String, Optional technique As Boolean = True)
        Me.Cause = cause
        Me.Conseil = conseil
        Me.Technique = technique
    End Sub

    ''' <summary>Cause et conseil, séparés par une ligne vide.</summary>
    Public ReadOnly Property Texte As String
        Get
            If Conseil = "" Then Return Cause
            Return Cause & vbCrLf & vbCrLf & Conseil
        End Get
    End Property

    Private Const VerifierAvantDeRecommencer As String =
        "Vérifiez si votre dernière action a été prise en compte avant de la refaire."

    Public Shared Function Expliquer(ex As Exception) As ExplicationErreur
        If ex Is Nothing Then Return Inattendue()
        Dim chaine = Derouler(ex)

        ' Les causes techniques connues d'abord : une erreur SQL est souvent enveloppée
        ' dans une Exception qui en recopie le texte.
        For Each e In chaine
            Dim connue = ExpliquerConnue(e)
            If connue IsNot Nothing Then Return connue
        Next

        ' Puis un texte écrit par Oasis, en partant de l'exception d'origine. Une
        ' enveloppe qui ne fait que recopier le texte d'une erreur technique est ignorée.
        For i = chaine.Count - 1 To 0 Step -1
            Dim recopie = i < chaine.Count - 1 AndAlso chaine(i).Message = chaine(i + 1).Message
            If Not recopie AndAlso EstTexteOasis(chaine(i)) Then
                Return New ExplicationErreur(chaine(i).Message, "", technique:=False)
            End If
        Next
        Return Inattendue()
    End Function

    ''' <summary>De l'exception reçue à celle d'origine, AggregateException comprises.</summary>
    Private Shared Function Derouler(ex As Exception) As List(Of Exception)
        Dim chaine As New List(Of Exception)
        Dim courante = ex
        While courante IsNot Nothing
            If Not TypeOf courante Is AggregateException Then chaine.Add(courante)
            courante = courante.InnerException
        End While
        If chaine.Count = 0 Then chaine.Add(ex)
        Return chaine
    End Function

    Private Shared Function ExpliquerConnue(e As Exception) As ExplicationErreur
        Dim sql = TryCast(e, SqlException)
        If sql IsNot Nothing Then Return ExpliquerSql(sql.Number)

        If TypeOf e Is HttpRequestException OrElse TypeOf e Is WebException OrElse TypeOf e Is SocketException Then
            Return New ExplicationErreur("Le serveur Oasis ne répond pas.",
                                         "Vérifiez votre connexion internet, puis réessayez.")
        End If
        If TypeOf e Is TaskCanceledException OrElse TypeOf e Is TimeoutException Then
            Return New ExplicationErreur("Le serveur a mis trop de temps à répondre.", VerifierAvantDeRecommencer)
        End If
        If TypeOf e Is OutOfMemoryException Then
            Return New ExplicationErreur("La mémoire du poste est saturée.",
                                         "Fermez des fenêtres ou d'autres applications, puis réessayez.")
        End If
        If TypeOf e Is FileNotFoundException OrElse TypeOf e Is DirectoryNotFoundException Then
            Return New ExplicationErreur("Le fichier est introuvable.",
                                         "Il a peut-être été déplacé ou supprimé.")
        End If
        If TypeOf e Is IOException Then
            Return New ExplicationErreur("Le fichier n'est pas accessible.",
                                         "S'il est ouvert dans une autre application, fermez-le, puis réessayez.")
        End If
        ' Texte renvoyé tel quel par le serveur Oasis (voir ApiOasis)
        If e.InnerException Is Nothing Then Return ExpliquerReponseServeur(e.Message)
        Return Nothing
    End Function

    ''' <summary>D'après le numéro d'erreur de SQL Server.</summary>
    Public Shared Function ExpliquerSql(numero As Integer) As ExplicationErreur
        Select Case numero
            Case -2
                Return New ExplicationErreur("La base de données a mis trop de temps à répondre.", VerifierAvantDeRecommencer)
            Case 1205, 1222
                Return New ExplicationErreur("Un autre utilisateur modifiait les mêmes données au même moment.",
                                             "Attendez quelques secondes, puis réessayez.")
            Case -1, 2, 20, 53, 64, 121, 233, 258, 1225, 10053, 10054, 10060, 10061, 11001, 17142
                Return New ExplicationErreur("La connexion à la base de données est interrompue.",
                                             "Vérifiez votre connexion réseau. " & VerifierAvantDeRecommencer)
            Case 229, 230, 916, 4060, 18452, 18456, 18486, 18487, 18488
                Return New ExplicationErreur("La base de données a refusé l'accès.", "Contactez votre administrateur.")
            Case 2601, 2627
                Return New ExplicationErreur("Cet élément existe déjà.",
                                             "Actualisez l'écran pour voir l'élément existant.")
            Case 547
                Return New ExplicationErreur("Cet élément est lié à d'autres données du dossier.",
                                             "L'opération a été refusée pour ne pas rompre ce lien.")
            Case 515
                Return New ExplicationErreur("Une information obligatoire est manquante.",
                                             "Complétez la saisie, puis réessayez.")
            Case 2628, 8152
                Return New ExplicationErreur("Un des textes saisis est trop long.",
                                             "Raccourcissez-le, puis réessayez.")
            Case Else
                Return New ExplicationErreur("La base de données a refusé l'opération.",
                                             "Réessayez. Si le problème persiste, transmettez les détails à votre administrateur.")
        End Select
    End Function

    Private Shared Function ExpliquerReponseServeur(message As String) As ExplicationErreur
        Select Case If(message, "").Trim().ToLowerInvariant()
            Case "internal server error", "bad gateway", "service unavailable"
                Return New ExplicationErreur("Le serveur Oasis a rencontré un problème.",
                                             "Réessayez dans quelques minutes. " & VerifierAvantDeRecommencer)
            Case "gateway timeout", "gateway time-out", "request timeout"
                Return New ExplicationErreur("Le serveur a mis trop de temps à répondre.", VerifierAvantDeRecommencer)
            Case "not found"
                Return New ExplicationErreur("Le document ou le service demandé est introuvable sur le serveur.",
                                             "Contactez votre administrateur si le problème persiste.")
            Case "forbidden", "unauthorized"
                Return New ExplicationErreur("Le serveur a refusé cette action pour votre compte.",
                                             "Reconnectez-vous. Si le refus persiste, contactez votre administrateur.")
            Case "request entity too large", "payload too large"
                Return New ExplicationErreur("Le fichier est trop volumineux pour être envoyé.", "")
            Case "bad request"
                Return New ExplicationErreur("Le serveur n'a pas accepté les informations envoyées.",
                                             "Vérifiez votre saisie, puis réessayez.")
            Case Else
                Return Nothing
        End Select
    End Function

    ''' <summary>
    ''' Vrai si le texte a été écrit dans Oasis pour l'utilisateur : type d'exception
    ''' d'usage général, levée par un assemblage d'Oasis et non par .NET ou Telerik.
    ''' </summary>
    Private Shared Function EstTexteOasis(e As Exception) As Boolean
        If String.IsNullOrWhiteSpace(e.Message) Then Return False
        Dim t = e.GetType()
        If t IsNot GetType(Exception) AndAlso t IsNot GetType(ArgumentException) AndAlso
           t IsNot GetType(InvalidOperationException) AndAlso t IsNot GetType(UnauthorizedAccessException) AndAlso
           t IsNot GetType(NotSupportedException) AndAlso
           t IsNot GetType(System.Configuration.ConfigurationErrorsException) Then Return False
        Dim origine = e.TargetSite
        If origine Is Nothing OrElse origine.DeclaringType Is Nothing Then Return True   ' créée mais pas levée
        Return origine.DeclaringType.Assembly.GetName().Name.StartsWith("Oasis", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Function Inattendue() As ExplicationErreur
        Return New ExplicationErreur("Une erreur inattendue s'est produite.",
                                     "Réessayez. Si le problème persiste, transmettez les détails à votre administrateur.")
    End Function

End Class
