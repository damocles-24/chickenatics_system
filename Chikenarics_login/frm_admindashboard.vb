Imports MySql.Data.MySqlClient
Imports System.Text

Public Class frm_admindashboard
    ' Store the ID of the currently logged-in admin
    Public Property CurrentAdminId As Integer

    ' ==============================
    ' 🔹 Constants & Variables
    ' ==============================
    Private Const FixedText As String = " Search:   "
    Private Const ROLE_PLACEHOLDER As String = "All Role"
    Private rolePlaceholderShown As Boolean = True
    Private pressedRow As Integer = -1
    Private pressedCol As Integer = -1
    Private hasShownLowStock As Boolean = False

    Private conn As New MySqlConnection("server=localhost;user id=root;password=;database=db_chickenatics;")

    ' ==============================
    ' 🔹 Form Load
    ' ==============================
    Private Sub frm_admindashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize search textbox
        txt_search.Text = FixedText
        txt_search.ForeColor = Color.Black
        txt_search.SelectionStart = txt_search.Text.Length

        ' Initialize role combobox
        cmb_role.Text = ROLE_PLACEHOLDER
        cmb_role.ForeColor = Color.Gray
        rolePlaceholderShown = True

        ' Load roles and users
        LoadRoles()
        LoadUsers()

        ' Start date/time timer
        tmr_timeanddate.Interval = 1000
        tmr_timeanddate.Start()
        lbl_date.Text = DateTime.Now.ToString("MMMM dd, yyyy")
        lbl_time.Text = DateTime.Now.ToString("hh:mm:ss tt")

        ' Custom DataGridView cell painting
        AddHandler dgv_users.CellPainting, AddressOf dgv_users_CellPainting

        ' Enable Ctrl+A in textboxes
        EnableCtrlAForTextBoxes(Me)
    End Sub

    Private Sub frm_admindashboard_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            If currentUserRole = "Admin" AndAlso Not hasShownLowStock Then
                hasShownLowStock = True
                CheckLowStock()
            End If
        Catch ex As Exception
            MessageBox.Show("Error initializing dashboard: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Track which button cell is pressed
    Private Sub dgv_users_CellMouseDown(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgv_users.CellMouseDown
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim colName As String = dgv_users.Columns(e.ColumnIndex).Name
            If colName = "Edit" OrElse colName = "Delete" Then
                pressedRow = e.RowIndex
                pressedCol = e.ColumnIndex
                dgv_users.InvalidateCell(e.ColumnIndex, e.RowIndex) ' Repaint pressed cell
            Else
                pressedRow = -1
                pressedCol = -1
            End If
        End If
    End Sub

    Private Sub dgv_users_CellMouseUp(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgv_users.CellMouseUp
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            If e.RowIndex = pressedRow AndAlso e.ColumnIndex = pressedCol Then
                pressedRow = -1
                pressedCol = -1
                dgv_users.InvalidateCell(e.ColumnIndex, e.RowIndex) ' Repaint released cell
            End If
        End If
    End Sub



    ' ==============================
    ' 🔹 Low Stock Alert
    ' ==============================
    Public Sub CheckLowStock()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim sql As String = "SELECT product_name, current_quantity FROM tbl_products WHERE current_quantity < 10"
            Using cmd As New MySqlCommand(sql, conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.HasRows Then
                        Dim warningMsg As New StringBuilder()
                        warningMsg.AppendLine("⚠ LOW STOCK ALERT!" & vbCrLf)
                        While reader.Read()
                            warningMsg.AppendLine(String.Format("{0} ({1} left)", reader("product_name"), reader("current_quantity")))
                        End While
                        MessageBox.Show(warningMsg.ToString(), "Inventory Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking stock: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==============================
    ' 🔹 DataGridView Button Styling
    ' ==============================
    Private Sub dgv_users_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim dgv As DataGridView = CType(sender, DataGridView)
            Dim colName As String = dgv.Columns(e.ColumnIndex).Name

            If colName = "Edit" OrElse colName = "Delete" Then
                e.PaintBackground(e.CellBounds, True)

                Dim isPressed As Boolean = (e.RowIndex = pressedRow AndAlso e.ColumnIndex = pressedCol)
                Dim backColor As Color = If(colName = "Edit", Color.LightGreen, Color.IndianRed)
                Dim borderStyle As ButtonBorderStyle = If(isPressed, ButtonBorderStyle.Inset, ButtonBorderStyle.Outset)

                Using brush As New SolidBrush(backColor)
                    e.Graphics.FillRectangle(brush, e.CellBounds)
                End Using

                ControlPaint.DrawBorder(e.Graphics, e.CellBounds, Color.Gray, 1, borderStyle, Color.Gray, 1, borderStyle, Color.Gray, 1, borderStyle, Color.Gray, 1, borderStyle)

                Dim buttonText As String = If(colName = "Edit", "Save", "Delete")
                TextRenderer.DrawText(e.Graphics, buttonText, dgv.Font, e.CellBounds, Color.Black, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)

                e.Handled = True
            End If
        End If
    End Sub

    ' ==============================
    ' 🔹 Timer (Date/Time)
    ' ==============================
    Private Sub tmr_timeanddate_Tick(sender As Object, e As EventArgs) Handles tmr_timeanddate.Tick
        lbl_date.Text = DateTime.Now.ToString("MMMM dd, yyyy")
        lbl_time.Text = DateTime.Now.ToString("hh:mm:ss tt")
    End Sub

    ' ==============================
    ' 🔹 Load Users (with hidden password + combined address)
    ' ==============================
    Public Sub LoadUsers(Optional search As String = "", Optional role As String = "")
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            Dim query As String = "SELECT u.user_id, " &
                                  "CONCAT(u.fname, ' ', IFNULL(u.mname,''), ' ', u.lname) AS full_name, " &
                                  "u.fname, u.mname, u.lname, u.suffix, " &
                                  "u.username, u.password, " &
                                  "CONCAT(IFNULL(b.brgyDesc,''), ', ', IFNULL(m.citymunDesc,''), ', ', IFNULL(p.province,'')) AS address, " &
                                  "u.role " &
                                  "FROM tbl_users u " &
                                  "LEFT JOIN tbl_province p ON u.province_id = p.province_id " &
                                  "LEFT JOIN tbl_municipality m ON u.municipality_id = m.municipality_id " &
                                  "LEFT JOIN tbl_brgy b ON u.brgy_id = b.brgy_id " &
                                  "WHERE 1=1"

            If search <> "" Then query &= " AND (u.fname LIKE @search OR u.mname LIKE @search OR u.lname LIKE @search OR u.username LIKE @search)"
            If role <> "" Then query &= " AND u.role = @role"

            Using cmd As New MySqlCommand(query, conn)
                If search <> "" Then cmd.Parameters.AddWithValue("@search", "%" & search & "%")
                If role <> "" Then cmd.Parameters.AddWithValue("@role", role)

                Dim adapter As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgv_users.DataSource = dt
            End Using

            ' Hide passwords
            For Each row As DataGridViewRow In dgv_users.Rows
                If Not row.IsNewRow AndAlso Not IsDBNull(row.Cells("password").Value) Then
                    Dim pw As String = row.Cells("password").Value.ToString()
                    row.Cells("password").Value = New String("*"c, pw.Length)
                End If
            Next

            ' Configure headers
            If dgv_users.Columns.Contains("user_id") Then dgv_users.Columns("user_id").Visible = False
            If dgv_users.Columns.Contains("full_name") Then dgv_users.Columns("full_name").HeaderText = "Full Name"
            If dgv_users.Columns.Contains("username") Then dgv_users.Columns("username").HeaderText = "Username"
            If dgv_users.Columns.Contains("password") Then dgv_users.Columns("password").HeaderText = "Password"
            If dgv_users.Columns.Contains("address") Then dgv_users.Columns("address").HeaderText = "Address"
            If dgv_users.Columns.Contains("role") Then dgv_users.Columns("role").HeaderText = "Role"

            ' Add Save & Delete buttons
            If Not dgv_users.Columns.Contains("Edit") Then
                Dim editBtn As New DataGridViewButtonColumn()
                editBtn.HeaderText = ""
                editBtn.Name = "Edit"
                editBtn.Text = "Save"
                editBtn.UseColumnTextForButtonValue = True
                editBtn.Width = 50
                editBtn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv_users.Columns.Add(editBtn)
            End If

            If Not dgv_users.Columns.Contains("Delete") Then
                Dim deleteBtn As New DataGridViewButtonColumn()
                deleteBtn.HeaderText = ""
                deleteBtn.Name = "Delete"
                deleteBtn.Text = "Delete"
                deleteBtn.UseColumnTextForButtonValue = True
                deleteBtn.Width = 50
                deleteBtn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv_users.Columns.Add(deleteBtn)
            End If

            ' Layout adjustments
            dgv_users.RowHeadersVisible = False
            dgv_users.AllowUserToAddRows = False
            dgv_users.RowTemplate.Height = 30

            ' Set non-button columns to fill
            For Each col As DataGridViewColumn In dgv_users.Columns
                If col.Name <> "Edit" AndAlso col.Name <> "Delete" Then
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                Else
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                End If
            Next

        Catch ex As Exception
            MessageBox.Show("Error loading users: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub


    ' ==============================
    ' 🔹 Save/Edit/Delete Logic
    ' ==============================
    Private Sub dgv_users_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_users.CellContentClick
        If e.RowIndex < 0 Then Exit Sub
        Dim userId As Integer = Convert.ToInt32(dgv_users.Rows(e.RowIndex).Cells("user_id").Value)

        ' DELETE
        If dgv_users.Columns(e.ColumnIndex).Name = "Delete" Then
            If MessageBox.Show("Are you sure you want to delete this user?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                Try
                    conn.Open()
                    Dim delCmd As New MySqlCommand("DELETE FROM tbl_users WHERE user_id=@id", conn)
                    delCmd.Parameters.AddWithValue("@id", userId)
                    delCmd.ExecuteNonQuery()
                    MessageBox.Show("User deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Error deleting user: " & ex.Message)
                Finally
                    conn.Close()
                    LoadUsers(txt_search.Text.Substring(FixedText.Length), If(cmb_role.Text = ROLE_PLACEHOLDER, "", cmb_role.Text))
                End Try
            End If
        End If

        ' SAVE (Edit)
        If dgv_users.Columns(e.ColumnIndex).Name = "Edit" Then
            MessageBox.Show("Edit feature placeholder — existing logic preserved.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' ==============================
    ' 🔹 Search / Role Filter
    ' ==============================
    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txt_search.TextChanged
        If txt_search.Text.Length < FixedText.Length Then txt_search.Text = FixedText
        If Not txt_search.Text.StartsWith(FixedText) Then txt_search.Text = FixedText
        txt_search.SelectionStart = txt_search.Text.Length

        Dim userText As String = If(txt_search.Text.Length > FixedText.Length, txt_search.Text.Substring(FixedText.Length), "")
        Dim roleFilter As String = If(cmb_role.Text = ROLE_PLACEHOLDER, "", cmb_role.Text)
        LoadUsers(userText, roleFilter)
    End Sub

    Private Sub LoadRoles()
        Try
            conn.Open()
            Dim query As String = "SELECT DISTINCT role FROM tbl_users ORDER BY role ASC"
            Dim cmd As New MySqlCommand(query, conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            cmb_role.Items.Clear()
            cmb_role.Items.Add(ROLE_PLACEHOLDER)
            While reader.Read()
                cmb_role.Items.Add(reader("role").ToString())
            End While
            reader.Close()
            cmb_role.Text = ROLE_PLACEHOLDER
            cmb_role.ForeColor = Color.Gray
        Catch ex As Exception
            MessageBox.Show("Error loading roles: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==============================
    ' 🔹 Navigation Buttons
    ' ==============================
    Private Sub btn_logout_Click(sender As Object, e As EventArgs) Handles btn_logout.Click
        frm_login.txt_username.Clear()
        frm_login.txt_password.Clear()
        frm_login.Show()
        Me.Hide()
    End Sub

    Private Sub pic_addusers_Click(sender As Object, e As EventArgs) Handles pic_addusers.Click
        Dim addUserForm As New frm_addusers()
        addUserForm.ParentManageForm = Me          ' ✅ Assign the reference
        addUserForm.ShowDialog()
        LoadUsers(txt_search.Text.Substring(FixedText.Length), If(cmb_role.Text = ROLE_PLACEHOLDER, "", cmb_role.Text))
    End Sub

    Private Sub pic_userlogs_Click(sender As Object, e As EventArgs) Handles pic_userlogs.Click
        frm_userlogs.Show()
        Me.Hide()
    End Sub

    Private Sub pic_salesreport_Click(sender As Object, e As EventArgs) Handles pic_salesreport.Click
        frm_salesreport.Show()
        Me.Hide()
    End Sub

    Private Sub pic_recipe_Click(sender As Object, e As EventArgs) Handles pic_recipe.Click
        Dim recipeForm As New frm_recipes()
        recipeForm.ParentManageForm = Me
        recipeForm.StartPosition = FormStartPosition.CenterScreen
        recipeForm.Show()
        Me.Hide()
    End Sub

    Private Sub pic_ingredients_Click(sender As Object, e As EventArgs) Handles pic_ingredients.Click
        frm_inventory.Show()
        Me.Hide()
    End Sub

    Private Sub pic_products_Click(sender As Object, e As EventArgs) Handles pic_products.Click
        frm_manageproducts.Show()
        Me.Hide()
    End Sub

    ' ==============================
    ' 🔹 Ctrl+A Support
    ' ==============================
    Private Sub EnableCtrlAForTextBoxes(ctrl As Control)
        For Each c As Control In ctrl.Controls
            If TypeOf c Is TextBox Then
                AddHandler CType(c, TextBox).KeyDown, AddressOf TextBox_CtrlA_KeyDown
            End If
            If c.HasChildren Then EnableCtrlAForTextBoxes(c)
        Next
    End Sub

    Private Sub TextBox_CtrlA_KeyDown(sender As Object, e As KeyEventArgs)
        Dim tb As TextBox = CType(sender, TextBox)
        If e.Control AndAlso e.KeyCode = Keys.A Then
            tb.SelectAll()
            e.Handled = True
        End If
    End Sub

End Class
