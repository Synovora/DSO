Imports System.ComponentModel
Imports System.Configuration
Imports System.Runtime.InteropServices
Imports System.Threading.Tasks
Imports Oasis_Common
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Localization

''' <summary>
''' Liste des patients : écran d'accueil d'Oasis après la connexion.
'''
''' Disposition : barre latérale (fonctions générales, regroupées par usage, et
''' compteurs), barre de recherche, liste, fiche du patient sélectionné.
'''
''' La base est distante : chaque lecture coûte un aller-retour réseau.
''' - La recherche part seule 500 ms après la dernière frappe, si les critères le
'''   permettent, ou tout de suite avec Entrée ; elle tourne hors du thread de
'''   l'interface, une recherche identique à celle affichée n'est pas refaite, et
'''   le résultat d'une recherche dépassée par une plus récente est ignoré.
''' - La fiche affiche aussitôt ce que la liste contient déjà ; l'ALD et l'épisode
'''   en cours sont lus 250 ms après le dernier déplacement dans la liste, en
'''   parallèle, et gardés pour la durée de la recherche.
''' - Les compteurs (épisodes à valider, tâches à traiter) sont lus en une fois à
'''   l'ouverture, puis au retour des écrans concernés et sur F5.
'''
''' Inchangés : les droits par profil, le filtre de sites, les écrans ouverts et
''' l'ouverture de la synthèse par double clic (et désormais par Entrée) pour les
''' profils médical et paramédical.
''' </summary>
Public Class RadFPatientListe

    Private Shared ReadOnly CouleurTexte As Color = Color.FromArgb(33, 37, 41)
    Private Shared ReadOnly CouleurTexteSecondaire As Color = Color.FromArgb(94, 100, 110)
    Private Shared ReadOnly CouleurTexteDiscret As Color = Color.FromArgb(134, 142, 150)
    Private Shared ReadOnly CouleurFondClair As Color = Color.FromArgb(246, 248, 250)
    Private Shared ReadOnly CouleurSelection As Color = Color.FromArgb(220, 238, 242)
    Private Shared ReadOnly CouleurAccentTexte As Color = Color.FromArgb(15, 110, 133)
    Private Shared ReadOnly CouleurErreur As Color = Color.FromArgb(163, 45, 45)
    Private Shared ReadOnly CouleurFondErreur As Color = Color.FromArgb(252, 235, 235)
    Private Shared ReadOnly CouleurAvertissement As Color = Color.FromArgb(133, 79, 11)
    Private Shared ReadOnly CouleurFondAvertissement As Color = Color.FromArgb(250, 238, 218)
    Private Shared ReadOnly DateMax As New Date(2999, 12, 31)

    Private Const TexteAide As String =
        "Nom ou prénom (3 lettres au moins), date de naissance ou sites : la recherche part seule. " &
        "Entrée pour lancer, ↓ pour aller dans la liste, Échap pour effacer."

    Private Enum ModeRecherche
        ''' <summary>Pendant la saisie : règle stricte, sans message d'erreur.</summary>
        Frappe
        ''' <summary>Entrée : règle historique, message si les critères ne suffisent pas.</summary>
        Explicite
        ''' <summary>Population ou sites changés : règle historique, sans message.</summary>
        Reprise
        ''' <summary>Bouton Rechercher, F5, retour de création ou de modification : relit même si rien n'a changé.</summary>
        Forcee
    End Enum

    Private privateUtilisateurConnecte As Utilisateur
    Private filterTache As New FiltreTache()

    Public Property UtilisateurConnecte As Utilisateur
        Get
            Return privateUtilisateurConnecte
        End Get
        Set(value As Utilisateur)
            privateUtilisateurConnecte = value
        End Set
    End Property

    ReadOnly aldDao As New AldDao
    ReadOnly patientDao As New PatientDao

    'Instanciation du patient pour le fournir aux Forms qui seront appelées depuis cette Form
    Dim SelectedPatient As New Patient

    Private _estSoignant As Boolean
    Private _estAccueil As Boolean
    Private _initialisation As Boolean = True

    ' Recherche
    Private _numeroRecherche As Integer
    Private _cleDemandee As String
    Private _remplissageGrille As Boolean

    ' Fiche du patient sélectionné
    Private _patientFiche As LignePatient
    Private _numeroFiche As Integer
    Private ReadOnly _infosFiche As New Dictionary(Of Integer, InfosFiche)

    ' Compteurs
    Private _numeroCompteurs As Integer
    Private _filtreTaches As FiltreTache

    Private Shared ReadOnly PoliceEntete As New Font("Segoe UI Semibold", 9.0F)

#Region "Ouverture"

    Private Sub RadFPatientListe_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AfficheTitleForm(Me, "Liste des patients", userLog)
        ' L'utilisateur, son profil et la version sont affichés dans la barre latérale.
        Me.Text = "Oasis - Liste des patients"

        RadGridLocalizationProvider.CurrentProvider = New FrenchRadGridViewLocalizationProvider()

        _estSoignant = userLog.TypeProfil = ProfilDao.EnumProfilType.MEDICAL.ToString OrElse
                       userLog.TypeProfil = ProfilDao.EnumProfilType.PARAMEDICAL.ToString
        _estAccueil = userLog.TypeProfil = ProfilDao.EnumProfilType.ACCUEIL.ToString

        CbxPopulation.Items.AddRange(New Object() {"Patients Oasis", "Patients non Oasis", "Tous les patients"})
        CbxPopulation.SelectedIndex = CInt(CritereRecherchePatient.EnumPopulation.PatientsOasis)

        LblUtilisateur.Text = (userLog.UtilisateurPrenom.Trim() & " " & userLog.UtilisateurNom.Trim()).Trim()
        LblProfil.Text = userLog.UtilisateurProfilId.ToLower().Trim().Replace("_", " ") & " / " & userLog.TypeProfil.ToLower().Trim()
        ToolTip.SetToolTip(LblProfil, LblProfil.Text)
        LblVersion.Text = "Version " & AssemblyVersion

        DefinirTexteIndicatif(InputNom, "3 lettres au moins")
        DefinirTexteIndicatif(InputPrenom, "3 lettres au moins")

        InitHabilitation()
        InitGrille()
        MajBoutonSites()
        AfficherMessage(TexteAide)
        LblResultats.Text = "Aucune recherche"
        AfficherFicheVide()

        _initialisation = False
    End Sub

    Private Async Sub RadFPatientListe_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        InputNom.Select()
        Dim compteurs = ActualiserCompteursAsync()

        'Traitement des contextes obsolètes, hors du thread de l'interface
        Dim traitement = LectureParallele.Demarrer(
            Function()
                Dim parametreOasisDao As New ParametreOasisDao
                parametreOasisDao.TraitementContexte()
                Return True
            End Function)
        Try
            Await traitement
        Catch
            'Refait ci-dessous sur ce thread, qui peut proposer de réessayer
        End Try
        If IsDisposed Then Return
        Try
            LectureParallele.Prendre(traitement,
                Function()
                    Dim parametreOasisDao As New ParametreOasisDao
                    parametreOasisDao.TraitementContexte()
                    Return True
                End Function)
        Catch ex As Exception
            Dialogue.Erreur(ex, "Les données de démarrage n'ont pas pu être chargées.")
        End Try
        Await compteurs
    End Sub

    Private Sub InitHabilitation()
        'Accès au menu Admin si l'utilisateur est autorisé
        Dim estAdmin = userLog.UtilisateurAdmin
        BtnNavAdministration.Visible = estAdmin
        BtnNavRdvEnCours.Visible = estAdmin
        BtnNavSansRdv.Visible = estAdmin
        LblSectionSuivi.Visible = estAdmin

        BtnNavEpisodesEnCours.Visible = _estSoignant
        BtnNavActivite.Visible = _estSoignant

        BtnNouveauPatient.Visible = _estSoignant OrElse _estAccueil
        LblFicheAide.Visible = _estSoignant
    End Sub

    Private Sub InitGrille()
        RadPatientGridView.TableElement.RowHeight = 30
        RadPatientGridView.TableElement.TableHeaderHeight = 32
        RadPatientGridView.TableElement.BackColor = Color.White
        RadPatientGridView.GridViewElement.BackColor = Color.White
        RadPatientGridView.GridViewElement.DrawFill = True
    End Sub

    <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
    End Function

    ''' <summary>Texte grisé affiché dans un champ vide (EM_SETCUEBANNER), même quand il a le focus.</summary>
    Private Shared Sub DefinirTexteIndicatif(champ As TextBox, texte As String)
        Const EM_SETCUEBANNER As Integer = &H1501
        SendMessage(champ.Handle, EM_SETCUEBANNER, New IntPtr(1), texte)
    End Sub

#End Region

#Region "Clavier"

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Dim grilleActive = RadPatientGridView.ContainsFocus
        Dim enEdition = grilleActive AndAlso RadPatientGridView.IsInEditMode

        Select Case keyData
            Case Keys.F5
                LancerRecherche(ModeRecherche.Forcee)
                Dim unused = ActualiserCompteursAsync()
                Return True

            Case Keys.Control Or Keys.F
                InputNom.Select()
                InputNom.SelectAll()
                Return True

            Case Keys.Escape
                ' Échap ne ferme plus la fenêtre (c'était une déconnexion) : il efface la recherche.
                If enEdition OrElse CbxPopulation.DroppedDown Then Exit Select
                If grilleActive AndAlso RadPatientGridView.MasterTemplate.ShowFilteringRow Then Exit Select
                ViderRecherche()
                Return True

            Case Keys.Enter
                If enEdition Then Exit Select
                If grilleActive Then
                    OuvrirPatientCourant()
                    Return True
                End If
                If ChampDeRechercheActif() Then
                    LancerRecherche(ModeRecherche.Explicite)
                    Return True
                End If

            Case Keys.Down
                If InputNom.Focused OrElse InputPrenom.Focused OrElse InputDdn.Focused Then
                    AllerDansLaListe()
                    Return True
                End If
        End Select

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Function ChampDeRechercheActif() As Boolean
        Return InputNom.Focused OrElse InputPrenom.Focused OrElse InputDdn.Focused OrElse CbxPopulation.Focused
    End Function

    Private Sub AllerDansLaListe()
        If RadPatientGridView.ChildRows.Count = 0 Then Return
        RadPatientGridView.Focus()
        If RadPatientGridView.CurrentRow Is Nothing OrElse Not TypeOf RadPatientGridView.CurrentRow Is GridViewDataRowInfo Then
            RadPatientGridView.CurrentRow = RadPatientGridView.ChildRows(0)
        End If
    End Sub

    Private Sub ViderRecherche()
        TimerRecherche.Stop()
        InputNom.Clear()
        InputPrenom.Clear()
        InputDdn.Clear()
        TimerRecherche.Stop()
        AfficherMessage(TexteAide)
        InputNom.Select()
    End Sub

