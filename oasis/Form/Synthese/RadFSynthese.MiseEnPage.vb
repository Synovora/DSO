Imports Telerik.WinControls.UI

''' <summary>
''' Disposition de la synthèse : bandeau du patient, cinq sections qui se partagent la
''' hauteur de la fenêtre, puis la barre d'actions.
''' </summary>
Partial Public Class RadFSynthese

    Private Const Marge As Integer = 12
    Private Const Intervalle As Integer = 8
    Private Const HauteurBandeau As Integer = 58
    Private Const HauteurBarre As Integer = 30

    Protected Overrides Sub MettreEnPage()
        SuspendLayout()
        BandeauPatient()

        MiseEnPage.Section(RadGroupBoxAntecedent, "Antécédents",
                           RadBtnCreationAntecedent, RadBtnUp, RadBtnDown, RadBtnRight, RadBtnLeft,
                           RadChkPublie, RadChkTous, RadChkParPriorite, RadChkParChronologie,
                           RadChkMajeurSeul, RadChkMajeurTous, ChkChaineEpisodeActive)
        MiseEnPage.Section(RadGroupBoxTraitement, "Traitements",
                           RadBtnCreationTraitement, LblContreIndication, LblAllergie, LblTraitementArret, LblSubstance)
        MiseEnPage.Section(RadGroupBoxParcours, "Parcours de soin",
                           RadBtnCreationParcours, RadChkParcoursNonCache, RadChkParcoursTous)
        MiseEnPage.Section(RadGroupBoxContexte, "Contexte",
                           RadBtnCreationContexte, RadChkContextePublie, RadChkContexteTous)
        MiseEnPage.Section(RadGroupBoxPPS, "Plan personnalisé de soin",
                           RadBtnCreationPPSObjectif, RadBtnCreationPPSMesure, RadBtnCreationPPSStrategie,
                           RadBtnCreationPPSSuivi, RadChkMesureMax)

        RadBtnUp.Text = "↑"
        RadBtnDown.Text = "↓"
        RadBtnRight.Text = "→"
        RadBtnLeft.Text = "←"
        For Each bouton In {RadBtnUp, RadBtnDown, RadBtnRight, RadBtnLeft}
            bouton.Font = New Font("Segoe UI", 9.0F)
        Next
        ToolTip.SetToolTip(RadBtnUp, "Monter l'antécédent")
        ToolTip.SetToolTip(RadBtnDown, "Descendre l'antécédent")
        ToolTip.SetToolTip(RadBtnRight, "Rattacher à l'antécédent du dessus")
        ToolTip.SetToolTip(RadBtnLeft, "Détacher de l'antécédent du dessus")

        Alignement.EcrireFermer(RadButtonAbandon)

        ' Cales grises sans contenu
        Panel1.Visible = False
        Panel2.Visible = False

        ResumeLayout(True)
        Repartir()
        AddHandler ClientSizeChanged, Sub() Repartir()

        ' Sur un petit écran, la barre d'actions restait sous la barre des tâches.
        MinimumSize = New Size(1000, 680)
        Dim place = Screen.FromControl(Me).WorkingArea
        If Height > place.Height Then
            Height = place.Height
            Top = place.Top
        End If
    End Sub

    Private Sub BandeauPatient()
        For Each libelle In {LblPatientPrenom, LblPatientNom}
            libelle.Font = New Font("Segoe UI Semibold", 11.0F)
        Next
        For Each libelle In {Label13, Label4, Label5}
            libelle.ForeColor = Palette.TexteSecondaire
        Next
        MiseEnPage.Rangee(RadGroupBoxEtatCivil, 4, 26, 10,
                          LblPatientPrenom, LblPatientNom, LblDateNaissance, LblPatientAge, LblPatientGenre, LblALD, LblNonOasis)
        MiseEnPage.Rangee(RadGroupBoxEtatCivil, 31, 22, 10,
                          Label13, LblPatientNIR, Label4, LblPatientSite, Label5, LblPatientDateMaj)
    End Sub

    ''' <summary>Partage la hauteur entre les sections et range la barre d'actions en bas.</summary>
    Private Sub Repartir()
        If ClientSize.Height < 200 Then Return   ' fenêtre réduite
        Dim largeur = ClientSize.Width - 2 * Marge
        RadGroupBoxEtatCivil.SetBounds(Marge, Intervalle, largeur, HauteurBandeau)

        Dim sections = {RadGroupBoxAntecedent, RadGroupBoxTraitement, RadGroupBoxParcours, RadGroupBoxContexte, RadGroupBoxPPS}
        Dim poids = {23, 23, 18, 18, 18}
        Dim hautBarre = ClientSize.Height - Marge - HauteurBarre
        Dim y = RadGroupBoxEtatCivil.Bottom + Intervalle
        Dim disponible = hautBarre - Marge - y - Intervalle * (sections.Length - 1)
        For i = 0 To sections.Length - 1
            Dim hauteur = disponible * poids(i) \ 100
            sections(i).SetBounds(Marge, y, largeur, hauteur)
            y += hauteur + Intervalle
        Next

        Dim x = Marge
        For Each bouton In {RadBtnEpisode, RadBtnLigneDeVie, RadBtnSocial, RadBtnVaccins, RadBtnNotesMedicales, RadBtnDirectives}
            bouton.SetBounds(x, hautBarre, Math.Max(bouton.Width, 90), HauteurBarre)
            x += bouton.Width + If(bouton Is RadBtnLigneDeVie, 24, 6)
        Next
        x = ClientSize.Width - Marge
        For Each bouton In {RadButtonAbandon, RadBtnRefresh, RadBtnImprimer, BtnMail}
            If bouton.Text.Trim() = "" Then bouton.Width = HauteurBarre
            x -= bouton.Width
            bouton.SetBounds(x, hautBarre, bouton.Width, HauteurBarre)
            x -= 6
        Next
    End Sub

End Class