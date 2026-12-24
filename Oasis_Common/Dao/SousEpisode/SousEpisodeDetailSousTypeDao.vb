Imports System.Data.SqlClient

Public Class SousEpisodeDetailSousTypeDao
    Inherits StandardDao

    Public Function getLstSousEpisodeDetailSousType(idSousEpisode As Long) As List(Of SousEpisodeDetailSousType)
        Dim lst As List(Of SousEpisodeDetailSousType) = New List(Of SousEpisodeDetailSousType)
        Dim data As DataTable = getTableSousEpisodeDetailSousType(idSousEpisode)
        For Each row In data.Rows
            lst.Add(BuildBean(row))
        Next
        Return lst
    End Function

    ''' <summary>
    ''' Détails de tous les sous-épisodes d'un épisode, groupés par sous-épisode : une seule
    ''' requête au lieu d'une par sous-épisode (la base est distante).
    ''' </summary>
    Public Function getLstSousEpisodeDetailSousTypeByEpisode(idEpisode As Long) As Dictionary(Of Long, List(Of SousEpisodeDetailSousType))
        Dim parSousEpisode As New Dictionary(Of Long, List(Of SousEpisodeDetailSousType))
        Dim data As DataTable = getTableSousEpisodeDetailSousTypeByEpisode(idEpisode)
        For Each row As DataRow In data.Rows
            Dim detail = BuildBean(row)
            If Not parSousEpisode.ContainsKey(detail.IdSousEpisode) Then
                parSousEpisode(detail.IdSousEpisode) = New List(Of SousEpisodeDetailSousType)
            End If
            parSousEpisode(detail.IdSousEpisode).Add(detail)
        Next
        Return parSousEpisode
    End Function

    ''' <summary>Lignes de détail (avec leur libellé) de tous les sous-épisodes d'un épisode.</summary>
    Public Function getTableSousEpisodeDetailSousTypeByEpisode(idEpisode As Long) As DataTable
        Return getTable("AND SED.id_sous_episode IN (SELECT SE.id FROM oasis.oa_sous_episode SE WHERE SE.episode_id = @id) ", idEpisode)
    End Function

    Public Function getTableSousEpisodeDetailSousType(idSousEpisode As Long) As DataTable
        Return getTable("AND SED.id_sous_episode = @id ", idSousEpisode)
    End Function

    Private Function getTable(filtre As String, id As Long) As DataTable
        Dim SQLString As String
        SQLString =
            "SELECT " & vbCrLf &
            "	  SED.id, " & vbCrLf &
            "     SED.id_sous_episode, " & vbCrLf &
            "     SED.id_sous_episode_sous_sous_type, " & vbCrLf &
            "	  SED.is_ald, " & vbCrLf &
            "	  SST.libelle " & vbCrLf

        SQLString += "FROM oasis.oa_sous_episode_detail SED " & vbCrLf
        SQLString += "JOIN oasis.oa_r_sous_episode_sous_sous_type SST ON SST.id = SED.id_sous_episode_sous_sous_type " & vbCrLf
        SQLString += "WHERE 1=1 " & vbCrLf
        SQLString += filtre & vbCrLf

        Using con As SqlConnection = GetConnection()

            Dim tacheDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Using tacheDataAdapter
                tacheDataAdapter.SelectCommand = New SqlCommand(SQLString, con)
                tacheDataAdapter.SelectCommand.Parameters.AddWithValue("@id", id)
                Dim tacheDataTable As DataTable = New DataTable()
                Using tacheDataTable
                    Try
                        tacheDataAdapter.Fill(tacheDataTable)
                    Catch ex As Exception
                        Throw ex
                    End Try
                    Return tacheDataTable
                End Using
            End Using
        End Using
    End Function

    Public Function Create(con As SqlConnection, sousEpisodeDetail As SousEpisodeDetailSousType, transaction As SqlTransaction) As Boolean
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim codeRetour As Boolean = True
        Dim isMyTransaction As Boolean = (transaction Is Nothing)
        If isMyTransaction Then con = GetConnection()

        Try
            Dim SQLstring As String = "INSERT INTO oasis.oa_sous_episode_detail " &
                    "(id_sous_episode, id_sous_episode_sous_sous_type, is_ald )" &
            " VALUES (@id_sous_episode, @id_sous_episode_sous_sous_type, @is_ald); SELECT SCOPE_IDENTITY()"

            Dim cmd As SqlCommand
            If transaction Is Nothing Then
                cmd = New SqlCommand(SQLstring, con)
            Else
                cmd = New SqlCommand(SQLstring, con, transaction)
            End If

            With cmd.Parameters
                .AddWithValue("@id_sous_episode", sousEpisodeDetail.IdSousEpisode)
                .AddWithValue("@id_sous_episode_sous_sous_type", sousEpisodeDetail.IdSousEpisodeSousSousType)
                .AddWithValue("@is_ald", sousEpisodeDetail.IsALD)
            End With

            da.InsertCommand = cmd
            sousEpisodeDetail.Id = da.InsertCommand.ExecuteScalar()

        Catch ex As Exception
            If Not isMyTransaction Then Throw ex   ' on remonte l'excaption a l'appelant
            Throw New Exception(ex.Message, ex)
            codeRetour = False
        Finally
            If isMyTransaction Then con.Close()
        End Try

        Return codeRetour
    End Function

    Private Function BuildBean(row As DataRow) As SousEpisodeDetailSousType
        Dim seType As New SousEpisodeDetailSousType(row)
        Return seType
    End Function

End Class