#End Region

#Region "Recherche"

    Private Sub Saisie_TextChanged(sender As Object, e As EventArgs) Handles InputNom.TextChanged, InputPrenom.TextChanged, InputDdn.TextChanged
        If _initialisation Then Return
        TimerRecherche.Stop()
        TimerRecherche.Start()
    End Sub

    Private Sub TimerRecherche_Tick(sender As Object, e As EventArgs) Handles TimerRecherche.Tick
        TimerRecherche.Stop()
        LancerRecherche(ModeRecherche.Frappe)
    End Sub

    Private Sub CbxPopulation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbxPopulation.SelectedIndexChanged
        If _initialisation Then Return
        LancerRecherche(ModeRecherche.Reprise)
    End Sub

    Private Sub BtnRechercher_Click(sender As Object, e As EventArgs) Handles BtnRechercher.Click
        LancerRecherche(ModeRecherche.Forcee)
    End Sub

    Private Sub InputDdn_Enter(sender As Object, e As EventArgs) Handles InputDdn.Enter
        ' Au clic dans un champ vide, le curseur se place au début du masque.
        If InputDdn.MaskCompleted OrElse InputDdn.Text.Any(Function(c) Char.IsDigit(c)) Then Return
        BeginInvoke(New MethodInvoker(Sub() InputDdn.Select(0, 0)))
    End Sub

    Private Function CritereSaisi(dateNaissance As Date?) As CritereRecherchePatient
        Return New CritereRecherchePatient With {
            .Prenom = InputPrenom.Text,
            .Nom = InputNom.Text,
            .DateNaissance = dateNaissance,
            .Population = CType(Math.Max(0, CbxPopulation.SelectedIndex), CritereRecherchePatient.EnumPopulation),
            .NombreUnitesFiltre = filterTache.LstUniteSanitaire.Count,
            .SiteIds = filterTache.GetListAllSite().Select(Function(x) CLng(x.Oa_site_id)).ToList()
        }
    End Function

    Private Async Sub LancerRecherche(mode As ModeRecherche)
        TimerRecherche.Stop()

        Dim dateNaissance As Date? = Nothing
        If Not CritereRecherchePatient.LireDate(InputDdn.Text, dateNaissance) Then
            Dim chiffres = InputDdn.Text.Count(Function(c) Char.IsDigit(c))
            If mode = ModeRecherche.Frappe AndAlso chiffres < 8 Then
                AfficherMessage("Date de naissance : terminez la saisie (jj/mm/aaaa).")
            Else
                AfficherMessage("La date de naissance est incomplète ou impossible (jj/mm/aaaa).", erreur:=True)
            End If
            Return
        End If

        Dim critere = CritereSaisi(dateNaissance)
        Dim lancer = If(mode = ModeRecherche.Frappe, critere.PeutLancerALaFrappe(), critere.EstExploitable())
        If Not lancer Then
            Select Case mode
                Case ModeRecherche.Explicite, ModeRecherche.Forcee
                    If critere.SaisieTropCourte() Then
                        AfficherMessage("Saisissez au moins 3 lettres du nom ou du prénom.", erreur:=True)
                    Else
                        AfficherMessage("Saisissez au moins 3 lettres du nom ou du prénom, une date de naissance, ou choisissez des sites.", erreur:=True)
                    End If
                Case Else
                    AfficherMessage(TexteAide)
            End Select
            Return
        End If

        Dim cle = critere.Cle()
        If mode <> ModeRecherche.Forcee AndAlso cle = _cleDemandee Then
            AfficherMessage(TexteAide)
            Return
        End If

        _numeroRecherche += 1
        Dim numero = _numeroRecherche
        _cleDemandee = cle
        AfficherMessage(TexteAide)
        BarreRecherche.EnMarche = True
        Me.Cursor = Cursors.AppStarting

        Dim lecture = LectureParallele.Demarrer(
            Function() New PatientDao().GetAllPatientWithFilter(critere.Tous, critere.PatientOasis,
                                                                critere.PrenomFiltre, critere.NomFiltre,
                                                                critere.DateNaissance, critere.SiteIds))
        Try
            Await lecture
        Catch
            'Refaite ci-dessous sur ce thread, qui peut proposer de réessayer
        End Try

        ' Fenêtre fermée, ou recherche dépassée par une plus récente : ce résultat ne sert plus.
        If IsDisposed OrElse numero <> _numeroRecherche Then Return

        Dim table As DataTable
        Try
            table = LectureParallele.Prendre(lecture,
                Function() patientDao.GetAllPatientWithFilter(critere.Tous, critere.PatientOasis,
                                                              critere.PrenomFiltre, critere.NomFiltre,
                                                              critere.DateNaissance, critere.SiteIds))
        Catch ex As Exception
            If IsDisposed OrElse numero <> _numeroRecherche Then Return
            TerminerAttente()
            _cleDemandee = Nothing
            AfficherMessage("La recherche a échoué : " & ex.Message, erreur:=True)
            Return
        End Try

        If numero <> _numeroRecherche Then Return
        TerminerAttente()
        RemplirGrille(table)
    End Sub

    Private Sub TerminerAttente()
        BarreRecherche.EnMarche = False
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub RemplirGrille(table As DataTable)
        SelectedPatient = Nothing
        TimerFiche.Stop()
        _infosFiche.Clear()

        _remplissageGrille = True
        RadPatientGridView.BeginUpdate()
        Try
            RadPatientGridView.Rows.Clear()
            For Each ligneLue As DataRow In table.Rows
                Dim patient = LignePatient.Depuis(ligneLue)
                ' Une ligne en un appel, valeurs dans l'ordre des colonnes
                RadPatientGridView.Rows.Add(
                    patient.Nom, patient.Prenom, DateAffichee(patient.DateNaissance),
                    If(patient.DateNaissance.HasValue, CalculAgeEnAnneeEtMoisString(patient.DateNaissance.Value), ""),
                    patient.Site, patient.Nir, patient.LieuNaissance,
                    DateAffichee(patient.DateEntree), DateAffichee(patient.DateSortie), patient.Id)
                RadPatientGridView.Rows(RadPatientGridView.Rows.Count - 1).Tag = patient
            Next
        Finally
            RadPatientGridView.EndUpdate()
        End Try

        ' Une ligne n'est choisie d'office que si elle est seule : lire la fiche
        ' d'un patient que l'on ne cherche pas coûterait deux lectures pour rien.
        If RadPatientGridView.ChildRows.Count = 1 Then
            RadPatientGridView.CurrentRow = RadPatientGridView.ChildRows(0)
        Else
            RadPatientGridView.CurrentRow = Nothing
        End If
        _remplissageGrille = False

        MajResultats()
        AfficherSelection()
    End Sub

    Private Shared Function DateAffichee(valeur As Date?) As Object
        ' 31/12/9998 est la valeur « sans date » de la base pour l'entrée et la sortie.
        If Not valeur.HasValue OrElse valeur.Value.Year >= 9998 Then Return Nothing
        Return valeur.Value
    End Function

    Private Sub MajResultats()
        Dim total = RadPatientGridView.Rows.Count
        Dim affiches = RadPatientGridView.ChildRows.Count
        Dim texte As String
        Select Case total
            Case 0 : texte = "Aucun patient trouvé"
            Case 1 : texte = "1 patient"
            Case Else : texte = total & " patients"
        End Select
        If affiches <> total Then texte &= " (" & affiches & " affiché" & If(affiches > 1, "s", "") & " par les filtres de colonnes)"
        LblResultats.Text = texte
    End Sub

    Private Sub RadPatientGridView_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles RadPatientGridView.FilterChanged
        MajResultats()
    End Sub

    Private Sub LnkFiltresColonnes_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LnkFiltresColonnes.LinkClicked
        Dim afficher = Not RadPatientGridView.MasterTemplate.ShowFilteringRow
        If Not afficher Then
            ' Des filtres invisibles continueraient de masquer des patients.
            RadPatientGridView.FilterDescriptors.Clear()
        End If
        RadPatientGridView.MasterTemplate.ShowFilteringRow = afficher
        LnkFiltresColonnes.Text = If(afficher, "Masquer les filtres de colonnes", "Filtrer dans la liste")
        MajResultats()
    End Sub

    Private Sub AfficherMessage(texte As String, Optional erreur As Boolean = False)
        LblMessage.Text = texte
        LblMessage.ForeColor = If(erreur, CouleurErreur, CouleurTexteSecondaire)
        LblMessage.BackColor = If(erreur, CouleurFondErreur, Color.White)
    End Sub

