Imports Oasis_Common

Namespace Controllers
    Public Class SignController
        Inherits Controller

        <AllowAnonymous>
        Function Check(id As String) As ActionResult
            Dim ordonnanceDao As New OrdonnanceDao
            Dim patientDao As New PatientDao
            Dim utilisateurDao As New UserDao
            Dim ordonnanceDetailDao As New OrdonnanceDetailDao

            Try
                ' Entrée anonyme : Base64Url lève FormatException, le Catch global
                ' rend alors la page « ordonnance inactive » plutôt qu'une erreur serveur.
                Dim signatue As Byte() = Base64Url.DecoderEnOctets(id)
                Dim sigHex As String = "0x" & LCase(BitConverter.ToString(signatue).Replace("-", String.Empty))
                Dim ordonnance = ordonnanceDao.GetOrdonnaceBySignature(sigHex)

                If ordonnance.Inactif = True Then
                    Return View("~/Views/Sign/Inactif.vbhtml")
                End If

                ' Vérification cryptographique : on retrouve l'adresse du signataire à
                ' partir de la charge signée, et ce doit être une clé que le serveur a
                ' enregistrée pour ce prescripteur. Rien de ce que porte la ligne ne
                ' fait foi par lui-même : un poste peut l'écrire.
                Dim resultat = VerificationSignature.Verifier(ordonnance, AddressOf utilisateurDao.AdressesSignature)
                If resultat = VerificationSignature.ResultatVerification.Invalide Then
                    Return View("~/Views/Sign/Invalide.vbhtml")
                End If
                ViewBag.SignatureVerifiee = (resultat = VerificationSignature.ResultatVerification.Valide)

                ' On affiche le contenu tel qu'il a été signé, pas la ligne vivante,
                ' qui a pu être modifiée depuis la signature.
                Dim ordonnanceSignee = VerificationSignature.OrdonnanceSignee(ordonnance)
                Dim ordonnanceAffichee = If(ordonnanceSignee IsNot Nothing, ordonnanceSignee.Ordonnance, ordonnance)
                ViewBag.Ordonnance = ordonnanceAffichee

                Dim ordonnanceDetails As List(Of OrdonnanceDetail)
                If ordonnanceSignee IsNot Nothing Then
                    ordonnanceDetails = ordonnanceSignee.Details
                Else
                    ordonnanceDetails = ordonnanceDetailDao.GetOrdonnanceLigneByOrdonnanceId(ordonnance.Id)
                End If
                ' La vue ne montre que ces lignes. Elle prenait le nom du médicament dans
                ' oa_traitement, modifiable après coup : la page pouvait annoncer comme
                ' vérifié un médicament qui n'avait pas été signé.
                ViewBag.OrdonnanceDetail = ordonnanceDetails

                Dim patient = patientDao.GetPatient(ordonnanceAffichee.PatientId)
                If patient Is Nothing Then
                    Return View("~/Views/Sign/Inactif.vbhtml")
                End If
                ' DTO : la vue n'a besoin que de l'identité, et surtout pas du NIR ni
                ' de l'objet Utilisateur complet, qui porte l'empreinte du mot de passe
                ' et la clé privée de signature.
                ViewBag.Patient = New With {
                    .PatientNom = patient.PatientNom,
                    .PatientPrenom = patient.PatientPrenom,
                    .AnneeNaissance = patient.PatientDateNaissance.Year
                }

                Dim user = utilisateurDao.GetUserById(ordonnanceAffichee.UserValidation)
                If user Is Nothing Then
                    Return View("~/Views/Sign/Inactif.vbhtml")
                End If
                ViewBag.User = New With {
                    .UtilisateurNom = user.UtilisateurNom,
                    .UtilisateurPrenom = user.UtilisateurPrenom
                }
            Catch
                Return View("~/Views/Sign/Inactif.vbhtml")
            End Try

            Return View()
        End Function
    End Class
End Namespace
