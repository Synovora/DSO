Imports System.Configuration
Imports System.Data.SqlClient
Imports Oasis_Common
Imports Telerik.WinControls.UI

Module Environnement

    ''' <summary>
    ''' Version affichée à l'utilisateur : celle publiée par ClickOnce (1.0.0.N, relevée à chaque
    ''' publication) quand l'application en vient, sinon celle de l'assemblage (lancement depuis
    ''' Visual Studio). AssemblyInfo.vb n'est pas incrémenté à la publication.
    ''' </summary>
    Public ReadOnly Property AssemblyVersion() As String
        Get
            If System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed Then
                Return System.Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString()
            End If
            Return System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString()
        End Get
    End Property

    ''' <param name="largeurVariable">voir AjustementEcran.Adapter</param>
    Public Sub AfficheTitleForm(form As RadForm, titre As String, userLog As Utilisateur, Optional largeurVariable As Boolean = False)
        AjustementEcran.Adapter(form, largeurVariable)
        ' --- centrage et chgt de style du titre du formulaire
        With form
            .Text = titre & " - " & GetProfilUserString(userLog) & " - " & String.Format("Version {0}", AssemblyVersion) & "   Date : " & Date.Now.ToString("dd.MM.yyyy")
            If form.FormElement IsNot Nothing Then
                Try
                    .FormElement.TitleBar.TitlePrimitive.StretchHorizontally = True
                    .FormElement.TitleBar.TitlePrimitive.TextAlignment = ContentAlignment.MiddleCenter
                    .FormElement.TitleBar.TitlePrimitive.ForeColor = Color.DarkBlue
                    '.FormElement.TitleBar.TitlePrimitive.Font = New Font(.FormElement.TitleBar.Font, FontStyle.Bold)
                Catch
                Finally
                End Try
            End If

        End With
    End Sub

    '=======================================================================================================================
    'Singleton : Sites
    '=======================================================================================================================
    Public Class Table_site
        Private ReadOnly SiteDico As New Dictionary(Of Integer, String)()
        Private ReadOnly SiteDicoParUniteSanitaire As New Dictionary(Of Integer, String)()
        Dim indice As Integer = 10
        Dim rowCount As Integer
        ' Variable locale pour stocker une référence vers l'instance
        Private Shared instance As Table_site = Nothing
        Private site_id(indice) As Integer
        Private site_description(indice) As String
        Private site_territoire_id(indice) As Integer
        Private site_unite_sanitaire_id(indice) As Integer
        Private site_adresse1(indice) As String
        Private site_adresse2(indice) As String
        Private site_ville(indice) As String
        Private site_code_postal(indice) As String

        ' Le constructeur est Private
        Private Sub New()
            'Déclaration des données de connexion
            Dim conxn As New SqlConnection(GetConnectionString())
            Dim siteDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Dim siteDataTable As DataTable = New DataTable()

            'Lecture des données en base
            siteDataAdapter.SelectCommand = New SqlCommand("select * from oasis.oa_site where oa_site_inactif = 'False' or oa_site_inactif is Null;", conxn)
            siteDataAdapter.Fill(siteDataTable)
            conxn.Open()

            'Parcours du DataTable pour alimenter les colonnes à calculer (hors BDD) : dans ce cas il s'agit du cacul de l'age à l'aide de la date de naissance du DataTable
            Dim i As Integer
            rowCount = siteDataTable.Rows.Count - 1

            'Redimensionnement du tableau selon le nombre d'occurrences lues
            indice = rowCount + 1
            ReDim site_id(rowCount + 1)
            ReDim site_description(rowCount + 1)
            ReDim site_territoire_id(rowCount + 1)
            ReDim site_unite_sanitaire_id(rowCount + 1)
            ReDim site_adresse1(rowCount + 1)
            ReDim site_adresse2(rowCount + 1)
            ReDim site_ville(rowCount + 1)
            ReDim site_code_postal(rowCount + 1)

            'Alimentation du tableau
            For i = 0 To rowCount Step 1
                SiteDico.Add(siteDataTable.Rows(i)("oa_site_id"), siteDataTable.Rows(i)("oa_site_description"))
                site_id(i) = siteDataTable.Rows(i)("oa_site_id")

                If siteDataTable.Rows(i)("oa_site_description") Is DBNull.Value Then
                    site_description(i) = ""
                Else
                    site_description(i) = siteDataTable.Rows(i)("oa_site_description")
                End If

                If siteDataTable.Rows(i)("oa_site_territoire_id") Is DBNull.Value Then
                    site_territoire_id(i) = 0
                Else
                    site_territoire_id(i) = siteDataTable.Rows(i)("oa_site_territoire_id")
                End If

                If siteDataTable.Rows(i)("oa_site_unite_sanitaire_id") Is DBNull.Value Then
                    site_unite_sanitaire_id(i) = 0
                Else
                    site_unite_sanitaire_id(i) = siteDataTable.Rows(i)("oa_site_unite_sanitaire_id")
                End If

                If siteDataTable.Rows(i)("oa_site_adresse1") Is DBNull.Value Then
                    site_adresse1(i) = ""
                Else
                    site_adresse1(i) = siteDataTable.Rows(i)("oa_site_adresse1")
                End If

                If siteDataTable.Rows(i)("oa_site_adresse2") Is DBNull.Value Then
                    site_adresse2(i) = ""
                Else
                    site_adresse2(i) = siteDataTable.Rows(i)("oa_site_adresse2")
                End If

                If siteDataTable.Rows(i)("oa_site_ville") Is DBNull.Value Then
                    site_ville(i) = ""
                Else
                    site_ville(i) = siteDataTable.Rows(i)("oa_site_ville")
                End If

                If siteDataTable.Rows(i)("oa_site_code_postal") Is DBNull.Value Then
                    site_code_postal(i) = ""
                Else
                    site_code_postal(i) = siteDataTable.Rows(i)("oa_site_code_postal")
                End If
            Next

            conxn.Close()
            siteDataAdapter.Dispose()
        End Sub

        Public Shared Function GetSiteDescription(pSite_id As String) As String
            ' Création de l'instance si elle n'existe pas
            If instance Is Nothing Then
                instance = New Table_site
            End If
            ' Renvoi de l'information demandée
            For i = 0 To instance.indice - 1 Step 1
                If pSite_id = instance.site_id(i) Then
                    Return instance.site_description(i)
                End If
            Next

            ' Renvoi du paramètre vide si l'élément demandé n'existe pas
            GetSiteDescription = ""

        End Function

        Public Shared Function GetSiteListe() As Dictionary(Of Integer, String)
            If instance Is Nothing Then
                instance = New Table_site
            End If

            Return Table_site.instance.SiteDico
        End Function


        Public Shared Function GetSiteListeParUniteSanitaire(uniteSantaireId As Integer) As Dictionary(Of Integer, String)
            If instance Is Nothing Then
                instance = New Table_site
            End If

            Table_site.instance.SiteDicoParUniteSanitaire.Clear()

            'Alimentation du tableau
            For i = 0 To instance.rowCount Step 1
                If instance.site_unite_sanitaire_id(i) = uniteSantaireId Then
                    instance.SiteDicoParUniteSanitaire.Add(instance.site_id(i), instance.site_description(i))
                End If
            Next

            Return Table_site.instance.SiteDicoParUniteSanitaire
        End Function
    End Class


    '=======================================================================================================================
    'Singleton : Unités sanitaires
    '=======================================================================================================================
    Public Class Table_unite_sanitaire
        Dim indice As Integer = 10
        ' Variable locale pour stocker une référence vers l'instance
        Private UniteSanitaireDico As New Dictionary(Of Integer, String)()
        Private Shared instance As Table_unite_sanitaire = Nothing
        Private unite_sanitaire_id(indice) As Integer
        Private unite_sanitaire_description(indice) As String
        Private unite_sanitaire_siege_id(indice) As Integer
        Private unite_sanitaire_adresse1(indice) As String
        Private unite_sanitaire_adresse2(indice) As String
        Private unite_sanitaire_ville(indice) As String
        Private unite_sanitaire_code_postal(indice) As String
        Private unite_sanitaire_numero_structure(indice) As Long

        ' Le constructeur est Private
        Private Sub New()
            'Déclaration des données de connexion
            Dim conxn As New SqlConnection(GetConnectionString())
            Dim unite_sanitaireDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Dim unite_sanitaireDataTable As DataTable = New DataTable()

            'Lecture des données en base
            unite_sanitaireDataAdapter.SelectCommand = New SqlCommand("select * from oasis.oa_unite_sanitaire where oa_unite_sanitaire_inactif = 'False' or oa_unite_sanitaire_inactif is Null;", conxn)
            unite_sanitaireDataAdapter.Fill(unite_sanitaireDataTable)
            conxn.Open()

            'Parcours du DataTable pour alimenter les colonnes à calculer (hors BDD) : dans ce cas il s'agit du cacul de l'age à l'aide de la date de naissance du DataTable
            Dim i As Integer
            Dim rowCount As Integer = unite_sanitaireDataTable.Rows.Count - 1

            'Redimensionnement du tableau selon le nombre d'occurrences lues
            indice = rowCount + 1
            ReDim unite_sanitaire_id(rowCount + 1)
            ReDim unite_sanitaire_description(rowCount + 1)
            ReDim unite_sanitaire_siege_id(rowCount + 1)
            ReDim unite_sanitaire_adresse1(rowCount + 1)
            ReDim unite_sanitaire_adresse2(rowCount + 1)
            ReDim unite_sanitaire_ville(rowCount + 1)
            ReDim unite_sanitaire_code_postal(rowCount + 1)
            ReDim unite_sanitaire_numero_structure(rowCount + 1)

            'Alimentation du tableau
            For i = 0 To rowCount Step 1
                UniteSanitaireDico.Add(unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_id"), unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_description"))
                unite_sanitaire_id(i) = unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_id")

                If unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_description") Is DBNull.Value Then
                    unite_sanitaire_description(i) = ""
                Else
                    unite_sanitaire_description(i) = unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_description")
                End If

                If unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_siege_id") Is DBNull.Value Then
                    unite_sanitaire_siege_id(i) = 0
                Else
                    unite_sanitaire_siege_id(i) = unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_siege_id")
                End If

                If unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_adresse1") Is DBNull.Value Then
                    unite_sanitaire_adresse1(i) = ""
                Else
                    unite_sanitaire_adresse1(i) = unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_adresse1")
                End If

                If unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_adresse2") Is DBNull.Value Then
                    unite_sanitaire_adresse2(i) = ""
                Else
                    unite_sanitaire_adresse2(i) = unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_adresse2")
                End If

                If unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_ville") Is DBNull.Value Then
                    unite_sanitaire_ville(i) = ""
                Else
                    unite_sanitaire_ville(i) = unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_ville")
                End If

                If unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_code_postal") Is DBNull.Value Then
                    unite_sanitaire_code_postal(i) = ""
                Else
                    unite_sanitaire_code_postal(i) = unite_sanitaireDataTable.Rows(i)("oa_unite_sanitaire_code_postal")
                End If
                unite_sanitaire_numero_structure(i) = Coalesce(unite_sanitaireDataTable.Rows(i)("numero_structure"), 0)
            Next

            conxn.Close()
            unite_sanitaireDataAdapter.Dispose()
        End Sub

        Public Shared Function GetUniteSanitaireDescription(pUnite_sanitaire_id As String) As String
            ' Création de l'instance si elle n'existe pas
            If instance Is Nothing Then
                instance = New Table_unite_sanitaire
            End If
            ' Renvoi de l'information demandée
            For i = 0 To instance.indice - 1 Step 1
                If pUnite_sanitaire_id = instance.unite_sanitaire_id(i) Then
                    Return instance.unite_sanitaire_description(i)
                End If
            Next

            ' Renvoi du paramètre vide si l'élément demandé n'existe pas
            GetUniteSanitaireDescription = ""

        End Function

        Public Shared Function GetUniteSanitaireListe() As Dictionary(Of Integer, String)
            If instance Is Nothing Then
                instance = New Table_unite_sanitaire
            End If

            Return Table_unite_sanitaire.instance.UniteSanitaireDico
        End Function
    End Class

    '=======================================================================================================================
    'Cache de session : sous-types et sous-sous-types de sous-épisode
    '=======================================================================================================================
    ''' <summary>
    ''' Les sous-types et sous-sous-types de sous-épisode sont des tables de
    ''' référence : on les lisait à chaque ouverture d'épisode et de sous-épisode,
    ''' soit deux allers-retours vers une base distante. Ils sont maintenant lus une
    ''' fois par session du client lourd. Une modification faite en base est vue au
    ''' prochain lancement d'Oasis.
    '''
    ''' Le cache est ici, et non dans les DAO d'Oasis_Common, parce que ces DAO
    ''' servent aussi à Oasis_Web, où un cache partagé durerait autant que le
    ''' processus IIS. Les listes sont en lecture seule : elles sont partagées
    ''' entre les écrans.
    ''' </summary>
    Public NotInheritable Class CacheSousEpisode
        Private Shared _sousTypes As IReadOnlyList(Of SousEpisodeSousType)
        Private Shared _sousSousTypes As IReadOnlyList(Of SousEpisodeSousSousType)

        Private Sub New()
        End Sub

        Public Shared Function SousTypes() As IReadOnlyList(Of SousEpisodeSousType)
            If _sousTypes Is Nothing Then
                _sousTypes = New SousEpisodeSousTypeDao().getLstSousEpisodeSousType().AsReadOnly()
            End If
            Return _sousTypes
        End Function

        Public Shared Function SousSousTypes() As IReadOnlyList(Of SousEpisodeSousSousType)
            If _sousSousTypes Is Nothing Then
                _sousSousTypes = New SousEpisodeSousSousTypeDao().getLstSousEpisodeSousSousType().AsReadOnly()
            End If
            Return _sousSousTypes
        End Function
    End Class

    '=======================================================================================================================
    'Cache de session : auteurs affichés dans les listes et historiques
    '=======================================================================================================================
    ''' <summary>
    ''' Les historiques et listes affichent l'auteur de chaque ligne : lire
    ''' l'utilisateur ligne par ligne coûtait un aller-retour vers la base distante
    ''' par ligne, alors que ce sont presque toujours les mêmes quelques personnes.
    ''' Chaque utilisateur n'est lu qu'une fois par session ; un nom modifié en base
    ''' est vu au prochain lancement d'Oasis.
    '''
    ''' Réservé à l'affichage : les droits et le profil de l'utilisateur connecté se
    ''' lisent toujours en base. LstFonction n'est pas lue.
    ''' </summary>
    Public NotInheritable Class CacheUtilisateur
        Private Shared ReadOnly _lus As New Dictionary(Of Long, Utilisateur)

        Private Sub New()
        End Sub

        Public Shared Function Lire(utilisateurId As Long) As Utilisateur
            SyncLock _lus
                Dim utilisateur As Utilisateur = Nothing
                If Not _lus.TryGetValue(utilisateurId, utilisateur) Then
                    Dim dao As New UserDao
                    'Un identifiant inconnu lève la même exception qu'avant, par GetUserById
                    If Not dao.GetUsersByIds({utilisateurId}).TryGetValue(utilisateurId, utilisateur) Then utilisateur = dao.GetUserById(utilisateurId)
                    _lus(utilisateurId) = utilisateur
                End If
                Return utilisateur
            End SyncLock
        End Function

        ''' <summary>
        ''' Lit en une seule requête les utilisateurs qui ne sont pas encore connus, avant une
        ''' boucle qui appelle Lire ligne par ligne. Un identifiant inconnu est ignoré ici :
        ''' c'est Lire qui le signale.
        ''' </summary>
        Public Shared Sub Precharger(utilisateurIds As IEnumerable(Of Long))
            SyncLock _lus
                Dim manquants = utilisateurIds.Where(Function(id) id <> 0 AndAlso Not _lus.ContainsKey(id)).Distinct().ToList()
                If manquants.Count = 0 Then Return
                For Each lu In New UserDao().GetUsersByIds(manquants)
                    _lus(lu.Key) = lu.Value
                Next
            End SyncLock
        End Sub

        Public Shared Sub Precharger(table As DataTable, colonne As String)
            Precharger(IdsColonne(table, colonne))
        End Sub
    End Class

    ''' <summary>Identifiants distincts d'une colonne, sans les vides ni les zéros.</summary>
    Public Function IdsColonne(table As DataTable, colonne As String) As List(Of Long)
        Return table.Rows.Cast(Of DataRow)().
            Where(Function(ligne) ligne(colonne) IsNot DBNull.Value).
            Select(Function(ligne) CLng(ligne(colonne))).
            Where(Function(id) id <> 0).Distinct().ToList()
    End Function

    ''' <summary>
    ''' Intervenant parmi ceux lus d'avance par RorDao.GetRorsByIds. S'il n'y est pas, il est
    ''' demandé seul à la base, qui signale l'identifiant inconnu comme avant.
    ''' </summary>
    Public Function RorLu(rors As Dictionary(Of Long, Ror), rorId As Long) As Ror
        Dim ror As Ror = Nothing
        If rors.TryGetValue(rorId, ror) Then Return ror
        Return New RorDao().GetRorById(rorId)
    End Function



End Module

