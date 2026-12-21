Imports System.Data.SqlClient

Public Class AldDao
    Inherits StandardDao

    ''' <summary>
    ''' Lit une ligne telle quelle, sans toucher à la base. IDataRecord plutôt que
    ''' SqlDataReader pour qu'un test puisse fournir la ligne.
    ''' </summary>
    Public Shared Function BuildBean(record As System.Data.IDataRecord) As Ald
        Dim ald As New Ald With {
            .AldId = record("oa_ald_id"),
            .AldCode = Coalesce(record("oa_ald_code"), ""),
            .AldDescription = Coalesce(record("oa_ald_description"), "")
        }
        Return ald
    End Function

    Public Function GetAldById(AldId As Integer) As Ald
        Dim ald As Ald
        Dim con As SqlConnection = GetConnection()
        Try
            Dim command As SqlCommand = con.CreateCommand()
            command.CommandText = "select * from oasis.oa_ald where oa_ald_id = @id"
            command.Parameters.AddWithValue("@id", AldId)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    ald = BuildBean(reader)
                Else
                    Throw New ArgumentException("ALD inexistante !")
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
        Return ald
    End Function

    'Public Function GetAllAld() As DataTable
    '    Dim SQLString As String = "SELECT oa_ald_id, oa_ald_code, oa_ald_description FROM oasis.oa_ald;"

    '    Using con As SqlConnection = GetConnection()
    '        Dim AldDataAdapter As SqlDataAdapter = New SqlDataAdapter()
    '        Using AldDataAdapter
    '            AldDataAdapter.SelectCommand = New SqlCommand(SQLString, con)
    '            Dim AldDataTable As DataTable = New DataTable()
    '            Using AldDataTable
    '                Try
    '                    AldDataAdapter.Fill(AldDataTable)
    '                    Dim command As SqlCommand = con.CreateCommand()
    '                Catch ex As Exception
    '                    Throw ex
    '                End Try
    '                Return AldDataTable
    '            End Using
    '        End Using
    '    End Using
    'End Function

    Public Function DateFinALD(patientId As Integer) As String
        Using con As SqlConnection = GetConnection()
            Using AldDataAdapter As New SqlDataAdapter(SqlAldValidesPatient(patientId), con)
                Using AldDataTable As New DataTable()
                    AldDataAdapter.Fill(AldDataTable)
                    Return TexteDateFinALD(AldDataTable)
                End Using
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Requête de DateFinALD, aussi lue par PatientDao.GetAlertesPatient avec
    ''' les contre-indications et les allergies, en un seul aller-retour.
    ''' </summary>
    Friend Shared Function SqlAldValidesPatient(patientId As Integer) As String
        Return "SELECT * FROM oasis.oa_antecedent" &
            " WHERE oa_antecedent_type = 'A'" &
            " AND oa_antecedent_statut_affichage = 'P'" &
            " AND (oa_antecedent_inactif = '0' OR oa_antecedent_inactif is Null)" &
            " AND oa_antecedent_ald_valide = 1" &
            " AND oa_antecedent_patient_id = " + patientId.ToString + ";"
    End Function

    ''' <summary>Infobulle des ALD à partir des lignes de SqlAldValidesPatient.</summary>
    Friend Shared Function TexteDateFinALD(AldDataTable As DataTable) As String
        Dim StringRetour As String = ""
        Dim PremierPassage As Boolean = True
        Dim rowCount As Integer = AldDataTable.Rows.Count - 1

        For i = 0 To rowCount Step 1
            Dim DateFin As Date = AldDataTable.Rows(i)("oa_antecedent_ald_date_fin")
            Dim DateControle As Date = DateFin.AddMonths(1)
            Dim DateMax As New Date(2999, 12, 31, 0, 0, 0)
            If DateControle.Date > Date.Now.Date OrElse DateFin.Date = DateMax.Date Then
                If PremierPassage = True Then
                    PremierPassage = False
                    StringRetour = "Expiration ALD : " + vbCrLf + "   " + DateFin.ToString("dd-MM-yyyy")
                Else
                    StringRetour = StringRetour + vbCrLf + "   " + DateFin.ToString("dd-MM-yyyy")
                End If
            End If
        Next

        Return StringRetour
    End Function

    ''' <summary>
    ''' IsPatientALD et DateFinALD en un seul aller-retour, pour la liste des patients
    ''' où ils sont lus à chaque clic sur une ligne.
    ''' </summary>
    Public Function LireALD(patientId As Integer) As (EnCours As Boolean, TexteDateFin As String)
        Using con As SqlConnection = GetConnection()
            Using AldDataAdapter As New SqlDataAdapter(SqlAldValidesPatient(patientId), con)
                Using AldDataTable As New DataTable()
                    AldDataAdapter.Fill(AldDataTable)
                    If Not ContientALDEnCours(AldDataTable, Date.Now) Then Return (False, "")
                    Return (True, TexteDateFinALD(AldDataTable))
                End Using
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Même règle que la requête de IsPatientALD, appliquée aux lignes de
    ''' SqlAldValidesPatient : fin au 31/12/2999, ou au plus tard il y a 30 jours.
    ''' </summary>
    Friend Shared Function ContientALDEnCours(AldDataTable As DataTable, maintenant As Date) As Boolean
        Dim DateMax As New Date(2999, 12, 31)
        Dim DateValide As Date = maintenant.AddDays(-30).Date
        For Each row As DataRow In AldDataTable.Rows
            If row("oa_antecedent_ald_date_fin") Is DBNull.Value Then Continue For
            Dim DateFin As Date = CDate(row("oa_antecedent_ald_date_fin")).Date
            If DateFin = DateMax OrElse DateFin >= DateValide Then Return True
        Next
        Return False
    End Function

    Public Function IsPatientALD(patientId As Integer) As Boolean
        Dim CodeRetour As Boolean = False
        Dim DateMax As New Date(2999, 12, 31, 0, 0, 0)
        Dim DateValide As Date = Date.Now().AddDays(-30)
        Dim SQLString As String = "SELECT oa_antecedent_id, oa_antecedent_ald_date_fin" &
            " FROM oasis.oa_antecedent" &
            " WHERE oa_antecedent_type = 'A'" &
            " AND oa_antecedent_statut_affichage = 'P'" &
            " AND (oa_antecedent_inactif = '0' OR oa_antecedent_inactif is Null)" &
            " AND oa_antecedent_ald_valide = 1" &
            " AND (oa_antecedent_ald_date_fin = '" & DateMax.ToString("yyyy-MM-dd") & "' OR oa_antecedent_ald_date_fin >= '" & DateValide.ToString("yyyy-MM-dd") & "')" &
            " AND oa_antecedent_patient_id = " + patientId.ToString + ";"

        Using con As SqlConnection = GetConnection()
            Dim AldDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Using AldDataAdapter
                AldDataAdapter.SelectCommand = New SqlCommand(SQLString, con)
                Dim AldDataTable As DataTable = New DataTable()
                Using AldDataTable
                    Try
                        AldDataAdapter.Fill(AldDataTable)
                        Dim command As SqlCommand = con.CreateCommand()
                    Catch ex As Exception
                        Throw ex
                    End Try

                    If AldDataTable.Rows.Count > 0 Then
                        CodeRetour = True
                    End If

                    Return CodeRetour
                End Using
            End Using
        End Using
    End Function

End Class
