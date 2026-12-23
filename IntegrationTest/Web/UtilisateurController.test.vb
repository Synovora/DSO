Imports System.Net
Imports System.Net.Http
Imports Oasis_Common
Imports Oasis_Web

''' <summary>
''' /api/utilisateur et /api/utilisateur/etat : seul chemin d'écriture de
''' oa_utilisateur ouvert aux postes, réservé aux administrateurs.
''' </summary>
<TestClass()> Public Class TestControleurUtilisateur
    Inherits TestIntegration

    <TestInitialize>
    Public Sub PreparerServeur()
        UtiliserCompte(Compte.Web)
        OuvrirContexteHttp()
    End Sub

    <TestCleanup>
    Public Sub FermerServeur()
        FermerContexteHttp()
    End Sub

    Private Shared Function Enregistrer(login As String, demande As UtilisateurRequest) As HttpResponseMessage
        Return AppelerApi(Of UtilisateurController)(EnteteBasic(login, MotDePasseParDefaut), "Enregistrer",
                                                    Function(c) c.Enregistrer(demande))
    End Function

    Private Shared Function ChangerEtat(login As String, id As Long, actif As Boolean) As HttpResponseMessage
        Return AppelerApi(Of UtilisateurController)(EnteteBasic(login, MotDePasseParDefaut), "ChangerEtat",
            Function(c) c.ChangerEtat(New EtatUtilisateurRequest With {.UtilisateurId = CInt(id), .Actif = actif}))
    End Function

    Private Shared Function Demande(login As String, Optional id As Long = 0, Optional admin As Boolean = False) As UtilisateurRequest
        AssurerProfil(ProfilDeTest)
        Return New UtilisateurRequest With {
            .UtilisateurId = CInt(id), .Login = login, .Nom = "DURAND", .Prenom = "Anne", .ProfilId = ProfilDeTest,
            .Admin = admin, .Telephone = "0102030405", .Mail = "anne.durand@exemple.fr", .Rpps = "10009876543",
            .MotDePasseInitial = "Initial#2026"}
    End Function

    Private Shared Function Valeur(colonne As String, id As Long) As Object
        Return Scalaire("SELECT " & colonne & " FROM oasis.oa_utilisateur WHERE oa_utilisateur_id = @p0", id)
    End Function

    Private Shared Function EstAdmin(id As Long) As Boolean
        Return CBool(Valeur("oa_utilisateur_admin", id))
    End Function

    <TestMethod()> Public Sub UnAdministrateurCreeUnCompteAMotDePasseUnique()
        CreerUtilisateur("ut.admin", admin:=True)

        Dim reponse = Enregistrer("ut.admin", Demande("ut.nouveau"))

        Assert.AreEqual(HttpStatusCode.Accepted, reponse.StatusCode, CorpsDe(reponse))
        Dim id = LireJson(Of UtilisateurResponse)(reponse).UtilisateurId
        Assert.AreEqual("ut.nouveau", CStr(Valeur("oa_utilisateur_login", id)))
        Assert.AreEqual("DURAND", CStr(Valeur("oa_utilisateur_nom", id)))
        Assert.IsFalse(EstAdmin(id))
        Assert.IsTrue(CBool(Valeur("oa_utilisateur_password_is_unique_usage", id)))
        Assert.IsTrue(MotDePasse.Verifier("Initial#2026", EmpreinteUtilisateur(id)))
        Assert.AreEqual(HttpStatusCode.Accepted, SeConnecter("ut.nouveau", "Initial#2026").StatusCode)
    End Sub

    <TestMethod()> Public Sub UnNonAdministrateurNePeutPasSePromouvoir()
        Dim id = CreerUtilisateur("ut.simple")

        Dim reponse = Enregistrer("ut.simple", Demande("ut.simple", id, admin:=True))

        Assert.AreEqual(HttpStatusCode.Forbidden, reponse.StatusCode)
        Assert.IsFalse(EstAdmin(id))
        Assert.AreEqual("TEST", CStr(Valeur("oa_utilisateur_nom", id)))
    End Sub

    <TestMethod()> Public Sub UnNonAdministrateurNePeutNiCreerNiDesactiver()
        CreerUtilisateur("ut.simple")
        Dim idCible = CreerUtilisateur("ut.cible")

        Assert.AreEqual(HttpStatusCode.Forbidden, Enregistrer("ut.simple", Demande("ut.complice", admin:=True)).StatusCode)
        Assert.AreEqual(HttpStatusCode.Forbidden, ChangerEtat("ut.simple", idCible, False).StatusCode)

        Assert.AreEqual(0, CInt(Scalaire("SELECT COUNT(*) FROM oasis.oa_utilisateur WHERE oa_utilisateur_login = @p0", "ut.complice")))
        Assert.AreEqual("A", CStr(Valeur("oa_utilisateur_etat", idCible)).Trim())
    End Sub

    <TestMethod()> Public Sub UneModificationNeToucheNiAuMotDePasseNiALaCle()
        Dim idAdmin = CreerUtilisateur("ut.admin", admin:=True)
        Dim id = CreerUtilisateur("ut.cible")
        Dim empreinte = EmpreinteUtilisateur(id)
        Dim cle = ClePriveeUtilisateur(id)

        Dim reponse = Enregistrer("ut.admin", Demande("ut.cible", id, admin:=True))

        Assert.AreEqual(HttpStatusCode.Accepted, reponse.StatusCode, CorpsDe(reponse))
        Assert.AreEqual("DURAND", CStr(Valeur("oa_utilisateur_nom", id)))
        Assert.IsTrue(EstAdmin(id))
        Assert.AreEqual(empreinte, EmpreinteUtilisateur(id), "MotDePasseInitial est ignoré sur un compte existant")
        Assert.AreEqual(cle, ClePriveeUtilisateur(id))
        ' La promotion se lit dans la trace.
        Assert.AreEqual(1, CInt(Scalaire("SELECT COUNT(*) FROM oasis.oa_action WHERE utilisateur_id = @p0 AND action = @p1", idAdmin,
                                         "MODIFICATION : Modification du compte " & id & " (droits administrateur accordes)")))
    End Sub

    <TestMethod()> Public Sub UnIdentifiantDejaPrisEstSignale()
        CreerUtilisateur("ut.admin", admin:=True)
        CreerUtilisateur("ut.pris")

        Assert.AreEqual(HttpStatusCode.Conflict, Enregistrer("ut.admin", Demande("ut.pris")).StatusCode)
    End Sub

    <TestMethod()> Public Sub ProfilOuCompteInconnuEstRefuse()
        CreerUtilisateur("ut.admin", admin:=True)
        Dim sansProfil = Demande("ut.profil")
        sansProfil.ProfilId = "IT_ABSENT"

        Assert.AreEqual(HttpStatusCode.BadRequest, Enregistrer("ut.admin", sansProfil).StatusCode)
        Assert.AreEqual(HttpStatusCode.NotFound, Enregistrer("ut.admin", Demande("ut.fantome", 999999999)).StatusCode)
    End Sub

    <TestMethod()> Public Sub UnCompteDesactiveNeSeConnectePlusPuisRevient()
        CreerUtilisateur("ut.admin", admin:=True)
        Dim id = CreerUtilisateur("ut.cible")

        Assert.AreEqual(HttpStatusCode.Accepted, ChangerEtat("ut.admin", id, False).StatusCode)
        Assert.AreEqual(HttpStatusCode.Unauthorized, SeConnecter("ut.cible", MotDePasseParDefaut).StatusCode)
        Assert.AreEqual(HttpStatusCode.Conflict, ChangerEtat("ut.admin", id, False).StatusCode, "déjà inactif")

        Assert.AreEqual(HttpStatusCode.Accepted, ChangerEtat("ut.admin", id, True).StatusCode)
        Assert.AreEqual(HttpStatusCode.Accepted, SeConnecter("ut.cible", MotDePasseParDefaut).StatusCode)
    End Sub

End Class
