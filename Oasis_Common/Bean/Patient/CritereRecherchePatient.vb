''' <summary>
''' Critères de recherche de la liste des patients (RadFPatientListe).
'''
''' Deux règles de déclenchement :
''' - EstExploitable, la règle historique du bouton Rechercher et de la touche
'''   Entrée : au moins 3 caractères en prénom ou en nom (un espace compte, c'est
'''   l'échappatoire pour tout lister), ou une date de naissance, ou une unité
'''   sanitaire dans le filtre de sites ;
''' - PeutLancerALaFrappe, plus stricte, pour la recherche lancée pendant la
'''   saisie : les 3 caractères doivent être autres que des espaces. Une saisie
'''   accidentelle d'espaces ne doit pas lire toute la table.
''' </summary>
Public Class CritereRecherchePatient

    Public Const LongueurMinimale As Integer = 3

    Public Enum EnumPopulation
        PatientsOasis
        PatientsNonOasis
        Tous
    End Enum

    Public Property Prenom As String = ""
    Public Property Nom As String = ""
    Public Property DateNaissance As Date?
    Public Property Population As EnumPopulation = EnumPopulation.PatientsOasis

    ''' <summary>Nombre d'unités sanitaires retenues par le filtre de sites.</summary>
    Public Property NombreUnitesFiltre As Integer

    ''' <summary>Sites retenus par le filtre (vide : tous les sites).</summary>
    Public Property SiteIds As New List(Of Long)

    ''' <summary>Prénom transmis à la requête, Nothing en dessous de 3 caractères.</summary>
    Public ReadOnly Property PrenomFiltre As String
        Get
            Return If(Texte(Prenom).Length >= LongueurMinimale, Prenom, Nothing)
        End Get
    End Property

    ''' <summary>Nom transmis à la requête, Nothing en dessous de 3 caractères.</summary>
    Public ReadOnly Property NomFiltre As String
        Get
            Return If(Texte(Nom).Length >= LongueurMinimale, Nom, Nothing)
        End Get
    End Property

    Public ReadOnly Property Tous As Boolean
        Get
            Return Population = EnumPopulation.Tous
        End Get
    End Property

    Public ReadOnly Property PatientOasis As Boolean
        Get
            Return Population = EnumPopulation.PatientsOasis
        End Get
    End Property

    Public Function EstExploitable() As Boolean
        Return PrenomFiltre IsNot Nothing OrElse NomFiltre IsNot Nothing OrElse
               DateNaissance.HasValue OrElse NombreUnitesFiltre > 0
    End Function

    Public Function PeutLancerALaFrappe() As Boolean
        Return Texte(Prenom).Trim().Length >= LongueurMinimale OrElse
               Texte(Nom).Trim().Length >= LongueurMinimale OrElse
               DateNaissance.HasValue OrElse NombreUnitesFiltre > 0
    End Function

    ''' <summary>
    ''' Vrai si un prénom ou un nom est commencé sans atteindre 3 caractères : la
    ''' saisie est en cours ou trop courte, ce n'est pas un champ laissé vide.
    ''' </summary>
    Public Function SaisieTropCourte() As Boolean
        Dim p = Texte(Prenom).Length, n = Texte(Nom).Length
        Return (p > 0 AndAlso p < LongueurMinimale) OrElse (n > 0 AndAlso n < LongueurMinimale)
    End Function

    ''' <summary>
    ''' Identifie une recherche : deux critères de même clé donnent la même requête,
    ''' inutile de la refaire.
    ''' </summary>
    Public Function Cle() As String
        Return String.Join("|",
            Population.ToString(),
            If(PrenomFiltre, "∅"),
            If(NomFiltre, "∅"),
            If(DateNaissance.HasValue, DateNaissance.Value.ToString("yyyyMMdd"), "∅"),
            NombreUnitesFiltre.ToString(),
            String.Join(",", SiteIds.OrderBy(Function(s) s)))
    End Function

    ''' <summary>
    ''' Lit une date saisie sous la forme jjmmaaaa (les séparateurs sont ignorés).
    ''' Vrai si la saisie est vide (date = Nothing) ou si c'est une date valide ;
    ''' faux si elle est incomplète ou impossible.
    ''' </summary>
    Public Shared Function LireDate(saisie As String, ByRef dateLue As Date?) As Boolean
        dateLue = Nothing
        Dim chiffres = New String(Texte(saisie).Where(Function(c) Char.IsDigit(c)).ToArray())
        If chiffres.Length = 0 Then Return True
        If chiffres.Length <> 8 Then Return False
        Dim resultat As Date
        If Date.TryParseExact(chiffres, "ddMMyyyy", Globalization.CultureInfo.InvariantCulture,
                              Globalization.DateTimeStyles.None, resultat) Then
            If resultat.Year < 1880 OrElse resultat > Date.Today Then Return False
            dateLue = resultat
            Return True
        End If
        Return False
    End Function

    ''' <summary>NIR lisible : « 1 23 45 67 890 123 45 ». Une valeur inattendue est rendue telle quelle.</summary>
    Public Shared Function FormaterNir(nir As String) As String
        Dim brut = Texte(nir).Trim()
        If brut.Length <> 13 AndAlso brut.Length <> 15 Then Return brut
        If Not brut.All(Function(c) Char.IsDigit(c)) Then Return brut
        Dim parties As New List(Of String) From {
            brut.Substring(0, 1), brut.Substring(1, 2), brut.Substring(3, 2),
            brut.Substring(5, 2), brut.Substring(7, 3), brut.Substring(10, 3)}
        If brut.Length = 15 Then parties.Add(brut.Substring(13, 2))
        Return String.Join(" ", parties)
    End Function

    Private Shared Function Texte(valeur As String) As String
        Return If(valeur, "")
    End Function

End Class