#End Region

#Region "Filtre des sites"

    Private Sub BtnSites_Click(sender As Object, e As EventArgs) Handles BtnSites.Click
        Try
            Me.Enabled = False
            Using frmFiltreTacheATraiter = New FrmFiltreTacheATraiter(filterTache)
                frmFiltreTacheATraiter.Tag = filterTache
                frmFiltreTacheATraiter.ShowDialog()
                If Not frmFiltreTacheATraiter.filtreTacheNouveau Is Nothing Then
                    filterTache = frmFiltreTacheATraiter.filtreTacheNouveau
                End If
            End Using
        Catch err As Exception
            Dialogue.ErreurEcran(err, GetType(FrmFiltreTacheATraiter))
        Finally
            Me.Enabled = True
        End Try
        MajBoutonSites()
        LancerRecherche(ModeRecherche.Reprise)
    End Sub

    Private Sub BtnEffacerSites_Click(sender As Object, e As EventArgs) Handles BtnEffacerSites.Click
        filterTache.Clear()
        MajBoutonSites()
        LancerRecherche(ModeRecherche.Reprise)
    End Sub

    Private Sub MajBoutonSites()
        Dim unites = filterTache.LstUniteSanitaire.Count
        Dim sites = filterTache.GetListAllSite().Count
        If unites = 0 Then
            BtnSites.Text = "Tous les sites ▾"
            BtnSites.ForeColor = CouleurTexte
            ToolTip.SetToolTip(BtnSites, "Filtrer par unité sanitaire et par site")
        Else
            BtnSites.Text = If(sites > 0,
                               sites & If(sites > 1, " sites", " site"),
                               unites & If(unites > 1, " unités", " unité")) & " ▾"
            BtnSites.ForeColor = CouleurAccentTexte
            ToolTip.SetToolTip(BtnSites, filterTache.ResumeFiltre())
        End If
        BtnEffacerSites.Visible = unites > 0
    End Sub

