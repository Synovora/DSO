Imports System.Data.SqlClient

Public Class DrcStandardDao
    Inherits StandardDao

    Public Function GetDrcStandardById(drcStandardId As Integer) As DrcStandard
        Dim drcStandard As DrcStandard
        Dim con As SqlConnection

        con = GetConnection()

        Try
            Dim command As SqlCommand = con.CreateCommand()

            command.CommandText =
                "SELECT * FROM oasis.oa_drc_standard WHERE id = @id"
            command.Parameters.AddWithValue("@id", drcStandardId)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    drcStandard = BuildBean(reader)
                Else
                    Throw New ArgumentException("DRC Standard inexistante !")
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try

        Return drcStandard
    End Function

    ''' <summary>
    ''' Lit une ligne telle quelle, sans toucher à la base. IDataRecord plutôt que
    ''' SqlDataReader pour qu'un test puisse fournir la ligne.
    ''' </summary>
    Public Shared Function BuildBean(record As System.Data.IDataRecord) As DrcStandard
        Dim drcStandard As New DrcStandard With {
            .Id = record("id"),
            .TypeActivite = Coalesce(record("type_activite_episode"), ""),
            .DrcId = Coalesce(record("drc_id"), 0),
            .CategorieOasis = Coalesce(record("categorie_oasis"), 0),
            .AgeMin = Coalesce(record("age_min"), 0),
            .AgeMax = Coalesce(record("age_max"), 0),
            .DateModification = Coalesce(record("date_modification"), Nothing),
            .Inactif = Coalesce(record("inactif"), False)
        }

        Return drcStandard
    End Function

    Public Function GetAllDrcByTypeActivite(TypeActivite As String) As DataTable
        Dim SQLString As String
        SQLString =
            "SELECT * FROM oasis.oa_drc_standard" &
            " WHERE type_activite_episode = @typeActivite" &
            " AND (inactif = 'False' or inactif is Null)"

        Dim ParcoursDataTable As DataTable = New DataTable()

        Using con As SqlConnection = GetConnection()
            Dim DrcDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Using DrcDataAdapter
                DrcDataAdapter.SelectCommand = New SqlCommand(SQLString, con)
                DrcDataAdapter.SelectCommand.Parameters.AddWithValue("@typeActivite", If(TypeActivite, ""))
                'Using ParcoursDataTable
                Try
                    DrcDataAdapter.Fill(ParcoursDataTable)
                    Dim command As SqlCommand = con.CreateCommand()
                Catch ex As Exception
                    Throw ex
                Finally

                End Try
            End Using
        End Using

        Return ParcoursDataTable
    End Function

    Public Function GetDrcStandardByTypeActivite(typeActivite As String) As DataTable
        Dim SQLString As String =
            "SELECT " & vbCrLf &
            "	  id," & vbCrLf &
            "	  type_activite_episode," & vbCrLf &
            "	  drc_id," & vbCrLf &
            "	  categorie_oasis," & vbCrLf &
            "	  age_min," & vbCrLf &
            "	  age_max" & vbCrLf &
            " FROM oasis.oa_drc_standard" & vbCrLf &
            " WHERE type_activite_episode = @typeActivite" & vbCrLf &
            " AND (inactif = 'False' OR inactif is Null)" & vbCrLf

        Using con As SqlConnection = GetConnection()

            Dim drcDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Using drcDataAdapter
                drcDataAdapter.SelectCommand = New SqlCommand(SQLString, con)
                drcDataAdapter.SelectCommand.Parameters.AddWithValue("@typeActivite", typeActivite)
                Dim dt As DataTable = New DataTable()
                Using dt
                    Try
                        drcDataAdapter.Fill(dt)
                    Catch ex As Exception
                        Throw ex
                    End Try
                    Return dt
                End Using
            End Using
        End Using
    End Function

    Public Function CreationDrcStandard(drcStandard As DrcStandard) As Boolean
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim codeRetour As Boolean = True
        Dim NbCreate As Integer
        Dim con As SqlConnection
        con = GetConnection()

        Dim SQLstring As String =
        "IF NOT EXISTS (SELECT 1 FROM oasis.oa_drc_standard" &
        " WHERE type_activite_episode = @typeActivite" &
        " AND drc_id = @drcId" &
        " AND (inactif = 'False' or inactif is Null))" &
        "INSERT INTO oasis.oa_drc_standard" &
        " (type_activite_episode, drc_id, categorie_oasis, age_min, age_max)" &
        " VALUES (@typeActivite, @drcId, @categorieOasis, @ageMin, @ageMax)"

        Dim cmd As New SqlCommand(SQLstring, con)
        With cmd.Parameters
            .AddWithValue("@typeActivite", drcStandard.TypeActivite)
            .AddWithValue("@drcId", drcStandard.DrcId)
            .AddWithValue("@categorieOasis", drcStandard.CategorieOasis)
            .AddWithValue("@ageMin", drcStandard.AgeMin)
            .AddWithValue("@ageMax", drcStandard.AgeMax)
        End With

        Try
            da.InsertCommand = cmd
            NbCreate = da.InsertCommand.ExecuteNonQuery()
            If NbCreate <= 0 Then
                Throw New ArgumentException("Collision: la DRC sélectionnée existe déjà pour ce type d'activité d'épisode : " & drcStandard.TypeActivite)
            End If
        Catch ex As Exception
            codeRetour = False
            Throw ex
        Finally
            con.Close()
        End Try

        Return codeRetour
    End Function

    Public Function GetDrcStandardCreated(drcStandard As DrcStandard) As Long
        Dim DrcStandardId As Long = 0
        Dim con As SqlConnection = GetConnection()

        Try
            Dim command As SqlCommand = con.CreateCommand()

            command.CommandText =
                "SELECT MAX(id) FROM oasis.oa_drc_standard WHERE type_activite_episode = @typeActivite" &
                " AND drc_id = @drcId" &
                " AND (inactif = 'False' or inactif is Null)"
            command.Parameters.AddWithValue("@id", DrcStandardId)
            command.Parameters.AddWithValue("@typeActivite", If(drcStandard.TypeActivite, ""))
            command.Parameters.AddWithValue("@drcId", drcStandard.DrcId)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.HasRows Then
                    reader.Read()
                    'Récupération de la clé de l'enregistrement créé
                    DrcStandardId = reader(0)
                Else
                    Throw New ArgumentException("Pasc de DRC Standard !")
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try

        Return DrcStandardId
    End Function

    Public Function SuppressionDrcStandard(Id As Long) As Boolean
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim codeRetour As Boolean = True
        Dim con As SqlConnection = GetConnection()

        Dim SQLstring As String = "DELETE oasis.oa_drc_standard" &
        " WHERE id = @Id"

        Dim cmd As New SqlCommand(SQLstring, con)

        With cmd.Parameters
            .AddWithValue("@Id", Id)
        End With

        Try
            da.DeleteCommand = cmd
            da.DeleteCommand.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message, ex)
            codeRetour = False
        Finally
            con.Close()
        End Try

        Return codeRetour
    End Function

    Public Function ModificationDrcStandard(drcStandard As DrcStandard, userLog As Utilisateur) As Boolean
        Dim NbUpdate As Integer
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim codeRetour As Boolean = True
        Dim con As SqlConnection = GetConnection()

        Dim SQLstring As String = "UPDATE oasis.oa_drc_standard SET" &
        " age_min = @ageMin, age_max = @ageMax, date_modification = @dateModification" &
        " WHERE id = @Id"

        Dim cmd As New SqlCommand(SQLstring, con)

        With cmd.Parameters
            .AddWithValue("@Id", drcStandard.Id)
            .AddWithValue("@ageMin", drcStandard.AgeMin)
            .AddWithValue("@ageMax", drcStandard.AgeMax)
            .AddWithValue("@dateModification", Date.Now().ToString("yyyy-MM-dd HH:mm:ss"))
        End With

        Try
            da.UpdateCommand = cmd
            NbUpdate = da.UpdateCommand.ExecuteNonQuery()
            If NbUpdate <= 0 Then
                Dim anomalie As String = "La modification de la DRC standard n'a pas abouti - Id : " & drcStandard.Id.ToString & " DRC N° : " & drcStandard.DrcId.ToString
                Throw New Exception(anomalie)
                Throw New Exception(anomalie)
                CreateLog(anomalie, "DrcStandardDao", Log.EnumTypeLog.ERREUR.ToString, userLog)
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message, ex)
            codeRetour = False
        Finally
            con.Close()
        End Try

        Return codeRetour
    End Function

    Public Function AnnulationDrcStandard(Id As Long, userLog As Utilisateur) As Boolean
        Dim NbUpdate As Integer
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim codeRetour As Boolean = True
        Dim con As SqlConnection = GetConnection()

        Dim SQLstring As String = "UPDATE oasis.oa_drc_standard SET" &
        " date_modification = @dateModification, inactif = @inactif" &
        " WHERE id = @Id"

        Dim cmd As New SqlCommand(SQLstring, con)

        With cmd.Parameters
            .AddWithValue("@Id", Id)
            .AddWithValue("@inactif", True)
            .AddWithValue("@dateModification", Date.Now().ToString("yyyy-MM-dd HH:mm:ss"))
        End With

        Try
            da.UpdateCommand = cmd
            NbUpdate = da.UpdateCommand.ExecuteNonQuery()
            If NbUpdate <= 0 Then
                Dim anomalie As String = "L'annulation de la DRC standard n'a pas abouti - Id : " & Id.ToString
                Throw New Exception(anomalie)
                Throw New Exception(anomalie)
                CreateLog(anomalie, "DrcStandardDao", Log.EnumTypeLog.ERREUR.ToString, userLog)
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message, ex)
            codeRetour = False
        Finally
            con.Close()
        End Try

        Return codeRetour
    End Function

End Class
