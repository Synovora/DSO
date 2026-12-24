Imports Oasis_Common

Namespace My
    ' Les événements suivants sont disponibles pour MyApplication :
    ' Startup : Déclenché au démarrage de l'application avant la création du formulaire de démarrage.
    ' Shutdown : Déclenché après la fermeture de tous les formulaires de l'application.  Cet événement n'est pas déclenché si l'application se termine de façon anormale.
    ' UnhandledException : Déclenché si l'application rencontre une exception non gérée.
    ' StartupNextInstance : Déclenché lors du lancement d'une application à instance unique et si cette application est déjà active. 
    ' NetworkAvailabilityChanged : Déclenché quand la connexion réseau est connectée ou déconnectée.
    Partial Friend Class MyApplication

        Protected Overrides Function OnInitialize(commandLineArgs As System.Collections.ObjectModel.ReadOnlyCollection(Of String)) As Boolean
            ' L'écran d'accueil reste le temps de préparer la connexion, sans les
            ' deux secondes minimales que Visual Basic lui impose par défaut.
            MinimumSplashScreenDisplayTime = 0
            Return MyBase.OnInitialize(commandLineArgs)
        End Function

        Private Sub MyApplication_Startup(sender As Object, e As Microsoft.VisualBasic.ApplicationServices.StartupEventArgs) Handles Me.Startup
            ' Le client lourd est interactif : il peut proposer de réessayer une
            ' connexion à la base. StandardDao ne le fait plus de lui-même, car la
            ' même classe sert au portail web où une boîte de dialogue bloque le
            ' thread IIS indéfiniment.
            Oasis_Common.StandardDao.DemanderNouvelEssaiConnexion =
                Function(messageErreur As String) As Boolean
                    TempsReleves.Interrompre()
                    Return MsgBox("Problème de connexion à la base de données (" & messageErreur & ")" & vbCrLf &
                                  "Voulez-vous réessayer ?",
                                  MsgBoxStyle.RetryCancel Or MsgBoxStyle.Exclamation,
                                  "Oasis") = MsgBoxResult.Retry
                End Function

            ' La clé de signature du prescripteur ne descend plus sur le poste :
            ' elle reste sur le serveur, qui signe pour le compte authentifié.
            ' Utilisateur.Sign passe donc par ce crochet côté client.
            Oasis_Common.Utilisateur.SignataireDistant =
                Function(charge As Byte()) As Oasis_Common.SignatureResponse
                    If loginRequestLog Is Nothing Then
                        Throw New InvalidOperationException(
                            "Aucune session ouverte : impossible de demander une signature au serveur.")
                    End If
                    Using apiOasis As New Oasis_Common.ApiOasis()
                        Return apiOasis.signerRest(loginRequestLog, charge)
                    End Using
                End Function

            ' Documents éventuellement laissés par une session précédente qui
            ' s'est terminée anormalement.
            FichiersRecus.PurgerCache()

            ' Temps d'attente réels, envoyés en arrière-plan toutes les dix minutes
            TempsReleves.Version = AssemblyVersion
            TempsReleves.Actif = True
            envoiTemps = New Threading.Timer(Sub(etat) TempsReleves.Envoyer(), Nothing,
                                             TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(10))
        End Sub

        Private envoiTemps As Threading.Timer

        ''' <summary>
        ''' Erreur qu'aucun écran n'a traitée : elle est journalisée, expliquée, et
        ''' l'application continue.
        ''' </summary>
        Private Sub MyApplication_UnhandledException(sender As Object, e As Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs) Handles Me.UnhandledException
            e.ExitApplication = False
            Erreurs.TraiterInattendue(e.Exception)
        End Sub

        Private Sub MyApplication_Shutdown(sender As Object, e As EventArgs) Handles Me.Shutdown
            ' Les documents médicaux ouverts pendant la session ne restent pas
            ' sur le poste après la fermeture.
            FichiersRecus.PurgerCache()

            ' Derniers temps relevés. Les fenêtres sont déjà fermées ; l'attente est bornée
            ' au cas où la base ne répond pas.
            If envoiTemps IsNot Nothing Then envoiTemps.Dispose()
            Threading.Tasks.Task.Run(Sub() TempsReleves.Envoyer()).Wait(TimeSpan.FromSeconds(3))
        End Sub

    End Class
