Imports System.Diagnostics
Imports System.Threading
Imports System.Threading.Tasks
Imports Oasis_Common

''' <summary>
''' Lit en arrière-plan, juste après l'authentification, les tables de référence que
''' les premiers écrans liraient chacune sur le thread de l'interface (sites, genres,
''' spécialités...). La première lecture amorce aussi le pool de connexions (voir
''' StandardDao.AvecConnexionsPretes).
'''
''' Rien n'en dépend : une table pas encore lue, ou dont la lecture a échoué, est lue
''' à son premier usage, comme sans cette préparation.
''' </summary>
Module PreparationSession

    Public Sub Demarrer()
        'L'une après l'autre, sur une seule connexion : les écrans gardent les autres
        Task.Factory.StartNew(AddressOf LireReferences, CancellationToken.None,
                              TaskCreationOptions.LongRunning, TaskScheduler.Default)
    End Sub

    Private Sub LireReferences()
        Dim lectures As System.Action() = {
            Sub() Table_site.GetSiteListe(),
            Sub() Table_genre.GetGenreListe(),
            Sub() Table_specialite.GetSpecialiteDescription(0),
            Sub() Table_unite_sanitaire.GetUniteSanitaireListe(),
            Sub() Table_ald.GetAldListe(),
            Sub() Table_categorie_majeure.GetCategorieMajeureListe(),
            Sub() CacheSousEpisode.SousTypes(),
            Sub() CacheSousEpisode.SousSousTypes()
        }
        For Each lecture In lectures
            Try
                StandardDao.SansNouvelEssai(Function()
                                                lecture()
                                                Return True
                                            End Function)
            Catch ex As Exception
                Debug.WriteLine("[Perf] PreparationSession : " & ex.Message)
            End Try
        Next
    End Sub

End Module