#End Region

#Region "Sélection et fiche du patient"

    Private Sub RadPatientGridView_CurrentRowChanged(sender As Object, e As CurrentRowChangedEventArgs) Handles RadPatientGridView.CurrentRowChanged
        If _remplissageGrille Then Return
        AfficherSelection()
    End Sub

    Private Function PatientCourant() As LignePatient
        Dim ligne = TryCast(RadPatientGridView.CurrentRow, GridViewDataRowInfo)
        If ligne Is Nothing Then Return Nothing
        Return TryCast(ligne.Tag, LignePatient)
    End Function

    Private Sub AfficherSelection()
        Dim patient = PatientCourant()
        If patient Is Nothing Then
            AfficherFicheVide()
        ElseIf patient IsNot _patientFiche Then
            AfficherFiche(patient)
        End If
    End Sub

    Private Sub AfficherFicheVide()
        TimerFiche.Stop()
        _patientFiche = Nothing
        TlpFiche.Visible = False
        PnlFicheVide.Visible = True
        Dim nombre = RadPatientGridView.ChildRows.Count
        LblFicheVideTitre.Text = If(nombre > 0, "Sélectionnez un patient", "Aucun patient sélectionné")
        LblFicheVideAide.Text = If(nombre > 0,
            "Cliquez sur une ligne, ou ↓ depuis la recherche. Sa fiche s'affiche ici, avec ses alertes et les actions possibles.",
            "Recherchez un patient : sa fiche s'affichera ici, avec ses alertes et les actions possibles.")
    End Sub

    ''' <summary>
    ''' Affiche ce que la liste sait déjà du patient, sans lecture en base, puis
    ''' programme la lecture de l'ALD et de l'épisode en cours (ou les reprend du cache).
    ''' Les règles d'affichage des boutons sont celles de l'ancien SelectionPatient.
    ''' </summary>
    Private Sub AfficherFiche(patient As LignePatient)
        _patientFiche = patient
        TlpFiche.SuspendLayout()
        Try
            LblFicheNom.Text = (patient.Nom & " " & patient.Prenom).Trim()
            If patient.DateNaissance.HasValue Then
                LblFicheIdentite.Text = "Né(e) le " & patient.DateNaissance.Value.ToString("dd/MM/yyyy") &
                                        " · " & CalculAgeEnAnneeEtMoisString(patient.DateNaissance.Value)
            Else
                LblFicheIdentite.Text = "Date de naissance non renseignée"
            End If
            LblFicheNir.Text = If(patient.Nir = "", "NIR non renseigné", "NIR " & CritereRecherchePatient.FormaterNir(patient.Nir))
            LblFicheSite.Text = If(patient.Site = "", "Aucun site affecté", "Site : " & patient.Site) & " · n° " & patient.Id

            ' Alertes
            Dim alertes As New List(Of String)
            Dim dateSortie = If(patient.DateSortie, DateMax)
            Dim dateEntree = If(patient.DateEntree, DateMax)
            If dateSortie < Date.Now() Then
                alertes.Add("Ce patient est sorti du dispositif Oasis le " & dateSortie.ToString("dd.MM.yyyy") & ".")
            End If
            If dateEntree > Date.Now() Then
                alertes.Add("Ce patient ne fait pas partie du dispositif Oasis.")
            End If
            Dim aUnSite = patient.Site <> ""
            If Not aUnSite Then
                alertes.Add("Options limitées : ce patient n'a pas de site affecté.")
            End If
            LblFicheAvertissement.Text = String.Join(Environment.NewLine, alertes)
            LblFicheAvertissement.Visible = alertes.Count > 0

            ' Boutons : mêmes règles qu'avant (site, puis habilitations)
            BtnDetailPatient.Visible = True
            BtnVaccin.Visible = True
            BtnSynthese.Visible = aUnSite AndAlso _estSoignant
            BtnEpisode.Visible = aUnSite AndAlso _estSoignant
            BtnRendezVous.Visible = aUnSite AndAlso (_estSoignant OrElse _estAccueil)
            BtnLigneDeVie.Visible = _estSoignant

            Dim infos As InfosFiche = Nothing
            If _infosFiche.TryGetValue(patient.Id, infos) Then
                AppliquerInfos(infos)
                TimerFiche.Stop()
            Else
                LblBadgeAld.Visible = False
                LblBadgeEpisode.Visible = False
                MajBoutonEpisode(Nothing)
                LblFicheChargement.Text = "Lecture du dossier…"
                LblFicheChargement.Visible = True
                TimerFiche.Stop()
                TimerFiche.Start()
            End If
        Finally
            TlpFiche.ResumeLayout()
        End Try
        PnlFicheVide.Visible = False
        TlpFiche.Visible = True
    End Sub

    Private Sub TimerFiche_Tick(sender As Object, e As EventArgs) Handles TimerFiche.Tick
        TimerFiche.Stop()
        If _patientFiche IsNot Nothing Then ChargerInfosFiche(_patientFiche)
    End Sub

    ''' <summary>ALD et épisode en cours, lus en parallèle : un aller-retour d'attente au lieu de deux.</summary>
    Private Async Sub ChargerInfosFiche(patient As LignePatient)
        _numeroFiche += 1
        Dim numero = _numeroFiche
        Dim idPatient = patient.Id
        Dim aldLu = LectureParallele.Demarrer(Function() New AldDao().LireALD(idPatient))
        ' L'épisode n'est utile que si le bouton Épisode peut s'afficher (patient avec un site).
        Dim episodeLu = If(patient.Site <> "",
                           LectureParallele.Demarrer(Function() New EpisodeDao().GetEpisodeEnCoursByPatientId(idPatient)),
                           Nothing)
        Try
            If episodeLu Is Nothing Then
                Await aldLu
            Else
                Await Task.WhenAll(aldLu, episodeLu)
            End If
        Catch
            'Une lecture en échec est refaite ci-dessous sur ce thread, qui peut proposer de réessayer
        End Try
        If IsDisposed OrElse numero <> _numeroFiche OrElse patient IsNot _patientFiche Then Return

        Dim infos As New InfosFiche
        Try
            infos.Ald = LectureParallele.Prendre(aldLu, Function() aldDao.LireALD(idPatient))
            If episodeLu IsNot Nothing Then
                infos.Episode = LectureParallele.Prendre(episodeLu, Function() New EpisodeDao().GetEpisodeEnCoursByPatientId(idPatient))
            End If
        Catch ex As Exception
            If patient IsNot _patientFiche Then Return
            LblFicheChargement.Text = "Lecture du dossier impossible : " & ex.Message
            Return
        End Try
        If IsDisposed OrElse patient IsNot _patientFiche Then Return

        _infosFiche(idPatient) = infos
        AppliquerInfos(infos)
    End Sub

    Private Sub AppliquerInfos(infos As InfosFiche)
        LblFicheChargement.Visible = False
        LblBadgeAld.Visible = infos.Ald.EnCours
        ToolTip.SetToolTip(LblBadgeAld, If(infos.Ald.EnCours, infos.Ald.TexteDateFin, ""))
        Dim enCours = infos.Episode IsNot Nothing AndAlso infos.Episode.Id <> 0
        LblBadgeEpisode.Visible = enCours
        MajBoutonEpisode(infos.Episode)
    End Sub

    Private Sub MajBoutonEpisode(episode As Episode)
        If episode IsNot Nothing AndAlso episode.Id <> 0 Then
            Dim episodeDao As New EpisodeDao
            Dim TypeActiviteEpisode = episodeDao.GetItemTypeActiviteByCode(episode.TypeActivite)
            Dim description = "Un épisode de type : " & episode.Type & " " & TypeActiviteEpisode & " est en cours pour ce patient" &
                              vbCrLf & "Episode créé par un profil : " & episode.TypeProfil
            BtnEpisode.Text = "Épisode en cours"
            BtnEpisode.Font = New Font(Me.Font, FontStyle.Bold)
            BtnEpisode.ForeColor = CouleurAvertissement
            ToolTip.SetToolTip(BtnEpisode, description)
            ToolTip.SetToolTip(LblBadgeEpisode, description)
        Else
            BtnEpisode.Text = "Épisode"
            BtnEpisode.Font = Me.Font
            BtnEpisode.ForeColor = CouleurTexte
            ToolTip.SetToolTip(BtnEpisode, If(episode Is Nothing, "", "Ce patient n'a pas d'épisode en cours"))
        End If
    End Sub

    ''' <summary>Après une action sur le patient : son ALD et son épisode en cours peuvent avoir changé.</summary>
    Private Sub RelireInfosFiche(patient As LignePatient)
        If patient Is Nothing OrElse IsDisposed Then Return
        _infosFiche.Remove(patient.Id)
        If patient Is _patientFiche Then
            _patientFiche = Nothing
            AfficherFiche(patient)
        End If
    End Sub

    Private Sub RadPatientGridView_CellDoubleClick(sender As Object, e As GridViewCellEventArgs) Handles RadPatientGridView.CellDoubleClick
        If Not TypeOf e.Row Is GridViewDataRowInfo Then Return
        OuvrirPatientCourant()
    End Sub

    ''' <summary>Double clic ou Entrée sur une ligne : la synthèse, pour les profils médical et paramédical.</summary>
    Private Sub OuvrirPatientCourant()
        Dim patient = PatientCourant()
        If patient Is Nothing Then Return
        If patient IsNot _patientFiche Then AfficherFiche(patient)
        If _estSoignant Then
            Synthese()
        End If
    End Sub

    Private Function PatientFicheOuMessage() As LignePatient
        If _patientFiche Is Nothing Then
            Dialogue.Avertir("Sélectionnez d'abord un patient.")
        End If
        Return _patientFiche
    End Function

    Private Sub RadPatientGridView_MouseDown(sender As Object, e As MouseEventArgs) Handles RadPatientGridView.MouseDown
        ' Le clic droit choisit la ligne visée : le menu contextuel agit sur celle-ci.
        If e.Button <> MouseButtons.Right Then Return
        Dim element = RadPatientGridView.ElementTree.GetElementAtPoint(e.Location)
        Dim ligne = TryCast(element, GridDataRowElement)
        If ligne Is Nothing AndAlso element IsNot Nothing Then ligne = element.FindAncestor(Of GridDataRowElement)()
        If ligne IsNot Nothing Then RadPatientGridView.CurrentRow = ligne.RowInfo
    End Sub

    Private Sub ContextMenuStrip1_Opening(sender As Object, e As CancelEventArgs) Handles ContextMenuStrip1.Opening
        e.Cancel = PatientCourant() Is Nothing
    End Sub

