Imports System.Globalization
Imports System.Threading
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports Oasis_Common

<TestClass()> Public Class SaisieDecimaleTest

    Private Shared Sub Verifier(texte As String, attendu As Decimal?)
        Dim cultureAvant = Thread.CurrentThread.CurrentCulture
        Try
            For Each culture In {"fr-FR", "en-US"}
                Thread.CurrentThread.CurrentCulture = New CultureInfo(culture)
                Dim lu As Decimal? = 99D
                Assert.IsTrue(TryLireDecimal(texte, lu), culture & " : " & texte)
                Assert.AreEqual(attendu.HasValue, lu.HasValue, culture & " : " & texte)
                If attendu.HasValue Then Assert.AreEqual(attendu.Value, lu.Value, culture & " : " & texte)
            Next
        Finally
            Thread.CurrentThread.CurrentCulture = cultureAvant
        End Try
    End Sub

    <TestMethod()> Public Sub VirguleEtPointDonnentLaMemeValeur()
        Verifier("36,5", 36.5D)
        Verifier("36.5", 36.5D)
        Verifier("0,125", 0.125D)
    End Sub

    <TestMethod()> Public Sub EntiersEtEspacesSontAcceptes()
        Verifier("72", 72D)
        Verifier(" 72,5 ", 72.5D)
        Verifier("1 200", 1200D)
        Verifier("1" & ChrW(&HA0) & "200,5", 1200.5D)
        Verifier("0", 0D)
    End Sub

    <TestMethod()> Public Sub SaisieVideDonneAucuneValeur()
        Verifier("", Nothing)
        Verifier("  ", Nothing)
        Verifier(Nothing, Nothing)
    End Sub

    <TestMethod()> Public Sub TexteQuiNEstPasUnNombreEstRefuse()
        For Each texte In {"abc", "120/80", "36,5,2", "1.200,5", "36,5kg", ","}
            Dim lu As Decimal? = 99D
            Assert.IsFalse(TryLireDecimal(texte, lu), texte)
            Assert.IsFalse(lu.HasValue, texte)
        Next
    End Sub

End Class
