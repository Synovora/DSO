Imports System.Data.SqlClient

Public Class AutoSuiviDao

    Inherits StandardDao

    ''' <summary>
    ''' Lit une ligne telle quelle, sans toucher à la base. IDataRecord plutôt que
    ''' SqlDataReader pour qu'un test puisse fournir la ligne.
    ''' </summary>
    Public Shared Function BuildBean(record As System.Data.IDataRecord) As AutoSuivi
        Return New AutoSuivi With {
            .PatientId = Coalesce(record("patient_id"), 0),
            .ParametreId = Coalesce(record("parametre_id"), 0)
        }
    End Function

    Public Function GetAutoSuiviByPatientIdAndParametreId(patientId As Long, parametreId As Long) As AutoSuivi
        Dim instance As AutoSuivi = Nothing
        Dim con As SqlConnection = GetConnection()
        Try
            Dim command As SqlCommand = con.CreateCommand()
            command.CommandText = "select * from oasis.oa_r_autosuivi where patient_id = @patient_id AND parametre_id = @parametre_id"
            command.Parameters.AddWithValue("@patient_id", patientId)
            command.Parameters.AddWithValue("@parametre_id", parametreId)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    instance = BuildBean(reader)
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
        Return instance
    End Function

    ''' <summary>Identifiants des paramètres qui ont une ligne d'auto-suivi pour ce patient.</summary>
    Public Function GetParametreIdsByPatient(patientId As Long) As HashSet(Of Long)
        Dim ids As New HashSet(Of Long)
        Using con As SqlConnection = GetConnection()
            Dim command As SqlCommand = con.CreateCommand()
            command.CommandText = "select * from oasis.oa_r_autosuivi where patient_id = @patient_id"
            command.Parameters.AddWithValue("@patient_id", patientId)
            Using reader As SqlDataReader = command.ExecuteReader()
                While reader.Read()
                    ids.Add(BuildBean(reader).ParametreId)
                End While
            End Using
        End Using
        Return ids
    End Function

    Public Function CreateAutoSuivi(autoSuivi As AutoSuivi) As Integer
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim autoSuiviId As Integer = 0
        Dim con As SqlConnection = GetConnection()
        Dim dateCreation As Date = Date.Now.Date
        Dim SQLstring As String = "INSERT INTO oasis.oa_r_autosuivi" &
        " (patient_id, parametre_id)" &
        " VALUES (@patient_id, @parametre_id)"
        Dim cmd As New SqlCommand(SQLstring, con)
        With cmd.Parameters
            .AddWithValue("@patient_id", autoSuivi.PatientId)
            .AddWithValue("@parametre_id", autoSuivi.ParametreId)
        End With
        Try
            da.InsertCommand = cmd
            autoSuiviId = da.InsertCommand.ExecuteScalar()
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
        Return autoSuiviId
    End Function

    Public Sub DeleteAutoSuivi(autoSuivi As AutoSuivi)
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim con As SqlConnection = GetConnection()
        Dim dateCreation As Date = Date.Now.Date
        Dim SQLstring As String = "DELETE oasis.oa_r_autosuivi" &
        " WHERE patient_id = @patient_id AND parametre_id = @parametre_id"
        Dim cmd As New SqlCommand(SQLstring, con)
        With cmd.Parameters
            .AddWithValue("@patient_id", autoSuivi.PatientId)
            .AddWithValue("@parametre_id", autoSuivi.ParametreId)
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
