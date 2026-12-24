Imports Telerik.WinControls.UI

''' <summary>
''' Remet d'aplomb les écrans dessinés à la main : boutons d'une même rangée à la même hauteur
''' et régulièrement espacés, libellés centrés sur leur champ, bords de blocs alignés.
'''
''' Seuls de petits écarts sont corrigés (quelques pixels, jamais une vraie intention), et un
''' déplacement qui créerait un chevauchement est abandonné. Appelé par ThemeOasis, avant
''' FormulaireOasis.MettreEnPage : la disposition propre à un écran garde donc le dernier mot.
''' </summary>
Public NotInheritable Class Alignement

    Private Const Ecart As Integer = 6
    Private Const Tolerance As Integer = 6
    Private Const HauteurBouton As Integer = 24
    Private Const LargeurFermer As Integer = 76
    Private Const LargeurSelection As Integer = 100

    Private Sub New()
    End Sub

    ' --- Libellés des boutons -------------------------------------------------

    ''' <summary>
    ''' Les mêmes actions portent le même nom partout. L'icône « marche/arrêt » laissait croire que
    ''' l'on quittait Oasis, la main ne disait rien : ces boutons sont maintenant écrits.
    ''' </summary>
    ''' <remarks>Un écran qui fait d'abord de la place dans MettreEnPage peut l'appeler de nouveau.</remarks>
    Public Shared Sub NommerBoutons(parent As Control)
        For Each enfant In parent.Controls.Cast(Of Control)().ToList()
            Dim bouton = enfant
            If Not EstBouton(bouton) Then
                If Not TypeOf enfant Is RadGridView Then NommerBoutons(enfant)
                Continue For
            End If
            Dim libelle = bouton.Text.Trim()
            If EstFermeture(bouton) Then
                If libelle <> "" Then
                    bouton.Text = "Fermer"
                Else
                    Ecrire(bouton, "Fermer", LargeurFermer)
                End If
            ElseIf (bouton.Name = "RadBtnSelection" OrElse bouton.Name = "BtnSelection") AndAlso AIcone(bouton) Then
                Ecrire(bouton, "Sélectionner", LargeurSelection)
            ElseIf libelle = "+" AndAlso bouton.Height < HauteurBouton AndAlso bouton.Dock = DockStyle.None Then
                ' 15 pixels : trop petit pour être visé du premier coup.
                For Each cote In {HauteurBouton, 20}
                    Dim haut = Math.Max(1, Math.Min(bouton.Top - (cote - bouton.Height) \ 2, parent.ClientSize.Height - cote - 1))
                    If Deplacer(parent, bouton, New Rectangle(bouton.Left, haut, Math.Max(cote, bouton.Width), cote)) Then Exit For
                Next
            ElseIf libelle = "<<< Ajouter" Then
                bouton.Text = "←  Ajouter"
            ElseIf libelle = "Enlever >>>" Then
                bouton.Text = "Enlever  →"
            End If
        Next
    End Sub

    Private Shared Function EstBouton(c As Control) As Boolean
        Return TypeOf c Is RadButton OrElse TypeOf c Is Button
    End Function

    Private Shared Function AIcone(bouton As Control) As Boolean
        Dim rad = TryCast(bouton, RadButton)
        If rad IsNot Nothing Then Return rad.Image IsNot Nothing
        Return DirectCast(bouton, Button).Image IsNot Nothing
    End Function

    Private Shared Function EstFermeture(bouton As Control) As Boolean
        Dim libelle = bouton.Text.Trim()
        If libelle = "Abandonner" OrElse libelle = "Abandon" Then Return True
        Return libelle = "" AndAlso AIcone(bouton) AndAlso
            Text.RegularExpressions.Regex.IsMatch(bouton.Name, "^(Rad)?(Btn|Dtn|Button)(Abandon|Abandonner|Retour)$")
    End Function

    ''' <summary>
    ''' Élargit un bouton à icône pour y écrire son action, vers l'intérieur de la fenêtre. Les
    ''' boutons collés à lui se décalent. Sans place, l'icône reste.
    ''' </summary>
    Private Shared Sub Ecrire(bouton As Control, texte As String, largeur As Integer)
        If bouton.Dock <> DockStyle.None Then Return
        Dim parent = bouton.Parent
        ' Des fenêtres s'ouvrent repliées, moins larges que leur dessin : s'étendre à droite sortirait du cadre.
        Dim versLaGauche = bouton.Left > 60 AndAlso texte = "Fermer"
        Dim hauteur = Math.Min(bouton.Height, 36)
        Dim deplacements As New List(Of KeyValuePair(Of Control, Rectangle))
        Dim place As New Rectangle(If(versLaGauche, bouton.Right - largeur, bouton.Left), bouton.Bottom - hauteur, largeur, hauteur)
        deplacements.Add(New KeyValuePair(Of Control, Rectangle)(bouton, place))
        If versLaGauche Then
            Dim voisin As Control = bouton
            Dim gauche = place.Left
            Do
                Dim courant = voisin
                voisin = parent.Controls.Cast(Of Control)().FirstOrDefault(
                    Function(c) c IsNot courant AndAlso EstBouton(c) AndAlso Math.Abs(c.Top - bouton.Top) <= Tolerance AndAlso
                                c.Right <= courant.Left AndAlso courant.Left - c.Right <= 24)
                If voisin Is Nothing OrElse voisin.Right <= gauche - Ecart Then Exit Do
                gauche -= Ecart + voisin.Width
                deplacements.Add(New KeyValuePair(Of Control, Rectangle)(voisin, New Rectangle(gauche, voisin.Top, voisin.Width, voisin.Height)))
            Loop
        End If
        If Not Deplacer(parent, deplacements) Then Return
        EcrireTexte(bouton, texte)
    End Sub

    ''' <summary>« Fermer » sans vérifier la place : pour un écran qui dispose lui-même ses boutons.</summary>
    Public Shared Sub EcrireFermer(bouton As Control)
        EcrireTexte(bouton, "Fermer")
        bouton.Width = LargeurFermer
    End Sub

    Private Shared Sub EcrireTexte(bouton As Control, texte As String)
        Dim rad = TryCast(bouton, RadButton)
        If rad IsNot Nothing Then
            rad.Image = Nothing
            rad.DisplayStyle = Telerik.WinControls.DisplayStyle.Text
            rad.TextAlignment = ContentAlignment.MiddleCenter
        Else
            DirectCast(bouton, Button).Image = Nothing
            DirectCast(bouton, Button).TextAlign = ContentAlignment.MiddleCenter
        End If
        bouton.Text = texte
    End Sub

    ' --- Alignement -----------------------------------------------------------

    Public Shared Sub Aligner(parent As Control)
        If TypeOf parent Is RadGridView OrElse TypeOf parent Is DataGridView OrElse EstChamp(parent) Then Return
        Dim poses = parent.Controls.Cast(Of Control)().Where(Function(c) c.Dock = DockStyle.None).ToList()
        If poses.Count > 1 Then
            Dim blocs = poses.Where(AddressOf EstBloc).ToList()
            Dim champs = poses.Where(AddressOf EstChamp).ToList()
            AccorderBords(parent, blocs)
            AccorderBords(parent, champs.Concat(blocs.Where(AddressOf EstTexteLong)).ToList())
            AccorderGauches(parent, poses.Where(AddressOf EstLibelle).ToList())
            AccorderGauches(parent, poses.Where(AddressOf EstCoche).ToList())
            AlignerRangeesDeChamps(parent, champs)
            CentrerSurChamps(parent, poses, champs)
            Dim boutons = poses.OfType(Of RadButton)().Cast(Of Control)().ToList()
            AccorderPiles(parent, boutons)
            AlignerRangeesDeBoutons(parent, boutons, blocs)
            RangerBarre(parent, poses)
        End If
        For Each enfant In parent.Controls.Cast(Of Control)().ToList()
            If enfant.HasChildren Then Aligner(enfant)
        Next
    End Sub

    Private Shared Function EstChamp(c As Control) As Boolean
        Dim texte = TryCast(c, TextBox)
        If texte IsNot Nothing Then Return Not texte.Multiline OrElse texte.Height <= 26
        Dim texteRad = TryCast(c, RadTextBox)
        If texteRad IsNot Nothing Then Return Not texteRad.Multiline
        Return TypeOf c Is DateTimePicker OrElse TypeOf c Is NumericUpDown OrElse TypeOf c Is ComboBox OrElse
            TypeOf c Is RadDropDownList OrElse TypeOf c Is RadDateTimePicker OrElse TypeOf c Is MaskedTextBox
    End Function

    Private Shared Function EstTexteLong(c As Control) As Boolean
        Return Not EstChamp(c) AndAlso (TypeOf c Is TextBoxBase OrElse TypeOf c Is RadTextBox)
    End Function

    Private Shared Function EstBloc(c As Control) As Boolean
        Return TypeOf c Is RadGridView OrElse TypeOf c Is RadGroupBox OrElse TypeOf c Is RadPanel OrElse
            c.GetType() Is GetType(Panel) OrElse EstTexteLong(c)
    End Function

    Private Shared Function EstLibelle(c As Control) As Boolean
        Return (TypeOf c Is Label OrElse TypeOf c Is RadLabel) AndAlso c.Height <= 26
    End Function

    Private Shared Function EstCoche(c As Control) As Boolean
        Return TypeOf c Is RadCheckBox OrElse TypeOf c Is RadRadioButton OrElse TypeOf c Is CheckBox OrElse TypeOf c Is RadioButton
    End Function

    ''' <summary>Bords gauches et droits presque alignés : ramenés sur le plus courant.</summary>
    Private Shared Sub AccorderBords(parent As Control, controles As List(Of Control))
        For Each groupe In Voisins(controles, Function(c) c.Left)
            Dim cible = PlusCourant(groupe.Select(Function(c) c.Left), prendreLePlusGrand:=False)
            For Each c In groupe
                Deplacer(parent, c, Rectangle.FromLTRB(cible, c.Top, c.Right, c.Bottom))
            Next
        Next
        For Each groupe In Voisins(controles, Function(c) c.Right)
            Dim cible = PlusCourant(groupe.Select(Function(c) c.Right), prendreLePlusGrand:=True)
            For Each c In groupe
                Deplacer(parent, c, Rectangle.FromLTRB(c.Left, c.Top, cible, c.Bottom))
            Next
        Next
    End Sub

    Private Shared Sub AccorderGauches(parent As Control, controles As List(Of Control))
        For Each groupe In Voisins(controles, Function(c) c.Left)
            Dim cible = PlusCourant(groupe.Select(Function(c) c.Left), prendreLePlusGrand:=False)
            For Each c In groupe
                Deplacer(parent, c, New Rectangle(cible, c.Top, c.Width, c.Height))
            Next
        Next
    End Sub

    Private Shared Sub AlignerRangeesDeChamps(parent As Control, champs As List(Of Control))
        For Each ligne In Voisins(champs, Function(c) c.Top)
            Dim cible = PlusCourant(ligne.Select(Function(c) c.Top), prendreLePlusGrand:=False)
            For Each c In ligne
                Deplacer(parent, c, New Rectangle(c.Left, cible, c.Width, c.Height))
            Next
        Next
    End Sub

    ''' <summary>Libellés, cases et boutons d'une ligne de saisie : centrés sur le champ le plus proche.</summary>
    Private Shared Sub CentrerSurChamps(parent As Control, poses As List(Of Control), champs As List(Of Control))
        Dim longs = poses.Where(AddressOf EstTexteLong).ToList()
        Dim places As New Dictionary(Of Control, Rectangle)
        For Each c In poses.Where(Function(p) EstLibelle(p) OrElse EstCoche(p) OrElse (TypeOf p Is RadButton AndAlso p.Height <= 28))
            Dim champ = champs.Where(Function(f) Math.Abs(Milieu(c) - Milieu(f)) <= 8 AndAlso Distance(c, f) >= -4 AndAlso Distance(c, f) <= 400).
                OrderBy(Function(f) Distance(c, f)).FirstOrDefault()
            If champ IsNot Nothing Then
                places(c) = New Rectangle(c.Left, champ.Top + (champ.Height - c.Height + 1) \ 2, c.Width, c.Height)
                Continue For
            End If
            If Not EstLibelle(c) Then Continue For
            ' Champ de plusieurs lignes : le libellé est en face de la première.
            Dim texte = longs.FirstOrDefault(Function(f) c.Right <= f.Left + 4 AndAlso f.Left - c.Right <= 120 AndAlso
                                                 c.Top >= f.Top - 8 AndAlso c.Bottom <= f.Bottom + 4)
            If texte IsNot Nothing Then places(c) = New Rectangle(c.Left, texte.Top + 4, c.Width, c.Height)
        Next
        For Each paire In places
            ' « Créé le … par … » : une ligne de texte reste d'un seul tenant.
            Dim c = paire.Key
            If EstLibelle(c) AndAlso poses.Any(Function(p) p IsNot c AndAlso EstLibelle(p) AndAlso p.Top = c.Top AndAlso Not places.ContainsKey(p)) Then Continue For
            Deplacer(parent, c, paire.Value)
        Next
    End Sub

    ''' <summary>Boutons empilés : mêmes bords.</summary>
    Private Shared Sub AccorderPiles(parent As Control, boutons As List(Of Control))
        Dim restants = boutons.OrderBy(Function(b) b.Top).ToList()
        While restants.Count > 0
            Dim pile As New List(Of Control) From {restants(0)}
            For Each suivant In restants.Skip(1)
                Dim dernier = pile(pile.Count - 1)
                If suivant.Top >= dernier.Bottom - 2 AndAlso suivant.Top - dernier.Bottom <= 24 AndAlso
                    Math.Abs(suivant.Left - dernier.Left) <= 8 AndAlso Math.Abs(suivant.Width - dernier.Width) <= 24 Then pile.Add(suivant)
            Next
            restants.RemoveAll(Function(b) pile.Contains(b))
            If pile.Count < 2 Then Continue While
            Dim gauche = pile.Min(Function(b) b.Left)
            Dim droite = pile.Max(Function(b) b.Right)
            For Each b In pile
                Deplacer(parent, b, Rectangle.FromLTRB(gauche, b.Top, droite, b.Bottom))
            Next
        End While
    End Sub

    ''' <summary>Rangées de boutons : même hauteur, même espacement, calées sur le bloc du dessus.</summary>
    Private Shared Sub AlignerRangeesDeBoutons(parent As Control, boutons As List(Of Control), blocs As List(Of Control))
        For Each ligne In Voisins(boutons, Function(b) b.Top, seuls:=True)
            Dim haut = PlusCourant(ligne.Select(Function(b) b.Top), prendreLePlusGrand:=False)
            Dim ordre = ligne.OrderBy(Function(b) b.Left).ToList()
            Dim suite As New List(Of Control)
            For i = 0 To ordre.Count - 1
                suite.Add(ordre(i))
                If i < ordre.Count - 1 Then
                    Dim vide = ordre(i + 1).Left - ordre(i).Right
                    If vide >= -3 AndAlso vide <= 20 Then Continue For
                End If
                AlignerSuite(parent, suite, haut, blocs)
                suite = New List(Of Control)
            Next
        Next
    End Sub

    Private Shared Sub AlignerSuite(parent As Control, suite As List(Of Control), haut As Integer, blocs As List(Of Control))
        Dim gauche = suite(0).Left
        Dim droite = suite(suite.Count - 1).Right
        Dim aDroite = parent.ClientSize.Width - droite < 40 AndAlso gauche > 40
        If aDroite Then
            Dim bord = blocs.Select(Function(b) b.Right).Where(Function(x) Math.Abs(x - droite) <= 12).OrderBy(Function(x) Math.Abs(x - droite)).ToList()
            If bord.Count > 0 Then droite = bord(0)
        Else
            Dim bord = blocs.Select(Function(b) b.Left).Where(Function(x) Math.Abs(x - gauche) <= 10).OrderBy(Function(x) Math.Abs(x - gauche)).ToList()
            If bord.Count > 0 Then gauche = bord(0)
        End If
        Dim largeur = suite.Sum(Function(b) b.Width) + Ecart * (suite.Count - 1)
        Dim x0 = If(aDroite, droite - largeur, gauche)
        Dim places As New List(Of KeyValuePair(Of Control, Rectangle))
        For Each b In suite
            Dim hauteur = If(b.Height >= 19 AndAlso b.Height <= 28, HauteurBouton, b.Height)
            places.Add(New KeyValuePair(Of Control, Rectangle)(b, New Rectangle(x0, haut, b.Width, hauteur)))
            x0 += b.Width + Ecart
        Next
        If Deplacer(parent, places) Then Return
        ' Faute de place pour l'espacement, au moins la même hauteur.
        For Each b In suite
            Deplacer(parent, b, New Rectangle(b.Left, haut, b.Width, b.Height))
        Next
    End Sub

    ''' <summary>Barre d'actions d'un écran : actions à gauche, fermeture à droite.</summary>
    Private Shared Sub RangerBarre(parent As Control, poses As List(Of Control))
        If TypeOf parent Is Form OrElse parent.Height > 70 OrElse poses.Count > 6 OrElse Not poses.All(AddressOf EstBouton) Then Return
        Dim fermeture = poses.Where(Function(b) b.Text.Trim() = "Fermer" OrElse b.Name = "BtnCancel").ToList()
        If fermeture.Count <> 1 Then Return
        Dim ordre = poses.OrderBy(Function(b) b.Left).ToList()
        If ordre.Max(Function(b) b.Top) - ordre.Min(Function(b) b.Top) > 12 Then Return
        For i = 1 To ordre.Count - 1
            If ordre(i).Left < ordre(i - 1).Right Then Return   ' boutons affichés l'un ou l'autre à la même place
        Next
        Dim hauteur = Math.Min(28, ordre.Max(Function(b) b.Height))
        Dim haut = (parent.ClientSize.Height - hauteur) \ 2
        Dim x = 12
        For Each b In ordre
            Dim largeur = Math.Min(b.Width, 160)
            If b Is fermeture(0) Then
                b.Bounds = New Rectangle(parent.ClientSize.Width - 12 - largeur, haut, largeur, hauteur)
                b.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            Else
                b.Bounds = New Rectangle(x, haut, largeur, hauteur)
                b.Anchor = AnchorStyles.Top Or AnchorStyles.Left
                x += largeur + Ecart
            End If
        Next
    End Sub

    ' --- Outils ---------------------------------------------------------------

    ''' <summary>Regroupe les contrôles dont la valeur diffère de peu.</summary>
    Private Shared Function Voisins(controles As IEnumerable(Of Control), valeur As Func(Of Control, Integer),
                                    Optional seuls As Boolean = False) As List(Of List(Of Control))
        Dim resultat As New List(Of List(Of Control))
        For Each c In controles.OrderBy(valeur)
            If resultat.Count > 0 AndAlso valeur(c) - valeur(resultat(resultat.Count - 1)(0)) <= Tolerance Then
                resultat(resultat.Count - 1).Add(c)
            Else
                resultat.Add(New List(Of Control) From {c})
            End If
        Next
        If Not seuls Then resultat.RemoveAll(Function(g) g.Count < 2)
        Return resultat
    End Function

    Private Shared Function PlusCourant(valeurs As IEnumerable(Of Integer), prendreLePlusGrand As Boolean) As Integer
        Dim groupes = valeurs.GroupBy(Function(v) v).ToList()
        Dim maximum = groupes.Max(Function(g) g.Count())
        Dim candidats = groupes.Where(Function(g) g.Count() = maximum).Select(Function(g) g.Key).ToList()
        Return If(prendreLePlusGrand, candidats.Max(), candidats.Min())
    End Function

    Private Shared Function Milieu(c As Control) As Double
        Return c.Top + c.Height / 2.0
    End Function

    ''' <summary>Vide horizontal entre deux contrôles, négatif s'ils se recouvrent.</summary>
    Private Shared Function Distance(a As Control, b As Control) As Integer
        Return Math.Max(b.Left - a.Right, a.Left - b.Right)
    End Function

    Private Shared Function Deplacer(parent As Control, controle As Control, place As Rectangle) As Boolean
        If controle.Bounds = place Then Return True
        Return Deplacer(parent, New List(Of KeyValuePair(Of Control, Rectangle)) From {New KeyValuePair(Of Control, Rectangle)(controle, place)})
    End Function

    ''' <summary>Tout ou rien : refusé si un contrôle sort de son parent ou en recouvre un nouveau.</summary>
    Private Shared Function Deplacer(parent As Control, places As List(Of KeyValuePair(Of Control, Rectangle))) As Boolean
        Dim zone = parent.ClientRectangle
        Dim deplaces As New HashSet(Of Control)(places.Select(Function(p) p.Key))
        For Each p In places
            If p.Value.Width < 8 OrElse p.Value.Height < 8 Then Return False
            If zone.Contains(p.Key.Bounds) AndAlso Not zone.Contains(p.Value) Then Return False
            For Each autre As Control In parent.Controls
                If deplaces.Contains(autre) Then Continue For
                Dim avant = Rectangle.Intersect(p.Key.Bounds, autre.Bounds)
                Dim apres = Rectangle.Intersect(p.Value, autre.Bounds)
                If apres.Width * apres.Height > avant.Width * avant.Height Then Return False
            Next
        Next
        For Each p In places
            p.Key.Bounds = p.Value
        Next
        Return True
    End Function

    ' --- Grilles --------------------------------------------------------------

    ''' <summary>
    ''' Une grille plus large que ses colonnes laissait un vide à droite : les colonnes se le
    ''' partagent. Une grille qui défile horizontalement garde ses largeurs.
    ''' </summary>
    Public Shared Sub RemplirGrilles(parent As Control)
        For Each enfant As Control In parent.Controls
            Dim grille = TryCast(enfant, RadGridView)
            If grille Is Nothing Then
                If enfant.HasChildren Then RemplirGrilles(enfant)
                Continue For
            End If
            Dim visibles = grille.Columns.Where(Function(c) c.IsVisible).ToList()
            If visibles.Count = 0 OrElse grille.AutoSizeColumnsMode <> GridViewAutoSizeColumnsMode.None Then Continue For
            If visibles.Any(Function(c) c.PinPosition <> PinnedColumnPosition.None) Then Continue For
            Dim largeur = visibles.Sum(Function(c) c.Width) + If(grille.ShowRowHeaderColumn, grille.TableElement.RowHeaderColumnWidth, 0)
            If largeur < grille.Width Then grille.AutoSizeColumnsMode = GridViewAutoSizeColumnsMode.Fill
        Next
    End Sub

End Class
