Imports Telerik.WinControls
Imports Telerik.WinControls.UI

''' <summary>
''' Blocs de mise en page des écrans denses : une section (titre, actions et options sur une
''' ligne, grille dessous) et une rangée de contrôles alignés, espacés régulièrement et
''' réajustés quand un texte ou une visibilité change.
''' À utiliser dans FormulaireOasis.MettreEnPage.
''' </summary>
Public Module MiseEnPage

    Public Const HauteurEntete As Integer = 34

    ''' <summary>
    ''' Transforme un RadGroupBox et sa grille en section. Les éléments posés sur le formulaire
    ''' au-dessus du bloc y sont rattachés, dans l'ordre donné.
    ''' </summary>
    Public Sub Section(groupe As RadGroupBox, titre As String, ParamArray elements As Control())
        groupe.HeaderText = ""
        groupe.GroupBoxElement.Header.Visibility = ElementVisibility.Collapsed
        groupe.Padding = New Padding(1, HauteurEntete, 1, 1)

        Dim libelle As New Label With {
            .AutoSize = True,
            .Text = titre,
            .Font = New Font("Segoe UI Semibold", 10.0F),
            .ForeColor = Palette.AccentTexte,
            .BackColor = Color.Transparent
        }
        Rangee(groupe, 0, HauteurEntete, 10, New Control() {libelle}.Concat(elements).ToArray())
    End Sub

    ''' <summary>Aligne des contrôles de gauche à droite, centrés dans la hauteur donnée.</summary>
    Public Sub Rangee(parent As Control, haut As Integer, hauteur As Integer, gauche As Integer, ParamArray elements As Control())
        For Each element In elements
            If element.Parent IsNot parent Then parent.Controls.Add(element)
            element.Anchor = AnchorStyles.Top Or AnchorStyles.Left
            element.BringToFront()
            If TypeOf element Is RadButton Then
                element.Height = 24
                If element.Text.Trim().Length <= 1 OrElse element.Width < 24 Then element.Width = 24
            End If
        Next

        Dim enCours = False
        Dim aligner =
            Sub()
                If enCours Then Return
                enCours = True
                Dim x = gauche
                For Each element In elements
                    ' Visible est faux tant que le formulaire n'est pas affiché : la rangée se réajuste alors.
                    If parent.Visible AndAlso Not element.Visible Then Continue For
                    element.Location = New Point(x, haut + (hauteur - element.Height) \ 2)
                    x += element.Width + Espace(element)
                Next
                enCours = False
            End Sub
        For Each element In elements
            AddHandler element.SizeChanged, Sub() aligner()
            AddHandler element.VisibleChanged, Sub() aligner()
        Next
        aligner()
    End Sub

    ''' <summary>Un libellé reste près de sa valeur, un petit bouton près du suivant.</summary>
    Private Function Espace(element As Control) As Integer
        If TypeOf element Is RadButton Then Return 6
        If element.Text.TrimEnd().EndsWith(":", StringComparison.Ordinal) Then Return 2
        Return 14
    End Function

End Module