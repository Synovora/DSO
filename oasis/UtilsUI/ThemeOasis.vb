Imports Telerik.WinControls
Imports Telerik.WinControls.Primitives
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Localization

''' <summary>
''' Couleurs de l'interface d'Oasis. Toute couleur d'un écran vient d'ici : ne pas
''' écrire de Color.FromArgb dans un formulaire.
''' </summary>
Public NotInheritable Class Palette

    Private Sub New()
    End Sub

    ' Marque
    Public Shared ReadOnly Accent As Color = Color.FromArgb(28, 151, 175)
    Public Shared ReadOnly AccentFonce As Color = Color.FromArgb(19, 111, 130)
    Public Shared ReadOnly AccentTexte As Color = Color.FromArgb(15, 110, 133)
    Public Shared ReadOnly AccentClair As Color = Color.FromArgb(220, 238, 242)

    ' Textes
    Public Shared ReadOnly Texte As Color = Color.FromArgb(33, 37, 41)
    Public Shared ReadOnly TexteSecondaire As Color = Color.FromArgb(94, 100, 110)

    ' Surfaces
    Public Shared ReadOnly Surface As Color = Color.White
    Public Shared ReadOnly Fond As Color = Color.FromArgb(246, 248, 250)
    Public Shared ReadOnly Survol As Color = Color.FromArgb(233, 236, 239)
    Public Shared ReadOnly Bordure As Color = Color.FromArgb(222, 226, 230)
    Public Shared ReadOnly BordureBouton As Color = Color.FromArgb(206, 212, 218)

    ' Alerte clinique (ALD, allergie, contre-indication) : contraste de 5,9 sur blanc
    Public Shared ReadOnly Alerte As Color = Color.FromArgb(200, 30, 30)
    Public Shared ReadOnly FondAlerte As Color = Color.FromArgb(252, 235, 235)

End Class

