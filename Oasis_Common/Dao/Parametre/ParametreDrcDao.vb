Imports System.Data.SqlClient

Public Class ParametreDrcDao

    Inherits StandardDao

    ''' <summary>
    ''' Lit une ligne telle quelle, sans toucher à la base. IDataRecord plutôt que
    ''' SqlDataReader pour qu'un test puisse fournir la ligne.
    ''' </summary>
    Public Shared Function BuildBean(record As System.Data.IDataRecord) As ParametreDrc
        Dim parametreDrc As New ParametreDrc With {
            .Id = record("id"),
            .DrcId = Coalesce(record("drc_id"), 0),
            .ParametreId = Coalesce(record("parametre_id"), 0)
        }
        Return parametreDrc
    End Function

    Public Function GetParametreDrcById(parametreId As Integer) As ParametreDrc
        Dim parametreDrc As ParametreDrc
        Dim con As SqlConnection = GetConnection()
        Try
            Dim command As SqlCommand = con.CreateCommand()
            command.CommandText = "SELECT * FROM oasis.oa_drc_parametre WHERE id = @id"
            command.Parameters.AddWithValue("@id", parametreId)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    parametreDrc = BuildBean(reader)
                Else
                    Throw New ArgumentException("Paramètre inexistant !")
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
        Return parametreDrc
    End Function

    Public Function GetParametreByDrcAndId(DrcId As Long, parametreId As Long) As ParametreDrc
        Dim parametreDrc As ParametreDrc
        Dim con As SqlConnection = GetConnection()
        Console.WriteLine("DrcId: " & DrcId)
        Console.WriteLine("parametreId: " & parametreId)
        Try
            Dim command As SqlCommand = con.CreateCommand()
            command.CommandText = "SELECT * FROM oasis.oa_drc_parametre " &
                                    " WHERE drc_id = @drcId AND parametre_id = @parametreId"
            command.Parameters.AddWithValue("@drcId", DrcId)
            command.Parameters.AddWithValue("@parametreId", parametreId)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    parametreDrc = BuildBean(reader)
                Else
                    parametreDrc = New ParametreDrc With {
                        .Id = 0,
                        .ParametreId = 0,
                        .DrcId = 0
                    }
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
        Return parametreDrc
    End Function

    ''' <summary>Identifiants de tous les paramètres associés à une DRC.</summary>
    Public Function GetParametreIdsByDrc(drcId As Long) As HashSet(Of Long)
        Dim ids As New HashSet(Of Long)
        Using con As SqlConnection = GetConnection()
            Dim command As SqlCommand = con.CreateCommand()
            command.CommandText = "SELECT * FROM oasis.oa_drc_parametre WHERE drc_id = @drcId"
            command.Parameters.AddWithValue("@drcId", drcId)
            Using reader As SqlDataReader = command.ExecuteReader()
                While reader.Read()
                    ids.Add(BuildBean(reader).ParametreId)
                End While
            End Using
        End Using
        Return ids
    End Function

    Public Sub CreationParametreDrc(parametreDrc As ParametreDrc)
        Dim da As SqlDataAdapter = New SqlDataAdapter
        Dim con As SqlConnection = GetConnection()
        Dim dateCreation As Date = Date.Now.Date
        Dim SQLstring As String = "INSERT INTO oasis.oa_drc_parametre" &
        " (drc_id, parametre_id)" &
        " VALUES (@drcId, @parametreId)"
        Dim cmd As New SqlCommand(SQLstring, con)
        With cmd.Parameters
            .AddWithValue("@drcId", parametreDrc.DrcId)
            .AddWithValue("@parametreId", parametreDrc.ParametreId)
        End With
        Try
            da.InsertCommand = cmd
            da.InsertCommand.ExecuteNonQuery()
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try
    End Sub

    Public Sub ModificationParametreDrc(parametreDrc As ParametreDrc)
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim con As SqlConnection = GetConnection()
        Dim SQLstring As String = "UPDATE oasis.oa_drc_parametre SET" &
        " drc_id = @drcId, parametre_id = @parametreId" &
        " WHERE id = @Id"
        Dim cmd As New SqlCommand(SQLstring, con)
        With cmd.Parameters
            .AddWithValue("@Id", parametreDrc.Id)
            .AddWithValue("@drcId", parametreDrc.DrcId)
            .AddWithValue("@parametreId", parametreDrc.ParametreId)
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

    Public Sub SuppressionParametreDrcByDrcId(DrcId As Long)
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim con As SqlConnection = GetConnection()
        Dim SQLstring As String = "DELETE oasis.oa_drc_parametre" &
        " WHERE Drc_id = @DrcId"
        Dim cmd As New SqlCommand(SQLstring, con)
        With cmd.Parameters
            .AddWithValue("@DrcId", DrcId)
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

    'TODO: Change it
    Public Function GetParametresByDrcId(DrcId As Long) As DataTable
        Dim SQLString As String
        SQLString = "SELECT * FROM oasis.oa_drc_parametre" &
        " WHERE drc_id = " & DrcId.ToString
        Using con As SqlConnection = GetConnection()
            Dim da As SqlDataAdapter = New SqlDataAdapter()
            Using da
                da.SelectCommand = New SqlCommand(SQLString, con)
                Dim dt As DataTable = New DataTable()
                Using dt
                    Try
                        da.Fill(dt)
                        Dim command As SqlCommand = con.CreateCommand()
                    Catch ex As Exception
                        Throw ex
                    End Try
                    Return dt
                End Using
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Ids des paramètres de ces groupes, sans doublon, groupe par groupe dans l'ordre
    ''' de drcIds : ce que donnait un GetParametresByDrcId par groupe, en une requête.
    ''' </summary>
    Public Function GetParametreIdsByDrcIds(drcIds As List(Of Long)) As List(Of Long)
        Dim ids As New List(Of Long)
        If drcIds.Count = 0 Then Return ids

        Dim dt As New DataTable()
        Using con As SqlConnection = GetConnection()
            Using da As New SqlDataAdapter(New SqlCommand("SELECT drc_id, parametre_id FROM oasis.oa_drc_parametre" &
                                                          " WHERE drc_id IN (" & String.Join(",", drcIds) & ")", con))
                da.Fill(dt)
            End Using
        End Using

        For Each drcId In drcIds
            For Each ligne As DataRow In dt.Select("drc_id = " & drcId.ToString)
                Dim parametreId As Long = Coalesce(ligne("parametre_id"), 0)
                If Not ids.Contains(parametreId) Then ids.Add(parametreId)
            Next
        Next
        Return ids
    End Function

End Class