End Namespace

''' <summary>Messages d'erreur affichés à l'utilisateur, et leur trace dans oa_log.</summary>
Friend Module Erreurs

    Private Const PrefixeCollision As String = "Collision"

    Private messageAffiche As Boolean
    Private dernierMessage As String
    Private finDernierMessage As Date

    ''' <summary>Vrai si un autre utilisateur a agi entre-temps (les DAO lèvent « Collision ... »).</summary>
    Public Function EstCollision(ex As Exception) As Boolean
        Return ex.Message.StartsWith(PrefixeCollision, StringComparison.Ordinal)
    End Function

    ''' <summary>Message de l'erreur, sans le préfixe technique « Collision ».</summary>
    Public Function MessageUtilisateur(ex As Exception) As String
        If Not EstCollision(ex) Then Return ex.Message
        Return ex.Message.Substring(PrefixeCollision.Length).TrimStart(" "c, ","c, ":"c)
    End Function

    ''' <summary>Affiche l'erreur en clair ; le détail technique part dans le journal.</summary>
    Public Sub Signaler(ex As Exception, origine As String, Optional contexte As String = "")
        If Not EstCollision(ex) Then Journaliser(ex, origine, contexte)
        MessageBox.Show(If(contexte = "", "", contexte & vbCrLf & vbCrLf) & MessageUtilisateur(ex),
                        "Oasis", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    End Sub

    Public Sub TraiterInattendue(ex As Exception)
        DebloquerFenetre()

        'Une erreur qui se répète (affichage, minuterie) ne doit pas empiler les messages
        If messageAffiche Then Return
        If ex.Message = dernierMessage AndAlso Date.Now < finDernierMessage.AddSeconds(5) Then Return

        messageAffiche = True
        Try
            If EstCollision(ex) Then
                Signaler(ex, "")
            Else
                Signaler(ex, "Erreur inattendue",
                         "Une erreur inattendue s'est produite. Votre dernière action n'a peut-être pas été enregistrée : vérifiez avant de continuer.")
            End If
        Finally
            messageAffiche = False
            dernierMessage = ex.Message
            finDernierMessage = Date.Now
        End Try
    End Sub

    ''' <summary>
    ''' Beaucoup d'écrans se désactivent pendant une action (Me.Enabled = False). Si
    ''' elle échoue sans être rattrapée, l'écran resterait figé. Seule la fenêtre du
    ''' dessus est réactivée : celles qui attendent la fermeture d'une autre restent
    ''' bloquées.
    ''' </summary>
    Friend Sub DebloquerFenetre()
        Dim visibles = Application.OpenForms.Cast(Of Form)().Where(Function(f) f.Visible AndAlso Not f.InvokeRequired).ToList()
        Dim modale = visibles.LastOrDefault(Function(f) f.Modal)
        For Each fenetre In If(modale Is Nothing, visibles, New List(Of Form) From {modale})
            If Not fenetre.Enabled Then fenetre.Enabled = True
            fenetre.Cursor = Cursors.Default
        Next
    End Sub

    ''' <summary>
    ''' Écrit dans oa_log hors du thread de l'interface, sans proposer de nouvel essai :
    ''' si la base est la cause de l'erreur, la trace est perdue mais rien ne bloque.
    ''' </summary>
    Private Sub Journaliser(ex As Exception, origine As String, contexte As String)
        If userLog Is Nothing Then Return
        Dim trace As New Log With {
            .Description = If(contexte = "", "", contexte & vbCrLf) & ex.ToString(),
            .TypeLog = Log.EnumTypeLog.ERREUR.ToString,
            .Origine = If(origine.Length > 50, origine.Substring(0, 50), origine),
            .UserLog = userLog
        }
        Threading.Tasks.Task.Run(
            Sub()
                Try
                    StandardDao.SansNouvelEssai(
                        Function()
                            Call New LogDao().CreateLog(trace)
                            Return True
                        End Function)
                Catch
                End Try
            End Sub)
    End Sub

End Module
