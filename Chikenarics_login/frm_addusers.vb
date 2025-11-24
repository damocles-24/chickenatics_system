' Import required namespaces
Imports MySql.Data.MySqlClient
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Text

Public Class frm_addusers

    ' ------------------------------
    ' VARIABLES
    ' ------------------------------
    Private passwordVisible As Boolean = False
    Private confirmPasswordVisible As Boolean = False

    ' MySQL connection
    Private conn As New MySqlConnection("server=localhost;user id=root;password=;database=db_chickenatics;")
    Public ParentManageForm As frm_admindashboard

    ' Dictionaries for location data
    Private provinceDict As New Dictionary(Of String, Integer)
    Private municipalityDict As New Dictionary(Of String, Integer)
    Private barangayDict As New Dictionary(Of String, Integer)

    ' ------------------------------
    ' PLACEHOLDERS
    ' ------------------------------
    Private Const FIRSTNAME_PLACEHOLDER As String = "Enter First Name"
    Private Const MIDDLENAME_PLACEHOLDER As String = "Enter Middle Name (Optional)"
    Private Const LASTNAME_PLACEHOLDER As String = "Enter Last Name"
    Private Const SUFFIX_PLACEHOLDER As String = "Select Suffix (Optional)"
    Private Const USERNAME_PLACEHOLDER As String = "Enter Username"
    Private Const PASSWORD_PLACEHOLDER As String = "Enter Password"
    Private Const CONFIRMPASSWORD_PLACEHOLDER As String = "Enter Confirm Password"
    Private Const PROVINCE_PLACEHOLDER As String = "Select Province"
    Private Const MUNICIPALITY_PLACEHOLDER As String = "Select Municipality"
    Private Const BARANGAY_PLACEHOLDER As String = "Select Barangay"

    ' Track placeholder visibility
    Private firstnamePlaceholderShown As Boolean = True
    Private middlenamePlaceholderShown As Boolean = True
    Private lastnamePlaceholderShown As Boolean = True
    Private suffixPlaceholderShown As Boolean = True
    Private provincePlaceholderShown As Boolean = True
    Private municipalityPlaceholderShown As Boolean = True
    Private barangayPlaceholderShown As Boolean = True
    Private usernamePlaceholderShown As Boolean = True
    Private passwordPlaceholderShown As Boolean = True
    Private confirmpasswordPlaceholderShown As Boolean = True

    ' ------------------------------
    ' DLL FOR PLACEHOLDER (OPTIONAL)
    ' ------------------------------
    <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
    End Function
    Private Const EM_SETCUEBANNER As Integer = &H1501
    Private Const CB_SETCUEBANNER As Integer = &H1703

    ' ------------------------------
    ' FORM LOAD
    ' ------------------------------
    Private Sub frm_addusers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadProvinces()
        LoadSuffixes()
        LoadRoles()
        InitializeManualPlaceholders()
        EnableCtrlAForTextBoxes(Me)
        RoundPanelEdges(pnl_main, 20)
    End Sub

    ' ------------------------------
    ' PASSWORD HASHING FUNCTION
    ' ------------------------------
    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Dim builder As New StringBuilder()
            For Each b As Byte In bytes
                builder.Append(b.ToString("x2"))
            Next
            Return builder.ToString()
        End Using
    End Function

    ' ------------------------------
    ' LOAD LOCATION AND SUFFIX
    ' ------------------------------
    Private Sub LoadProvinces()
        cmb_prov.Items.Clear()
        provinceDict.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT province_id, province FROM tbl_province ORDER BY province", conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                Dim name As String = reader("province").ToString()
                Dim id As Integer = Convert.ToInt32(reader("province_id"))
                cmb_prov.Items.Add(name)
                provinceDict(name) = id
            End While
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Failed to load provinces: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadMunicipalities()
        cmb_mun.Items.Clear()
        municipalityDict.Clear()
        If cmb_prov.SelectedItem Is Nothing Then Exit Sub
        Dim selectedProv = cmb_prov.SelectedItem.ToString()
        If Not provinceDict.ContainsKey(selectedProv) Then Exit Sub
        Dim provinceId = provinceDict(selectedProv)
        Dim provCode As String = ""

        ' Get provCode
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT provCode FROM tbl_province WHERE province_id=@id", conn)
            cmd.Parameters.AddWithValue("@id", provinceId)
            Dim reader = cmd.ExecuteReader()
            If reader.Read() Then provCode = reader("provCode").ToString()
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Failed to get provCode: " & ex.Message)
        Finally
            conn.Close()
        End Try

        ' Load municipalities
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT municipality_id, citymunDesc FROM tbl_municipality WHERE provCode=@provCode ORDER BY citymunDesc", conn)
            cmd.Parameters.AddWithValue("@provCode", provCode)
            Dim reader = cmd.ExecuteReader()
            While reader.Read()
                Dim name = reader("citymunDesc").ToString()
                Dim id = Convert.ToInt32(reader("municipality_id"))
                cmb_mun.Items.Add(name)
                municipalityDict(name) = id
            End While
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Failed to load municipalities: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadBarangays()
        cmb_brgy.Items.Clear()
        barangayDict.Clear()
        If cmb_mun.SelectedItem Is Nothing Then Exit Sub
        Dim selectedMun = cmb_mun.SelectedItem.ToString()
        If Not municipalityDict.ContainsKey(selectedMun) Then Exit Sub
        Dim municipalityId = municipalityDict(selectedMun)
        Dim citymunCode As String = ""

        ' Get citymunCode
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT citymunCode FROM tbl_municipality WHERE municipality_id=@id", conn)
            cmd.Parameters.AddWithValue("@id", municipalityId)
            Dim reader = cmd.ExecuteReader()
            If reader.Read() Then citymunCode = reader("citymunCode").ToString()
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Failed to get citymunCode: " & ex.Message)
        Finally
            conn.Close()
        End Try

        ' Load barangays
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT brgy_id, brgyDesc FROM tbl_brgy WHERE citymunCode=@code ORDER BY brgyDesc", conn)
            cmd.Parameters.AddWithValue("@code", citymunCode)
            Dim reader = cmd.ExecuteReader()
            While reader.Read()
                Dim name = reader("brgyDesc").ToString()
                Dim id = Convert.ToInt32(reader("brgy_id"))
                cmb_brgy.Items.Add(name)
                barangayDict(name) = id
            End While
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Failed to load barangays: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadSuffixes()
        cmb_suffix.Items.Clear()
        cmb_suffix.Items.Add("") ' Optional blank
        cmb_suffix.Items.AddRange({"Jr.", "Sr.", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X"})
        cmb_suffix.Text = SUFFIX_PLACEHOLDER
        cmb_suffix.ForeColor = Color.Gray
        suffixPlaceholderShown = True
    End Sub

    Private Sub LoadRoles()
        cmb_role.Items.Clear()
        cmb_role.Items.AddRange({"Cashier", "Inventory Manager"})
    End Sub

    ' ------------------------------
    ' ROUND PANEL EDGES
    ' ------------------------------
    Private Sub RoundPanelEdges(panel As Panel, radius As Integer)
        Dim path As New Drawing2D.GraphicsPath()
        path.StartFigure()
        path.AddArc(New Rectangle(0, 0, radius, radius), 180, 90)
        path.AddLine(radius, 0, panel.Width - radius, 0)
        path.AddArc(New Rectangle(panel.Width - radius, 0, radius, radius), -90, 90)
        path.AddLine(panel.Width, radius, panel.Width, panel.Height - radius)
        path.AddArc(New Rectangle(panel.Width - radius, panel.Height - radius, radius, radius), 0, 90)
        path.AddLine(panel.Width - radius, panel.Height, radius, panel.Height)
        path.AddArc(New Rectangle(0, panel.Height - radius, radius, radius), 90, 90)
        path.CloseFigure()
        panel.Region = New Region(path)
    End Sub

    ' ------------------------------
    ' PLACEHOLDER MANAGEMENT
    ' ------------------------------
    Private Sub InitializeManualPlaceholders()
        ' Password placeholders
        txt_password.UseSystemPasswordChar = False
        txt_password.PasswordChar = ControlChars.NullChar
        txt_password.Text = PASSWORD_PLACEHOLDER
        txt_password.ForeColor = Color.Gray
        passwordPlaceholderShown = True

        txt_confirmpass.UseSystemPasswordChar = False
        txt_confirmpass.PasswordChar = ControlChars.NullChar
        txt_confirmpass.Text = CONFIRMPASSWORD_PLACEHOLDER
        txt_confirmpass.ForeColor = Color.Gray
        confirmpasswordPlaceholderShown = True
    End Sub

    ' ------------------------------
    ' ENABLE CTRL+A
    ' ------------------------------
    Private Sub EnableCtrlAForTextBoxes(parent As Control)
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is TextBox Then
                AddHandler CType(ctrl, TextBox).KeyDown, Sub(s, e)
                                                             If e.Control AndAlso e.KeyCode = Keys.A Then
                                                                 CType(s, TextBox).SelectAll()
                                                                 e.SuppressKeyPress = True
                                                             End If
                                                         End Sub
            End If
            If ctrl.HasChildren Then EnableCtrlAForTextBoxes(ctrl)
        Next
    End Sub

    ' ------------------------------
    ' BACK BUTTON
    ' ------------------------------
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_admindashboard.Show()
        Me.Hide()
    End Sub

    ' ------------------------------
    ' ADD USER BUTTON
    ' ------------------------------
    Private Sub btn_adduser_Click(sender As Object, e As EventArgs) Handles btn_adduser.Click
        ' VALIDATION
        If String.IsNullOrWhiteSpace(txt_fname.Text) OrElse firstnamePlaceholderShown OrElse
           String.IsNullOrWhiteSpace(txt_username.Text) OrElse usernamePlaceholderShown OrElse
           String.IsNullOrWhiteSpace(txt_password.Text) OrElse passwordPlaceholderShown OrElse
           String.IsNullOrWhiteSpace(txt_confirmpass.Text) OrElse confirmpasswordPlaceholderShown Then
            MessageBox.Show("Please complete all required fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If cmb_prov.SelectedItem Is Nothing OrElse cmb_mun.SelectedItem Is Nothing OrElse cmb_brgy.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a province, municipality, and barangay.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If cmb_role.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a user role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If txt_password.Text <> txt_confirmpass.Text Then
            MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If txt_password.Text.Length < 8 Then
            MessageBox.Show("Password must be at least 8 characters long.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' VARIABLE DECLARATIONS
        Dim fname As String = txt_fname.Text
        Dim mname As String = If(middlenamePlaceholderShown, "", txt_mname.Text)
        Dim lname As String = txt_lname.Text
        Dim suffix As String = If(suffixPlaceholderShown OrElse String.IsNullOrWhiteSpace(cmb_suffix.Text), "", cmb_suffix.Text)
        Dim username As String = txt_username.Text
        Dim hashedPassword As String = HashPassword(txt_password.Text)
        Dim provinceId As Integer = provinceDict(cmb_prov.Text)
        Dim municipalityId As Integer = municipalityDict(cmb_mun.Text)
        Dim brgyId As Integer = barangayDict(cmb_brgy.Text)
        Dim role As String = cmb_role.Text

        ' SECURITY QUESTION
        Dim secQuestion As String = InputBox("Enter a security question (for password recovery):", "Security Question")
        Dim secAnswerInput As String = InputBox("Enter the answer to your security question:", "Security Answer")
        If String.IsNullOrWhiteSpace(secQuestion) OrElse String.IsNullOrWhiteSpace(secAnswerInput) Then
            MessageBox.Show("Security question and answer are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim hashedSecAnswer As String = HashPassword(secAnswerInput)

        ' DATABASE INSERTION
        Try
            conn.Open()

            ' Check username uniqueness
            Dim cmdCheck As New MySqlCommand("SELECT COUNT(*) FROM tbl_users WHERE username=@username", conn)
            cmdCheck.Parameters.AddWithValue("@username", username)
            If Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0 Then
                MessageBox.Show("Username already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Insert user
            Dim query As String = "INSERT INTO tbl_users (fname, mname, lname, suffix, username, password, security_question, security_answer, province_id, municipality_id, brgy_id, role) " &
                                  "VALUES (@fname, @mname, @lname, @suffix, @username, @password, @question, @answer, @province, @municipality, @barangay, @role); SELECT LAST_INSERT_ID();"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@fname", fname)
            cmd.Parameters.AddWithValue("@mname", mname)
            cmd.Parameters.AddWithValue("@lname", lname)
            cmd.Parameters.AddWithValue("@suffix", suffix)
            cmd.Parameters.AddWithValue("@username", username)
            cmd.Parameters.AddWithValue("@password", hashedPassword)
            cmd.Parameters.AddWithValue("@question", secQuestion)
            cmd.Parameters.AddWithValue("@answer", hashedSecAnswer)
            cmd.Parameters.AddWithValue("@province", provinceId)
            cmd.Parameters.AddWithValue("@municipality", municipalityId)
            cmd.Parameters.AddWithValue("@barangay", brgyId)
            cmd.Parameters.AddWithValue("@role", role)

            ' Execute and get newly created user ID
            Dim newUserId As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            ' INSERT INTO USER LOGS
            ' Assuming ParentManageForm.CurrentAdminId holds the ID of the admin performing the action
            Dim logQuery As String = "INSERT INTO tbl_userlogs (user_id, action, timestamp) VALUES (@userId, @action, @time)"
            Dim cmdLog As New MySqlCommand(logQuery, conn)
            cmdLog.Parameters.AddWithValue("@userId", ParentManageForm.CurrentAdminId)
            cmdLog.Parameters.AddWithValue("@action", "Created new user account: {username}")
            cmdLog.Parameters.AddWithValue("@time", DateTime.Now)
            cmdLog.ExecuteNonQuery()

            MessageBox.Show("User registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearForm()
            If ParentManageForm IsNot Nothing Then ParentManageForm.LoadUsers()
            frm_admindashboard.Show()
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Error during signup: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' ------------------------------
    ' CLEAR FORM
    ' ------------------------------
    Private Sub ClearForm()
        txt_fname.Text = FIRSTNAME_PLACEHOLDER : txt_fname.ForeColor = Color.Gray : firstnamePlaceholderShown = True
        txt_mname.Text = MIDDLENAME_PLACEHOLDER : txt_mname.ForeColor = Color.Gray : middlenamePlaceholderShown = True
        txt_lname.Text = LASTNAME_PLACEHOLDER : txt_lname.ForeColor = Color.Gray : lastnamePlaceholderShown = True
        cmb_suffix.SelectedIndex = -1 : cmb_suffix.Text = SUFFIX_PLACEHOLDER : cmb_suffix.ForeColor = Color.Gray : suffixPlaceholderShown = True
        txt_username.Text = USERNAME_PLACEHOLDER : txt_username.ForeColor = Color.Gray : usernamePlaceholderShown = True
        txt_password.Text = PASSWORD_PLACEHOLDER : txt_password.ForeColor = Color.Gray : passwordPlaceholderShown = True : txt_password.PasswordChar = ControlChars.NullChar
        txt_confirmpass.Text = CONFIRMPASSWORD_PLACEHOLDER : txt_confirmpass.ForeColor = Color.Gray : confirmpasswordPlaceholderShown = True : txt_confirmpass.PasswordChar = ControlChars.NullChar
        cmb_prov.SelectedIndex = -1 : cmb_mun.Items.Clear() : cmb_brgy.Items.Clear()
        cmb_role.SelectedIndex = -1
    End Sub

    ' ------------------------------
    ' SHOW/HIDE PASSWORD
    ' ------------------------------
    Private Sub pic_showpass_Click(sender As Object, e As EventArgs) Handles pic_showpass.Click
        passwordVisible = Not passwordVisible
        txt_password.UseSystemPasswordChar = Not passwordVisible
        txt_password.PasswordChar = If(passwordVisible, ControlChars.NullChar, ChrW(&H25CF))
        pic_showpass.Image = If(passwordVisible, My.Resources.eye_open, My.Resources.eye_close)
    End Sub

    Private Sub pic_conpass_Click(sender As Object, e As EventArgs) Handles pic_conpass.Click
        confirmPasswordVisible = Not confirmPasswordVisible
        txt_confirmpass.UseSystemPasswordChar = Not confirmPasswordVisible
        txt_confirmpass.PasswordChar = If(confirmPasswordVisible, ControlChars.NullChar, ChrW(&H25CF))
        pic_conpass.Image = If(confirmPasswordVisible, My.Resources.eye_open, My.Resources.eye_close)
    End Sub

    ' ------------------------------
    ' DYNAMIC LOCATION CHANGE
    ' ------------------------------
    Private Sub cmb_prov_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_prov.SelectedIndexChanged
        cmb_mun.Items.Clear() : cmb_brgy.Items.Clear()
        LoadMunicipalities()
    End Sub

    Private Sub cmb_mun_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_mun.SelectedIndexChanged
        cmb_brgy.Items.Clear()
        LoadBarangays()
    End Sub

End Class
