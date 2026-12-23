Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Security.Principal
Imports System.Text
Imports System.Threading
Imports System.Web.Http
Imports System.Web.Http.Controllers
Imports Oasis_Common
Imports Oasis_Web
Imports Oasis_Web.Filters

''' <summary>
''' Lecture de l'en-tête Authorization: Basic par le filtre d'authentification
''' de l'API, et identité qui en découle.
''' </summary>
<TestClass()> Public Class TestAuthentificationApi

    Private Shared Function Requete(Optional entete As AuthenticationHeaderValue = Nothing) As HttpRequestMessage
        Dim message = New HttpRequestMessage(HttpMethod.Post, "https://serveur/api/login")
        message.Headers.Authorization = entete
        Return message
    End Function

    Private Shared Function Basic(texte As String) As AuthenticationHeaderValue
        Return New AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(texte)))
    End Function

    Private Shared Function Lire(requete As HttpRequestMessage) As Tuple(Of String, String)
        Return AuthentificationApiAttribute.LireIdentifiants(requete)
    End Function

    <TestMethod()> Public Sub LoginEtMotDePasseSontLusDeLEnTeteBasic()
        Dim identifiants = Lire(Requete(Basic("dupont:secret")))
        Assert.AreEqual("dupont", identifiants.Item1)
        Assert.AreEqual("secret", identifiants.Item2)
    End Sub

    <TestMethod()> Public Sub LeMotDePassePeutContenirDesDeuxPoints()
        Dim identifiants = Lire(Requete(Basic("dupont:a:b:c")))
        Assert.AreEqual("dupont", identifiants.Item1)
        Assert.AreEqual("a:b:c", identifiants.Item2)
    End Sub

    <TestMethod()> Public Sub LesAccentsSontDecodesEnUtf8()
        Assert.AreEqual("léa", Lire(Requete(Basic("léa:motdepasse"))).Item1)
    End Sub

    <TestMethod()> Public Sub LeSchemaEstCompareSansTenirCompteDeLaCasse()
        Dim param = Convert.ToBase64String(Encoding.UTF8.GetBytes("dupont:secret"))
        Assert.AreEqual("dupont", Lire(Requete(New AuthenticationHeaderValue("basic", param))).Item1)
    End Sub

    <TestMethod()> Public Sub SansEnTeteIlNYAPasDIdentifiants()
        Assert.IsNull(Lire(Requete()))
    End Sub

    <TestMethod()> Public Sub UnAutreSchemaEstIgnore()
        Dim param = Convert.ToBase64String(Encoding.UTF8.GetBytes("dupont:secret"))
        Assert.IsNull(Lire(Requete(New AuthenticationHeaderValue("Bearer", param))))
    End Sub

    <TestMethod()> Public Sub UnParametreAbsentEstIgnore()
        Assert.IsNull(Lire(Requete(New AuthenticationHeaderValue("Basic"))))
    End Sub

    <TestMethod()> Public Sub UnBase64IllisibleEstIgnore()
        Assert.IsNull(Lire(Requete(New AuthenticationHeaderValue("Basic", "pas-du-base64!"))))
    End Sub

    <TestMethod()> Public Sub SansDeuxPointsOuSansLoginIlNYAPasDIdentifiants()
        Assert.IsNull(Lire(Requete(Basic("dupontsecret"))), "pas de séparateur")
        Assert.IsNull(Lire(Requete(Basic(":secret"))), "login vide")
    End Sub

    <TestMethod()> Public Sub UnMotDePasseVideEstTransmisTelQuel()
        Dim identifiants = Lire(Requete(Basic("dupont:")))
        Assert.AreEqual("dupont", identifiants.Item1)
        Assert.AreEqual("", identifiants.Item2)
    End Sub

    <TestMethod()> Public Sub LIdentitePorteLUtilisateurResolu()
        Dim utilisateur = New Utilisateur With {.UtilisateurLogin = "dupont"}
        Dim identite = New IdentiteUtilisateur(utilisateur)
        Assert.IsTrue(identite.IsAuthenticated)
        Assert.AreEqual("dupont", identite.Name)
        Assert.AreEqual("Basic", identite.AuthenticationType)
        Assert.AreSame(utilisateur, identite.Utilisateur)
    End Sub

    <TestMethod()> Public Sub SansUtilisateurLIdentiteEstAnonyme()
        Dim identite = New IdentiteUtilisateur(Nothing)
        Assert.IsFalse(identite.IsAuthenticated)
        Assert.AreEqual("", identite.Name)
    End Sub

    <TestMethod()> Public Sub LeFiltreNeSAppliqueQuUneFois()
        Assert.IsFalse(New AuthentificationApiAttribute().AllowMultiple)
    End Sub

    ' --- Le cookie du portail patient n'ouvre pas l'API --------------------------------

    ''' <summary>Identité que pose le cookie Forms du portail : le nom est l'id de l'internaute.</summary>
    Private Shared Function PatientConnecte() As IPrincipal
        Return New GenericPrincipal(New GenericIdentity("42", "Forms"), New String() {})
    End Function

    Private Shared Function CompteStructure(typeProfil As String) As IPrincipal
        Dim utilisateur = New Utilisateur With {.UtilisateurLogin = "dupont", .TypeProfil = typeProfil}
        Return New GenericPrincipal(New IdentiteUtilisateur(utilisateur), New String() {})
    End Function

    ''' <summary>Passe le seul filtre d'autorisation. Nothing : l'appel est admis.</summary>
    Private Shared Function Autoriser(principal As IPrincipal) As HttpResponseMessage
        Dim configurationApi = New HttpConfiguration()
        Dim contexte = New HttpRequestContext With {.Configuration = configurationApi, .Principal = principal}
        Dim descripteur = New HttpControllerDescriptor(configurationApi, "Rename", GetType(RenameController))
        Dim contexteControleur = New HttpControllerContext(contexte, Requete(), descripteur, New RenameController())
        Dim contexteAction = New HttpActionContext(contexteControleur,
            New ReflectedHttpActionDescriptor(descripteur, GetType(RenameController).GetMethod("PostValue")))
        Dim filtre = New AutorisationApiAttribute()
        filtre.OnAuthorization(contexteAction)
        Return contexteAction.Response
    End Function

    <TestMethod()> Public Sub LAutorisationNAdmetQuUnCompteDeLaStructure()
        Assert.IsNull(Autoriser(CompteStructure("MEDICAL")), "compte de la structure")
        Assert.AreEqual(HttpStatusCode.Unauthorized, Autoriser(PatientConnecte()).StatusCode, "cookie patient")
        Assert.AreEqual(HttpStatusCode.Unauthorized, Autoriser(Nothing).StatusCode, "anonyme")
        Assert.AreEqual(HttpStatusCode.Unauthorized,
                        Autoriser(New GenericPrincipal(New IdentiteUtilisateur(Nothing), New String() {})).StatusCode,
                        "identité sans utilisateur")
    End Sub

    <TestMethod()> Public Sub AucuneRouteDeLApiNAccepteLeCookiePatient()
        Dim principalAvant = Thread.CurrentPrincipal
        Try
            ' La configuration réelle de l'application, et tout le pipeline Web API.
            Dim configurationApi = New HttpConfiguration()
            WebApiConfig.Register(configurationApi)
            configurationApi.EnsureInitialized()

            Using client = New HttpMessageInvoker(New HttpServer(configurationApi))
                For Each route In {"login", "motdepasse", "signature", "signature/cle", "docfiledownload",
                                   "docfileupload", "rename", "sendMail", "utilisateur", "utilisateur/etat"}
                    Dim message = New HttpRequestMessage(HttpMethod.Post, "https://serveur/api/" & route)
                    message.Content = New StringContent("{}", Encoding.UTF8, "application/json")
                    message.SetRequestContext(New HttpRequestContext With {
                        .Configuration = configurationApi, .Principal = PatientConnecte()})

                    Using reponse = client.SendAsync(message, CancellationToken.None).Result
                        Assert.AreEqual(HttpStatusCode.Unauthorized, reponse.StatusCode, route)
                    End Using
                Next
            End Using
        Finally
            Thread.CurrentPrincipal = principalAvant
        End Try
    End Sub

    ' --- Signature : une ordonnance se signe par un médecin, en son nom ----------------

    <TestMethod()> Public Sub LeServeurRefuseDeSignerUneOrdonnanceSansDroit()
        Dim charge = New OrdonnanceFull With {
            .Ordonnance = New Ordonnance With {.Id = 5, .UserValidation = 7, .Commentaire = ""},
            .Details = New List(Of OrdonnanceDetail)}.Serialize()
        Dim cas = {
            New Utilisateur With {.UtilisateurId = 7, .TypeProfil = "ACCUEIL"},
            New Utilisateur With {.UtilisateurId = 8, .TypeProfil = "MEDICAL"}}
        For Each appelant In cas
            Dim controleur = New SignatureController() With {
                .RequestContext = New HttpRequestContext With {
                    .Principal = New GenericPrincipal(New IdentiteUtilisateur(appelant), New String() {})}}
            Dim reponse = controleur.Signer(New SignatureRequest With {.Charge = Convert.ToBase64String(charge)})
            Assert.AreEqual(HttpStatusCode.Forbidden, reponse.StatusCode, appelant.TypeProfil)
        Next
    End Sub

    ' --- Gestion des comptes : administrateurs seulement -------------------------------

    Private Shared Function ControleurUtilisateur(principal As IPrincipal) As UtilisateurController
        Return New UtilisateurController() With {
            .RequestContext = New HttpRequestContext With {.Principal = principal}}
    End Function

    <TestMethod()> Public Sub SeulUnAdministrateurGereLesComptes()
        ' Le refus tombe avant tout accès à la base, quel que soit le profil.
        Dim promotion = New UtilisateurRequest With {.UtilisateurId = 7, .Login = "dupont", .Admin = True}
        For Each principal In {CompteStructure("MEDICAL"), CompteStructure("GESTION"), PatientConnecte()}
            Dim controleur = ControleurUtilisateur(principal)
            Assert.AreEqual(HttpStatusCode.Forbidden, controleur.Enregistrer(promotion).StatusCode)
            Assert.AreEqual(HttpStatusCode.Forbidden, controleur.Enregistrer(Nothing).StatusCode)
            Assert.AreEqual(HttpStatusCode.Forbidden, controleur.ChangerEtat(
                New EtatUtilisateurRequest With {.UtilisateurId = 7, .Actif = False}).StatusCode)
        Next
    End Sub

    <TestMethod()> Public Sub UneFicheInvalideEstRefuseeAvantLaBase()
        Dim admin = New Utilisateur With {.UtilisateurLogin = "admin", .UtilisateurAdmin = True}
        Dim controleur = ControleurUtilisateur(New GenericPrincipal(New IdentiteUtilisateur(admin), New String() {}))
        Dim valide = Function() New UtilisateurRequest With {
            .Login = "nouveau", .Nom = "DURAND", .Prenom = "Anne", .ProfilId = "MEDECIN", .MotDePasseInitial = "Initial#2026"}

        Dim cas = New Dictionary(Of String, Action(Of UtilisateurRequest)) From {
            {"login court", Sub(r) r.Login = "abc"},
            {"login long", Sub(r) r.Login = New String("a"c, 46)},
            {"login avec deux-points", Sub(r) r.Login = "nou:veau"},
            {"nom absent", Sub(r) r.Nom = Nothing},
            {"profil absent", Sub(r) r.ProfilId = " "},
            {"RPPS long", Sub(r) r.Rpps = "123456789012"},
            {"mot de passe faible", Sub(r) r.MotDePasseInitial = "faible"},
            {"mot de passe absent", Sub(r) r.MotDePasseInitial = Nothing}}
        For Each unCas In cas
            Dim requete = valide()
            unCas.Value.Invoke(requete)
            Assert.AreEqual(HttpStatusCode.BadRequest, controleur.Enregistrer(requete).StatusCode, unCas.Key)
        Next
        Assert.AreEqual(HttpStatusCode.BadRequest, controleur.Enregistrer(Nothing).StatusCode)
        Assert.AreEqual(HttpStatusCode.BadRequest, controleur.ChangerEtat(Nothing).StatusCode)
    End Sub

    <TestMethod()> Public Sub LEnvoiDeCourrielEstRefuseAuxProfilsSansAccesAuxDocuments()
        ' Le refus tombe avant la lecture du corps : ni HttpContext, ni base, ni disque.
        For Each principal In {CompteStructure("GESTION"), CompteStructure("PATIENT"), PatientConnecte()}
            Dim controleur = New SendMailController()
            controleur.RequestContext = New HttpRequestContext With {.Principal = principal}

            Assert.AreEqual(HttpStatusCode.Forbidden, controleur.SendMail().Result.StatusCode)
        Next
    End Sub

End Class
