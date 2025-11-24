Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Module mod_userlogs

    ' 🔗 Database connection
    Dim conn As New MySqlConnection("server=localhost;user id=root;password=;database=db_chickenatics;")

    ' ======================================
    ' Add User Log with optional details
    ' ======================================
    Public Sub AddUserLog(ByVal userId As Integer, ByVal username As String, ByVal role As String, ByVal action As String, Optional ByVal details As String = "")
        Try
            ' Ensure connection is closed before opening
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            ' If userId is 0, try to fetch it from username
            If userId = 0 AndAlso Not String.IsNullOrEmpty(username) Then
                Using cmd As New MySqlCommand("SELECT user_id FROM tbl_users WHERE username=@username LIMIT 1", conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        userId = Convert.ToInt32(result)
                    Else
                        MessageBox.Show("Cannot add log. User not found: " & username)
                        Return
                    End If
                End Using
            End If

            ' Insert log into tbl_userlogs
            Using cmd As New MySqlCommand("INSERT INTO tbl_userlogs (user_id, user, role, action, details, log_time) " &
                                          "VALUES (@uid, @user, @role, @action, @details, NOW())", conn)
                cmd.Parameters.AddWithValue("@uid", userId)
                cmd.Parameters.AddWithValue("@user", username)
                cmd.Parameters.AddWithValue("@role", role)
                cmd.Parameters.AddWithValue("@action", action)
                cmd.Parameters.AddWithValue("@details", details)
                cmd.ExecuteNonQuery()
            End Using

        Catch ex As Exception
            MessageBox.Show("Error adding log: " & ex.Message, "Log Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

End Module
