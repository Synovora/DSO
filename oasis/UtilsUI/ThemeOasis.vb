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

    ' États : en attente ou à surveiller, fait ou valide, masqué
    Public Shared ReadOnly Attention As Color = Color.FromArgb(166, 84, 0)
    Public Shared ReadOnly FondAttention As Color = Color.FromArgb(252, 234, 210)
    Public Shared ReadOnly Succes As Color = Color.FromArgb(28, 117, 68)
    Public Shared ReadOnly FondSucces As Color = Color.FromArgb(218, 241, 227)
    Public Shared ReadOnly Masque As Color = Color.FromArgb(72, 104, 168)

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
    Private Const TailleIcone As Integer = 16
    Private Const EspaceIcone As Integer = 6
    Private Shared ReadOnly TailleCoche As New Size(14, 14)

    Private Shared ReadOnly PoliceBase As New Font(PoliceCourante, 8.25F)
    Private Shared ReadOnly PoliceEnteteGrille As New Font(PoliceForte, 8.25F)
    Private Shared _initialise As Boolean
    Private Shared ReadOnly _polices As New Dictionary(Of String, Font)
    Private Shared ReadOnly BordureCoche As Color = Color.FromArgb(110, 118, 128)
    Private Shared ReadOnly _doubleTampon As Reflection.PropertyInfo =
        GetType(Control).GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
    Private Shared ReadOnly _icones As New System.Runtime.CompilerServices.ConditionalWeakTable(Of Bitmap, Bitmap)

    Private Shared ReadOnly _fondsHistoriques As New HashSet(Of Integer) From {
        Color.FromArgb(191, 219, 255).ToArgb(),
        Color.FromArgb(178, 207, 250).ToArgb(),
        Color.FromArgb(233, 240, 249).ToArgb(),
        Color.Bisque.ToArgb(), Color.Thistle.ToArgb(), Color.Cornsilk.ToArgb(), Color.AntiqueWhite.ToArgb(),
        SystemColors.Info.ToArgb()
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
            If EstFondHistorique(formulaire.BackColor) OrElse EstGrisNeutre(formulaire.BackColor) Then
                formulaire.BackColor = Palette.Fond
            End If
            ' Transmise à tous les libellés : un rouge ici faisait passer chaque intitulé pour une alerte.
            If formulaire.ForeColor <> Palette.Texte Then formulaire.ForeColor = Palette.Texte
            AppliquerPoliceParDefaut(formulaire)
            Alignement.NommerBoutons(formulaire)
            AppliquerAuxEnfants(formulaire, TrouverPrincipal(formulaire))
            Alignement.Aligner(formulaire)
            Alignement.RemplirGrilles(formulaire)
            ViderExemples(formulaire)
        Finally
            formulaire.ResumeLayout(True)
        End Try
    End Sub

    ''' <summary>
    ''' Les écrans ont été dessinés avec un patient d'exemple. Si une valeur manque ou si le
    ''' chargement échoue, mieux vaut un blanc que les coordonnées de quelqu'un d'autre.
    ''' </summary>
    Private Shared Sub ViderExemples(formulaire As Control)
        For Each libelle In Descendants(formulaire).OfType(Of Label)()
            Dim texte = libelle.Text.Trim()
            If _exemples.Contains(texte) OrElse texte.StartsWith("RHODODENDRON", StringComparison.Ordinal) OrElse Text.RegularExpressions.Regex.IsMatch(texte, "^(\d{2}[-./]\d{2}[-./]\d{4}|(Label|CheckBox)\d+|Lbl\w+)$") Then libelle.Text = ""
        Next
    End Sub

    Private Shared ReadOnly _exemples As New HashSet(Of String) From {
        ".", "Jean-Pierre", "Jean-Paul", "Durand", "Stéphane Durand", "Georges Moustaki", "DR Jean Servier", "CHU Bayonne",
        "35 ans", "20 ans", "Masculin", "1840675370367", "126344578141", "12345678", "3 rue de la république", "adresse 2", "71250",
        "Lournand", "Cluny", "Auxerre", "0288425678", "0968542357", "Brûlure", "comprime pellicule", "ACCORD HEALTHCARE FRANCE",
        "43", "orale", "60002283", "60005856", "99999999", "1601275125143", "11:11", "granules et  solution en gouttes en gouttes",
        "TRAMADOL EG L.P. 200 mg, comprime a liberation prolongee", "ANASTROZOLE ACCORD 1 mg, comprime pellicule",
        "Utilisateur en création", "Utilisateur en modification"
    }

    Private Shared Sub AppliquerAuxEnfants(parent As Control, principal As Control)
        For Each enfant As Control In parent.Controls
            AppliquerPolice(enfant)
            AppliquerCouleurs(enfant)

            If TypeOf enfant Is RadGridView Then
                AppliquerGrille(DirectCast(enfant, RadGridView))
                Continue For   ' ses contrôles internes sont ceux de Telerik
            ElseIf TypeOf enfant Is RadButton Then
                Dim bouton = DirectCast(enfant, RadButton)
                If bouton Is principal Then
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
            ElseIf TypeOf enfant Is RadLabel Then
                enfant.BackColor = Color.Transparent
                Continue For
            ElseIf TypeOf enfant Is RadGroupBox Then
                AppliquerPoliceParDefaut(enfant)
                AppliquerGroupe(DirectCast(enfant, RadGroupBox))
            ElseIf TypeOf enfant Is RadPanel OrElse TypeOf enfant Is SplitPanel Then
                AppliquerPoliceParDefaut(enfant)
            ElseIf TypeOf enfant Is Button Then
                AppliquerBouton(DirectCast(enfant, Button), enfant Is principal)
            ElseIf TypeOf enfant Is DataGridView Then
                AppliquerGrilleStandard(DirectCast(enfant, DataGridView))
                Continue For
            End If

            If enfant.HasChildren Then AppliquerAuxEnfants(enfant, principal)
        Next
        DegagerBordures(parent)
    End Sub

    ' --- Police ---------------------------------------------------------------

    ''' <summary>
    ''' Microsoft Sans Serif devient Segoe UI à taille égale : à 8,25 points les deux
    ''' ont le même encombrement (6 × 13), les mises en page fixes ne bougent pas.
    ''' Le gras devient Semibold, moins large que l'ancien gras.
    ''' </summary>
    Private Shared Sub AppliquerPolice(controle As Control)
        Dim police = controle.Font
        ' Dessinés par Windows, ces champs gardent l'ancienne police si on ne leur en donne pas une.
        If (TypeOf controle Is DateTimePicker OrElse TypeOf controle Is NumericUpDown) AndAlso police.SizeInPoints < 8.5F Then
            controle.Font = ObtenirPolice(New Font(PoliceCourante, 8.25F, police.Style))
            Return
        End If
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

    ''' <summary>Gris clair de Windows ou de Fluent, par opposition à une couleur choisie par l'écran.</summary>
    Private Shared Function EstGrisNeutre(couleur As Color) As Boolean
        Return couleur.A = 255 AndAlso couleur.R = couleur.G AndAlso couleur.G = couleur.B AndAlso couleur.R >= 220 AndAlso couleur.R < 255
    End Function

    Private Shared Sub AppliquerCouleurs(controle As Control)
        ' Un panneau simple se redessine en deux temps, fond puis contenu : il scintillait.
        If controle.GetType() Is GetType(Panel) Then
            _doubleTampon.SetValue(controle, True)
            Dim panneau = DirectCast(controle, Panel)
            If panneau.BorderStyle = BorderStyle.Fixed3D Then panneau.BorderStyle = BorderStyle.None
        End If
        If TypeOf controle Is RadPanel Then DirectCast(controle, RadPanel).RootElement.EnableElementShadow = False
        If controle.GetType() Is GetType(Panel) AndAlso EstGrisNeutre(controle.BackColor) Then controle.BackColor = Color.Transparent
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
        AddHandler grille.ViewRowFormatting, AddressOf MettreEnFormeLigneEntete
        ' Les en-têtes sont déjà mis en forme à ce stade : les refaire avec ce qui précède.
        If table IsNot Nothing Then table.Update(GridUINotifyAction.Reset)
    End Sub

    ''' <summary>En-têtes de colonnes gris clair, comme sur la liste des patients. Les lignes ne sont pas touchées.</summary>
    Private Shared Sub MettreEnFormeEntete(sender As Object, e As CellFormattingEventArgs)
        If TypeOf e.CellElement Is GridFilterCellElement Then
            ' Ligne de recherche : plus discrète que les données
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = GradientStyles.Solid
            e.CellElement.BackColor = Palette.Surface
            e.CellElement.ForeColor = Palette.TexteSecondaire
            e.CellElement.Font = PoliceBase
            Return
        End If
        If TypeOf e.CellElement Is GridRowHeaderCellElement OrElse TypeOf e.CellElement Is GridTableHeaderCellElement Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = GradientStyles.Solid
            e.CellElement.BackColor = Palette.Fond
            e.CellElement.DrawBorder = False
            Return
        End If
        If Not TypeOf e.CellElement Is GridHeaderCellElement Then Return
        e.CellElement.DrawFill = True
        e.CellElement.GradientStyle = GradientStyles.Solid
        e.CellElement.BackColor = Palette.Fond
        e.CellElement.ForeColor = Palette.TexteSecondaire
        e.CellElement.Font = PoliceEnteteGrille
    End Sub

    ''' <summary>Le fond des en-têtes va jusqu'au bord de la grille, au-delà de la dernière colonne.</summary>
    Private Shared Sub MettreEnFormeLigneEntete(sender As Object, e As RowFormattingEventArgs)
        If Not TypeOf e.RowElement Is GridTableHeaderRowElement Then Return
        e.RowElement.DrawFill = True
        e.RowElement.GradientStyle = GradientStyles.Solid
        e.RowElement.BackColor = Palette.Fond
    End Sub

    ''' <summary>Bloc blanc à bordure fine, sans ombre ni cadre autour du titre.</summary>
    Private Shared Sub AppliquerGroupe(groupe As RadGroupBox)
        ' Le fond est celui du contrôle : peint par le contenu, il recouvrait la bordure.
        groupe.BackColor = Palette.Surface
        groupe.GroupBoxElement.Content.BackColor = Color.Transparent
        For Each fond In groupe.GroupBoxElement.Content.ChildrenHierarchy.OfType(Of FillPrimitive)()
            fond.BackColor = Color.Transparent
            fond.GradientStyle = GradientStyles.Solid
        Next
        For Each bord In groupe.GroupBoxElement.Content.ChildrenHierarchy.OfType(Of BorderPrimitive)()
            bord.BoxStyle = BorderBoxStyle.SingleBorder
            bord.GradientStyle = GradientStyles.Solid
            bord.Width = 1
            bord.ForeColor = Palette.BordureBouton
        Next
        For Each bord In groupe.GroupBoxElement.Header.ChildrenHierarchy.OfType(Of BorderPrimitive)()
            bord.Visibility = ElementVisibility.Collapsed
        Next
        Dim entete = groupe.GroupBoxElement.Header
        If entete.TextPrimitive IsNot Nothing Then
            ' Certains Designer écrivent la couleur sur le texte lui-même.
            entete.TextPrimitive.ForeColor = Palette.AccentTexte
        End If
        ' Le fond du titre recouvrait la bordure du bloc.
        For Each fond In entete.ChildrenHierarchy.OfType(Of FillPrimitive)()
            fond.Visibility = ElementVisibility.Collapsed
        Next
        groupe.RootElement.EnableElementShadow = False   ' dessinée sur le formulaire, autour du bloc
        groupe.GroupBoxElement.EnableElementShadow = False
        For Each element In groupe.GroupBoxElement.ChildrenHierarchy.OfType(Of RadItem)()
            element.EnableElementShadow = False
        Next
    End Sub

    ''' <summary>Une seule action mise en avant par écran : celle qui enregistre.</summary>
    Private Shared Function EstActionPrincipale(bouton As Control) As Boolean
        Dim libelle = bouton.Text.Trim()
        Return libelle.StartsWith("Valider", StringComparison.CurrentCultureIgnoreCase) OrElse
               libelle.StartsWith("Enregistrer", StringComparison.CurrentCultureIgnoreCase)
    End Function

    ''' <summary>« Valider » ou « Enregistrer » ; à défaut « Validation… », libellé de quelques écrans plus anciens.</summary>
    Private Shared Function TrouverPrincipal(formulaire As Control) As Control
        Dim boutons = Descendants(formulaire).Where(Function(c) TypeOf c Is RadButton OrElse TypeOf c Is Button).ToList()
        Return If(boutons.FirstOrDefault(AddressOf EstActionPrincipale),
                  boutons.FirstOrDefault(Function(c) c.Text.Trim().StartsWith("Validation", StringComparison.CurrentCultureIgnoreCase)))
    End Function

    Private Shared Iterator Function Descendants(parent As Control) As IEnumerable(Of Control)
        For Each enfant As Control In parent.Controls
            Yield enfant
            If TypeOf enfant Is RadGridView OrElse TypeOf enfant Is DataGridView Then Continue For
            For Each suivant In Descendants(enfant)
                Yield suivant
            Next
        Next
    End Function

    ''' <summary>
    ''' Bouton blanc à bordure fine. Sa couleur de texte n'est pas imposée : des écrans
    ''' la passent au rouge pour signaler une action attendue.
    ''' </summary>
    Private Shared Sub RendreSecondaire(bouton As RadButton)
        AjusterBouton(bouton)
        ' Rouge écrit dans un fichier Designer : une action n'est pas une alerte. Celui que le code pose ensuite reste.
        If bouton.ForeColor = Palette.Alerte Then bouton.ForeColor = Palette.Texte
        TeinterIcone(bouton, Palette.TexteSecondaire)
        Dim element = bouton.ButtonElement
        ' Le bouton qui a le clavier restait gris, comme s'il était désactivé.
        For Each etat In {"", "IsDefault", "ContainsFocus", "ContainsFocus.IsDefault"}
            element.SetThemeValueOverride(FillPrimitive.BackColorProperty, Palette.Surface, etat, GetType(FillPrimitive))
            element.SetThemeValueOverride(FillPrimitive.GradientStyleProperty, GradientStyles.Solid, etat, GetType(FillPrimitive))
        Next
        element.SetThemeValueOverride(FillPrimitive.BackColorProperty, Palette.Survol, "MouseOver", GetType(FillPrimitive))
        element.SetThemeValueOverride(FillPrimitive.BackColorProperty, Palette.AccentClair, "Pressed", GetType(FillPrimitive))
        element.ShowBorder = True
        element.BorderElement.Visibility = ElementVisibility.Visible   ' masquée par Fluent
        element.BorderElement.BoxStyle = BorderBoxStyle.SingleBorder
        element.BorderElement.Width = 1
        element.BorderElement.ForeColor = Palette.BordureBouton
        element.BorderElement.GradientStyle = GradientStyles.Solid
    End Sub

    ''' <summary>
    ''' Les icônes sont des images à fond blanc opaque : on n'en garde que le trait, dans la
    ''' couleur voulue. Celle de fermeture perd ainsi son rouge, réservé aux alertes.
    ''' </summary>
    Private Shared Sub TeinterIcone(bouton As RadButton, couleur As Color)
        Dim source = TryCast(bouton.Image, Bitmap)
        If source IsNot Nothing Then
            Dim origine As Bitmap = Nothing
            If _icones.TryGetValue(source, origine) Then source = origine   ' déjà teintée : repartir de l'image d'origine
        End If
        If source Is Nothing OrElse source.Width > 32 OrElse source.Height > 32 Then Return
        Dim reduite = ReduireIcone(source)
        Dim resultat As New Bitmap(reduite.Width, reduite.Height, Imaging.PixelFormat.Format32bppArgb)
        For ligne = 0 To reduite.Height - 1
            For colonne = 0 To reduite.Width - 1
                Dim p = reduite.GetPixel(colonne, ligne)
                Dim encre = 255 - Math.Min(p.R, Math.Min(p.G, p.B))
                resultat.SetPixel(colonne, ligne, Color.FromArgb(CInt(p.A) * encre \ 255, couleur))
            Next
        Next
        If reduite IsNot source Then reduite.Dispose()
        Dim premiereFois = bouton.Image Is source
        _icones.Add(resultat, source)
        bouton.Image = resultat
        If bouton.Text.Trim() = "" Then
            bouton.ImageAlignment = ContentAlignment.MiddleCenter
            Return
        End If
        bouton.Text = bouton.Text.Trim()
        bouton.TextImageRelation = TextImageRelation.ImageBeforeText
        bouton.ImageAlignment = ContentAlignment.MiddleLeft
        bouton.TextAlignment = ContentAlignment.MiddleLeft
        bouton.ButtonElement.TextElement.Margin = New Padding(EspaceIcone, 0, 0, 0)
        CentrerIconeEtTexte(bouton)
        If Not premiereFois Then Return
        AddHandler bouton.SizeChanged, Sub() CentrerIconeEtTexte(bouton)
        AddHandler bouton.TextChanged, Sub() CentrerIconeEtTexte(bouton)
    End Sub

    ''' <summary>L'icône et son libellé forment un groupe centré, au lieu d'occuper chacun un côté du bouton.</summary>
    Private Shared Sub CentrerIconeEtTexte(bouton As RadButton)
        If bouton.Image Is Nothing Then Return
        Dim texte = TextRenderer.MeasureText(bouton.Text, bouton.Font, Size.Empty, TextFormatFlags.NoPadding).Width
        Dim retrait = Math.Max(2, (bouton.Width - bouton.Image.Width - EspaceIcone - texte) \ 2)
        bouton.ButtonElement.Padding = New Padding(retrait, 0, 0, 0)
    End Sub

    ''' <summary>Les images vont de 15 à 24 pixels : à côté d'un texte de 8 points, 16 au plus.</summary>
    Private Shared Function ReduireIcone(source As Bitmap) As Bitmap
        If source.Width <= TailleIcone AndAlso source.Height <= TailleIcone Then Return source
        Dim resultat As New Bitmap(TailleIcone, TailleIcone, Imaging.PixelFormat.Format32bppArgb)
        Using g = Graphics.FromImage(resultat), bords As New Imaging.ImageAttributes()
            bords.SetWrapMode(Drawing2D.WrapMode.TileFlipXY)   ' sans cela, un liseré apparaît au bord
            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            g.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality
            g.DrawImage(source, New Rectangle(0, 0, TailleIcone, TailleIcone), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, bords)
        End Using
        Return resultat
    End Function

    ''' <summary>
    ''' Des libellés et des cases débordent d'un pixel ou deux sur le bord d'un bloc et y
    ''' effacent la bordure : on les ramène à l'intérieur.
    ''' </summary>
    Private Shared Sub DegagerBordures(parent As Control)
        If Not TypeOf parent Is Form Then
            Dim poses = parent.Controls.Cast(Of Control)().Where(
                Function(c) (TypeOf c Is Label OrElse TypeOf c Is RadCheckBox OrElse TypeOf c Is RadRadioButton) AndAlso c.Dock = DockStyle.None).ToList()
            Dim exces = poses.Select(Function(c) c.Bottom - (parent.Height - 2)).Where(Function(e) e > 0 AndAlso e <= 8).DefaultIfEmpty(0).Max()
            If exces > 0 Then
                If PeutGrandir(parent, exces) Then
                    parent.Height += exces
                Else
                    ' Remonter sans passer sous le libellé du dessus, qui en cacherait le haut.
                    For Each pose In poses.Where(Function(c) c.Bottom > parent.Height - 2 AndAlso c.Bottom <= parent.Height + 6)
                        Dim dessus = poses.Where(Function(c) c IsNot pose AndAlso c.Top < pose.Top AndAlso c.Left < pose.Right AndAlso c.Right > pose.Left).
                            Select(Function(c) c.Bottom).DefaultIfEmpty(0).Max()
                        pose.Top = Math.Max(Math.Min(pose.Top, dessus), pose.Top - (pose.Bottom - (parent.Height - 2)))
                    Next
                End If
            End If
        End If
        For Each bloc In parent.Controls.OfType(Of RadGroupBox)()
            ' Toute la rangée descend ensemble, sinon ses éléments ne sont plus alignés.
            Dim rangee = parent.Controls.Cast(Of Control)().Where(
                Function(c) (TypeOf c Is Label OrElse TypeOf c Is RadCheckBox OrElse TypeOf c Is RadRadioButton) AndAlso
                            c.Left >= bloc.Left AndAlso c.Right <= bloc.Right AndAlso
                            c.Top >= bloc.Top - 6 AndAlso c.Top <= bloc.Top + 6 AndAlso c.Bottom > bloc.Top).ToList()
            If rangee.Count = 0 Then Continue For
            Dim descente = bloc.Top + 1 - rangee.Min(Function(c) c.Top)
            If descente <= 0 Then Continue For
            For Each pose In rangee
                pose.Top += descente
            Next
        Next
    End Sub

    ''' <summary>Vrai s'il reste de la place sous un bloc pour l'agrandir sans toucher le suivant.</summary>
    Private Shared Function PeutGrandir(bloc As Control, hauteur As Integer) As Boolean
        If bloc.Dock <> DockStyle.None OrElse bloc.Parent Is Nothing OrElse Not TypeOf bloc Is RadGroupBox Then Return False
        Dim zone As New Rectangle(bloc.Left, bloc.Bottom, bloc.Width, hauteur + 1)
        Return zone.Bottom <= bloc.Parent.ClientSize.Height AndAlso
            Not bloc.Parent.Controls.Cast(Of Control)().Any(Function(c) c IsNot bloc AndAlso c.Bounds.IntersectsWith(zone))
    End Function

    ''' <summary>Fluent ajoute des marges qui tronquent les libellés de nos boutons, dessinés au plus juste.</summary>
    Private Shared Sub AjusterBouton(bouton As RadButton)
        bouton.ButtonElement.Padding = Padding.Empty
        bouton.ButtonElement.TextElement.Margin = Padding.Empty
    End Sub

    ''' <summary>Bouton plein, à la couleur d'accent. Son état désactivé reste celui du thème.</summary>
    Public Shared Sub RendrePrincipal(bouton As RadButton)
        AjusterBouton(bouton)
        If bouton.ForeColor = Palette.Alerte Then bouton.ForeColor = Color.White
        If bouton.Image IsNot Nothing Then
            TeinterIcone(bouton, If(bouton.Enabled, Color.White, Palette.TexteSecondaire))
            AddHandler bouton.EnabledChanged, Sub() TeinterIcone(bouton, If(bouton.Enabled, Color.White, Palette.TexteSecondaire))
        End If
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
    Private Shared Sub ReduireCoche(coche As RadItem)
        coche.MinSize = TailleCoche
        coche.MaxSize = TailleCoche
        For Each bord In coche.ChildrenHierarchy.OfType(Of BorderPrimitive)()
            bord.Width = 1
            bord.ForeColor = BordureCoche
        Next
    End Sub

    ''' <summary>
    ''' Des cases de filtre sont posées sur un bloc sans en être les enfants : elles
    ''' prendraient le fond de la fenêtre au lieu de celui du bloc.
    ''' </summary>
    Private Shared Sub AccorderAuBloc(coche As Control)
        Dim surUnBloc = coche.Parent.Controls.OfType(Of RadGroupBox)().Any(Function(bloc) bloc.Bounds.IntersectsWith(coche.Bounds))
        If surUnBloc Then coche.BackColor = Palette.Surface
    End Sub

    Private Shared Sub AppliquerBouton(bouton As Button, estPrincipal As Boolean)
        ' Déjà dessiné par son écran, sauf un bouton plat laissé avec sa bordure noire
        If bouton.FlatStyle = FlatStyle.Flat AndAlso (bouton.FlatAppearance.BorderSize = 0 OrElse Not bouton.FlatAppearance.BorderColor.IsEmpty) Then Return
        bouton.FlatStyle = FlatStyle.Flat
        If estPrincipal Then
            bouton.BackColor = Palette.Accent
            bouton.ForeColor = Color.White
            bouton.FlatAppearance.BorderColor = Palette.Accent
            bouton.FlatAppearance.MouseOverBackColor = Palette.AccentFonce
            bouton.FlatAppearance.MouseDownBackColor = Palette.AccentFonce
            Return
        End If
        If bouton.ForeColor = Palette.Alerte Then bouton.ForeColor = Palette.Texte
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
