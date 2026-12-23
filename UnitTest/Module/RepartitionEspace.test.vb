Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports Oasis_Common

<TestClass()> Public Class RepartitionEspaceTest

    Private Shared Function Rigide(debut As Integer, fin As Integer) As RepartitionEspace.Element
        Return New RepartitionEspace.Element(debut, fin, False)
    End Function

    Private Shared Function Souple(debut As Integer, fin As Integer) As RepartitionEspace.Element
        Return New RepartitionEspace.Element(debut, fin, True)
    End Function

    <TestMethod()> Public Sub MemeLongueur_RienNeBouge()
        Dim r As New RepartitionEspace({Rigide(10, 30), Souple(40, 90)}, 100, 100)
        For Each p In {0, 10, 30, 40, 65, 90, 100}
            Assert.AreEqual(p, r.Position(p))
        Next
        Assert.AreEqual(100, r.Longueur)
    End Sub

    <TestMethod()> Public Sub Reduction_SeuleLaGrilleRetrecit()
        ' bouton 0-20, grille 20-180, bouton 180-200, réduit de 40
        Dim r As New RepartitionEspace({Rigide(0, 20), Souple(20, 180), Rigide(180, 200)}, 200, 160)
        Assert.AreEqual(20, r.Position(20))
        Assert.AreEqual(140, r.Position(180))
        Assert.AreEqual(160, r.Position(200))
    End Sub

    <TestMethod()> Public Sub BoutonPoseSurUneGrille_GardeSaTaille()
        ' la case à cocher (110-130) est posée par-dessus le cadre (100-300)
        Dim r As New RepartitionEspace({Souple(100, 300), Rigide(110, 130)}, 300, 200)
        Assert.AreEqual(20, r.Position(130) - r.Position(110))
        Assert.AreEqual(200, r.Position(300))
    End Sub

    <TestMethod()> Public Sub Agrandissement_LesGrillesPrennentLaPlaceEnProportion()
        Dim r As New RepartitionEspace({Souple(0, 100), Souple(100, 400)}, 400, 800)
        Assert.AreEqual(200, r.Position(100))
        Assert.AreEqual(800, r.Position(400))
    End Sub

    <TestMethod()> Public Sub AjoutEnFin_CeQuiPrecedeNeBougePas()
        ' deux boutons d'en-tête (80-95 et 109-124) posés sur un cadre 0-1000
        Dim r As New RepartitionEspace({Souple(0, 1000), Rigide(80, 95), Rigide(109, 124)}, 1000, 1900, ajoutEnFin:=True)
        Assert.AreEqual(80, r.Position(80))
        Assert.AreEqual(109, r.Position(109))
        Assert.AreEqual(1900, r.Position(1000))
    End Sub

    <TestMethod()> Public Sub SansGrille_LesVidesAbsorbent()
        Dim r As New RepartitionEspace({Rigide(0, 40), Rigide(60, 100)}, 100, 120)
        Assert.AreEqual(40, r.Position(40))
        Assert.AreEqual(80, r.Position(60))
        Assert.AreEqual(120, r.Position(100))
    End Sub

    <TestMethod()> Public Sub PlaceInsuffisante_LaLongueurDepasseLaCible()
        ' 100 rigides et 100 souples réductibles à 35 : 135 au minimum
        Dim r As New RepartitionEspace({Rigide(0, 100), Souple(100, 200)}, 200, 50)
        Assert.AreEqual(135, r.Longueur)
    End Sub

    <TestMethod()> Public Sub Reduction_RespecteLeMinimumDUnCadre()
        ' cadre 0-100 dont le contenu demande 90 ; la grille voisine absorbe le reste
        Dim r As New RepartitionEspace({New RepartitionEspace.Element(0, 100, True, 90), Souple(100, 300)}, 300, 200)
        Assert.IsTrue(r.Position(100) >= 90)
        Assert.AreEqual(200, r.Longueur)
    End Sub

    <TestMethod()> Public Sub ElementHorsDuCadre_ResteOrdonne()
        Dim r As New RepartitionEspace({Souple(0, 100), Rigide(110, 130)}, 100, 80)
        Assert.IsTrue(r.Position(110) >= r.Position(100))
        Assert.AreEqual(20, r.Position(130) - r.Position(110))
    End Sub

    <TestMethod()> Public Sub AucunElement_NeLevePasDErreur()
        Assert.AreEqual(50, New RepartitionEspace(Nothing, 100, 50).Position(100))
    End Sub
End Class
