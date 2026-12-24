Imports Oasis_Common

Public Class RadFEpisodeProtocoleAiguDetail
    Private _episodeActeParamedicalId As Long
    Private _codeRetour As Boolean

    Public Property EpisodeActeParamedicalId As Long
        Get
            Return _episodeActeParamedicalId
        End Get
        Set(value As Long)
            _episodeActeParamedicalId = value
        End Set
    End Property

    Public Property CodeRetour As Boolean
        Get
            Return _codeRetour
        End Get
        Set(value As Boolean)
            _codeRetour = value
        End Set
    End Property

    Dim episodeActeParamedicalDao As New EpisodeActeParamedicalDao
    Dim drcDao As New DrcDao

    Dim episodeActeParamedical As EpisodeActeParamedical
    Dim drc As Drc

    Private Sub RadFEpisodeProtocoleAiguDetail_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ChargementObservation()

    End Sub

    Private Sub ChargementObservation()
        episodeActeParamedical = episodeActeParamedicalDao.GetEpisodeActeParamedicalById(EpisodeActeParamedicalId)
        drc = drcDao.GetDrcById(episodeActeParamedical.DrcId)
        TxtObservation.Text = episodeActeParamedical.Observation
        TxtGuide.Text = drc.Commentaire
        TxtReponseCommentee.Text = drc.ReponseCommentee
    End Sub

    Private Sub RadBtnValidation_Click(sender As Object, e As EventArgs) Handles RadBtnValidation.Click
        If episodeActeParamedicalDao.ModificationEpisodeActeParamedicalObservation(EpisodeActeParamedicalId, TxtObservation.Text, userLog) = True Then
            Dim form As New RadFNotification()
            form.Titre = "OBservation spécifique - Protocole aigu"
            form.Message = "Observation mise à jour"
            form.Show()
            CodeRetour = True
            Close()
        Else
            Dialogue.Avertir("Le protocole n'a pas été enregistré.", "Réessayez. Si le problème persiste, contactez votre administrateur.")
        End If

    End Sub

    Private Sub RadBtnAbandon_Click(sender As Object, e As EventArgs) Handles RadBtnAbandon.Click
        Close()
    End Sub

End Class
