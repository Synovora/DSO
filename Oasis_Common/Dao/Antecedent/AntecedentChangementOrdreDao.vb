Imports System.Data.SqlClient

Public Class AntecedentChangementOrdreDao
    Inherits StandardDao

    'Mise à jour de l'ordre des antécédents en réorganisant l'ordre sur un pas de 20
    Public Function AntecedentReorganisationOrdre(niveau As Integer, selectedPatientId As Long, AntecedentIdPere As Long, NiveauAntecedentAOrdonner As Integer, Cacher As String) As Boolean
        'Déclaration des données de connexion
        Dim con As SqlConnection = GetConnection()
        Try

            Dim antecedentDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Dim antecedentDataTable As DataTable = New DataTable()
            Dim SQLString As String
            Dim CodeRetour As Boolean = True

            Select Case niveau
                Case 1
                    SQLString = "SELECT * FROM oasis.oa_antecedent" &
                                " WHERE oa_antecedent_type = 'A'" &
                                " AND (oa_antecedent_statut_affichage = 'P' OR oa_antecedent_statut_affichage = '" & Cacher & "')" &
                                " AND (oa_antecedent_inactif = '0' OR oa_antecedent_inactif is Null)" &
                                " AND oa_antecedent_patient_id = " & selectedPatientId.ToString &
                                " AND oa_antecedent_niveau = 1" &
                                " ORDER BY oa_antecedent_ordre_affichage1;"
                Case 2
                    SQLString = "SELECT * FROM oasis.oa_antecedent" &
                                " WHERE oa_antecedent_type = 'A'" &
                                " AND (oa_antecedent_statut_affichage = 'P' OR oa_antecedent_statut_affichage = '" & Cacher & "')" &
                                " AND (oa_antecedent_inactif = '0' OR oa_antecedent_inactif is Null)" &
                                " AND oa_antecedent_patient_id = " & selectedPatientId.ToString &
                                " AND oa_antecedent_id_niveau1 = " & AntecedentIdPere.ToString &
                                " AND oa_antecedent_niveau = 2" &
                                " ORDER BY oa_antecedent_ordre_affichage2;"
                Case 3
                    SQLString = "SELECT * FROM oasis.oa_antecedent" &
                                " WHERE oa_antecedent_type = 'A'" &
                                " AND (oa_antecedent_statut_affichage = 'P' OR oa_antecedent_statut_affichage = '" & Cacher & "')" &
                                " AND (oa_antecedent_inactif = '0' OR oa_antecedent_inactif is Null)" &
                                " AND oa_antecedent_patient_id = " & selectedPatientId.ToString &
                                " AND oa_antecedent_id_niveau2 = " & AntecedentIdPere.ToString &
                                " AND oa_antecedent_niveau = 3" &
                                " ORDER BY oa_antecedent_ordre_affichage3;"
                Case Else
                    SQLString = ""
                    CodeRetour = False
            End Select

            'Lecture des données en base
            antecedentDataAdapter.SelectCommand = New SqlCommand(SQLString, con)
            antecedentDataAdapter.Fill(antecedentDataTable)

            'Renumérotation de 20 en 20. La base est distante : les nouveaux ordres sont
            'calculés ici puis écrits en une fois, au lieu d'un UPDATE et d'une lecture
            'des descendants par antécédent (voir AffectationOrdreAntecedenetsLies, même règle).
            Dim ordres As New List(Of KeyValuePair(Of Integer, Integer))
            Dim ordreParPere As New Dictionary(Of Integer, Integer)
            Dim ordreAffichage As Integer = 0
            For Each row As DataRow In antecedentDataTable.Rows
                ordreAffichage += 20
                Dim AntecedentId As Integer = CInt(row("oa_antecedent_id"))
                ordres.Add(New KeyValuePair(Of Integer, Integer)(AntecedentId, ordreAffichage))
                ordreParPere(AntecedentId) = ordreAffichage
            Next

            'Les descendants prennent l'ordre de leur antécédent de rattachement
            Dim colonnePere As String = Nothing
            Dim niveauxDescendants As String = Nothing
            Select Case niveau
                Case 1
                    colonnePere = "oa_antecedent_id_niveau1"
                    niveauxDescendants = "(oa_antecedent_niveau = 2 OR oa_antecedent_niveau = 3)"
                Case 2
                    colonnePere = "oa_antecedent_id_niveau2"
                    niveauxDescendants = "oa_antecedent_niveau = 3"
            End Select
            If colonnePere IsNot Nothing AndAlso ordreParPere.Count > 0 Then
                Dim descendantsSql = "SELECT oa_antecedent_id, " & colonnePere & " FROM oasis.oa_antecedent" &
                                " WHERE oa_antecedent_type = 'A'" &
                                " AND (oa_antecedent_statut_affichage = 'P' OR oa_antecedent_statut_affichage = '" & Cacher & "')" &
                                " AND (oa_antecedent_inactif = '0' OR oa_antecedent_inactif is Null)" &
                                " AND oa_antecedent_patient_id = " & selectedPatientId.ToString &
                                " AND " & niveauxDescendants &
                                " AND " & colonnePere & " IN (" & String.Join(",", ordreParPere.Keys) & ");"
                Using descendants As New DataTable()
                    Using da As New SqlDataAdapter(descendantsSql, con)
                        da.Fill(descendants)
                    End Using
                    For Each row As DataRow In descendants.Rows
                        ordres.Add(New KeyValuePair(Of Integer, Integer)(CInt(row("oa_antecedent_id")), ordreParPere(CInt(row(colonnePere)))))
                    Next
                End Using
            End If

            UpdateOrdresAntecedents(ordres, NiveauAntecedentAOrdonner)


            Return CodeRetour
        Finally
            ' La connexion était fermée uniquement sur le chemin nominal :
            ' toute exception en cours de route la laissait ouverte.
            con.Close()
        End Try
    End Function

    'Affectation aux antécédents fils, de l'ordre d'affichage attribué à l'antécédent père
    Public Function AffectationOrdreAntecedenetsLies(antecedentIdRef As Integer, niveau As Integer, OrdreAffichageRef As Integer, selectedPatientId As Long, NiveauAntecedentAOrdonner As Integer, Cacher As String)
        'Déclaration des données de connexion
        Dim CodeRetour As Boolean = True
        Dim con3 As SqlConnection = GetConnection()
        Dim antecedentDataAdapter As SqlDataAdapter = New SqlDataAdapter()
        Dim antecedentDataTable As DataTable = New DataTable()
        Dim SQLString As String

        Select Case niveau
            Case 1
                SQLString = "SELECT * FROM oasis.oa_antecedent" &
                            " WHERE oa_antecedent_type = 'A'" &
                            " AND (oa_antecedent_statut_affichage = 'P' OR oa_antecedent_statut_affichage = '" & Cacher & "')" &
                            " AND (oa_antecedent_inactif = '0' OR oa_antecedent_inactif is Null)" &
                            " AND oa_antecedent_patient_id = " & selectedPatientId.ToString &
                            " AND (oa_antecedent_niveau = 2 OR oa_antecedent_niveau = 3)" &
                            " AND oa_antecedent_id_niveau1 = " + antecedentIdRef.ToString + ";"
            Case 2
                SQLString = "SELECT * FROM oasis.oa_antecedent" &
                            " WHERE oa_antecedent_type = 'A'" &
                            " AND (oa_antecedent_statut_affichage = 'P' OR oa_antecedent_statut_affichage = '" & Cacher & "')" &
                            " AND (oa_antecedent_inactif = '0' OR oa_antecedent_inactif is Null)" &
                            " AND oa_antecedent_patient_id = " & selectedPatientId.ToString &
                            " AND oa_antecedent_niveau = 3" &
                            " AND oa_antecedent_id_niveau2 = " & antecedentIdRef.ToString + ";"
            Case Else
                Return False
        End Select

        'Lecture des données en base
        antecedentDataAdapter.SelectCommand = New SqlCommand(SQLString, con3)
        antecedentDataAdapter.Fill(antecedentDataTable)

        'Déclaration des variables pour réaliser le parcours du DataTable pour alimenter le DataGridView
        Dim i As Integer
        Dim rowCount As Integer = antecedentDataTable.Rows.Count - 1
        'Parcours du DataTable pour mettre à jour l'ordre d'affichage
        For i = 0 To rowCount Step 1
            Dim AntecedentIdaTraiter As Integer = CInt(antecedentDataTable.Rows(i)("oa_antecedent_id"))
            UpdateAntecedent(AntecedentIdaTraiter, OrdreAffichageRef, NiveauAntecedentAOrdonner)
        Next

        con3.Close()

        Return CodeRetour
    End Function

    ''' <summary>
    ''' Même effet qu'un UpdateAntecedent par couple (antécédent, ordre), mais en un
    ''' seul aller-retour vers la base et dans une transaction : tout ou rien.
    ''' </summary>
    Public Function UpdateOrdresAntecedents(ordres As IList(Of KeyValuePair(Of Integer, Integer)), NiveauAntecedentAOrdonner As Integer) As Boolean
        Dim colonne As String
        Select Case NiveauAntecedentAOrdonner
            Case 1 : colonne = "oa_antecedent_ordre_affichage1"
            Case 2 : colonne = "oa_antecedent_ordre_affichage2"
            Case 3 : colonne = "oa_antecedent_ordre_affichage3"
            Case Else : Return False
        End Select
        If ordres Is Nothing OrElse ordres.Count = 0 Then Return True

        'Deux paramètres par ligne : SQL Server en accepte 2100 par commande
        Const LignesParCommande As Integer = 500
        Using con As SqlConnection = GetConnection()
            Using transaction = con.BeginTransaction()
                For debut = 0 To ordres.Count - 1 Step LignesParCommande
                    Using cmd As New SqlCommand("", con, transaction)
                        Dim sql As New System.Text.StringBuilder()
                        For i = debut To Math.Min(debut + LignesParCommande, ordres.Count) - 1
                            sql.Append("UPDATE oasis.oa_antecedent SET ").Append(colonne).Append(" = @o").Append(i).
                                Append(" WHERE oa_antecedent_id = @a").Append(i).Append(";")
                            cmd.Parameters.AddWithValue("@o" & i, ordres(i).Value)
                            cmd.Parameters.AddWithValue("@a" & i, ordres(i).Key)
                        Next
                        cmd.CommandText = sql.ToString()
                        cmd.ExecuteNonQuery()
                    End Using
                Next
                transaction.Commit()
            End Using
        End Using
        Return True
    End Function

    Public Function UpdateAntecedent(antecedentId As Integer, ordreAffichage As Integer, NiveauAntecedentAOrdonner As Integer) As Boolean
        Dim con2 As SqlConnection = GetConnection()
        Dim da As SqlDataAdapter = New SqlDataAdapter()
        Dim CodeRetour As Boolean = True

        Dim dateModification As Date = Date.Now.Date
        Dim SQLstring As String

        Select Case NiveauAntecedentAOrdonner
            Case 1
                SQLstring = "UPDATE oasis.oa_antecedent" &
                            " SET oa_antecedent_ordre_affichage1 = @ordreAffichage" &
                            " WHERE oa_antecedent_id = @antecedentId"
            Case 2
                SQLstring = "UPDATE oasis.oa_antecedent" &
                            " SET oa_antecedent_ordre_affichage2 = @ordreAffichage" &
                            " WHERE oa_antecedent_id = @antecedentId"
            Case 3
                SQLstring = "UPDATE oasis.oa_antecedent" &
                            " SET oa_antecedent_ordre_affichage3 = @ordreAffichage" &
                            " WHERE oa_antecedent_id = @antecedentId"
            Case Else
                Return False
        End Select

        Dim cmd As New SqlCommand(SQLstring, con2)

        With cmd.Parameters
            .AddWithValue("@ordreAffichage", ordreAffichage.ToString)
            .AddWithValue("@antecedentId", antecedentId.ToString)
        End With

        Try
            da.UpdateCommand = cmd
            da.UpdateCommand.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message, ex)
            CodeRetour = False
        Finally
            con2.Close()
        End Try

        Return CodeRetour
    End Function

End Class
