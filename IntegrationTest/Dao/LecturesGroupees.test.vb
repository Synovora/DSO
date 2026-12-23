Imports System.Reflection
Imports Oasis_Common

''' <summary>
''' Lectures et écritures groupées des DAO : une requête pour plusieurs lignes, là où
''' les écrans en faisaient une par ligne. Chacune doit donner ce que donne l'appel
''' unitaire qu'elle remplace, sous oasis_client comme sur un poste.
''' </summary>
<TestClass()> Public Class LecturesGroupeesTest
    Inherits TestIntegration

    Private Const IdAbsent As Long = 987654321

    ''' <summary>Propriétés simples d'un bean, pour comparer deux lectures.</summary>
    Private Shared Function Decrire(bean As Object) As String
        Return String.Join(vbLf, bean.GetType().GetProperties(BindingFlags.Public Or BindingFlags.Instance).
            Where(Function(p) p.CanRead AndAlso p.GetIndexParameters().Length = 0 AndAlso
                (p.PropertyType.IsValueType OrElse p.PropertyType Is GetType(String))).
            OrderBy(Function(p) p.Name).
            Select(Function(p) p.Name & "=" & Convert.ToString(p.GetValue(bean))))
    End Function

    Private Shared Function Lignes(sql As String, ParamArray valeurs() As Object) As Integer
        Return CInt(Scalaire(sql, valeurs))
    End Function

    ' --- Lectures par identifiants ---------------------------------------------------

    <TestMethod()> Public Sub Utilisateurs_CommeUnParUn_SansLInconnu()
        Dim a = CreerUtilisateur(avecCle:=False), b = CreerUtilisateur(avecCle:=False)
        Dim dao As New UserDao

        Dim lus = dao.GetUsersByIds({a, b, a, IdAbsent})

        CollectionAssert.AreEquivalent({a, b}, lus.Keys)
        For Each id In {a, b}
            Assert.AreEqual(Decrire(dao.GetUserById(CInt(id))), Decrire(lus(id)))
        Next
        Assert.AreEqual(0, dao.GetUsersByIds(New Long() {}).Count)
    End Sub

    <TestMethod()> Public Sub Intervenants_CommeUnParUn_SansLInconnu()
        Dim a = CreerRorParcours("ALPHA"), b = CreerRorParcours("BETA", email:="b@exemple.fr")
        Dim dao As New RorDao

        Dim lus = dao.GetRorsByIds({a, b, b, IdAbsent})

        CollectionAssert.AreEquivalent({a, b}, lus.Keys)
        For Each id In {a, b}
            Assert.AreEqual(Decrire(dao.GetRorById(CInt(id))), Decrire(lus(id)))
        Next
    End Sub

    <TestMethod()> Public Sub Drc_CommeUnParUn_InactivesComprises()
        Dim a = CreerDrc("Drc A"), b = CreerDrc("Drc B")
        InvaliderDrc(b)
        Dim dao As New DrcDao

        Dim lues = dao.GetDrcsByIds({a, b, IdAbsent})

        CollectionAssert.AreEquivalent({a, b}, lues.Keys)
        For Each id In {a, b}
            Assert.AreEqual(Decrire(dao.GetDrcById(id)), Decrire(lues(id)))
        Next
    End Sub

    <TestMethod()> Public Sub Traitements_CommeUnParUn_SansLInconnu()
        Dim idUtilisateur = CreerUtilisateur(avecCle:=False)
        Dim idPatient = CreerPatient()
        Dim a = CreerTraitement(idPatient, idUtilisateur, 1), b = CreerTraitement(idPatient, idUtilisateur, 2)
        Dim dao As New TraitementDao

        Dim lus = dao.GetTraitementsById({a, b, IdAbsent})

        CollectionAssert.AreEquivalent({a, b}, lus.Keys)
        For Each id In {a, b}
            Assert.AreEqual(Decrire(dao.GetTraitementById(CInt(id))), Decrire(lus(id)))
        Next
    End Sub

    <TestMethod()> Public Sub Parametres_DansLOrdreDemande_EchoueSurLInconnu()
        Dim a = CreerParametreDeMesure("Poids", "kg"), b = CreerParametreDeMesure("Taille", "cm")
        Dim dao As New ParametreDao

        Dim lus = dao.GetParametresById(New List(Of Long) From {b, a})

        CollectionAssert.AreEqual({b, a}, lus.Select(Function(p) p.Id).ToArray())
        Assert.AreEqual(Decrire(dao.GetParametreById(CInt(b))), Decrire(lus(0)))
        Assert.ThrowsException(Of ArgumentException)(Sub() dao.GetParametresById(New List(Of Long) From {a, IdAbsent}))
    End Sub

    ' --- Associations ----------------------------------------------------------------

    <TestMethod()> Public Sub ParametresDesDrc_GroupeParGroupeSansDoublon()
        Dim drc1 = CreerDrc("Groupe 1"), drc2 = CreerDrc("Groupe 2"), drcVide = CreerDrc("Groupe vide")
        Dim a = CreerParametreDeMesure("A"), b = CreerParametreDeMesure("B"), c = CreerParametreDeMesure("C")
        AssocierParametreDrcEpisode(drc1, b)
        AssocierParametreDrcEpisode(drc1, a)
        AssocierParametreDrcEpisode(drc2, a)
        AssocierParametreDrcEpisode(drc2, c)
        Dim dao As New ParametreDrcDao

        Dim lus = dao.GetParametreIdsByDrcIds(New List(Of Long) From {drc2, drcVide, drc1})

        Dim attendus = {drc2, drcVide, drc1}.SelectMany(
            Function(id) dao.GetParametresByDrcId(id).Rows.Cast(Of DataRow)().Select(Function(r) CLng(r("parametre_id")))).Distinct().ToArray()
        CollectionAssert.AreEquivalent(attendus, lus)
        Assert.IsTrue(lus.IndexOf(c) < lus.IndexOf(b), "les groupes gardent l'ordre demandé")
        CollectionAssert.AreEquivalent({a, b}, dao.GetParametreIdsByDrc(drc1).ToArray())
        Assert.AreEqual(0, dao.GetParametreIdsByDrc(drcVide).Count)
    End Sub

    <TestMethod()> Public Sub ActesDesProtocoles_SansDoublon()
        Dim p1 = CreerDrc("Protocole 1"), p2 = CreerDrc("Protocole 2")
        Dim acteA = CreerDrc("Acte A"), acteB = CreerDrc("Acte B")
        AssocierActeProtocoleEpisode(p1, acteA)
        AssocierActeProtocoleEpisode(p2, acteB)
        AssocierActeProtocoleEpisode(p2, acteA)

        Dim lus = New DrcActeParamedicalAssoDao().GetActeParamedicalIdsByProtocoles(New List(Of Long) From {p1, p2})

        CollectionAssert.AreEqual({acteA, acteB}, lus)
    End Sub

    <TestMethod()> Public Sub AutoSuivi_SeulementLesParametresDuPatient()
        Dim idPatient = CreerPatient(), autre = CreerPatient("AUTRE")
        Dim a = CreerParametreDeMesure("A"), b = CreerParametreDeMesure("B")
        Dim dao As New AutoSuiviDao
        dao.CreateAutoSuivi(New AutoSuivi With {.PatientId = idPatient, .ParametreId = a})
        dao.CreateAutoSuivi(New AutoSuivi With {.PatientId = autre, .ParametreId = b})

        CollectionAssert.AreEquivalent({a}, dao.GetParametreIdsByPatient(idPatient).ToArray())
    End Sub

    ' --- Écritures groupées ----------------------------------------------------------

    <TestMethod()> Public Sub ActesDeLEpisode_CreesUneFois()
        Dim idPatient = CreerPatient()
        Dim idEpisode = CreerEpisode(idPatient, CreerUtilisateur(avecCle:=False))
        Dim a = CreerDrc("Acte A"), b = CreerDrc("Acte B")
        CreerActeParamedicalEpisode(idEpisode, idPatient, a)
        Dim dao As New EpisodeActeParamedicalDao

        dao.CreateActesDeLEpisode(idEpisode, idPatient, New List(Of Long) From {a, b})

        Assert.AreEqual(2, Lignes("SELECT COUNT(*) FROM oasis.oa_episode_acte_paramedical WHERE episode_id = @p0", idEpisode))
        Dim colonnes = "SELECT CONCAT(patient_id, '|', observation, '|', type_observation, '|', user_id, '|', inactif)" &
            " FROM oasis.oa_episode_acte_paramedical WHERE episode_id = @p0 AND drc_id = @p1"
        Assert.AreEqual(CStr(Scalaire(colonnes, idEpisode, a)), CStr(Scalaire(colonnes, idEpisode, b)), "même ligne que l'appel unitaire")
    End Sub

    <TestMethod()> Public Sub ParametresDeLEpisode_CreesPuisCollision()
        Dim idPatient = CreerPatient()
        Dim idEpisode = CreerEpisode(idPatient, CreerUtilisateur(avecCle:=False))
        Dim parametres = New ParametreDao().GetParametresById(New List(Of Long) From {
            CreerParametreDeMesure("Poids", "kg", ordre:=2), CreerParametreDeMesure("Taille", "cm", ordre:=1)})
        Dim dao As New EpisodeParametreDao

        dao.CreateParametresDeLEpisode(idEpisode, idPatient, parametres, Nothing)

        Dim table = dao.getAllParametreEpisodeByEpisodeId(idEpisode)
        CollectionAssert.AreEqual({"Taille", "Poids"}, table.Rows.Cast(Of DataRow)().Select(Function(r) CStr(r("description"))).ToArray())
        Assert.IsTrue(table.Rows.Cast(Of DataRow)().All(Function(r) IsDBNull(r("valeur"))))
        Dim erreur = Assert.ThrowsException(Of Exception)(Sub() dao.CreateParametresDeLEpisode(idEpisode, idPatient, parametres, Nothing))
        StringAssert.Contains(erreur.Message, "Collision")
        Assert.AreEqual(2, dao.getAllParametreEpisodeByEpisodeId(idEpisode).Rows.Count)
    End Sub

    <TestMethod()> Public Sub ValeurModifieeEtRelue_GardeLesDecimales()
        Dim idPatient = CreerPatient()
        Dim idEpisode = CreerEpisode(idPatient, CreerUtilisateur(avecCle:=False))
        Dim idLigne = CreerParametreEpisode(idEpisode, idPatient, CreerParametreDeMesure("Temperature", "C"), 37D)
        Dim dao As New EpisodeParametreDao
        Dim saisie As Decimal? = Nothing
        Assert.IsTrue(TryLireDecimal("36,5", saisie))

        Dim relue = dao.ModifierValeurEtRelire(idLigne, saisie, idEpisode)

        Assert.AreEqual(1, relue.Rows.Count)
        Assert.AreEqual(36.5D, CDec(relue.Rows(0)("valeur")))
        Assert.IsTrue(IsDBNull(dao.ModifierValeurEtRelire(idLigne, Nothing, idEpisode).Rows(0)("valeur")))
    End Sub

    <TestMethod()> Public Sub ChainesDeLEpisode_ToutesRattacheesOuAucune()
        Dim idUtilisateur = CreerUtilisateur(avecCle:=False)
        Dim idPatient = CreerPatient()
        Dim idEpisode = CreerEpisode(idPatient, idUtilisateur)
        Dim chaines As New List(Of Long)
        For i = 1 To 3
            chaines.Add(CreerAntecedentSurDrc(idPatient, CreerDrc("Chaine " & i), idUtilisateur))
        Next
        Dim dao As New ChaineEpisodeDao

        dao.AddRelations(idEpisode, chaines)

        Assert.AreEqual(3, Lignes("SELECT COUNT(DISTINCT chaine_id) FROM oasis.oa_relation_chaine_episode WHERE episode_id = @p0", idEpisode))
        Assert.ThrowsException(Of Exception)(Sub() dao.AddRelations(idEpisode, New List(Of Long) From {chaines(0), IdAbsent}))
        Assert.AreEqual(3, Lignes("SELECT COUNT(*) FROM oasis.oa_relation_chaine_episode WHERE episode_id = @p0", idEpisode), "toutes ou aucune")
    End Sub

    <TestMethod()> Public Sub LignesDOrdonnance_PlusDUnEnvoi_DansLOrdre()
        Dim idOrdonnance = CreerOrdonnance(CreerPatient(), CreerUtilisateur(avecCle:=False), nbLignes:=0)
        Dim dao As New OrdonnanceDetailDao
        'Deux envois : 70 lignes au plus par envoi
        Dim lignesACreer = Enumerable.Range(1, 75).Select(Function(rang) LigneDeTraitement(idOrdonnance, rang)).ToList()

        dao.CreationOrdonnanceDetails(lignesACreer)

        Assert.AreEqual(75, Lignes("SELECT COUNT(*) FROM oasis.oa_patient_ordonnance_detail WHERE oa_ordonnance_id = @p0", idOrdonnance))
    End Sub

    <TestMethod()> Public Sub DerniersRendezVous_CommeUnParcoursALaFois()
        Dim idUtilisateur = CreerUtilisateur(avecCle:=False)
        Dim idPatient = CreerPatient()
        Dim idRor = CreerRorParcours("GAMMA")
        Dim p1 = CreerParcoursPatient(idPatient, idRor), p2 = CreerParcoursPatient(idPatient, idRor), sansRdv = CreerParcoursPatient(idPatient, idRor)
        For Each cas In {Tuple.Create(p1, New Date(2026, 3, 1)), Tuple.Create(p1, New Date(2026, 5, 2)), Tuple.Create(p2, New Date(2026, 4, 3))}
            CreerTacheRendezVousParcours(idPatient, cas.Item1, idUtilisateur, Tache.TypeTache.RDV, Tache.EtatTache.TERMINEE, cas.Item2)
        Next
        CreerTacheRendezVousParcours(idPatient, sansRdv, idUtilisateur, Tache.TypeTache.RDV, Tache.EtatTache.EN_ATTENTE, New Date(2026, 6, 4))
        Dim dao As New TacheDao

        Dim dates = dao.GetDatesDerniersRendezVous(idPatient)

        CollectionAssert.AreEquivalent({p1, p2}, dates.Keys)
        For Each parcoursId In {p1, p2}
            Assert.AreEqual(dao.GetDernierRenezVousByPatientId(idPatient, parcoursId).DateRendezVous, dates(parcoursId))
        Next
    End Sub

End Class