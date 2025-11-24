Imports MySql.Data.MySqlClient
Imports System.Runtime.InteropServices

Public Class frm_login

    ' =============================
    ' DATABASE CONNECTION
    ' =============================
    Private connString As String = "server=localhost;user id=root;password=;database=db_chickenatics;"
    Private conn As New MySqlConnection(connString)

    ' =============================
    ' PLACEHOLDER CONSTANTS
    ' =============================
    Private Const USERNAME_PLACEHOLDER As String = "Enter username"
    Private Const PASSWORD_PLACEHOLDER As String = "Enter password"

    Private usernamePlaceholderShown As Boolean = True
    Private passwordPlaceholderShown As Boolean = True
    Private isPasswordVisible As Boolean = False


    ' =============================
    ' FORM LOAD
    ' =============================
    Private Sub frm_login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txt_username.BorderStyle = BorderStyle.FixedSingle
        txt_password.BorderStyle = BorderStyle.FixedSingle
        InitializePlaceholders()
        EnableCtrlAForTextBoxes(Me)
    End Sub

    ' =============================
    ' INITIALIZE PLACEHOLDERS
    ' =============================
    Private Sub InitializePlaceholders()
        txt_username.Text = USERNAME_PLACEHOLDER
        txt_username.ForeColor = Color.Gray
        usernamePlaceholderShown = True

        txt_password.UseSystemPasswordChar = False
        txt_password.PasswordChar = ControlChars.NullChar
        txt_password.Text = PASSWORD_PLACEHOLDER
        txt_password.ForeColor = Color.Gray
        passwordPlaceholderShown = True
    End Sub

    ' =============================
    ' PLACEHOLDER HANDLERS
    ' =============================
    Private Sub txt_username_Enter(sender As Object, e As EventArgs) Handles txt_username.Enter
        If usernamePlaceholderShown Then
            txt_username.Text = ""
            txt_username.ForeColor = Color.Black
            usernamePlaceholderShown = False
        End If
    End Sub

    Private Sub txt_username_Leave(sender As Object, e As EventArgs) Handles txt_username.Leave
        If String.IsNullOrWhiteSpace(txt_username.Text) Then
            txt_username.Text = USERNAME_PLACEHOLDER
            txt_username.ForeColor = Color.Gray
            usernamePlaceholderShown = True
        End If
    End Sub

    Private Sub txt_password_Enter(sender As Object, e As EventArgs) Handles txt_password.Enter
        If passwordPlaceholderShown Then
            txt_password.Text = ""
            txt_password.ForeColor = Color.Black
            passwordPlaceholderShown = False
            txt_password.PasswordChar = ChrW(&H2022)

            ' Reset toggle
            isPasswordVisible = False
            pic_showpass.Image = My.Resources.eye_close
        End If

    End Sub

    Private Sub txt_password_Leave(sender As Object, e As EventArgs) Handles txt_password.Leave
        If String.IsNullOrWhiteSpace(txt_password.Text) Then
            txt_password.Text = PASSWORD_PLACEHOLDER
            txt_password.ForeColor = Color.Gray
            txt_password.PasswordChar = ControlChars.NullChar
            passwordPlaceholderShown = True

            ' Reset icon + visibility
            isPasswordVisible = False
            pic_showpass.Image = My.Resources.eye_close
        End If

    End Sub

    ' =============================
    ' SHOW / HIDE PASSWORD
    ' =============================
   

    ' =============================
    ' ENTER KEY LOGIN
    ' =============================
    Private Sub txt_password_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_password.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btn_login.PerformClick()
        End If
    End Sub

    ' =============================
    ' LOGIN BUTTON CLICK
    ' =============================
    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click
        Dim username As String = If(usernamePlaceholderShown, "", txt_username.Text)
        Dim password As String = If(passwordPlaceholderShown, "", txt_password.Text)

        ' --- VALIDATION ---
        If String.IsNullOrWhiteSpace(username) Then
            MessageBox.Show(Me, "Please enter username.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txt_username.Focus()
            Exit Sub
        ElseIf String.IsNullOrWhiteSpace(password) Then
            MessageBox.Show(Me, "Please enter password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txt_password.Focus()
            Exit Sub
        End If

        Try
            ' --- OPEN CONNECTION ---
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim loginQuery As String = "SELECT user_id, username, role FROM tbl_users WHERE username = @username AND password = @password"
            Using cmd As New MySqlCommand(loginQuery, conn)
                cmd.Parameters.AddWithValue("@username", username)
                cmd.Parameters.AddWithValue("@password", password)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    Dim userId As Integer = 0
                    Dim loggedUsername As String = ""
                    Dim userRole As String = ""

                    If reader.Read() Then
                        userId = Convert.ToInt32(reader("user_id"))
                        loggedUsername = reader("username").ToString()
                        userRole = reader("role").ToString()
                    End If

                    reader.Close()

                    If userId <> 0 Then
                        ' ✅ Save session info
                        mod_session.currentUserId = userId
                        mod_session.currentUsername = loggedUsername
                        mod_session.currentUserRole = userRole

                        ' ✅ Close connection before doing anything else
                        conn.Close()

                        ' ✅ Log successful login (with new connection)
                        LogUserAction(userId, loggedUsername, userRole, "Logged in")

                        ' ✅ Load proper dashboard by role
                        Select Case userRole.ToLower()
                            Case "admin"
                                frm_admindashboard.Show()

                            Case "cashier"
                                frm_createorder.Show()


                                Dim frmQueue As New frm_queuenumberingdisplay()
                                ModuleFormHelpers.MoveFormToMonitorFullScreen(frmQueue)
                                frmQueue.Show()



                            Case "staff"
                                frm_staffdashboard.Show()

                           

                            Case Else
                                MessageBox.Show(Me, "Your role is not authorized to access this system.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                        End Select

                  




                        Me.Hide()

                    Else
                        MessageBox.Show(Me, "Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        conn.Close()
                        LogUserAction(Nothing, username, "N/A", "Failed login attempt")
                        txt_username.Focus()
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show(Me, "Error during login: " & ex.Message, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' =============================
    ' LOG USER ACTION (SAFE)
    ' =============================
    Private Sub LogUserAction(userId As Object, username As String, role As String, action As String)
        Try
            Using logConn As New MySqlConnection(connString)
                logConn.Open()
                Dim query As String = "INSERT INTO tbl_userlogs (user_id, `user`, role, action) VALUES (@uid, @user, @role, @action)"
                Using cmd As New MySqlCommand(query, logConn)
                    cmd.Parameters.AddWithValue("@uid", If(userId Is Nothing, DBNull.Value, userId))
                    cmd.Parameters.AddWithValue("@user", username)
                    cmd.Parameters.AddWithValue("@role", role)
                    cmd.Parameters.AddWithValue("@action", action)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch
            ' Ignore errors in logging
        End Try
    End Sub

    ' =============================
    ' FORGOT PASSWORD LINK
    ' =============================
    Private Sub lbl_forgotpass_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lbl_forgotpass.LinkClicked
        frm_forgotpass.Show()
        Me.Hide()

    End Sub

    ' =============================
    ' FORM CLOSING
    ' =============================
    Private Sub frm_login_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            If Not String.IsNullOrEmpty(currentUsername) Then
                LogUserAction(GetUserId(currentUsername), currentUsername, currentUserRole, "Closed application")
            End If
        Catch
            ' Ignore logging errors  
        End Try
    End Sub

    ' =============================
    ' GET USER ID HELPER
    ' =============================
    Private Function GetUserId(username As String) As Integer
        Try
            Using lookupConn As New MySqlConnection(connString)
                lookupConn.Open()
                Dim query As String = "SELECT user_id FROM tbl_users WHERE username=@username"
                Using cmd As New MySqlCommand(query, lookupConn)
                    cmd.Parameters.AddWithValue("@username", username)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch
        End Try
        Return 0
    End Function

    Private Sub FadeEyeIcon(newImage As Image)
        Try
            pic_showpass.Image = newImage
            pic_showpass.Enabled = False

            For fade = 0.3 To 1.0 Step 0.1
                pic_showpass.BackColor = Color.FromArgb(
                    CInt(255 * fade),
                    CInt(255 * fade),
                    CInt(255 * fade)
                )
                pic_showpass.Refresh()
                Threading.Thread.Sleep(15)
            Next

        Catch
        Finally
            pic_showpass.BackColor = Color.Transparent
            pic_showpass.Enabled = True
        End Try
    End Sub


    Private Sub pic_showpass_Click(sender As Object, e As EventArgs) Handles pic_showpass.Click

        ' Disable when placeholder is active
        If passwordPlaceholderShown Then
            Exit Sub
        End If

        ' Disable when textbox is empty
        If String.IsNullOrWhiteSpace(txt_password.Text) Then
            Exit Sub
        End If

        If isPasswordVisible = False Then
            FadeEyeIcon(My.Resources.eye_open)
            txt_password.PasswordChar = ControlChars.NullChar
            isPasswordVisible = True
        Else
            FadeEyeIcon(My.Resources.eye_close)
            txt_password.PasswordChar = ChrW(&H2022)
            isPasswordVisible = False
        End If

    End Sub

    Private Sub pic_showpass_MouseEnter(sender As Object, e As EventArgs) Handles pic_showpass.MouseEnter
        pic_showpass.BackColor = Color.FromArgb(230, 230, 230)
        pic_showpass.Cursor = Cursors.Hand
    End Sub

    Private Sub pic_showpass_MouseLeave(sender As Object, e As EventArgs) Handles pic_showpass.MouseLeave
        pic_showpass.BackColor = Color.Transparent
    End Sub

End Class
