Imports Oasis_Common

''' <summary>
''' Lecture d'une ligne par AldDao.BuildBean. Généré à partir du code : la liste des
''' colonnes et les valeurs de repli sont celles de la source, pas une reprise à la main.
''' </summary>
<TestClass()> Public Class TestAldDaoLecture

    Private Shared ReadOnly Colonnes As String() = {
        "oa_ald_id", "oa_ald_code", "oa_ald_description"}

    <TestMethod()> Public Sub UneLigneCompleteEstLueChampParChamp()
        Dim b = AldDao.BuildBean(LigneDeTest.Ligne(Colonnes, New Dictionary(Of String, Object) From {
            {"oa_ald_id", 101},
            {"oa_ald_code", "valeur_2"},
            {"oa_ald_description", "valeur_3"}}))

        Assert.AreEqual(101, b.AldId)
        Assert.AreEqual("valeur_2", b.AldCode)
        Assert.AreEqual("valeur_3", b.AldDescription)
    End Sub

    <TestMethod()> Public Sub UneLigneVideDonneLesValeursParDefaut()
        Dim b = AldDao.BuildBean(LigneDeTest.Ligne(Colonnes, New Dictionary(Of String, Object) From {
            {"oa_ald_id", 101}}))

        Assert.AreEqual("", b.AldCode)
        Assert.AreEqual("", b.AldDescription)
    End Sub

    <TestMethod()> <ExpectedException(GetType(InvalidCastException))>
    Public Sub UneLigneSansAldIdEstUneErreur()
        ' oa_ald_id n'a pas de valeur de repli : une ligne sans cette colonne est une erreur, pas un bean à zéro.
        Dim valeurs = New Dictionary(Of String, Object) From {
            {"oa_ald_id", 101}}
        valeurs.Remove("oa_ald_id")
        AldDao.BuildBean(LigneDeTest.Ligne(Colonnes, valeurs))
    End Sub

End Class

''' <summary>
''' AldDao.ContientALDEnCours doit reprendre la règle de la requête de IsPatientALD,
''' puisque LireALD la remplace sur la liste des patients.
''' </summary>
<TestClass()> Public Class TestAldDaoAldEnCours

    Private Shared ReadOnly Maintenant As New Date(2026, 6, 15, 10, 30, 0)

    Private Shared Function Lignes(ParamArray datesFin As Object()) As DataTable
        Dim table As New DataTable()
        table.Columns.Add("oa_antecedent_ald_date_fin", GetType(Object))
        For Each dateFin In datesFin
            table.Rows.Add(dateFin)
        Next
        Return table
    End Function

    <TestMethod()> Public Sub SansLigneIlNyAPasDAld()
        Assert.IsFalse(AldDao.ContientALDEnCours(Lignes(), Maintenant))
    End Sub

    <TestMethod()> Public Sub UneAldSansFinEstEnCours()
        Assert.IsTrue(AldDao.ContientALDEnCours(Lignes(New Date(2999, 12, 31)), Maintenant))
    End Sub

    <TestMethod()> Public Sub UneAldFinieIlYATrenteJoursEstEncoreEnCours()
        Assert.IsTrue(AldDao.ContientALDEnCours(Lignes(New Date(2026, 5, 16)), Maintenant))
    End Sub

    <TestMethod()> Public Sub UneAldFinieIlYATrenteEtUnJoursNEstPlusEnCours()
        Assert.IsFalse(AldDao.ContientALDEnCours(Lignes(New Date(2026, 5, 15)), Maintenant))
    End Sub

    <TestMethod()> Public Sub UneDateDeFinAbsenteEstIgnoree()
        Assert.IsFalse(AldDao.ContientALDEnCours(Lignes(DBNull.Value), Maintenant))
        Assert.IsTrue(AldDao.ContientALDEnCours(Lignes(DBNull.Value, New Date(2027, 1, 1)), Maintenant))
    End Sub

End Class
