Imports System.Threading.Tasks
Imports Telerik.WinForms.Documents.Model
Imports Telerik.WinForms.Documents.Layout
Imports Telerik.WinControls.RichTextEditor.UI
Imports Oasis_Common
Imports Nethereum.Hex.HexConvertors.Extensions
Imports QRCoder

Public Class PrtOrdonnance

    Public Enum TypeOrdonnance
        BASE
        VACCIN
    End Enum

    Public Property SelectedPatient As Patient
    Public Property SelectedOrdonnanceId As Long
    Public Property Type As TypeOrdonnance = TypeOrdonnance.BASE

    ReadOnly EditTools As New OasisTextTools

    ReadOnly ordonnanceDao As New OrdonnanceDao
    ReadOnly ordonnanceDetailDao As New OrdonnanceDetailDao
    ReadOnly episodeParametreDao As New EpisodeParametreDao
    ReadOnly traitementDao As New TraitementDao
    ReadOnly userDao As New UserDao
    ReadOnly siteDao As New SiteDao
    ReadOnly uniteSanitaireDao As New UniteSanitaireDao
    ReadOnly siegeDao As New SiegeDao
    ReadOnly profilDao As New ProfilDao
    ReadOnly theriaqueDao As New TheriaqueDao
    ReadOnly aldDao As New AldDao
    ' Adresse du vérificateur imprimée dans le QR code des ordonnances. Construite
    ' depuis la configuration : elle était figée sur un serveur particulier, et
    ' une ordonnance imprimée conserve ce lien pour des années.
    ReadOnly SIGN_URL As String = UrlPortail() & "/Sign/Check/"

    Dim ordonnance As Ordonnance

    Dim PatientIsAld As Boolean = False
    Dim TraitementAldExiste As Boolean = False

    Public Sub PrintDocument()
        Try
            GenereDocument()
            EditTools.PrintPreview()
        Catch ex As Exception
            MsgBox(ex.Message())
        Finally
            EditTools.Dispose()
        End Try
    End Sub

    Public Function ExportDocumenttoPdfBytes() As Byte()

        Try
            GenereDocument()
            Return EditTools.exportToPdf()
        Finally
            EditTools.Dispose()
        End Try
    End Function

    'Lectures du document, lancées ensemble. Prendre refait ici celle qui aurait échoué.
    Private lecturePoids As Task(Of Double)
    Private lectureLignesAld As Task(Of DataTable)
    Private lectureLignesNonAld As Task(Of DataTable)
    Private lectureSignataire As Task(Of Tuple(Of Utilisateur, Profil))
    Private signataire As Tuple(Of Utilisateur, Profil)

    Private Shared Function LireSignataire(utilisateurId As Long) As Tuple(Of Utilisateur, Profil)
        Dim medecin As Utilisateur = New UserDao().GetUserById(utilisateurId)
        Return Tuple.Create(medecin, New ProfilDao().getProfilById(medecin.UtilisateurProfilId))
    End Function

    Private Sub GenereDocument()

        Dim ordonnanceId As Long = SelectedOrdonnanceId
        Dim patientId As Long = SelectedPatient.PatientId
        Dim lectureOrdonnance = LectureParallele.Demarrer(Function() New OrdonnanceDao().GetOrdonnaceById(ordonnanceId))
        Dim lectureALD = LectureParallele.Demarrer(Function() New AldDao().IsPatientALD(patientId))
        lecturePoids = LectureParallele.Demarrer(Function() New EpisodeParametreDao().GetPoidsByEpisodeIdOrLastKnow(0, patientId))
        lectureLignesAld = LectureParallele.Demarrer(Function() New OrdonnanceDetailDao().GetAllOrdonnanceLigneSelectAldByOrdonnanceId(ordonnanceId, True))
        lectureLignesNonAld = LectureParallele.Demarrer(Function() New OrdonnanceDetailDao().GetAllOrdonnanceLigneSelectAldByOrdonnanceId(ordonnanceId, False))
        EditTools.PreparerEntete(SelectedPatient)

        LectureParallele.Attendre(lectureOrdonnance)
        ordonnance = LectureParallele.Prendre(lectureOrdonnance, Function() ordonnanceDao.GetOrdonnaceById(SelectedOrdonnanceId))
        Dim signataireId As Long = ordonnance.UserValidation
        lectureSignataire = LectureParallele.Demarrer(Function() LireSignataire(signataireId))
        LectureParallele.Attendre(lectureALD, lecturePoids, lectureLignesAld, lectureLignesNonAld)

        If LectureParallele.Prendre(lectureALD, Function() aldDao.IsPatientALD(patientId)) Then
            PatientIsAld = True
        End If

        Dim section = EditTools.CreateSection()
        Dim document = EditTools.AddSectionIntoDocument(Nothing, section)

        PrintEtatCivil(section)
        PrintEnteteALD(section)
        EditTools.InsertFragmentToEditor(document)
        EditTools.InsertFragmentToEditor(PrintOrdonnanceDetail(True))

        'Si au moins un traitement ALD existe, il faut présenter la signature du praticien qui a validé l'ordonnance
        Dim sectionAld = EditTools.CreateSection()
        Dim documentAld = EditTools.AddSectionIntoDocument(Nothing, sectionAld)
        If TraitementAldExiste = True Then
            PrintBasPage(sectionAld)
            EditTools.InsertFragmentToEditor(documentAld)
        Else
            EditTools.CreateParagraphIntoSection(sectionAld)
            EditTools.AddNewLigne()
            EditTools.AddNewLigne()
            EditTools.AddNewLigne()
            EditTools.AddNewLigne()
            EditTools.InsertFragmentToEditor(documentAld)
        End If

        Dim sectionNonALD = EditTools.CreateSection()
        Dim documentNonALD = EditTools.AddSectionIntoDocument(Nothing, sectionNonALD)
        PrintEnteteNonALD(sectionNonALD)
        EditTools.InsertFragmentToEditor(documentNonALD)
        EditTools.InsertFragmentToEditor(PrintOrdonnanceDetail(False))

        Dim sectionFin = EditTools.CreateSection()
        Dim documentFin = EditTools.AddSectionIntoDocument(Nothing, sectionFin)
        PrintBasPage(sectionFin)
        EditTools.InsertFragmentToEditor(documentFin)
        EditTools.AddHeader(SelectedPatient, "Ordonnance")
        EditTools.AddPageNumber()
    End Sub

    Private Sub PrintEtatCivil(section As Section)
        With EditTools
            .CreateParagraphIntoSection(section,, RadTextAlignment.Left)
            Dim Poids As Double = LectureParallele.Prendre(lecturePoids, Function() episodeParametreDao.GetPoidsByEpisodeIdOrLastKnow(0, SelectedPatient.PatientId))
            If Poids > 0 Then
                .AddTexteLine("Poids : " & Poids & " Kg")
            End If
            .AddTexte("Age : " & SelectedPatient.PatientAge)

            .CreateParagraphIntoSection(section,, RadTextAlignment.Right)
            Dim SiteDescription As String = Environnement.Table_site.GetSiteDescription(SelectedPatient.PatientSiteId)
            Dim DateValidationOrdonnance As Date = ordonnance.DateValidation
            .AddTexteLine(SiteDescription & ", le " & DateValidationOrdonnance.ToString("dd.MM.yyyy"))
        End With
    End Sub

    Private Sub PrintEnteteALD(section As Section)
        If PatientIsAld = False Then
            Return
        End If

        With EditTools
            .CreateParagraphIntoSection(section, 12, RadTextAlignment.Center)
            .AddTexteLine("-------------------------------------------------------------------------------------------------------------------")
            Dim enteteAld As String = "Prescriptions relatives au traitement de l'affection longue durée reconnue (liste ou hors liste)"
            .AddTexteLine(enteteAld, 11, FontWeights.Bold)
            .AddTexteLine("AFFECTION EXONERANTE", 14)
            .AddTexte("-------------------------------------------------------------------------------------------------------------------")
        End With
    End Sub

    Private Sub PrintEnteteNonALD(section As Section)
        If PatientIsAld = False Then
            Return
        End If

        With EditTools
            .CreateParagraphIntoSection(section, 12, RadTextAlignment.Center)
            .AddTexteLine("-------------------------------------------------------------------------------------------------------------------")
            Dim enteteAld As String = "Prescriptions sans rapport avec l'affection longue durée"
            .AddTexteLine(enteteAld, 11, FontWeights.Bold)
            .AddTexteLine("MALADIES INTERCURRENTES", 14)
            .AddTexte("-------------------------------------------------------------------------------------------------------------------")
        End With
    End Sub

    Private Function PrintOrdonnanceDetail(SelectionALD As Boolean) As RadDocument
        Try
            Dim document As New RadDocument()
            If PatientIsAld = False AndAlso SelectionALD = True Then
                Return document
            End If

            Const LargeurCol1 As Integer = 475
            Const LargeurCol2 As Integer = 70
            Const LargeurCol3 As Integer = 85


            Dim section As New Section()
            Dim table As New Table With {
                .LayoutMode = TableLayoutMode.Fixed,
                .StyleName = RadDocumentDefaultStyles.DefaultTableGridStyleName
            }

            Dim dt As DataTable
            Dim lireLignes = Function() ordonnanceDetailDao.GetAllOrdonnanceLigneSelectAldByOrdonnanceId(SelectedOrdonnanceId, SelectionALD)
            If SelectionALD Then
                dt = LectureParallele.Prendre(lectureLignesAld, lireLignes)
            Else
                dt = LectureParallele.Prendre(lectureLignesNonAld, lireLignes)
            End If
            Dim traitements = traitementDao.GetTraitementsById(
                From ligne In dt.AsEnumerable() Let id = CLng(Coalesce(ligne("oa_traitement_id"), 0)) Where id <> 0 Select id)
            Dim i As Integer
            Dim rowCount As Integer = dt.Rows.Count - 1

            If dt.Rows.Count > 0 Then
                Dim row0 As New TableRow()

                Dim celleTitre1 As New TableCell With {
                    .PreferredWidth = New TableWidthUnit(TableWidthUnitType.Fixed, LargeurCol1)
                }
                Dim spanTitre1 As New Span With {
                    .FontSize = 10,
                    .FontWeight = Telerik.WinControls.RichTextEditor.UI.FontWeights.Bold
                }
                Dim paragrapheTitre1 As New Paragraph()
                spanTitre1.Text = "Spécialité"
                paragrapheTitre1.Inlines.Add(spanTitre1)
                celleTitre1.Blocks.Add(paragrapheTitre1)
                row0.Cells.Add(celleTitre1)

                Dim cellTitre2 As New TableCell With {
                    .PreferredWidth = New TableWidthUnit(TableWidthUnitType.Fixed, LargeurCol2)
                }
                Dim spanTitre2 As New Span With {
                    .FontSize = 10,
                    .FontWeight = Telerik.WinControls.RichTextEditor.UI.FontWeights.Normal
                }
                Dim paragrapheTitre2 As New Paragraph()
                spanTitre2.Text = "Durée"
                paragrapheTitre2.TextAlignment = RadTextAlignment.Center
                paragrapheTitre2.Inlines.Add(spanTitre2)
                cellTitre2.Blocks.Add(paragrapheTitre2)
                row0.Cells.Add(cellTitre2)

                Dim cellTitre3 As New TableCell With {
                    .PreferredWidth = New TableWidthUnit(TableWidthUnitType.Fixed, LargeurCol3)
                }
                Dim spanTitre3 As New Span With {
                    .FontSize = 10
                }
                spanTitre2.FontWeight = Telerik.WinControls.RichTextEditor.UI.FontWeights.Normal
                Dim paragrapheTitre3 As New Paragraph()
                spanTitre3.Text = "Délivrance"
                paragrapheTitre3.Inlines.Add(spanTitre3)
                cellTitre3.Blocks.Add(paragrapheTitre3)
                row0.Cells.Add(cellTitre3)

                table.Rows.Add(row0)

                For i = 0 To rowCount Step 1
                    Dim traitementALD As Boolean = Coalesce(dt.Rows(i)("oa_traitement_ald"), False)
                    If SelectionALD = True Then
                        If traitementALD = False Then
                            Continue For
                        End If
                    Else
                        If traitementALD = True Then
                            Continue For
                        End If
                    End If

                    If SelectionALD = True AndAlso TraitementAldExiste = False Then
                        TraitementAldExiste = True
                    End If

                    Dim Posologie As String = dt.Rows(i)("oa_traitement_posologie")
                    Dim traitementId As Long = Coalesce(dt.Rows(i)("oa_traitement_id"), 0)

                    Dim traitement As New Traitement
                    If traitementId <> 0 AndAlso Not traitements.TryGetValue(traitementId, traitement) Then
                        'Même erreur que TraitementDao.GetTraitementById
                        Throw New ArgumentException("Traitement inexistant !")
                    End If

                    Dim duree As Integer = Coalesce(dt.Rows(i)("oa_traitement_duree"), 0)
                    Dim MedicamentAld As Boolean = Coalesce(dt.Rows(i)("oa_traitement_ald"), False)
                    Dim MedicamentADelivrer As Boolean = Coalesce(dt.Rows(i)("oa_traitement_a_delivrer"), False)

                    Dim row As New TableRow()

                    Dim cellDetail1 As New TableCell With {
                        .PreferredWidth = New TableWidthUnit(TableWidthUnitType.Fixed, LargeurCol1)
                    }
                    Dim spanDetail11 As New Span With {
                        .FontSize = 10,
                        .FontWeight = Telerik.WinControls.RichTextEditor.UI.FontWeights.Bold
                    }
                    Dim paragrapheDetail1 As New Paragraph()

                    If traitementId <> 0 Then
                        spanDetail11.Text = traitement.DenominationLongue
                    Else
                        spanDetail11.Text = Coalesce(dt.Rows(i)("oa_traitement_posologie_commentaire"), "")
                    End If

                    If spanDetail11.Text <> "" Then
                        paragrapheDetail1.Inlines.Add(spanDetail11)
                    End If

                    Dim spanDetail12 As New Span With {
                        .FontSize = 10,
                        .FontWeight = Telerik.WinControls.RichTextEditor.UI.FontWeights.Normal
                    }

                    Dim PosologieBase As String = ""
                    If Coalesce(dt.Rows(i)("oa_traitement_posologie_base"), "") = "J" Then
                        PosologieBase = " / jour"
                    End If

                    If traitementId <> 0 Then
                        spanDetail12.Text = vbCrLf & "Posologie " & Posologie & PosologieBase & Coalesce(dt.Rows(i)("oa_traitement_posologie_commentaire"), "")
                        If spanDetail12.Text <> "" Then
                            paragrapheDetail1.Inlines.Add(spanDetail12)
                        End If
                    End If

                    cellDetail1.Blocks.Add(paragrapheDetail1)
                    row.Cells.Add(cellDetail1)

                    Dim cellDetail2 As New TableCell With {
                        .PreferredWidth = New TableWidthUnit(TableWidthUnitType.Fixed, LargeurCol2)
                    }
                    Dim spanDetail2 As New Span With {
                        .FontSize = 10
                    }
                    Dim paragrapheDetail2 As New Paragraph With {
                        .TextAlignment = TextAlignment.Center
                    }
                    spanDetail2.Text = duree & " jour(s)"
                    If spanDetail2.Text <> "" Then
                        paragrapheDetail2.Inlines.Add(spanDetail2)
                    End If
                    cellDetail2.Blocks.Add(paragrapheDetail2)
                    row.Cells.Add(cellDetail2)

                    Dim Delivrance As String = ""
                    If traitementId <> 0 Then
                        If MedicamentADelivrer = False Then
                            Delivrance = "Ne pas delivrer"
                        End If
                    End If

                    Dim cellDetail3 As New TableCell With {
                        .PreferredWidth = New TableWidthUnit(TableWidthUnitType.Fixed, LargeurCol3)
                    }
                    Dim spanDetail3 As New Span With {
                        .FontSize = 9
                    }
                    Dim paragrapheDetail3 As New Paragraph()
                    spanDetail3.Text = Delivrance
                    If spanDetail3.Text <> "" Then
                        paragrapheDetail3.Inlines.Add(spanDetail3)
                    End If
                    cellDetail3.Blocks.Add(paragrapheDetail3)
                    row.Cells.Add(cellDetail3)

                    table.Rows.Add(row)
                Next

                section.Blocks.Add(table)
                section.Blocks.Add(New Paragraph())
                document.Sections.Add(section)
            End If

            Return document
        Catch ex As Exception
            MsgBox(ex.Message())
        End Try
    End Function

    Private Sub PrintBasPage(section As Section)
        Try
            Dim QG As QRCodeGenerator = New QRCoder.QRCodeGenerator()
            Dim Data As QRCodeData = QG.CreateQrCode(SIGN_URL & Base64Url.Encoder(ordonnance.Signature.HexToByteArray()), QRCodeGenerator.ECCLevel.L)
            Dim my_qrCode = New QRCode(Data)
            With EditTools
                .CreateParagraphIntoSection(section,, RadTextAlignment.Right)
                If signataire Is Nothing Then
                    If lectureSignataire IsNot Nothing Then LectureParallele.Attendre(lectureSignataire)
                    signataire = LectureParallele.Prendre(lectureSignataire, Function() LireSignataire(ordonnance.UserValidation))
                End If
                Dim Medecin As Utilisateur = signataire.Item1
                Dim profil As Profil = signataire.Item2
                .AddTexteLine(Medecin.UtilisateurPrenom & " " & Medecin.UtilisateurNom & ", " & profil.Designation)
                .AddTexteLine("RPPS : " & Medecin.UtilisateurRPPS)
                .AddImage(New WriteableBitmap(my_qrCode.GetGraphic(3)), New Size(150, 150))
            End With
            With EditTools
                .CreateParagraphIntoSection(section,, RadTextAlignment.Left)
                .AddTexteLine(If(ordonnance.Renouvellement > 0, "A renouveller " & ordonnance.Renouvellement & " fois", "Non renouvelable"))
            End With
        Catch ex As Exception
            MsgBox(ex.Message())
        End Try
    End Sub
End Class
