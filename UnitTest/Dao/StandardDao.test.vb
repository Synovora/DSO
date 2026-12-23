Imports System.Data.SqlClient
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports Oasis_Common

<TestClass()> Public Class StandardDaoTest

    Private Const Chaine As String = "Data Source=serveur;Initial Catalog=oasis;persist security info=True;user id=u;password=p;encrypt=true;trustServerCertificate=false;MultipleActiveResultSets=True"

    <TestMethod()> Public Sub AvecConnexionsPretes_FixeUnMinimumEtGardeLeReste()
        Dim r As New SqlConnectionStringBuilder(StandardDao.AvecConnexionsPretes(Chaine))
        Assert.AreEqual(10, r.MinPoolSize)
        Assert.AreEqual("serveur", r.DataSource)
        Assert.AreEqual("oasis", r.InitialCatalog)
        Assert.AreEqual("u", r.UserID)
        Assert.AreEqual("p", r.Password)
        Assert.IsTrue(r.Encrypt)
        Assert.IsFalse(r.TrustServerCertificate)
        Assert.IsTrue(r.MultipleActiveResultSets)
    End Sub

    <TestMethod()> Public Sub AvecConnexionsPretes_RespecteLeChoixDuServeur()
        For Each choix In {";Min Pool Size=3", ";Pooling=false"}
            Assert.AreEqual(Chaine & choix, StandardDao.AvecConnexionsPretes(Chaine & choix))
        Next
    End Sub

    <TestMethod()> Public Sub AvecConnexionsPretes_NeDepassePasLeMaximum()
        Dim r As New SqlConnectionStringBuilder(StandardDao.AvecConnexionsPretes(Chaine & ";Max Pool Size=4"))
        Assert.AreEqual(4, r.MinPoolSize)
    End Sub

End Class
