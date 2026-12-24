Imports System.IO
Imports System.Net.Http
Imports System.Threading.Tasks
Imports Oasis_Common

''' <summary>
''' Ce que l'utilisateur lit quand une action échoue : jamais le texte d'une erreur
''' technique, toujours celui qu'Oasis a écrit pour lui.
''' </summary>
<TestClass()> Public Class TestExplicationErreur

    Private Shared Function Attraper(essai As System.Action) As Exception
        Try
            essai()
        Catch ex As Exception
            Return ex
        End Try
        Throw New AssertFailedException("Une exception était attendue.")
    End Function

    <TestMethod()> Public Sub TexteOasis_EstRenduTelQuel()
        Dim recu = ExplicationErreur.Expliquer(New Exception("Collision: Un épisode en cours existe déjà pour ce patient"))
        Assert.AreEqual("Collision: Un épisode en cours existe déjà pour ce patient", recu.Texte)
        Assert.IsFalse(recu.Technique)
    End Sub

    <TestMethod()> Public Sub TexteOasis_LeveParOasisCommon()
        ' FichiersRecus refuse l'extension avec un texte destiné à l'utilisateur
        Dim recu = ExplicationErreur.Expliquer(Attraper(Sub() FichiersRecus.EcrireDansCache("virus.exe", New Byte() {})))
        StringAssert.StartsWith(recu.Cause, "Type de fichier non autorisé")
        Assert.IsFalse(recu.Technique)
    End Sub

    <TestMethod()> Public Sub TexteOasis_SousUneEnveloppe()
        Dim origine As New ArgumentException("Patient inexistant !")
        Dim recu = ExplicationErreur.Expliquer(New Exception(origine.Message, origine))
        Assert.AreEqual("Patient inexistant !", recu.Cause)
    End Sub

    <TestMethod()> Public Sub ErreurDotNet_NEstPasMontree()
        Dim ex = Attraper(Sub()
                              Dim rien As String = Nothing
                              Dim n = rien.Length
                          End Sub)
        Dim recu = ExplicationErreur.Expliquer(ex)
        Assert.IsTrue(recu.Technique)
        Assert.IsFalse(recu.Texte.Contains(ex.Message))
    End Sub

    <TestMethod()> Public Sub ErreurDotNet_RecopieeParUnDao_NEstPasMontree()
        Dim origine = Attraper(Sub() Integer.Parse("abc"))
        Dim recu = ExplicationErreur.Expliquer(New Exception(origine.Message, origine))
        Assert.IsTrue(recu.Technique)
        Assert.IsFalse(recu.Texte.Contains(origine.Message))
    End Sub

    <TestMethod()> Public Sub InvalidOperation_DeDotNet_EstTechnique()
        ' Même type que des exceptions d'Oasis : seule l'origine les distingue
        Dim ex = Attraper(Sub() Enumerable.Empty(Of Integer)().First())
        Assert.IsTrue(ExplicationErreur.Expliquer(ex).Technique)
    End Sub

    <TestMethod()> Public Sub ServeurInjoignable()
        Dim recu = ExplicationErreur.Expliquer(New AggregateException(New HttpRequestException("An error occurred while sending the request.")))
        Assert.AreEqual("Le serveur Oasis ne répond pas.", recu.Cause)
    End Sub

    <TestMethod()> Public Sub DelaiDepasse_InviteAVerifierAvantDeRecommencer()
        For Each recu In {ExplicationErreur.Expliquer(New AggregateException(New TaskCanceledException())), ExplicationErreur.ExpliquerSql(-2)}
            StringAssert.Contains(recu.Cause, "trop de temps")
            StringAssert.Contains(recu.Conseil, "Vérifiez si votre dernière action a été prise en compte")
        Next
    End Sub

    <TestMethod()> Public Sub ReponseHttpEnAnglais_EstTraduite()
        For Each reponse In {"Internal Server Error", "Bad Gateway", "Not Found", "Forbidden", "Request Entity Too Large", "Bad Request"}
            Dim recu = ExplicationErreur.Expliquer(New Exception(reponse))
            Assert.IsTrue(recu.Technique, reponse)
            Assert.IsFalse(recu.Texte.Contains(reponse), reponse)
        Next
    End Sub

    <TestMethod()> Public Sub FichierOuvertAilleurs()
        Assert.AreEqual("Le fichier n'est pas accessible.", ExplicationErreur.Expliquer(New IOException("used by another process")).Cause)
        Assert.AreEqual("Le fichier est introuvable.", ExplicationErreur.Expliquer(New FileNotFoundException()).Cause)
    End Sub

    <TestMethod()> Public Sub SqlConnus_OntUneCauseDistincte()
        Dim generale = ExplicationErreur.ExpliquerSql(50000).Cause
        For Each numero In {-2, 53, 1205, 18456, 2627, 547, 515, 8152}
            Dim recu = ExplicationErreur.ExpliquerSql(numero)
            Assert.AreNotEqual(generale, recu.Cause, numero.ToString())
            Assert.IsTrue(recu.Technique)
        Next
    End Sub

    <TestMethod()> Public Sub Rien_DonneUneErreurInattendue()
        Assert.IsTrue(ExplicationErreur.Expliquer(Nothing).Technique)
        Assert.IsTrue(ExplicationErreur.Expliquer(New Exception("")).Technique)
    End Sub

End Class
