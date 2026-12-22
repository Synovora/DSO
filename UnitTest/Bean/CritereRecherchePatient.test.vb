Imports Oasis_Common

''' <summary>
''' Règles de déclenchement de la recherche de la liste des patients.
''' EstExploitable reprend la condition historique de ChargementPatient.
''' </summary>
<TestClass()> Public Class TestCritereRecherchePatient

    <TestMethod()> Public Sub SansCritereLaRechercheNEstPasLancee()
        Dim c As New CritereRecherchePatient
        Assert.IsFalse(c.EstExploitable())
        Assert.IsFalse(c.PeutLancerALaFrappe())
        Assert.IsFalse(c.SaisieTropCourte())
    End Sub

    <TestMethod()> Public Sub DeuxLettresNeSuffisentPas()
        Dim c As New CritereRecherchePatient With {.Nom = "DU"}
        Assert.IsFalse(c.EstExploitable())
        Assert.IsTrue(c.SaisieTropCourte())
        Assert.IsNull(c.NomFiltre)
    End Sub

    <TestMethod()> Public Sub TroisLettresDuNomOuDuPrenomSuffisent()
        Assert.IsTrue(New CritereRecherchePatient With {.Nom = "DUP"}.EstExploitable())
        Assert.IsTrue(New CritereRecherchePatient With {.Prenom = "MAR"}.PeutLancerALaFrappe())
        Assert.AreEqual("DUP", New CritereRecherchePatient With {.Nom = "DUP"}.NomFiltre)
    End Sub

    <TestMethod()> Public Sub TroisEspacesListentToutAuClicMaisPasALaFrappe()
        Dim c As New CritereRecherchePatient With {.Nom = "   "}
        Assert.IsTrue(c.EstExploitable())
        Assert.IsFalse(c.PeutLancerALaFrappe())
    End Sub

    <TestMethod()> Public Sub UneDateDeNaissanceOuUneUniteSuffit()
        Assert.IsTrue(New CritereRecherchePatient With {.DateNaissance = New Date(1954, 3, 12)}.PeutLancerALaFrappe())
        Assert.IsTrue(New CritereRecherchePatient With {.NombreUnitesFiltre = 1}.EstExploitable())
    End Sub

    <TestMethod()> Public Sub LaPopulationDonneLesIndicateursDeLaRequete()
        Dim oasis As New CritereRecherchePatient
        Assert.IsTrue(oasis.PatientOasis)
        Assert.IsFalse(oasis.Tous)
        Dim nonOasis As New CritereRecherchePatient With {.Population = CritereRecherchePatient.EnumPopulation.PatientsNonOasis}
        Assert.IsFalse(nonOasis.PatientOasis)
        Assert.IsFalse(nonOasis.Tous)
        Assert.IsTrue(New CritereRecherchePatient With {.Population = CritereRecherchePatient.EnumPopulation.Tous}.Tous)
    End Sub

    <TestMethod()> Public Sub LaCleIgnoreLaSaisieInferieureATroisCaracteres()
        Dim a As New CritereRecherchePatient With {.Nom = "DUPONT", .Prenom = "MA"}
        Dim b As New CritereRecherchePatient With {.Nom = "DUPONT", .Prenom = ""}
        Assert.AreEqual(a.Cle(), b.Cle())
        Dim c As New CritereRecherchePatient With {.Nom = "DUPONT", .Population = CritereRecherchePatient.EnumPopulation.Tous}
        Assert.AreNotEqual(a.Cle(), c.Cle())
    End Sub

    <TestMethod()> Public Sub LaCleNeDependPasDeLOrdreDesSites()
        Dim a As New CritereRecherchePatient With {.NombreUnitesFiltre = 1, .SiteIds = New List(Of Long) From {3, 1}}
        Dim b As New CritereRecherchePatient With {.NombreUnitesFiltre = 1, .SiteIds = New List(Of Long) From {1, 3}}
        Assert.AreEqual(a.Cle(), b.Cle())
    End Sub

    <TestMethod()> Public Sub LireDateAccepteLaSaisieAvecOuSansSeparateurs()
        Dim d As Date?
        Assert.IsTrue(CritereRecherchePatient.LireDate("12/03/1954", d))
        Assert.AreEqual(New Date(1954, 3, 12), d.Value)
        Assert.IsTrue(CritereRecherchePatient.LireDate("12031954", d))
        Assert.AreEqual(New Date(1954, 3, 12), d.Value)
    End Sub

    <TestMethod()> Public Sub LireDateVideNestPasUneErreur()
        Dim d As Date? = New Date(2000, 1, 1)
        Assert.IsTrue(CritereRecherchePatient.LireDate("__/__/____", d))
        Assert.IsFalse(d.HasValue)
        Assert.IsTrue(CritereRecherchePatient.LireDate(Nothing, d))
    End Sub

    <TestMethod()> Public Sub LireDateRefuseUneDateIncompleteOuImpossible()
        Dim d As Date?
        Assert.IsFalse(CritereRecherchePatient.LireDate("12/03/19__", d))
        Assert.IsFalse(CritereRecherchePatient.LireDate("31/02/1954", d))
        Assert.IsFalse(CritereRecherchePatient.LireDate("01/01/" & (Date.Today.Year + 1), d))
        Assert.IsFalse(d.HasValue)
    End Sub

    <TestMethod()> Public Sub LeNirEstGroupeParBlocs()
        Assert.AreEqual("2 54 03 69 123 456 78", CritereRecherchePatient.FormaterNir("254036912345678"))
        Assert.AreEqual("1 49 11 75 056 012", CritereRecherchePatient.FormaterNir("1491175056012"))
    End Sub

    <TestMethod()> Public Sub UnNirInattenduEstRenduTelQuel()
        Assert.AreEqual("", CritereRecherchePatient.FormaterNir(Nothing))
        Assert.AreEqual("12345", CritereRecherchePatient.FormaterNir("12345"))
        Assert.AreEqual("2A4036912345678", CritereRecherchePatient.FormaterNir("2A4036912345678"))
    End Sub

End Class

''' <summary>
''' Les compteurs de la liste des patients reprennent les requêtes des écrans
''' qu'ils annoncent : ils ne doivent pas compter autre chose que ce qu'on y voit.
''' </summary>
<TestClass()> Public Class TestCompteursListePatients

    <TestMethod()> Public Sub LeCompteurAValiderReprendLaRequeteDeLEcran()
        Dim sql = EpisodeDao.SqlNombreEnAttenteValidation()
        StringAssert.Contains(sql, EpisodeDao.SqlEpisodesEnAttenteValidation())
        StringAssert.Contains(sql, CGVDateDao.ClauseASigner)
        Assert.IsFalse(sql.Contains("ORDER BY"), "un ORDER BY est refusé dans une table dérivée")
    End Sub

    <TestMethod()> Public Sub LeCompteurDesTachesReprendLaConditionDeLEcran()
        Dim sql = TacheDao.SqlNombreTacheATraiter(New List(Of Fonction), New FiltreTache)
        StringAssert.StartsWith(sql, "SELECT COUNT(*) FROM [oasis].[oa_tache] T")
        StringAssert.Contains(sql, TacheDao.ClauseTacheATraiter)
    End Sub

    <TestMethod()> Public Sub SansFonctionLeCompteurDesTachesNeCompteRien()
        ' Même sécurité que la liste : pas de fonction, pas de tâche.
        StringAssert.Contains(TacheDao.SqlNombreTacheATraiter(New List(Of Fonction), New FiltreTache), "AND 0=1")
    End Sub

End Class
