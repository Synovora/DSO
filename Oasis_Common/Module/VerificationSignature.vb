Imports Nethereum.Signer
Imports Nethereum.Util

''' <summary>
''' Vérification cryptographique des signatures d'ordonnance.
'''
''' La page publique /Sign/Check se contentait jusqu'ici de retrouver une ligne
''' dont la colonne signature valait la valeur passée dans l'URL, puis d'afficher
''' le contenu vivant de cette ligne. Elle ne prouvait donc rien : toute ligne
''' portant cette valeur s'affichait comme authentique, quel que soit son contenu
''' et quel qu'en soit l'auteur.
'''
''' On récupère désormais l'adresse publique à partir de la signature et de la
''' charge signée. Elle doit être celle d'une clé que le serveur a enregistrée pour
''' le prescripteur nommé dans la charge. La comparer à la seule adresse portée par
''' la ligne ne prouvait rien : le poste écrit cette ligne, il suffisait de signer
''' avec une clé fabriquée et d'inscrire son adresse à côté.
''' </summary>
Public Module VerificationSignature

    Public Enum ResultatVerification
        ''' <summary>Signature valide : la charge est signée par une clé enregistrée du prescripteur.</summary>
        Valide
        ''' <summary>Signature invalide : la charge ou le signataire ne correspond pas.</summary>
        Invalide
        ''' <summary>
        ''' Ordonnance signée avant la conservation de la charge : rien à vérifier.
        ''' Elle ne doit pas être présentée comme authentifiée.
        ''' </summary>
        NonVerifiable
    End Enum

    ''' <summary>
    ''' Vérifie la signature d'une ordonnance à partir de la charge conservée lors de
    ''' la validation.
    ''' </summary>
    ''' <param name="adressesEnregistrees">
    ''' Donne, pour un id d'utilisateur, les adresses de ses clés actuelle et
    ''' retirées : UserDao.AdressesSignature. Une erreur de lecture remonte à
    ''' l'appelant, elle ne dit rien de la signature.
    ''' </param>
    Public Function Verifier(ordonnance As Ordonnance,
                             adressesEnregistrees As Func(Of Long, IEnumerable(Of String))) As ResultatVerification
        If ordonnance Is Nothing Then Return ResultatVerification.Invalide

        If ordonnance.SignaturePayload Is Nothing OrElse ordonnance.SignaturePayload.Length = 0 OrElse
           String.IsNullOrWhiteSpace(ordonnance.Signature) Then
            Return ResultatVerification.NonVerifiable
        End If

        ' Une charge qui n'est pas une ordonnance (un sous-épisode, signé avec la même
        ' clé) ou qui en est une autre ne prouve rien sur cette ligne.
        Dim signee = LireCharge(ordonnance.SignaturePayload)
        If signee Is Nothing OrElse signee.Ordonnance.Id <> ordonnance.Id Then
            Return ResultatVerification.Invalide
        End If

        Dim adresseRecuperee As String
        Try
            Dim signer As New MessageSigner()
            adresseRecuperee = signer.EcRecover(signer.Hash(ordonnance.SignaturePayload), ordonnance.Signature)
        Catch ex As Exception
            ' Signature illisible : invalide, jamais « valide par défaut ».
            Return ResultatVerification.Invalide
        End Try

        If Not String.IsNullOrWhiteSpace(ordonnance.SignatureAdresse) AndAlso
           Not MemeAdresse(adresseRecuperee, ordonnance.SignatureAdresse) Then
            Return ResultatVerification.Invalide
        End If

        For Each adresse In adressesEnregistrees(signee.Ordonnance.UserValidation)
            If MemeAdresse(adresseRecuperee, adresse) Then Return ResultatVerification.Valide
        Next
        Return ResultatVerification.Invalide
    End Function

    Private Function MemeAdresse(a As String, b As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(a) AndAlso Not String.IsNullOrWhiteSpace(b) AndAlso
               AddressUtil.Current.AreAddressesTheSame(a, b)
    End Function

    ''' <summary>
    ''' Vrai si l'utilisateur peut faire signer cette charge par le serveur.
    '''
    ''' Une ordonnance ne se signe que par un profil médical et en son propre nom.
    ''' Le contrôle n'existait que sur l'écran du poste : tout compte pouvait appeler
    ''' /api/signature. Il lit la charge avec LireCharge, comme Verifier : ce qui ne
    ''' passe pas ici pour une ordonnance ne passera pas non plus pour une
    ''' ordonnance à la vérification. Les autres documents ne sont pas concernés.
    ''' </summary>
    Public Function PeutSigner(utilisateur As Utilisateur, charge As Byte()) As Boolean
        If utilisateur Is Nothing Then Return False
        Dim demandee = LireCharge(charge)
        If demandee Is Nothing Then Return True
        Return utilisateur.TypeProfil = ProfilDao.EnumProfilType.MEDICAL.ToString AndAlso
               demandee.Ordonnance.UserValidation = utilisateur.UtilisateurId
    End Function

    ''' <summary>
    ''' Reconstruit l'ordonnance telle qu'elle a été signée. C'est ce contenu qui
    ''' doit être affiché au vérificateur, et non la ligne vivante en base, qui a
    ''' pu être modifiée depuis.
    ''' </summary>
    Public Function OrdonnanceSignee(ordonnance As Ordonnance) As OrdonnanceFull
        If ordonnance Is Nothing Then Return Nothing
        Return LireCharge(ordonnance.SignaturePayload)
    End Function

    ''' <summary>
    ''' Ordonnance contenue dans une charge, ou Nothing si la charge n'en est pas
    ''' exactement une. Resérialiser doit redonner les mêmes octets : sans cela, des
    ''' octets quelconques, ou ajoutés en fin de charge, passeraient pour une ordonnance.
    ''' </summary>
    Private Function LireCharge(charge As Byte()) As OrdonnanceFull
        If charge Is Nothing Then Return Nothing
        Try
            Dim lue = OrdonnanceFull.Deserialize(charge)
            Return If(lue.Serialize().SequenceEqual(charge), lue, Nothing)
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

End Module