''' <summary>
''' Apparence commune à tous les écrans, appliquée par FormulaireOasis juste avant
''' le Load de chaque formulaire.
'''
''' Deux étages :
''' - le thème Telerik « Fluent », dont l'accent est ramené au bleu-vert d'Oasis ;
''' - une passe sur les contrôles, qui remplace les couleurs et la police de
'''   l'ancienne interface écrites dans les fichiers Designer. Seules ces valeurs
'''   précises sont remplacées : un écran déjà refait n'est pas modifié.
'''
''' La passe a lieu AVANT le Load : une couleur posée par le code d'un écran selon les
''' données (alerte, valeur hors norme, traitement arrêté…) est donc toujours conservée.
''' </summary>
Public NotInheritable Class ThemeOasis

    Private Const NomTheme As String = "Fluent"
    Private Const PoliceCourante As String = "Segoe UI"
    Private Const PoliceForte As String = "Segoe UI Semibold"
    Private Const HauteurLigneGrille As Integer = 26
    Private Const HauteurEnteteGrille As Integer = 28
    Private Shared ReadOnly TailleCoche As New Size(14, 14)

    Private Shared ReadOnly PoliceBase As New Font(PoliceCourante, 8.25F)
    Private Shared ReadOnly PoliceEnteteGrille As New Font(PoliceForte, 8.25F)
    Private Shared _initialise As Boolean
    Private Shared ReadOnly _polices As New Dictionary(Of String, Font)

    Private Shared ReadOnly _fondsHistoriques As New HashSet(Of Integer) From {
        Color.FromArgb(191, 219, 255).ToArgb(),
        Color.FromArgb(178, 207, 250).ToArgb(),
        Color.FromArgb(233, 240, 249).ToArgb()
    }

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Charge le thème, une fois par session. Appelé par le constructeur de
    ''' FormulaireOasis, donc avant la création du premier contrôle.
    ''' </summary>
    Public Shared Sub Initialiser()
        If _initialise Then Return
        _initialise = True
        Dim chargement As New Telerik.WinControls.Themes.FluentTheme()
        RemplacerAccent(ThemeRepository.FindTheme(NomTheme))
        ThemeResolutionService.ApplicationThemeName = NomTheme
        ToolStripManager.Renderer = New RenduMenus()
        ' Pour les écrans qui ne le font pas eux-mêmes (« No data to display »)
        RadGridLocalizationProvider.CurrentProvider = New FrenchRadGridViewLocalizationProvider()
    End Sub

    ''' <summary>L'accent de Fluent (0,153,188) et ses nuances deviennent ceux du logo.</summary>
    Private Shared Sub RemplacerAccent(theme As Theme)
        If theme Is Nothing Then Return
        Dim nuances As New Dictionary(Of Integer, Color) From {
            {Color.FromArgb(0, 153, 188).ToArgb(), Palette.Accent},
            {Color.FromArgb(0, 135, 164).ToArgb(), Palette.AccentFonce},
            {Color.FromArgb(0, 191, 232).ToArgb(), Color.FromArgb(96, 184, 202)},
            {Color.FromArgb(21, 215, 255).ToArgb(), Color.FromArgb(141, 205, 218)}
        }
        For Each depot In theme.Repositories
            For Each reglage In depot.Settings
                RemplacerNuance(reglage, nuances)
            Next
        Next
        For Each groupe In theme.StyleGroups
            For Each ensemble In groupe.PropertySettingGroups
                For Each reglage In ensemble.PropertySettings
                    RemplacerNuance(reglage, nuances)
                Next
            Next
        Next
    End Sub

    Private Shared Sub RemplacerNuance(reglage As PropertySetting, nuances As Dictionary(Of Integer, Color))
        If Not TypeOf reglage.Value Is Color Then Return
        Dim nouvelle As Color
        If nuances.TryGetValue(CType(reglage.Value, Color).ToArgb(), nouvelle) Then reglage.Value = nouvelle
    End Sub

    ''' <summary>Met un formulaire et tous ses contrôles à l'apparence commune.</summary>
    Public Shared Sub Appliquer(formulaire As Form)
        formulaire.SuspendLayout()
        Try
            If EstFondHistorique(formulaire.BackColor) OrElse formulaire.BackColor = SystemColors.Control Then
                formulaire.BackColor = Palette.Fond
            End If
            AppliquerPoliceParDefaut(formulaire)
            Dim principalTrouve = False
            AppliquerAuxEnfants(formulaire, principalTrouve)
        Finally
            formulaire.ResumeLayout(True)
        End Try
    End Sub

    Private Shared Sub AppliquerAuxEnfants(parent As Control, ByRef principalTrouve As Boolean)
        For Each enfant As Control In parent.Controls
            AppliquerPolice(enfant)
            AppliquerCouleurs(enfant)

            If TypeOf enfant Is RadGridView Then
                AppliquerGrille(DirectCast(enfant, RadGridView))
                Continue For   ' ses contrôles internes sont ceux de Telerik
            ElseIf TypeOf enfant Is RadButton Then
                Dim bouton = DirectCast(enfant, RadButton)
                If Not principalTrouve AndAlso EstActionPrincipale(bouton) Then
                    principalTrouve = True
                    RendrePrincipal(bouton)
                Else
                    RendreSecondaire(bouton)
                End If
                Continue For
            ElseIf TypeOf enfant Is RadCheckBox Then
                ReduireCoche(DirectCast(enfant, RadCheckBox).ButtonElement.CheckMarkPrimitive)
                AccorderAuBloc(enfant)
                Continue For
            ElseIf TypeOf enfant Is RadRadioButton Then
                ReduireCoche(DirectCast(enfant, RadRadioButton).ButtonElement.CheckMarkPrimitive)
                AccorderAuBloc(enfant)
                Continue For
            ElseIf TypeOf enfant Is Label Then
                If EstPastilleAlerte(enfant) Then
                    RendrePastilleAlerte(enfant)
                ElseIf enfant.Name = "LblPatientNom" OrElse enfant.Name = "LblPatientPrenom" Then
                    enfant.Font = ObtenirPolice(New Font(enfant.Font, FontStyle.Bold))
                End If
                Continue For
            ElseIf TypeOf enfant Is RadGroupBox Then
                AppliquerPoliceParDefaut(enfant)
                AppliquerGroupe(DirectCast(enfant, RadGroupBox))
            ElseIf TypeOf enfant Is RadPanel OrElse TypeOf enfant Is SplitPanel Then
                AppliquerPoliceParDefaut(enfant)
            ElseIf TypeOf enfant Is Button Then
                AppliquerBouton(DirectCast(enfant, Button), principalTrouve)
            ElseIf TypeOf enfant Is DataGridView Then
                AppliquerGrilleStandard(DirectCast(enfant, DataGridView))
                Continue For
            End If

            If enfant.HasChildren Then AppliquerAuxEnfants(enfant, principalTrouve)
        Next
    End Sub

    ' --- Police ---------------------------------------------------------------

    ''' <summary>
    ''' Microsoft Sans Serif devient Segoe UI à taille égale : à 8,25 points les deux
    ''' ont le même encombrement (6 × 13), les mises en page fixes ne bougent pas.
    ''' Le gras devient Semibold, moins large que l'ancien gras.
    ''' </summary>
    Private Shared Sub AppliquerPolice(controle As Control)
        Dim police = controle.Font
        Dim nom = police.Name
        If nom <> "Microsoft Sans Serif" AndAlso nom <> "Calibri" AndAlso nom <> "Tahoma" Then Return
        ' Une police héritée suit celle du parent, déjà traitée : ne rien figer.
        If controle.Parent IsNot Nothing AndAlso controle.Parent.Font Is police Then Return
        controle.Font = ObtenirPolice(police)
    End Sub

    ''' <summary>
    ''' Un conteneur sans police propre reçoit celle, plus grande, de Fluent, et la
    ''' transmet à ses libellés. On lui donne la taille pour laquelle il a été dessiné.
    ''' </summary>
    Private Shared Sub AppliquerPoliceParDefaut(conteneur As Control)
        Dim propriete = System.ComponentModel.TypeDescriptor.GetProperties(conteneur)("Font")
        If propriete Is Nothing OrElse propriete.ShouldSerializeValue(conteneur) Then Return
        Dim formulaire = TryCast(conteneur, Form)
        ' La mise à l'échelle est déjà faite : changer la police ne doit pas la refaire.
        If formulaire IsNot Nothing Then formulaire.AutoScaleMode = AutoScaleMode.None
        conteneur.Font = PoliceBase
    End Sub

    Private Shared Function ObtenirPolice(ancienne As Font) As Font
        Dim cle = ancienne.SizeInPoints.ToString("0.00") & "/" & CInt(ancienne.Style)
        Dim police As Font = Nothing
        If Not _polices.TryGetValue(cle, police) Then
            ' Jamais libérées : partagées par tous les écrans, une poignée par session.
            If ancienne.Bold Then
                police = New Font(PoliceForte, ancienne.SizeInPoints, ancienne.Style And Not FontStyle.Bold)
            Else
                police = New Font(PoliceCourante, ancienne.SizeInPoints, ancienne.Style)
            End If
            _polices(cle) = police
        End If
        Return police
    End Function

    ' --- Couleurs -------------------------------------------------------------

    Private Shared Function EstFondHistorique(couleur As Color) As Boolean
        Return couleur = SystemColors.GradientInactiveCaption OrElse
               couleur = SystemColors.GradientActiveCaption OrElse
               couleur = SystemColors.ActiveCaption OrElse
               _fondsHistoriques.Contains(couleur.ToArgb())
    End Function

    Private Shared Sub AppliquerCouleurs(controle As Control)
        ' Une couleur héritée vient d'un parent déjà traité : seules restent à remplacer
        ' celles écrites sur le contrôle lui-même.
        If EstFondHistorique(controle.BackColor) Then
            If TypeOf controle Is Label OrElse TypeOf controle Is CheckBox OrElse TypeOf controle Is RadioButton Then
                controle.BackColor = Color.Transparent
            Else
                controle.BackColor = Palette.Surface
            End If
        End If

        Dim texte = controle.ForeColor
        If texte = Color.Black Then
            controle.ForeColor = Palette.Texte
        ElseIf texte = Color.DarkBlue OrElse texte = Color.MediumBlue Then
            controle.ForeColor = Palette.AccentTexte
        ElseIf texte = Color.DarkRed AndAlso TypeOf controle Is Label Then
            ' Rouge foncé : simple mise en valeur (âge, profil, nombre de lignes lues), jamais une alerte.
            controle.ForeColor = Palette.Texte
        ElseIf texte = Color.Red OrElse texte = Color.OrangeRed OrElse texte = Color.DarkRed OrElse texte = Color.Crimson Then
            ' Le rouge est réservé aux alertes : l'identité du patient n'en est pas une.
            controle.ForeColor = If(EstIdentite(controle), Palette.Texte, Palette.Alerte)
        End If
    End Sub

    Private Shared Function EstIdentite(controle As Control) As Boolean
        Return TypeOf controle Is Label AndAlso
               (controle.Name.StartsWith("LblPatient", StringComparison.OrdinalIgnoreCase) OrElse
                controle.Name.StartsWith("LblDateNaissance", StringComparison.OrdinalIgnoreCase))
    End Function

    ''' <summary>ALD, allergies, contre-indications, patient hors dispositif : visibles d'un coup d'œil.</summary>
    Private Shared Function EstPastilleAlerte(controle As Control) As Boolean
        If controle.ForeColor <> Palette.Alerte Then Return False
        ' Le nom du contrôle varie d'un écran à l'autre, le libellé non.
        Dim libelle = controle.Text.Trim()
        Return libelle = "ALD" OrElse
               libelle.StartsWith("Allergie", StringComparison.OrdinalIgnoreCase) OrElse
               libelle.StartsWith("Contre-indication", StringComparison.OrdinalIgnoreCase) OrElse
               controle.Name = "LblNonOasis"
    End Function

    Private Shared Sub RendrePastilleAlerte(controle As Control)
        controle.BackColor = Palette.FondAlerte
        controle.Font = ObtenirPolice(New Font(PoliceCourante, 8.25F, FontStyle.Bold))
    End Sub

    ' --- Contrôles ------------------------------------------------------------

    Private Shared Sub AppliquerGrille(grille As RadGridView)
        If EstFondHistorique(grille.BackColor) Then grille.BackColor = Palette.Surface
        ' Fluent prévoit des lignes de 36 pixels : trop peu de lignes visibles pour un dossier.
        Dim table = grille.TableElement
        If table IsNot Nothing Then
            table.RowHeight = HauteurLigneGrille
            table.TableHeaderHeight = HauteurEnteteGrille
        End If
        ' Fluent agrandit la police des grilles, ce qui tronque des colonnes prévues pour 8,25 points.
        grille.Font = PoliceBase
        AddHandler grille.ViewCellFormatting, AddressOf MettreEnFormeEntete
        ' Les en-têtes sont déjà mis en forme à ce stade : les refaire avec ce qui précède.
        If table IsNot Nothing Then table.Update(GridUINotifyAction.Reset)
    End Sub

    ''' <summary>En-têtes de colonnes gris clair, comme sur la liste des patients. Les lignes ne sont pas touchées.</summary>
    Private Shared Sub MettreEnFormeEntete(sender As Object, e As CellFormattingEventArgs)
        If Not TypeOf e.CellElement Is GridHeaderCellElement Then Return
        e.CellElement.DrawFill = True
        e.CellElement.GradientStyle = GradientStyles.Solid
        e.CellElement.BackColor = Palette.Fond
        e.CellElement.ForeColor = Palette.TexteSecondaire
        e.CellElement.Font = PoliceEnteteGrille
    End Sub

    Private Shared Sub AppliquerGroupe(groupe As RadGroupBox)
        groupe.GroupBoxElement.Content.BackColor = Palette.Surface
        Dim entete = groupe.GroupBoxElement.Header
        If entete.TextPrimitive IsNot Nothing Then
            ' Certains Designer écrivent la couleur sur le texte lui-même.
            entete.TextPrimitive.ForeColor = Palette.AccentTexte
        End If
        For Each fond In entete.ChildrenHierarchy.OfType(Of FillPrimitive)()
            If EstFondHistorique(fond.BackColor) Then
                fond.BackColor = Palette.Surface
                fond.GradientStyle = GradientStyles.Solid
            End If
        Next
    End Sub

    ''' <summary>Une seule action mise en avant par écran : celle qui enregistre.</summary>
    Private Shared Function EstActionPrincipale(bouton As Control) As Boolean
        Dim libelle = bouton.Text.Trim()
        Return libelle.StartsWith("Valider", StringComparison.CurrentCultureIgnoreCase) OrElse
               libelle.StartsWith("Enregistrer", StringComparison.CurrentCultureIgnoreCase)
    End Function

    ''' <summary>
    ''' Bouton blanc à bordure fine. Sa couleur de texte n'est pas imposée : des écrans
    ''' la passent au rouge pour signaler une action attendue.
    ''' </summary>
    Private Shared Sub RendreSecondaire(bouton As RadButton)
        AjusterBouton(bouton)
        Dim element = bouton.ButtonElement
        element.SetThemeValueOverride(FillPrimitive.BackColorProperty, Palette.Surface, "", GetType(FillPrimitive))
        element.SetThemeValueOverride(FillPrimitive.BackColorProperty, Palette.Survol, "MouseOver", GetType(FillPrimitive))
        element.SetThemeValueOverride(FillPrimitive.BackColorProperty, Palette.AccentClair, "Pressed", GetType(FillPrimitive))
        element.ShowBorder = True
        element.BorderElement.Visibility = ElementVisibility.Visible   ' masquée par Fluent
        element.BorderElement.BoxStyle = BorderBoxStyle.SingleBorder
        element.BorderElement.Width = 1
        element.BorderElement.ForeColor = Palette.BordureBouton
        element.BorderElement.GradientStyle = GradientStyles.Solid
    End Sub

    ''' <summary>Fluent ajoute des marges qui tronquent les libellés de nos boutons, dessinés au plus juste.</summary>
    Private Shared Sub AjusterBouton(bouton As RadButton)
        bouton.ButtonElement.Padding = Padding.Empty
        bouton.ButtonElement.TextElement.Margin = Padding.Empty
    End Sub

    ''' <summary>Bouton plein, à la couleur d'accent. Son état désactivé reste celui du thème.</summary>
    Public Shared Sub RendrePrincipal(bouton As RadButton)
        AjusterBouton(bouton)
        If bouton.ForeColor = Palette.Alerte Then bouton.ForeColor = Color.White
        For Each etat In {"", "IsDefault", "ContainsFocus", "ContainsFocus.IsDefault"}
            Remplir(bouton.ButtonElement, Palette.Accent, etat)
        Next
        For Each etat In {"MouseOver", "Pressed", "MouseOver.IsDefault", "MouseOver.Pressed"}
            Remplir(bouton.ButtonElement, Palette.AccentFonce, etat)
        Next
    End Sub

    Private Shared Sub Remplir(element As RadButtonElement, couleur As Color, etat As String)
        Dim fond = GetType(FillPrimitive)
        element.SetThemeValueOverride(FillPrimitive.BackColorProperty, couleur, etat, fond)
        element.SetThemeValueOverride(FillPrimitive.GradientStyleProperty, GradientStyles.Solid, etat, fond)
        element.SetThemeValueOverride(VisualElement.ForeColorProperty, Color.White, etat, GetType(TextPrimitive))
    End Sub

    ''' <summary>Fluent dessine des cases de 18 pixels ; nos lignes de filtres en prévoient 14.</summary>
    Private Shared Sub ReduireCoche(coche As RadElement)
        coche.MinSize = TailleCoche
        coche.MaxSize = TailleCoche
    End Sub

    ''' <summary>
    ''' Des cases de filtre sont posées sur un bloc sans en être les enfants : elles
    ''' prendraient le fond de la fenêtre au lieu de celui du bloc.
    ''' </summary>
    Private Shared Sub AccorderAuBloc(coche As Control)
        Dim surUnBloc = coche.Parent.Controls.OfType(Of RadGroupBox)().Any(Function(bloc) bloc.Bounds.IntersectsWith(coche.Bounds))
        If surUnBloc Then coche.BackColor = Palette.Surface
    End Sub

    Private Shared Sub AppliquerBouton(bouton As Button, ByRef principalTrouve As Boolean)
        If bouton.FlatStyle = FlatStyle.Flat Then Return   ' déjà dessiné par son écran
        bouton.FlatStyle = FlatStyle.Flat
        If Not principalTrouve AndAlso EstActionPrincipale(bouton) Then
            principalTrouve = True
            bouton.BackColor = Palette.Accent
            bouton.ForeColor = Color.White
            bouton.FlatAppearance.BorderColor = Palette.Accent
            bouton.FlatAppearance.MouseOverBackColor = Palette.AccentFonce
            bouton.FlatAppearance.MouseDownBackColor = Palette.AccentFonce
            Return
        End If
        bouton.BackColor = Palette.Surface
        bouton.FlatAppearance.BorderColor = Palette.BordureBouton
        bouton.FlatAppearance.MouseOverBackColor = Palette.Survol
        bouton.FlatAppearance.MouseDownBackColor = Palette.AccentClair
    End Sub

    Private Shared Sub AppliquerGrilleStandard(grille As DataGridView)
        grille.BackgroundColor = Palette.Surface
        grille.BorderStyle = BorderStyle.None
        grille.GridColor = Palette.Bordure
        grille.EnableHeadersVisualStyles = False
        grille.ColumnHeadersDefaultCellStyle.BackColor = Palette.Fond
        grille.ColumnHeadersDefaultCellStyle.ForeColor = Palette.TexteSecondaire
        grille.DefaultCellStyle.SelectionBackColor = Palette.AccentClair
        grille.DefaultCellStyle.SelectionForeColor = Palette.Texte
    End Sub

    ''' <summary>Menus contextuels et barres d'outils : plats, blancs, survol à l'accent clair.</summary>
    Private NotInheritable Class RenduMenus
        Inherits ToolStripProfessionalRenderer

        Public Sub New()
            MyBase.New(New CouleursMenus())
            RoundedEdges = False
        End Sub
    End Class

    Private NotInheritable Class CouleursMenus
        Inherits ProfessionalColorTable

        Public Overrides ReadOnly Property ToolStripDropDownBackground As Color = Palette.Surface
        Public Overrides ReadOnly Property ImageMarginGradientBegin As Color = Palette.Surface
        Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color = Palette.Surface
        Public Overrides ReadOnly Property ImageMarginGradientEnd As Color = Palette.Surface
        Public Overrides ReadOnly Property MenuBorder As Color = Palette.Bordure
        Public Overrides ReadOnly Property MenuItemBorder As Color = Palette.AccentClair
        Public Overrides ReadOnly Property MenuItemSelected As Color = Palette.AccentClair
        Public Overrides ReadOnly Property SeparatorDark As Color = Palette.Bordure
        Public Overrides ReadOnly Property SeparatorLight As Color = Palette.Surface
        Public Overrides ReadOnly Property ToolStripGradientBegin As Color = Palette.Fond
        Public Overrides ReadOnly Property ToolStripGradientMiddle As Color = Palette.Fond
        Public Overrides ReadOnly Property ToolStripGradientEnd As Color = Palette.Fond
        Public Overrides ReadOnly Property ToolStripBorder As Color = Palette.Bordure
        Public Overrides ReadOnly Property ButtonSelectedHighlight As Color = Palette.AccentClair
        Public Overrides ReadOnly Property ButtonSelectedBorder As Color = Palette.AccentClair
    End Class

End Class
