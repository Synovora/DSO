Imports System.Data.SqlClient
Imports System.Net
Imports System.Net.Http
Imports System.Web.Http
Imports Oasis_Common

''' <summary>
''' Gestion des comptes de la structure : création, modification, activation.
'''
''' Le poste écrivait oa_utilisateur lui-même. Tout poste recevant une connexion à
''' la base, il suffisait d'une requête pour se donner oa_utilisateur_admin, puis
''' de changer par /api/motdepasse le mot de passe de n'importe quel confrère. La
''' base refuse maintenant toute écriture de cette table au compte des postes : ce
''' chemin est le seul, et il est réservé aux administrateurs.
''' </summary>
Public Class UtilisateurController
    Inherits ApiControllerOasis

    ' Tailles des colonnes oa_utilisateur_login et oa_utilisateur_rpps.
    Private Const LoginMini As Integer = 5
    Private Const LoginMaxi As Integer = 45
    Private Const RppsMaxi As Integer = 11

    ''' <summary>Crée le compte si UtilisateurId vaut 0, le modifie sinon.</summary>
    <HttpPost>
    <Route("api/utilisateur")>
    Public Function Enregistrer(<FromBody()> ByVal requete As UtilisateurRequest) As HttpResponseMessage
        Try
            Dim appelant = UtilisateurConnecte
            If appelant Is Nothing OrElse Not appelant.UtilisateurAdmin Then
                Return Refus(HttpStatusCode.Forbidden, "Droits insuffisants")
            End If
            If requete Is Nothing OrElse requete.UtilisateurId < 0 Then
                Return Refus(HttpStatusCode.BadRequest, "Requete incomplete")
            End If

            Dim fiche = requete.VersFiche()
            Dim creation = (fiche.UtilisateurId = 0)

            Dim anomalie = ControlerFiche(fiche)
            If anomalie = "" AndAlso creation AndAlso Not isValidePassword(If(requete.MotDePasseInitial, "")) Then
                anomalie = "Mot de passe trop faible"
            End If
            If anomalie <> "" Then Return Refus(HttpStatusCode.BadRequest, anomalie)

            Try
                Dim profilDao As New ProfilDao
                profilDao.getProfilById(fiche.UtilisateurProfilId)
            Catch exProfil As ArgumentException
                Return Refus(HttpStatusCode.BadRequest, "Profil inconnu")
            End Try

            Dim userDao As New UserDao
            Dim etaitAdmin = False
            If creation Then
                ' Un administrateur a forcément connu ce mot de passe : le titulaire
                ' devra le changer à sa première connexion.
                fiche.Password = MotDePasse.Hacher(requete.MotDePasseInitial)
                fiche.IsPasswordUniqueUsage = True
            Else
                Try
                    etaitAdmin = userDao.GetUserById(fiche.UtilisateurId).UtilisateurAdmin
                Catch exInconnu As ArgumentException
                    Return Refus(HttpStatusCode.NotFound, "Utilisateur introuvable")
                End Try
            End If

            Try
                If creation Then
                    userDao.Create(fiche)
                Else
                    userDao.UpdateSansChangerEtatEtDates(fiche)
                End If
            Catch exDoublon As Exception When exDoublon.Message.Contains("LoginUnique")
                ' Contrainte oa_utilisateur$LoginUnique. Le DAO ne transmet que le message.
                Return Refus(HttpStatusCode.Conflict, "Cet identifiant est deja utilise")
            End Try

            Dim trace = If(creation, "Creation du compte ", "Modification du compte ") & fiche.UtilisateurId
            If fiche.UtilisateurAdmin <> etaitAdmin Then
                trace &= If(fiche.UtilisateurAdmin, " (droits administrateur accordes)", " (droits administrateur retires)")
            End If
            JournalAcces.Modification(appelant, 0, trace)

            Return Request.CreateResponse(HttpStatusCode.Accepted,
                                          New UtilisateurResponse With {.UtilisateurId = fiche.UtilisateurId})

        Catch e As Exception
            Return Refus(HttpStatusCode.InternalServerError, "Erreur interne au serveur")
        End Try
    End Function

    ''' <summary>Active ou désactive un compte. Un compte ne se supprime pas.</summary>
    <HttpPost>
    <Route("api/utilisateur/etat")>
    Public Function ChangerEtat(<FromBody()> ByVal requete As EtatUtilisateurRequest) As HttpResponseMessage
        Try
            Dim appelant = UtilisateurConnecte
            If appelant Is Nothing OrElse Not appelant.UtilisateurAdmin Then
                Return Refus(HttpStatusCode.Forbidden, "Droits insuffisants")
            End If
            If requete Is Nothing OrElse requete.UtilisateurId <= 0 Then
                Return Refus(HttpStatusCode.BadRequest, "Requete incomplete")
            End If

            Dim userDao As New UserDao
            Try
                userDao.ActivationOuDesactivation(requete.UtilisateurId, isInactivation:=Not requete.Actif)
            Catch exSql As SqlException
                Throw
            Catch exCollision As Exception
                ' Compte inconnu, ou déjà dans l'état demandé.
                Return Refus(HttpStatusCode.Conflict, "Etat du compte deja modifie")
            End Try

            JournalAcces.Modification(appelant, 0,
                                      If(requete.Actif, "Activation du compte ", "Desactivation du compte ") & requete.UtilisateurId)

            Return Request.CreateResponse(HttpStatusCode.Accepted, "true")

        Catch e As Exception
            Return Refus(HttpStatusCode.InternalServerError, "Erreur interne au serveur")
        End Try
    End Function

    ''' <summary>Première anomalie de la fiche, ou une chaîne vide.</summary>
    Private Shared Function ControlerFiche(fiche As Utilisateur) As String
        If fiche.UtilisateurLogin.Length < LoginMini OrElse fiche.UtilisateurLogin.Length > LoginMaxi Then
            Return "Identifiant de longueur invalide"
        End If
        ' L'en-tête Basic sépare login et mot de passe par un deux-points : un tel
        ' compte ne pourrait jamais se connecter.
        If fiche.UtilisateurLogin.Contains(":") Then Return "Identifiant invalide"
        If fiche.UtilisateurNom = "" OrElse fiche.UtilisateurPrenom = "" Then Return "Nom et prenom obligatoires"
        If fiche.UtilisateurProfilId = "" Then Return "Profil obligatoire"
        If fiche.UtilisateurRPPS.Length > RppsMaxi Then Return "No RPPS invalide"
        Return ""
    End Function

End Class
