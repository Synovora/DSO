Imports System.Data.SqlClient

Public Class OrdonnanceDetailDao
    Inherits StandardDao

    ''' <summary>
    ''' Lit une ligne d'ordonnance (détail) telle quelle, sans toucher à la base.
    ''' IDataRecord plutôt que SqlDataReader pour qu'un test puisse fournir la ligne.
    ''' </summary>
    Public Shared Function BuildBean(record As System.Data.IDataRecord) As OrdonnanceDetail
        Dim ordonnanceDetail As New OrdonnanceDetail With {
            .LigneId = record("oa_ordonnance_ligne_id"),
            .Traitement = Coalesce(record("oa_ordonnance_traitement"), False),
            .TraitementId = Coalesce(record("oa_traitement_id"), 0),
            .OrdreAffichage = Coalesce(record("oa_traitement_ordre_affichage"), 0),
            .Ald = Coalesce(record("oa_traitement_ald"), False),
            .ADelivrer = Coalesce(record("oa_traitement_a_delivrer"), False),
            .MedicamentCis = Coalesce(record("oa_traitement_medicament_cis"), 0),
            .MedicamentDci = Coalesce(record("oa_traitement_medicament_dci"), ""),
            .DateDebut = Coalesce(record("oa_traitement_date_debut"), Nothing),
            .DateFin = Coalesce(record("oa_traitement_date_fin"), Nothing),
            .Duree = Coalesce(record("oa_traitement_duree"), 0),
            .Posologie = Coalesce(record("oa_traitement_posologie"), ""),
            .PosologieBase = Coalesce(record("oa_traitement_posologie_base"), ""),
            .PosologieRythme = Coalesce(record("oa_traitement_posologie_rythme"), 0),
            .PosologieMatin = Coalesce(record("oa_traitement_posologie_matin"), 0),
            .PosologieMidi = Coalesce(record("oa_traitement_posologie_midi"), 0),
            .PosologieApresMidi = Coalesce(record("oa_traitement_posologie_apres_midi"), 0),
            .PosologieSoir = Coalesce(record("oa_traitement_posologie_soir"), 0),
            .FractionMatin = Coalesce(record("oa_traitement_fraction_matin"), ""),
            .FractionMidi = Coalesce(record("oa_traitement_fraction_midi"), ""),
            .FractionApresMidi = Coalesce(record("oa_traitement_fraction_apres_midi"), ""),
            .FractionSoir = Coalesce(record("oa_traitement_fraction_soir"), ""),
            .PosologieCommentaire = Coalesce(record("oa_traitement_posologie_commentaire"), ""),
            .Commentaire = Coalesce(record("oa_traitement_commentaire"), ""),
            .Fenetre = Coalesce(record("oa_traitement_fenetre"), False),
            .FenetreDateDebut = Coalesce(record("oa_traitement_fenetre_date_debut"), Nothing),
            .FenetreDateFin = Coalesce(record("oa_traitement_fenetre_date_fin"), Nothing),
            .Inactif = Coalesce(record("oa_traitement_inactif"), False)
        }
        Return ordonnanceDetail
    End Function

    Public Function GetOrdonnanceLigneById(OrdonnanceLigneId As Long) As OrdonnanceDetail
        Dim ordonnanceDetail As OrdonnanceDetail
        Dim con As SqlConnection = GetConnection()
        Try
            Dim command As SqlCommand = con.CreateCommand()
            command.CommandText = "SELECT * FROM oasis.oa_patient_ordonnance_detail WHERE oa_ordonnance_ligne_id = @ordonnanceLigneId"
            command.Parameters.AddWithValue("@ordonnanceLigneId", OrdonnanceLigneId)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    ordonnanceDetail = BuildBean(reader)
                Else
                    Throw New ArgumentException("Ordonnance inexistante !")
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
        Return ordonnanceDetail
    End Function

    Public Function GetOrdonnanceLigneByOrdonnanceId(ordonnanceId As Integer) As List(Of OrdonnanceDetail)
        Dim ordonnanceDetail As New List(Of OrdonnanceDetail)
        Dim con As SqlConnection = GetConnection()
        Try
            Dim command As SqlCommand = con.CreateCommand()
            command.CommandText =
                "SELECT * FROM oasis.oa_patient_ordonnance_detail WHERE oa_ordonnance_id = @ordonnanceId " &
                "ORDER BY oa_traitement_ordre_affichage, oa_ordonnance_ligne_id;"
            command.Parameters.AddWithValue("@ordonnanceId", ordonnanceId)
            Using reader As SqlDataReader = command.ExecuteReader()
                While (reader.Read())
                    ordonnanceDetail.Add(BuildBean(reader))
                End While
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
        Return ordonnanceDetail
    End Function

    'TODO: change it
    Public Function GetAllOrdonnanceLigneSelectAldByOrdonnanceId(ordonnanceId As Integer, traitementAld As Boolean) As DataTable
        ' Un Boolean concaténé donne 'True'/'False', que SQL Server doit convertir
        ' vers bit : comparaison fragile et dépendante de la culture.
        Dim SQLString As String = "SELECT * FROM oasis.oa_patient_ordonnance_detail" &
                    " WHERE oa_ordonnance_id = @ordonnanceId" &
                    " And oa_traitement_ald = @traitementAld" &
                    " ORDER BY oa_traitement_ordre_affichage, oa_ordonnance_ligne_id"
        Using con As SqlConnection = GetConnection()
            Dim OrdonnanceDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Using OrdonnanceDataAdapter
                OrdonnanceDataAdapter.SelectCommand = New SqlCommand(SQLString, con)
                With OrdonnanceDataAdapter.SelectCommand.Parameters
                    .AddWithValue("@ordonnanceId", ordonnanceId)
                    .AddWithValue("@traitementAld", traitementAld)
                End With
                Dim OrdonnanceDataTable As DataTable = New DataTable()
                Using OrdonnanceDataTable
                    Try
                        OrdonnanceDataAdapter.Fill(OrdonnanceDataTable)
                    Catch ex As Exception
                        Throw ex
                    End Try
                    Return OrdonnanceDataTable
                End Using
            End Using
        End Using
    End Function

    Public Function CreationOrdonnanceDetail(ordonnanceDetail As OrdonnanceDetail) As Integer
        CreationOrdonnanceDetails({ordonnanceDetail})
        Return 0
    End Function

    ''' <summary>
    ''' Crée ces lignes d'ordonnance dans l'ordre reçu, en un aller-retour par
    ''' LignesParEnvoi lignes. Chaque envoi est une transaction : en cas d'erreur, aucune
    ''' de ses lignes n'est écrite.
    ''' </summary>
    Public Sub CreationOrdonnanceDetails(ordonnanceDetails As IReadOnlyList(Of OrdonnanceDetail))
        '28 paramètres SQL par ligne, pour 2 100 admis par SQL Server
        Const LignesParEnvoi As Integer = 70
        For debut = 0 To ordonnanceDetails.Count - 1 Step LignesParEnvoi
            Using con As SqlConnection = GetConnection()
                Dim cmd As New SqlCommand() With {.Connection = con}
                Dim sql As New System.Text.StringBuilder("SET XACT_ABORT ON; BEGIN TRANSACTION;" & vbCrLf)
                For i = debut To Math.Min(debut + LignesParEnvoi, ordonnanceDetails.Count) - 1
                    AjouterInsertion(sql, cmd.Parameters, ordonnanceDetails(i), i.ToString)
                Next
                sql.AppendLine("COMMIT TRANSACTION;")
                cmd.CommandText = sql.ToString()
                cmd.ExecuteNonQuery()
            End Using
        Next
    End Sub

    ''' <param name="n">Suffixe des paramètres SQL de cette ligne.</param>
    Private Shared Sub AjouterInsertion(sql As System.Text.StringBuilder, parametres As SqlParameterCollection, ordonnanceDetail As OrdonnanceDetail, n As String)
        Dim SQLstring As String = "insert into oasis.oa_patient_ordonnance_detail" &
        " (oa_ordonnance_id, oa_ordonnance_traitement, oa_traitement_id, oa_traitement_ordre_affichage, oa_traitement_ald," &
        " oa_traitement_a_delivrer, oa_traitement_medicament_cis, oa_traitement_medicament_dci, oa_traitement_duree, oa_traitement_posologie," &
        " oa_traitement_date_debut, oa_traitement_date_fin, oa_traitement_posologie_base, oa_traitement_posologie_rythme, oa_traitement_posologie_matin," &
        " oa_traitement_posologie_midi, oa_traitement_posologie_apres_midi, oa_traitement_posologie_soir, oa_traitement_posologie_commentaire, oa_traitement_commentaire," &
        " oa_traitement_fraction_matin,oa_traitement_fraction_midi, oa_traitement_fraction_apres_midi, oa_traitement_fraction_soir," &
        " oa_traitement_fenetre, oa_traitement_fenetre_date_debut, oa_traitement_fenetre_date_fin, oa_traitement_inactif)" &
        " VALUES (@ordonnanceId, @traitement, @traitementId, @ordreAffichage, @ald," &
        " @aDelivrer, @medicamentCis, @medicamentDci, @duree, @posologie," &
        " @dateDebut, @dateFin, @posologieBase, @posologieRythme, @posologieMatin," &
        " @posologieMidi, @posologieApresMidi, @posologieSoir, @posologieCommentaire, @commentaire," &
        " @FractionMatin, @FractionMidi, @FractionApresMidi, @FractionSoir," &
        " @fenetre, @fenetreDateDebut, @fenetreDateFin, @inactif)"
        sql.AppendLine(System.Text.RegularExpressions.Regex.Replace(SQLstring, "@\w+", "$0_" & n) & ";")
        With parametres
            .AddWithValue("@ordonnanceId_" & n, ordonnanceDetail.OrdonnanceId)
            .AddWithValue("@traitement_" & n, ordonnanceDetail.Traitement)
            .AddWithValue("@traitementId_" & n, ordonnanceDetail.TraitementId)
            .AddWithValue("@ordreAffichage_" & n, ordonnanceDetail.OrdreAffichage.ToString)
            .AddWithValue("@ald_" & n, ordonnanceDetail.Ald)
            .AddWithValue("@aDelivrer_" & n, ordonnanceDetail.ADelivrer)
            .AddWithValue("@medicamentCis_" & n, ordonnanceDetail.MedicamentCis.ToString)
            .AddWithValue("@medicamentDci_" & n, ordonnanceDetail.MedicamentDci)
            .AddWithValue("@dateDebut_" & n, ordonnanceDetail.DateDebut)
            .AddWithValue("@dateFin_" & n, ordonnanceDetail.DateFin)
            .AddWithValue("@duree_" & n, ordonnanceDetail.Duree)
            .AddWithValue("@posologie_" & n, ordonnanceDetail.Posologie)
            .AddWithValue("@posologieBase_" & n, ordonnanceDetail.PosologieBase)
            .AddWithValue("@posologieRythme_" & n, ordonnanceDetail.PosologieRythme.ToString)
            .AddWithValue("@posologieMatin_" & n, ordonnanceDetail.PosologieMatin.ToString)
            .AddWithValue("@posologieMidi_" & n, ordonnanceDetail.PosologieMidi.ToString)
            .AddWithValue("@posologieApresMidi_" & n, ordonnanceDetail.PosologieApresMidi.ToString)
            .AddWithValue("@posologieSoir_" & n, ordonnanceDetail.PosologieSoir.ToString)
            .AddWithValue("@fractionMatin_" & n, ordonnanceDetail.FractionMatin)
            .AddWithValue("@fractionMidi_" & n, ordonnanceDetail.FractionMidi)
            .AddWithValue("@fractionApresMidi_" & n, ordonnanceDetail.FractionApresMidi)
            .AddWithValue("@fractionSoir_" & n, ordonnanceDetail.FractionSoir)
            .AddWithValue("@posologieCommentaire_" & n, ordonnanceDetail.PosologieCommentaire)
            .AddWithValue("@commentaire_" & n, ordonnanceDetail.Commentaire)
            .AddWithValue("@fenetre_" & n, ordonnanceDetail.Fenetre)
            .AddWithValue("@fenetreDateDebut_" & n, ordonnanceDetail.FenetreDateDebut)
            .AddWithValue("@fenetreDateFin_" & n, ordonnanceDetail.FenetreDateFin)
            .AddWithValue("@inactif_" & n, False)
        End With
    End Sub

    Public Sub ModificationOrdonnanceDetailALD(OrdonnanceLigneId As Integer, ald As Boolean)
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim con As SqlConnection = GetConnection()
        Dim SQLstring As String = "UPDATE oasis.oa_patient_ordonnance_detail SET" &
        " oa_traitement_ald = @ald" &
        " WHERE oa_ordonnance_ligne_id = @ordonnanceId"
        Dim cmd As New SqlCommand(SQLstring, con)
        With cmd.Parameters
            .AddWithValue("@ordonnanceId", OrdonnanceLigneId)
            .AddWithValue("@ald", ald)
        End With
        Try
            da.UpdateCommand = cmd
            da.UpdateCommand.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
    End Sub

    Public Sub ModificationOrdonnanceDetailDelivrance(OrdonnanceLigneId As Integer, delivrance As Boolean)
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim con As SqlConnection = GetConnection()
        Dim SQLstring As String = "UPDATE oasis.oa_patient_ordonnance_detail SET" &
        " oa_traitement_a_delivrer = @delivrance" &
        " WHERE oa_ordonnance_ligne_id = @ordonnanceId"
        Dim cmd As New SqlCommand(SQLstring, con)
        With cmd.Parameters
            .AddWithValue("@ordonnanceId", OrdonnanceLigneId)
            .AddWithValue("@delivrance", delivrance)
        End With
        Try
            da.UpdateCommand = cmd
            da.UpdateCommand.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
    End Sub

    Public Sub ModificationOrdonnanceDetail(OrdonnanceLigneId As Integer, posologieCommentaire As String, duree As Integer, posologie As String)
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim con As SqlConnection = GetConnection()
        Dim SQLstring As String = "UPDATE oasis.oa_patient_ordonnance_detail SET" &
        " oa_traitement_posologie_commentaire = @posologieCommentaire," &
        " oa_traitement_posologie = @posologie," &
        " oa_traitement_duree = @duree" &
        " WHERE oa_ordonnance_ligne_id = @ordonnanceId"
        Dim cmd As New SqlCommand(SQLstring, con)
        With cmd.Parameters
            .AddWithValue("@ordonnanceId", OrdonnanceLigneId)
            .AddWithValue("@posologie", posologie)
            .AddWithValue("@posologieCommentaire", posologieCommentaire)
            .AddWithValue("@duree", duree)
        End With
        Try
            da.UpdateCommand = cmd
            da.UpdateCommand.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
    End Sub

    Public Sub SuppressionOrdonnanceDetailByDrcId(ordonnanceId As Long)
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim con As SqlConnection = GetConnection()
        Dim SQLstring As String = "DELETE oasis.oa_patient_ordonnance_detail" &
        " WHERE oa_ordonnance_ligne_id = @ordonnanceId"
        Dim cmd As New SqlCommand(SQLstring, con)
        With cmd.Parameters
            .AddWithValue("@ordonnanceId", ordonnanceId)
        End With
        Try
            da.DeleteCommand = cmd
            da.DeleteCommand.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
    End Sub

End Class
