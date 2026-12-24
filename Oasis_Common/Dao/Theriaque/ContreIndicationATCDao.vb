Imports System.Data.SqlClient
Imports Oasis_Common
Public Class ContreIndicationATCDao
    Inherits StandardDao

    Public Function GetContreIndicationATCById(contreIndicationATCId As Long) As ContreIndicationATC
        Dim contreIndication As ContreIndicationATC
        Dim con As SqlConnection

        con = GetConnection()

        Try
            Dim command As SqlCommand = con.CreateCommand()

            command.CommandText =
                "SELECT * FROM oasis.oa_patient_contre_indication_atc WHERE contre_indication_id = @Id"
            command.Parameters.AddWithValue("@id", contreIndicationATCId)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    contreIndication = BuildBean(reader)
                Else
                    Throw New ArgumentException("Contre-indication ATC inexistante !")
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            con.Close()
        End Try

        Return contreIndication
    End Function

    ''' <summary>
    ''' Lit une ligne telle quelle, sans toucher à la base. IDataRecord plutôt que
    ''' SqlDataReader pour qu'un test puisse fournir la ligne.
    ''' </summary>
    Public Shared Function BuildBean(record As System.Data.IDataRecord) As ContreIndicationATC
        Dim contreIndication As New ContreIndicationATC

        contreIndication.ContreIndicationId = record("contre_indication_id")
        contreIndication.PatientId = Coalesce(record("patient_id"), 0)
        contreIndication.ATCId = Coalesce(record("code_atc"), "")
        contreIndication.DenominationATC = Coalesce(record("Denomination_atc"), "")
        contreIndication.UserCreation = Coalesce(record("creation_user_id"), 0)
        contreIndication.DateCreation = Coalesce(record("creation_date"), Nothing)
        contreIndication.UserAnnulation = Coalesce(record("annulation_user_id"), 0)
        contreIndication.DateAnnulation = Coalesce(record("annulation_date"), Nothing)
        contreIndication.Inactif = Coalesce(record("inactif"), False)

        Return contreIndication
    End Function

    ''' <summary>Requête de getAllContreIndicationATCbyPatient, partagée avec PatientDao.GetAlertesPatient.</summary>
    Friend Shared Function SqlContreIndicationsAtcPatient(patientId As Integer) As String
        Return "SELECT * " &
        " FROM oasis.oa_patient_contre_indication_atc" &
        " WHERE (inactif Is Null OR inactif = 'False')" &
        " AND patient_id = " & patientId.ToString &
        " ORDER BY code_atc"
    End Function

    Public Function getAllContreIndicationATCbyPatient(patientId As Integer) As DataTable
        Dim SQLString As String = SqlContreIndicationsAtcPatient(patientId)

        Using con As SqlConnection = GetConnection()
            Dim TraitementDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Using TraitementDataAdapter
                TraitementDataAdapter.SelectCommand = New SqlCommand(SQLString, con)
                Dim TraitementDataTable As DataTable = New DataTable()
                Using TraitementDataTable
                    Try
                        TraitementDataAdapter.Fill(TraitementDataTable)
                        Dim command As SqlCommand = con.CreateCommand()
                    Catch ex As Exception
                        Throw ex
                    End Try
                    Return TraitementDataTable
                End Using
            End Using
        End Using
    End Function

    Public Function CreationContreIndicationATC(contreIndicationATC As ContreIndicationATC, userLog As Utilisateur) As Boolean
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim codeRetour As Boolean = True
        Dim n As Integer 'Pour récupérer le nombre d'occurences enregistrées

        Dim SQLstring As String = "IF NOT EXISTS" &
            " (SELECT 1 FROM oasis.oa_patient_contre_indication_atc" &
            " WHERE patient_id = @patientId" &
            " AND code_atc = @atcCode" &
            " AND (inactif Is Null OR inactif = 'False'))" &
            " INSERT INTO oasis.oa_patient_contre_indication_atc" &
            " (patient_id, code_atc, denomination_atc, creation_user_id, creation_date, inactif)" &
            " VALUES" &
            " (@patientId, @atcCode, @atcDenomination, @userCreation, @dateCreation, @inactif)"

        Dim con As SqlConnection = GetConnection()
        Dim cmd As New SqlCommand(SQLstring, con)

        With cmd.Parameters
            .AddWithValue("@patientId", contreIndicationATC.PatientId.ToString)
            .AddWithValue("@atcCode", contreIndicationATC.ATCId)
            .AddWithValue("@atcDenomination", contreIndicationATC.DenominationATC)
            .AddWithValue("@userCreation", userLog.UtilisateurId)
            .AddWithValue("@dateCreation", Date.Now())
            .AddWithValue("@inactif", False)
        End With

        Try
            da.InsertCommand = cmd
            n = da.InsertCommand.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message, ex)
            codeRetour = False
        Finally
            con.Close()
        End Try

        If n <= 0 Then
            codeRetour = False
        End If

        Return codeRetour
    End Function

    Public Function AnnulationContreIndicationATC(contreIndicationId As Integer, userLog As Utilisateur) As Boolean
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim codeRetour As Boolean = True
        Dim n As Integer 'Pour récupérer le nombre d'occurences enregistrées

        Dim SQLstring As String = "UPDATE oasis.oa_patient_contre_indication_atc" &
            " SET inactif = @inactif, annulation_user_id = @user, annulation_date = @dateAnnulation" &
            " WHERE contre_indication_id = @contreIndicationId"

        Dim con As SqlConnection = GetConnection()
        Dim cmd As New SqlCommand(SQLstring, con)

        With cmd.Parameters
            .AddWithValue("@contreIndicationId", contreIndicationId)
            .AddWithValue("@inactif", True)
            .AddWithValue("@user", userLog.UtilisateurId)
            .AddWithValue("@dateAnnulation", Date.Now())
        End With

        Try
            da.InsertCommand = cmd
            n = da.InsertCommand.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message, ex)
            codeRetour = False
        Finally
            con.Close()
        End Try

        If n <= 0 Then
            codeRetour = False
        End If

        Return codeRetour
    End Function

End Class
