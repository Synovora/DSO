Imports Oasis_Common
Public Class RadFMailEdit
    Property sendMailTo As String
    Property sendMailFrom As String
    Property sendMailsender As String
    Property sendMailSubject As String

    Protected Overrides Sub MettreEnPage()
        ' Quatre lignes de même hauteur, libellés étroits : le message garde toute la place.
        For Each ligne In {SplitPanel1, SplitPanel2, SplitPanel3, SplitPanel4}
            Fixer(ligne, New Size(0, 28))
        Next
        Fixer(SplitPanel14, New Size(0, 42))
        For Each colonne In {SplitPanel6, SplitPanel8, SplitPanel10, SplitPanel12, SplitPanel18}
            Fixer(colonne, New Size(90, 0))
        Next
        For Each libelle In {Label1, Label2, Label3, Label4, Label5}
            libelle.Location = New Point(12, 7)
        Next
    End Sub

    Private Shared Sub Fixer(panneau As Telerik.WinControls.UI.SplitPanel, taille As Size)
        panneau.SizeInfo.SizeMode = Telerik.WinControls.UI.Docking.SplitPanelSizeMode.Absolute
        panneau.SizeInfo.AbsoluteSize = taille
    End Sub

    Private Sub RadFMailEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If sendMailTo <> "" Then
            TxtSendMailTo.Text = sendMailTo
        End If

        If sendMailSubject <> "" Then
            TxtSendMailSubject.Text = sendMailSubject
        End If

    End Sub

    Private Sub RadBtnValider_Click(sender As Object, e As EventArgs) Handles RadBtnValider.Click
        Dim validation As Boolean = True
        'Contrôle mail sendMailTo
        If TxtSendMailTo.Text <> "" Then
            If ModuleUtilsBase.IsValidEmail(TxtSendMailTo.Text) = False Then
                Dialogue.Avertir("L'adresse du destinataire n'est pas valide.", "Exemple : prenom.nom@domaine.fr")
                validation = False
            End If
        Else
            Dialogue.Avertir("Le destinataire est obligatoire.")
            validation = False
        End If

        'Contrôle mail sendMailCc
        If TxtSendMailCc.Text <> "" Then
            If ModuleUtilsBase.IsValidEmail(TxtSendMailCc.Text) = False Then
                Dialogue.Avertir("L'adresse en Cc n'est pas valide.", "Exemple : prenom.nom@domaine.fr")
                validation = False
            End If
        End If

        'Contrôle mail sendMailBc
        If TxtSendMailBc.Text <> "" Then
            If ModuleUtilsBase.IsValidEmail(TxtSendMailBc.Text) = False Then
                Dialogue.Avertir("L'adresse en Cci n'est pas valide.", "Exemple : prenom.nom@domaine.fr")
                validation = False
            End If
        End If

        'Contrôle mail sendMailFrom

        'Contrôle sujet est renseignée
        If TxtSendMailSubject.Text = "" Then
            Dialogue.Avertir("Le sujet est obligatoire.")
            validation = False
        End If

        'Contrôle message est renseignée
        If TxtSendMailMessage.Text = "" Then
            Dialogue.Avertir("Le message est vide.", "Rédigez-le avant d'envoyer.")
            validation = False
        End If

        'Validation
        If validation = True Then
            SendMessage()
        End If

    End Sub

    Private Sub SendMessage()

        'Ecriture dans la table "send_mail_trigger"
        Dim mail As New MailDB
        mail.sendMailTo = TxtSendMailTo.Text
        mail.sendMailCc = TxtSendMailCc.Text
        mail.sendMailBcc = TxtSendMailBc.Text
        mail.sendMailFrom = sendMailFrom
        mail.sendMailSender = sendMailsender
        mail.sendMailSubject = TxtSendMailSubject.Text
        mail.sendMailMessage = TxtSendMailMessage.Text
        mail.sendMailPath = ""

        Dim mailDao As New MailDao
        If mailDao.CreateMail(mail, userLog) = True Then
            Dim form As New RadFNotification()
            form.Message = "Mail en cours d'envoi"
            form.Show()
            Close()
        Else
            Dialogue.Avertir("L'email n'a pas été envoyé.", "Réessayez. Si le problème persiste, contactez votre administrateur.")
        End If

    End Sub

    Private Sub RadBtnAbandon_Click(sender As Object, e As EventArgs) Handles RadBtnAbandon.Click
        Close()
    End Sub
End Class
