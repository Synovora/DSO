Imports Telerik.WinControls.UI

''' <summary>Barres d'outils des onglets de synthèse et barre d'actions de l'épisode.</summary>
Partial Public Class RadFEpisodeDetail

    Protected Overrides Sub MettreEnPage()
        ' Sur une seule ligne, « Majeur » et « Tous » sortaient du panneau et restaient hors d'atteinte.
        RadPanel4.Height = 62
        MiseEnPage.Rangee(RadPanel4, 2, 30, 6,
                          RadBtnCreationAntecedent, RadBtnUp, RadBtnDown, RadBtnRight, RadBtnLeft, RadChkPublie, RadChkTous)
        MiseEnPage.Rangee(RadPanel4, 34, 24, 6,
                          RadChkParPriorite, RadChkParChronologie, RadChkMajeurSeul, RadChkMajeurTous)
        For Each bouton In {RadBtnUp, RadBtnDown, RadBtnRight, RadBtnLeft}
            bouton.Font = New Font("Segoe UI", 9.0F)
        Next
        RadBtnUp.Text = "↑"
        RadBtnDown.Text = "↓"
        RadBtnRight.Text = "→"
        RadBtnLeft.Text = "←"
        ToolTip.SetToolTip(RadBtnUp, "Monter l'antécédent")
        ToolTip.SetToolTip(RadBtnDown, "Descendre l'antécédent")
        ToolTip.SetToolTip(RadBtnRight, "Rattacher à l'antécédent du dessus")
        ToolTip.SetToolTip(RadBtnLeft, "Détacher de l'antécédent du dessus")

        MiseEnPage.Rangee(RadPanel6, 2, 30, 6,
                          RadBtnCreationTraitement, RadBtnOrdonnance, LblContreIndication, LblAllergie, LblTraitementArret, LblSubstance)

        MiseEnPage.Rangee(RadPanelConclusionIdeType, 1, 28, 6, RadioBtnRolePropre, RadioBtnSurProtocole, RadioBtnDemandeAvis)

        For Each bouton In {RadBtnCloture, RadBtnAnnulerEpisode, RadBtnGenProtocole, RadBtnSynthèse, RadBtnLigneDeVie, RadBtnRefresh, RadBtnAbandon}
            bouton.Top = 5
        Next
    End Sub

End Class