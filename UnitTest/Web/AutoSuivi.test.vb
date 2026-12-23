Imports Oasis_Web.Oasis_Web.Controllers

''' <summary>Lecture des mesures que le patient saisit dans l'auto-suivi du portail.</summary>
<TestClass()> Public Class TestAutoSuiviMesures

    <TestMethod()> Public Sub LaVirguleEtLePointSontDesSeparateursDecimaux()
        For Each saisie In {"37,5", "37.5", " 37,5 "}
            Dim valeur As Decimal
            Assert.IsTrue(MesurePatient.LireMesure(saisie, valeur), saisie)
            Assert.AreEqual(37.5D, valeur, saisie)
        Next
    End Sub

    <TestMethod()> Public Sub UneSaisieAmbigueEstRefusee()
        For Each saisie In {"1,234.5", "1.234,5", "12/8", "abc", "", Nothing}
            Dim valeur As Decimal
            Assert.IsFalse(MesurePatient.LireMesure(saisie, valeur), saisie)
        Next
    End Sub

End Class