#End Region

#Region "Mise en forme de la grille"

    Private Sub RadPatientGridView_ViewCellFormatting(sender As Object, e As CellFormattingEventArgs) Handles RadPatientGridView.ViewCellFormatting
        If TypeOf e.CellElement Is GridHeaderCellElement Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = GradientStyles.Solid
            e.CellElement.BackColor = CouleurFondClair
            e.CellElement.ForeColor = CouleurTexteSecondaire
            e.CellElement.Font = PoliceEntete
        End If
    End Sub

    Private Sub RadPatientGridView_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles RadPatientGridView.CellFormatting
        Dim patient = TryCast(e.Row.Tag, LignePatient)
        e.CellElement.DrawFill = True
        e.CellElement.GradientStyle = GradientStyles.Solid
        e.CellElement.BackColor = If(e.Row.IsCurrent OrElse e.Row.IsSelected, CouleurSelection, Color.White)
        e.CellElement.ForeColor = If(patient IsNot Nothing AndAlso patient.EstSorti, CouleurTexteDiscret, CouleurTexte)
        If e.Column.Name = "Nir" Then
            e.CellElement.Text = CritereRecherchePatient.FormaterNir(TryCast(e.CellElement.Value, String))
        End If
    End Sub

#End Region

#Region "Compteurs"

    ''' <summary>
    ''' Épisodes à valider et tâches à traiter, lus en parallèle hors du thread de
    ''' l'interface. En cas d'échec, le compteur disparaît : pas de boîte de dialogue
    ''' pour un simple nombre.
    ''' </summary>
    Private Async Function ActualiserCompteursAsync() As Task
        _numeroCompteurs += 1
        Dim numero = _numeroCompteurs
        Dim utilisateur = userLog
        Dim fonctions = If(utilisateur.LstFonction, New List(Of Fonction)).ToList()
        Dim filtreConnu = _filtreTaches

        Dim aValider = LectureParallele.Demarrer(Function() New EpisodeDao().GetNombreEnAttenteValidation())
        Dim taches = LectureParallele.Demarrer(
            Function()
                Dim filtre = If(filtreConnu, TacheDao.GetFiltreParDefaut(utilisateur))
                Return (Filtre:=filtre, Nombre:=New TacheDao().GetNombreTacheATraiter(fonctions, filtre))
            End Function)
        Try
            Await Task.WhenAll(aValider, taches)
        Catch
            'Chaque compteur est traité ci-dessous selon l'état de sa lecture
        End Try
        If IsDisposed OrElse numero <> _numeroCompteurs Then Return

        BtnNavAValider.Compteur = If(aValider.Status = TaskStatus.RanToCompletion, aValider.Result, -1)
        If taches.Status = TaskStatus.RanToCompletion Then
            _filtreTaches = taches.Result.Filtre
            BtnNavTaches.Compteur = taches.Result.Nombre
        Else
            BtnNavTaches.Compteur = -1
        End If
    End Function

#End Region

#Region "Actions sur le patient sélectionné"

    Private Sub BtnNouveauPatient_Click(sender As Object, e As EventArgs) Handles BtnNouveauPatient.Click
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using form As New RadFPatientDetailEdit
                Me.SelectedPatient = patientDao.GetPatient(0)
                form.SelectedPatientId = 0
                form.UtilisateurConnecte = userLog
                form.SelectedPatient = Me.SelectedPatient
                form.ShowDialog() 'Modal
                'Si le patient a été créé, on recharge la grid
                If form.CodeRetour = True Then
                    LancerRecherche(ModeRecherche.Forcee)
                End If
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFPatientDetailEdit))
        End Try

        Me.Enabled = True
    End Sub

    Private Sub BtnDetailPatient_Click(sender As Object, e As EventArgs) Handles BtnDetailPatient.Click
        Dim patient = PatientFicheOuMessage()
        If patient Is Nothing Then Return
        'Initialisation du patient sélectionné
        Dim patientId As Integer = patient.Id
        Me.SelectedPatient = patientDao.GetPatient(patientId)
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using form As New RadFPatientDetailEdit
                form.SelectedPatientId = patientId
                form.SelectedPatient = Me.SelectedPatient
                form.UtilisateurConnecte = userLog
                form.ShowDialog()
                'Si le patient a été modifié, on recharge la grid
                If form.CodeRetour = True Then
                    LancerRecherche(ModeRecherche.Forcee)
                End If
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFPatientDetailEdit))
        End Try

        Me.Enabled = True
    End Sub

    'Création des intervenants par défaut
    Private Sub CréerLesIntervenantsOasisParDéfautToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CréerLesIntervenantsOasisParDéfautToolStripMenuItem.Click
        Dim patient = PatientCourant()
        If patient Is Nothing Then Return
        Dim parcoursDao As New ParcoursDao
        parcoursDao.CreateIntervenantOasisByPatient(patient.Id, userLog)
    End Sub

    Private Sub BtnSynthese_Click(sender As Object, e As EventArgs) Handles BtnSynthese.Click
        Synthese()
    End Sub

    Private Sub Synthese()
        Dim patient = PatientFicheOuMessage()
        If patient Is Nothing Then Return
        'Création instance patient
        Dim patientId As Integer = patient.Id
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using form As New RadFSynthese
                Me.SelectedPatient = patientDao.GetPatient(patientId)
                form.SelectedPatient = Me.SelectedPatient
                form.UtilisateurConnecte = userLog
                form.EcranPrecedent = EnumAccesEcranPrecedent.SANS
                form.ShowDialog()
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFSynthese))
        End Try

        Me.Enabled = True
        RelireInfosFiche(patient)
    End Sub

    Private Sub BtnEpisode_Click(sender As Object, e As EventArgs) Handles BtnEpisode.Click
        Dim patient = PatientFicheOuMessage()
        If patient Is Nothing Then Return
        'Initialisation du patient sélectionné
        Dim patientId As Integer = patient.Id
        Me.SelectedPatient = patientDao.GetPatient(patientId)
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False
        EpisodeUtils.CallEpisode(SelectedPatient, 0, userLog, EnumAccesEcranPrecedent.SANS)
        Me.Enabled = True
        'L'épisode en cours a pu être créé ou clôturé
        RelireInfosFiche(patient)
    End Sub

    Private Sub BtnRendezVous_Click(sender As Object, e As EventArgs) Handles BtnRendezVous.Click
        Dim patient = PatientFicheOuMessage()
        If patient Is Nothing Then Return
        Dim patientId As Integer = patient.Id
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using form As New RadFPatientRendezVousListe
                Me.SelectedPatient = patientDao.GetPatient(patientId)
                form.SelectedPatient = Me.SelectedPatient
                form.ShowDialog() 'Modal
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFPatientRendezVousListe))
        End Try

        Me.Enabled = True
    End Sub

    Private Sub BtnLigneDeVie_Click(sender As Object, e As EventArgs) Handles BtnLigneDeVie.Click
        Dim patient = PatientFicheOuMessage()
        If patient Is Nothing Then Return
        Me.Enabled = False
        Cursor.Current = Cursors.WaitCursor
        Dim patientId As Integer = patient.Id
        Try
            Using vadFEpisodeListe As New RadFEpisodeLigneDeVie
                Me.SelectedPatient = patientDao.GetPatient(patientId)
                vadFEpisodeListe.SelectedPatient = Me.SelectedPatient
                vadFEpisodeListe.UtilisateurConnecte = userLog
                vadFEpisodeListe.EcranPrecedent = EnumAccesEcranPrecedent.SANS
                vadFEpisodeListe.ShowDialog()
            End Using
        Finally
            Me.Enabled = True
        End Try
        RelireInfosFiche(patient)
    End Sub

    Private Sub BtnVaccin_Click(sender As Object, e As EventArgs) Handles BtnVaccin.Click
        Dim patient = PatientFicheOuMessage()
        If patient Is Nothing Then Return
        Me.Enabled = False
        Cursor.Current = Cursors.WaitCursor
        Try
            Dim patientId As Integer = patient.Id
            Me.SelectedPatient = patientDao.GetPatient(patientId)

            Using radFCPV As New RadFCPV
                radFCPV.Patient = SelectedPatient
                radFCPV.ShowDialog()
            End Using
        Finally
            Cursor.Current = Cursors.Default
            Me.Enabled = True
        End Try
    End Sub

#End Region

#Region "Barre latérale"

    Private Sub BtnNavPatients_Click(sender As Object, e As EventArgs) Handles BtnNavPatients.Click
        InputNom.Select()
        InputNom.SelectAll()
    End Sub

    Private Sub BtnDeconnexion_Click(sender As Object, e As EventArgs) Handles BtnDeconnexion.Click
        Close()
    End Sub

    Private Sub BtnNavAdministration_Click(sender As Object, e As EventArgs) Handles BtnNavAdministration.Click
        Me.Cursor = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using vFMenuAdmin As New FrmMain
                Me.SelectedPatient = patientDao.GetPatient(0)
                vFMenuAdmin.ShowDialog() 'Modal
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(FrmMain))
        End Try

        Me.Enabled = True
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub BtnNavActivite_Click(sender As Object, e As EventArgs) Handles BtnNavActivite.Click
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using form As New RadFListeActions
                form.UserId = userLog.UtilisateurId
                form.ShowDialog()
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFListeActions))
        End Try

        Me.Enabled = True
    End Sub

    Private Async Sub BtnNavAValider_Click(sender As Object, e As EventArgs) Handles BtnNavAValider.Click
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using form As New RadFEpisodeEnAttenteValidation
                form.ShowDialog()
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFEpisodeEnAttenteValidation))
        End Try

        Me.Enabled = True
        Await ActualiserCompteursAsync()
    End Sub

    Private Async Sub BtnNavTaches_Click(sender As Object, e As EventArgs) Handles BtnNavTaches.Click
        Cursor.Current = Cursors.WaitCursor

        Try
            Me.Enabled = False
            Using form As New FrmTacheMain
                form.ShowDialog()
            End Using
        Catch err As Exception
            Dialogue.ErreurEcran(err, GetType(FrmTacheMain))
        Finally
            Me.Enabled = True
            Me.Cursor = Cursors.Default
        End Try
        Await ActualiserCompteursAsync()
    End Sub

    Private Sub BtnNavRdvEnCours_Click(sender As Object, e As EventArgs) Handles BtnNavRdvEnCours.Click
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using form As New RadFListeRendezVousEnCours
                form.ShowDialog()
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFListeRendezVousEnCours))
        End Try

        Me.Enabled = True
    End Sub

    Private Sub BtnNavSansRdv_Click(sender As Object, e As EventArgs) Handles BtnNavSansRdv.Click
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using form As New RadFListeIntervenantSansRDV
                form.ShowDialog()
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFListeIntervenantSansRDV))
        End Try

        Me.Enabled = True
    End Sub

    Private Sub BtnNavEpisodesEnCours_Click(sender As Object, e As EventArgs) Handles BtnNavEpisodesEnCours.Click
        Cursor.Current = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using form As New RadFEpisodeEnCoursListe
                form.ShowDialog()
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFEpisodeEnCoursListe))
        End Try

        Me.Enabled = True
    End Sub

    Private Sub BtnNavWiki_Click(sender As Object, e As EventArgs) Handles BtnNavWiki.Click
        'Récupération de l'URL du WiKi dans les paramètres de l'application
        Dim UriProcedureTutorielle As String = ConfigurationManager.AppSettings("UriProcedureTutorielle")
        If UriProcedureTutorielle = "" Then
            CreateLog("Paramètre application 'UriProcedureTutorielle' non trouvé !", "Procédure tutorielle", Log.EnumTypeLog.ERREUR.ToString, userLog)
            UriProcedureTutorielle = "http://wiki.synovora.com/doku.php?id="
        End If

        Dim MonURL As String
        MonURL = UriProcedureTutorielle
        Try
            Using form As New RadFWebBrowser
                form.Url = MonURL
                form.ShowDialog()
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFWebBrowser))
        End Try
    End Sub

    Private Sub BtnNavResultats_Click(sender As Object, e As EventArgs) Handles BtnNavResultats.Click
        Me.Cursor = Cursors.WaitCursor
        Me.Enabled = False

        Try
            Using frm As New FrmSousEpisodeReponseAttribution
                frm.ShowDialog()
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(FrmSousEpisodeReponseAttribution))
        End Try

        Me.Enabled = True
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub BtnNavRequetes_Click(sender As Object, e As EventArgs) Handles BtnNavRequetes.Click
        Try
            Using form As New RadFPatientRequestSelector
                form.ShowDialog() 'Modal
            End Using
        Catch ex As Exception
            Dialogue.ErreurEcran(ex, GetType(RadFPatientRequestSelector))
        End Try
    End Sub

#End Region

#Region "Types internes"

    ''' <summary>Un patient de la liste, tel que lu par la recherche (dates brutes de la base).</summary>
    Private NotInheritable Class LignePatient
        Public Id As Integer
        Public Nir As String = ""
        Public Prenom As String = ""
        Public Nom As String = ""
        Public DateNaissance As Date?
        Public LieuNaissance As String = ""
        Public DateEntree As Date?
        Public DateSortie As Date?
        Public SiteId As Long
        Public Site As String = ""

        Public ReadOnly Property EstSorti As Boolean
            Get
                Return DateSortie.HasValue AndAlso DateSortie.Value < Date.Now()
            End Get
        End Property

        Public Shared Function Depuis(ligne As DataRow) As LignePatient
            Dim patient As New LignePatient With {
                .Id = CInt(ligne("oa_patient_id")),
                .Prenom = Texte(ligne("oa_patient_prenom")),
                .Nom = Texte(ligne("oa_patient_nom")),
                .LieuNaissance = Texte(ligne("oa_patient_lieu_naissance")),
                .DateNaissance = DateOuRien(ligne("oa_patient_date_naissance")),
                .DateEntree = DateOuRien(ligne("oa_patient_date_entree_oasis")),
                .DateSortie = DateOuRien(ligne("oa_patient_date_sortie_oasis"))
            }
            Dim nir = ligne("oa_patient_nir")
            If nir IsNot DBNull.Value AndAlso CLng(nir) <> 0 Then patient.Nir = CLng(nir).ToString()
            Dim site = ligne("oa_patient_site_id")
            If site IsNot DBNull.Value AndAlso CLng(site) <> 0 Then
                patient.SiteId = CLng(site)
                patient.Site = If(Environnement.Table_site.GetSiteDescription(patient.SiteId), "")
            End If
            Return patient
        End Function

        Private Shared Function Texte(valeur As Object) As String
            Return If(valeur Is DBNull.Value OrElse valeur Is Nothing, "", valeur.ToString())
        End Function

        Private Shared Function DateOuRien(valeur As Object) As Date?
            If valeur Is DBNull.Value OrElse valeur Is Nothing Then Return Nothing
            Return CDate(valeur)
        End Function
    End Class

    Private NotInheritable Class InfosFiche
        Public Ald As (EnCours As Boolean, TexteDateFin As String)
        Public Episode As Episode
    End Class

