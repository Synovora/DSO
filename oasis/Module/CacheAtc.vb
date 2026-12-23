Imports System.Collections.Concurrent
Imports Oasis_Common

''' <summary>
''' Classification ATC (niveaux des classes thérapeutiques), gardée pour la session :
''' les sélecteurs de médicaments la relisaient à chaque clic, alors qu'elle ne change
''' qu'à la mise à jour de la base Theriaque. Rien du patient n'est gardé ici.
''' </summary>
Module CacheAtc

    Private ReadOnly filles As New ConcurrentDictionary(Of String, DataTable)(StringComparer.OrdinalIgnoreCase)
    Private premierNiveau As DataTable

    ''' <summary>Classes de premier niveau (voir TheriaqueDao.GetAllATC).</summary>
    Public Function PremierNiveauAtc() As DataTable
        If premierNiveau Is Nothing Then premierNiveau = New TheriaqueDao().GetAllATC()
        'Une copie : l'appelant peut la modifier ou l'afficher sans toucher au cache
        Return premierNiveau.Copy()
    End Function

    ''' <summary>Classes filles d'une classe (voir TheriaqueDao.GetATCListeByATCPere).</summary>
    Public Function ClassesFillesAtc(codeAtc As String) As DataTable
        'Un échec de lecture remonte sans rien garder
        Return filles.GetOrAdd(codeAtc, Function(code) New TheriaqueDao().GetATCListeByATCPere(code)).Copy()
    End Function

End Module
