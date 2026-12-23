''' <summary>
''' Création ou modification d'un compte de la structure, adressée à /api/utilisateur.
'''
''' Le poste écrivait la fiche directement en base. Comme tout poste reçoit une
''' connexion à la base, n'importe quel utilisateur pouvait se déclarer
''' administrateur. L'écriture appartient désormais au serveur, qui ne l'accepte que
''' d'un administrateur, et la base la refuse au compte des postes.
'''
''' Ne porte que les champs que la fiche a le droit de changer : ni empreinte, ni
''' clé, ni compteur d'échecs.
''' </summary>
Public Class UtilisateurRequest

    ''' <summary>Compte à modifier, 0 pour une création.</summary>
    Property UtilisateurId As Integer
    Property Login As String
    Property Nom As String
    Property Prenom As String
    Property ProfilId As String
    Property Admin As Boolean
    Property SiegeId As Integer
    Property UniteSanitaireId As Integer
    Property SiteId As Integer
    Property Telephone As String
    Property Fax As String
    Property Mail As String
    Property Rpps As String

    ''' <summary>
    ''' Mot de passe initial, en clair, lu à la création seulement. Il est à usage
    ''' unique. Sur un compte existant, passer par /api/motdepasse.
    ''' </summary>
    Property MotDePasseInitial As String

    ''' <summary>Demande correspondant à une fiche saisie, sans mot de passe.</summary>
    Public Shared Function DepuisFiche(utilisateur As Utilisateur) As UtilisateurRequest
        Return New UtilisateurRequest With {
            .UtilisateurId = utilisateur.UtilisateurId,
            .Login = utilisateur.UtilisateurLogin,
            .Nom = utilisateur.UtilisateurNom,
            .Prenom = utilisateur.UtilisateurPrenom,
            .ProfilId = utilisateur.UtilisateurProfilId,
            .Admin = utilisateur.UtilisateurAdmin,
            .SiegeId = utilisateur.UtilisateurSiegeId,
            .UniteSanitaireId = utilisateur.UtilisateurUniteSanitaireId,
            .SiteId = utilisateur.UtilisateurSiteId,
            .Telephone = utilisateur.UtilisateurTelephone,
            .Fax = utilisateur.UtilisateurFax,
            .Mail = utilisateur.UtilisateurMail,
            .Rpps = utilisateur.UtilisateurRPPS
        }
    End Function

    ''' <summary>Fiche prête à enregistrer. Un champ absent devient une chaîne vide.</summary>
    Public Function VersFiche() As Utilisateur
        Return New Utilisateur With {
            .UtilisateurId = UtilisateurId,
            .UtilisateurLogin = If(Login, "").Trim(),
            .UtilisateurNom = If(Nom, "").Trim(),
            .UtilisateurPrenom = If(Prenom, "").Trim(),
            .UtilisateurProfilId = If(ProfilId, "").Trim(),
            .UtilisateurAdmin = Admin,
            .UtilisateurSiegeId = SiegeId,
            .UtilisateurUniteSanitaireId = UniteSanitaireId,
            .UtilisateurSiteId = SiteId,
            .UtilisateurTelephone = If(Telephone, "").Trim(),
            .UtilisateurFax = If(Fax, "").Trim(),
            .UtilisateurMail = If(Mail, "").Trim(),
            .UtilisateurRPPS = If(Rpps, "").Trim()
        }
    End Function

End Class

''' <summary>Compte enregistré par /api/utilisateur.</summary>
Public Class UtilisateurResponse
    Property UtilisateurId As Integer
End Class

''' <summary>Activation ou désactivation d'un compte, adressée à /api/utilisateur/etat.</summary>
Public Class EtatUtilisateurRequest
    Property UtilisateurId As Integer
    Property Actif As Boolean
End Class