#End Region

End Class

''' <summary>
''' Entrée de la barre latérale : icône (police Segoe MDL2 Assets, si elle est
''' installée), libellé et compteur facultatif dans une pastille.
''' </summary>
<ToolboxItem(False)>
Public Class BoutonNavigation
    Inherits Button

    Private Shared ReadOnly PoliceIcones As Font = CreerPoliceIcones()
    Private Shared ReadOnly CouleurTexte As Color = Color.FromArgb(33, 37, 41)
    Private Shared ReadOnly CouleurIcone As Color = Color.FromArgb(94, 100, 110)
    Private Shared ReadOnly CouleurAccent As Color = Color.FromArgb(15, 110, 133)
    Private Shared ReadOnly CouleurSurvol As Color = Color.FromArgb(233, 236, 239)
    Private Shared ReadOnly CouleurSelection As Color = Color.FromArgb(220, 238, 242)
    Private Shared ReadOnly CouleurPastille As Color = Color.FromArgb(28, 151, 175)

    Private _survol As Boolean
    Private _compteur As Integer = -1
    Private _selectionne As Boolean
    Private _glyphe As String = ""

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint, True)
        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        Cursor = Cursors.Hand
        Font = New Font("Segoe UI", 9.0F)
        TextAlign = ContentAlignment.MiddleLeft
    End Sub

    Private Shared Function CreerPoliceIcones() As Font
        If FontFamily.Families.Any(Function(f) f.Name = "Segoe MDL2 Assets") Then
            Return New Font("Segoe MDL2 Assets", 11.0F)
        End If
        Return Nothing
    End Function

    ''' <summary>Caractère de la police Segoe MDL2 Assets dessiné avant le libellé.</summary>
    <Category("Apparence"), DefaultValue("")>
    Public Property Glyphe As String
        Get
            Return _glyphe
        End Get
        Set(value As String)
            _glyphe = If(value, "")
            Invalidate()
        End Set
    End Property

    ''' <summary>Écran en cours : fond et texte accentués.</summary>
    <Category("Apparence"), DefaultValue(False)>
    Public Property Selectionne As Boolean
        Get
            Return _selectionne
        End Get
        Set(value As Boolean)
            _selectionne = value
            Invalidate()
        End Set
    End Property

    ''' <summary>Nombre affiché dans la pastille ; rien en dessous de 1.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Compteur As Integer
        Get
            Return _compteur
        End Get
        Set(value As Integer)
            _compteur = value
            AccessibleDescription = If(value > 0, value.ToString(), Nothing)
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _survol = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _survol = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Dim fond = If(_selectionne, CouleurSelection, If(_survol, CouleurSurvol, If(Parent IsNot Nothing, Parent.BackColor, BackColor)))
        Using pinceau As New SolidBrush(fond)
            g.FillRectangle(pinceau, ClientRectangle)
        End Using

        Dim texte = If(_selectionne, CouleurAccent, CouleurTexte)
        Dim x = 10
        If PoliceIcones IsNot Nothing AndAlso _glyphe <> "" Then
            TextRenderer.DrawText(g, _glyphe, PoliceIcones, New Rectangle(x, 0, 22, Height),
                                  If(_selectionne, CouleurAccent, CouleurIcone),
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
            x += 30
        End If

        Dim largeurPastille = 0
        If _compteur > 0 Then
            Dim libelle = If(_compteur > 999, "999+", _compteur.ToString())
            Using police As New Font(Font, FontStyle.Bold)
                Dim taille = TextRenderer.MeasureText(g, libelle, police, Size.Empty, TextFormatFlags.NoPadding)
                largeurPastille = Math.Max(22, taille.Width + 12)
                Dim pastille As New Rectangle(Width - largeurPastille - 10, (Height - 20) \ 2, largeurPastille, 20)
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                Using chemin = Arrondi(pastille, 10), pinceau As New SolidBrush(CouleurPastille)
                    g.FillPath(pinceau, chemin)
                End Using
                g.SmoothingMode = Drawing2D.SmoothingMode.Default
                TextRenderer.DrawText(g, libelle, police, pastille, Color.White,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
            End Using
        End If

        Dim zoneTexte As New Rectangle(x, 0, Width - x - largeurPastille - 14, Height)
        Using police As New Font(Font, If(_selectionne, FontStyle.Bold, FontStyle.Regular))
            TextRenderer.DrawText(g, Text, police, zoneTexte, texte,
                                  TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        End Using

        If Focused AndAlso ShowFocusCues Then
            ControlPaint.DrawFocusRectangle(g, New Rectangle(2, 2, Width - 4, Height - 4))
        End If
    End Sub

    Private Shared Function Arrondi(r As Rectangle, rayon As Integer) As Drawing2D.GraphicsPath
        Dim chemin As New Drawing2D.GraphicsPath()
        Dim d = rayon * 2
        chemin.AddArc(r.X, r.Y, d, d, 180, 90)
        chemin.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        chemin.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        chemin.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        chemin.CloseFigure()
        Return chemin
    End Function

End Class

''' <summary>
''' Fine barre d'attente indéterminée aux couleurs d'Oasis (celle de l'écran de
''' connexion) : un segment parcourt la largeur tant que EnMarche est vrai.
''' </summary>
<ToolboxItem(False)>
Public Class BarreActivite
    Inherits Control

    Private ReadOnly _minuterie As New System.Windows.Forms.Timer With {.Interval = 20}
    Private _position As Single
    Private _enMarche As Boolean

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        SetStyle(ControlStyles.Selectable, False)
        BackColor = Color.Transparent
        AddHandler _minuterie.Tick, AddressOf Avancer
    End Sub

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property EnMarche As Boolean
        Get
            Return _enMarche
        End Get
        Set(value As Boolean)
            If value = _enMarche Then Return
            _enMarche = value
            _position = 0
            _minuterie.Enabled = value
            Invalidate()
        End Set
    End Property

    Private Sub Avancer(sender As Object, e As EventArgs)
        _position += 0.012F
        If _position > 1.0F Then _position = 0
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If Not _enMarche OrElse Width <= 0 Then Return
        Using fond As New SolidBrush(Color.FromArgb(220, 238, 242))
            e.Graphics.FillRectangle(fond, ClientRectangle)
        End Using
        Dim largeurSegment = Math.Max(24, CInt(Width * 0.3))
        Dim x = CInt((Width + largeurSegment) * _position) - largeurSegment
        Using segment As New SolidBrush(Color.FromArgb(28, 151, 175))
            e.Graphics.FillRectangle(segment, New Rectangle(x, 0, largeurSegment, Height))
        End Using
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _minuterie.Dispose()
        MyBase.Dispose(disposing)
    End Sub

End Class
