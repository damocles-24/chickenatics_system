Imports MySql.Data.MySqlClient

Public Class frm_forgotpass
    Dim conn As New MySqlConnection("server=localhost;user id=root;password=;database=db_chickenatics;")

    Private Sub frm_forgotpass_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        EnableCtrlAForTextBoxes(Me)

        ' Hide unnecessary controls on load
        lbl_secquestion.Visible = False
        cmb_secquestion.Visible = False
        lbl_answer.Visible = False
        txt_answer.Visible = False
        lbl_newpass.Visible = False
        lbl_conpass.Visible = False
        txt_newpass.Visible = False
        txt_conpass.Visible = False
        btn_confirm.Visible = False
        btn_back2.Visible = False
        btn_verify.Visible = False
        pic_conpass.Visible = False
        pic_newpass.Visible = False
    End Sub

    ' =========================
    ' Step 1: Find User & Show Security Question
    ' =========================
    Private Sub btn_finduser_Click(sender As Object, e As EventArgs) Handles btn_finduser.Click
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT user_id, role, security_question FROM tbl_users WHERE username=@user", conn)
            cmd.Parameters.AddWithValue("@user", txt_username.Text)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                Dim userId As Integer = Convert.ToInt32(reader("user_id"))
                Dim role As String = reader("role").ToString()
                Dim question As String = reader("security_question").ToString()

                cmb_secquestion.Items.Clear()
                cmb_secquestion.Items.Add(question)
                cmb_secquestion.SelectedIndex = 0

                lbl_secquestion.Visible = True
                cmb_secquestion.Visible = True
                lbl_answer.Visible = True
                txt_answer.Visible = True
                btn_verify.Visible = True

                ' ✅ Log request
                AddUserLog(userId, txt_username.Text, role, "Requested password reset", "User requested password reset")

            Else
                MessageBox.Show("User not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                lbl_secquestion.Visible = False
                cmb_secquestion.Visible = False
                lbl_answer.Visible = False
                txt_answer.Visible = False
                btn_verify.Visible = False
            End If
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    ' =========================
    ' Step 2: Verify Security Answer
    ' =========================
    Private Sub btn_verify_Click(sender As Object, e As EventArgs) Handles btn_verify.Click
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT user_id, role FROM tbl_users WHERE username=@user AND security_answer=@ans", conn)
            cmd.Parameters.AddWithValue("@user", txt_username.Text)
            cmd.Parameters.AddWithValue("@ans", txt_answer.Text)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                Dim userId As Integer = Convert.ToInt32(reader("user_id"))
                Dim role As String = reader("role").ToString()

                MessageBox.Show("Answer correct! Please reset your password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' ✅ Show new password fields
                lbl_newpass.Visible = True
                lbl_conpass.Visible = True
                txt_newpass.Visible = True
                txt_conpass.Visible = True
                btn_confirm.Visible = True
                btn_back2.Visible = True
                pic_conpass.Visible = True
                pic_newpass.Visible = True

                ' ❌ Hide old fields
                lbl_username.Visible = False
                txt_username.Visible = False
                lbl_secquestion.Visible = False
                cmb_secquestion.Visible = False
                lbl_answer.Visible = False
                txt_answer.Visible = False
                btn_verify.Visible = False
                btn_finduser.Visible = False
                btn_back.Visible = False

                ' ✅ Log successful verification
                AddUserLog(userId, txt_username.Text, role, "Passed security verification", "User answered security question correctly")

            Else
                MessageBox.Show("Wrong answer!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                ' Log failed attempt with dummy values if user not found
                AddUserLog(0, txt_username.Text, "N/A", "Failed security answer attempt", "Wrong security answer entered")
            End If
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    ' =========================
    ' Step 3: Reset Password
    ' =========================
    Private Sub btn_confirm_Click(sender As Object, e As EventArgs) Handles btn_confirm.Click
        If txt_newpass.Text = "" Or txt_conpass.Text = "" Then
            MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txt_newpass.Text.Length < 8 Then
            MessageBox.Show("Password must be at least 8 characters long.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If txt_newpass.Text <> txt_conpass.Text Then
            MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            conn.Open()
            Dim cmd As New MySqlCommand("UPDATE tbl_users SET password=@newpass WHERE username=@user", conn)
            cmd.Parameters.AddWithValue("@newpass", txt_newpass.Text)
            cmd.Parameters.AddWithValue("@user", txt_username.Text)

            If cmd.ExecuteNonQuery() > 0 Then
                ' Get userId & role for logging
                Dim userId As Integer = 0
                Dim role As String = "N/A"
                Dim getUserCmd As New MySqlCommand("SELECT user_id, role FROM tbl_users WHERE username=@user", conn)
                getUserCmd.Parameters.AddWithValue("@user", txt_username.Text)
                Dim reader As MySqlDataReader = getUserCmd.ExecuteReader()
                If reader.Read() Then
                    userId = Convert.ToInt32(reader("user_id"))
                    role = reader("role").ToString()
                End If
                reader.Close()

                MessageBox.Show("Password successfully reset!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                AddUserLog(userId, txt_username.Text, role, "Password reset successfully", "User reset password via forgot password form")

                frm_login.Show()
                Me.Hide()
            Else
                MessageBox.Show("Failed to update password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    ' =========================
    ' Back Buttons
    ' =========================
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        ' ✅ Clear fields before going back
        txt_username.Clear()
        txt_answer.Clear()
        cmb_secquestion.SelectedIndex = -1

        frm_login.Show()
        Me.Hide()
    End Sub

    Private Sub btn_back2_Click(sender As Object, e As EventArgs) Handles btn_back2.Click
        ' Hide new password fields
        lbl_newpass.Visible = False
        lbl_conpass.Visible = False
        txt_newpass.Visible = False
        txt_conpass.Visible = False
        btn_confirm.Visible = False
        btn_back2.Visible = False
        pic_conpass.Visible = False
        pic_newpass.Visible = False

        ' Show old fields again
        lbl_username.Visible = True
        txt_username.Visible = True
        lbl_secquestion.Visible = True
        cmb_secquestion.Visible = True
        lbl_answer.Visible = True
        txt_answer.Visible = True
        btn_verify.Visible = True
        btn_finduser.Visible = True
        btn_back.Visible = True

        ' ============================
        ' 🔹 CLEAR ALL INPUT FIELDS
        ' ============================
        txt_username.Clear()
        txt_answer.Clear()
        txt_newpass.Clear()
        txt_conpass.Clear()
        cmb_secquestion.SelectedIndex = -1
    End Sub


    
   

    Private Sub pic_conpass_Click(sender As Object, e As EventArgs) Handles pic_conpass.Click
        ' Toggle password visibility
        If txt_conpass.UseSystemPasswordChar = True Then
            txt_conpass.UseSystemPasswordChar = False
            ' Optional: change picture to "eye open" icon
            pic_conpass.Image = My.Resources.eye_open
        Else
            txt_conpass.UseSystemPasswordChar = True
            ' Optional: change picture to "eye closed" icon
            pic_conpass.Image = My.Resources.eye_close
        End If
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles pic_newpass.Click
        ' Toggle password visibility
        If txt_newpass.UseSystemPasswordChar = True Then
            txt_newpass.UseSystemPasswordChar = False
            ' Optional: change picture to "eye open" icon
            pic_newpass.Image = My.Resources.eye_open
        Else
            txt_newpass.UseSystemPasswordChar = True
            ' Optional: change picture to "eye closed" icon
            pic_newpass.Image = My.Resources.eye_close
        End If
    End Sub
End Class
