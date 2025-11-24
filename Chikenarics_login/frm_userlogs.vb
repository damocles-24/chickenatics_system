Imports MySql.Data.MySqlClient

Public Class frm_userlogs

    ' ==============================
    ' 🔹 Constants & Variables
    ' ==============================
    Private Const FixedText As String = " Search:   "
    Private Const ROLE_PLACEHOLDER As String = "Filter by Role..."
    Private rolePlaceholderShown As Boolean = True
    Private conn As New MySqlConnection("server=localhost;user id=root;password=;database=db_chickenatics;")
    Private lastLogCount As Integer = 0 ' Track changes for smarter refresh
    Private isUserScrolling As Boolean = False ' Track if user is scrolling
    Private scrollResetTimer As New Timer() ' Timer to reset scroll flag

    ' ==============================
    ' 🔹 Form Load
    ' ==============================
    Private Sub frm_userlogs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize search textbox
        txt_search.Text = FixedText
        txt_search.ForeColor = Color.Black
        txt_search.SelectionStart = txt_search.Text.Length

        ' Initialize role filter
        cmb_role.Text = ROLE_PLACEHOLDER
        cmb_role.ForeColor = Color.Gray
        rolePlaceholderShown = True

        ' Initialize DateTimePicker
        dtp_date.Format = DateTimePickerFormat.Short
        dtp_date.ShowCheckBox = False ' No checkbox - always shows date picker
        dtp_date.Value = DateTime.Today ' Default to today

        ' Setup UI components
        SetupListView()
        LoadRoles()
        LoadUserLogs() ' Load all logs initially
        ResizeAllColumns()

        ' Setup scroll reset timer
        scrollResetTimer.Interval = 1000 ' 1 second after scroll stops
        AddHandler scrollResetTimer.Tick, AddressOf OnScrollResetTimer

        ' 🔄 Start auto-refresh timer (every 5 seconds)
        tmr_refresh.Interval = 5000 ' 5000 ms = 5 seconds
        tmr_refresh.Start()
    End Sub

    Private Sub OnScrollResetTimer(sender As Object, e As EventArgs)
        ' User stopped scrolling
        isUserScrolling = False
        scrollResetTimer.Stop()
    End Sub

    Private Sub tmr_refresh_Tick(sender As Object, e As EventArgs) Handles tmr_refresh.Tick
        ' Only refresh if there are actual changes (performance optimization)
        Dim currentCount As Integer = GetLogCount()
        If currentCount <> lastLogCount Then
            lastLogCount = currentCount

            ' ✅ Remember what user typed & current filters
            Dim searchText As String = ""
            If txt_search.Text.Length > FixedText.Length Then
                searchText = txt_search.Text.Substring(FixedText.Length)
            End If

            Dim roleFilter As String = If(cmb_role.Text = ROLE_PLACEHOLDER, "", cmb_role.Text)
            Dim dateFilter As Date? = If(dtp_date.Checked, dtp_date.Value.Date, Nothing)

            ' ✅ Reload logs without losing search/filter
            LoadUserLogs(searchText, roleFilter, dateFilter)
        End If
    End Sub

    ' ==============================
    ' 🔹 Get Log Count (for smart refresh)
    ' ==============================
    Private Function GetLogCount() As Integer
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Using cmd As New MySqlCommand("SELECT COUNT(*) FROM tbl_userlogs", conn)
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        Catch ex As Exception
            Return lastLogCount ' Return last known count on error
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Function

    ' ==============================
    ' 🔹 Setup ListView
    ' ==============================
    Private Sub SetupListView()
        With lst_userlogs
            .View = View.Details
            .FullRowSelect = True
            .GridLines = True
            .OwnerDraw = True
            .Columns.Clear()
            .Columns.Add("Log ID", 80)
            .Columns.Add("User", 120)
            .Columns.Add("Role", 100)
            .Columns.Add("Date", 100)
            .Columns.Add("Time", 100)
            .Columns.Add("Action", 200)
        End With
    End Sub

    ' ==============================
    ' 🔹 Load Roles into ComboBox
    ' ==============================
    Private Sub LoadRoles()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String = "SELECT DISTINCT role FROM tbl_userlogs WHERE role IS NOT NULL AND role <> '' ORDER BY role ASC"
            Using cmd As New MySqlCommand(query, conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    cmb_role.Items.Clear()
                    cmb_role.Items.Add(ROLE_PLACEHOLDER)
                    While reader.Read()
                        Dim role As String = reader("role").ToString().Trim()
                        If Not String.IsNullOrWhiteSpace(role) Then
                            cmb_role.Items.Add(role)
                        End If
                    End While
                End Using
            End Using

            cmb_role.Text = ROLE_PLACEHOLDER
            cmb_role.ForeColor = Color.Gray
            rolePlaceholderShown = True
        Catch ex As Exception
            MessageBox.Show("Error loading roles: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==============================
    ' 🔹 Load User Logs
    ' ==============================
    Private Sub LoadUserLogs(Optional searchText As String = "", Optional roleFilter As String = "", Optional dateFilter As Date? = Nothing)
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            ' Build query with proper filtering
            Dim query As String = "SELECT log_id, `user`, `action`, `role`, log_time FROM tbl_userlogs WHERE 1=1"

            ' Search filter
            If Not String.IsNullOrWhiteSpace(searchText) Then
                query &= " AND (`user` LIKE @search OR `action` LIKE @search OR `role` LIKE @search)"
            End If

            ' Role filter
            If Not String.IsNullOrWhiteSpace(roleFilter) AndAlso roleFilter <> ROLE_PLACEHOLDER Then
                query &= " AND `role` = @role"
            End If

            ' Date filter
            If dateFilter.HasValue Then
                query &= " AND DATE(log_time) = @date"
            End If

            query &= " ORDER BY log_time DESC"

            Using cmd As New MySqlCommand(query, conn)
                ' Add parameters
                If Not String.IsNullOrWhiteSpace(searchText) Then
                    cmd.Parameters.AddWithValue("@search", "%" & searchText & "%")
                End If
                If Not String.IsNullOrWhiteSpace(roleFilter) AndAlso roleFilter <> ROLE_PLACEHOLDER Then
                    cmd.Parameters.AddWithValue("@role", roleFilter)
                End If
                If dateFilter.HasValue Then
                    cmd.Parameters.AddWithValue("@date", dateFilter.Value.ToString("yyyy-MM-dd"))
                End If

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    ' Prevent flickering
                    lst_userlogs.BeginUpdate()

                    ' Build a dictionary of existing items for fast lookup
                    Dim existingItems As New Dictionary(Of String, ListViewItem)
                    For Each item As ListViewItem In lst_userlogs.Items
                        existingItems(item.Text) = item
                    Next

                    ' Track currently valid items
                    Dim currentKeys As New HashSet(Of String)

                    While reader.Read()
                        Dim logID As String = reader("log_id").ToString()
                        currentKeys.Add(logID)

                        ' Format action text with improved display
                        Dim actionText As String = FormatActionText(reader("action").ToString(), reader("role").ToString())

                        Dim logDateTime As DateTime = Convert.ToDateTime(reader("log_time"))
                        Dim dateText As String = logDateTime.ToString("MM/dd/yyyy")
                        Dim timeText As String = logDateTime.ToString("hh:mm:ss tt")

                        ' Get role with fallback
                        Dim roleText As String = If(IsDBNull(reader("role")) OrElse String.IsNullOrWhiteSpace(reader("role").ToString()),
                                                     "N/A",
                                                     reader("role").ToString().Trim())

                        If existingItems.ContainsKey(logID) Then
                            ' Update existing item
                            Dim item As ListViewItem = existingItems(logID)
                            item.SubItems(1).Text = reader("user").ToString()
                            item.SubItems(2).Text = roleText
                            item.SubItems(3).Text = dateText
                            item.SubItems(4).Text = timeText
                            item.SubItems(5).Text = actionText
                        Else
                            ' Add new item - Order: Log ID, User, Role, Date, Time, Action
                            Dim item As New ListViewItem(logID)
                            item.SubItems.Add(reader("user").ToString())
                            item.SubItems.Add(roleText)
                            item.SubItems.Add(dateText)
                            item.SubItems.Add(timeText)
                            item.SubItems.Add(actionText)
                            lst_userlogs.Items.Add(item)
                        End If
                    End While

                    ' Remove items no longer in DB or filtered out
                    Dim itemsToRemove As New List(Of String)
                    For Each key As String In existingItems.Keys
                        If Not currentKeys.Contains(key) Then
                            itemsToRemove.Add(key)
                        End If
                    Next
                    For Each key As String In itemsToRemove
                        lst_userlogs.Items.Remove(existingItems(key))
                    Next

                    lst_userlogs.EndUpdate()
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading logs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==============================
    ' 🔹 Format Action Text
    ' ==============================
    Private Function FormatActionText(actionText As String, role As String) As String
        If String.IsNullOrWhiteSpace(actionText) Then
            Return "N/A"
        End If

        actionText = actionText.Trim()

        ' Check if it's an order number (numeric)
        Dim orderNumber As Long
        If Long.TryParse(actionText, orderNumber) Then
            ' Add role-specific context to order actions
            If Not String.IsNullOrWhiteSpace(role) Then
                Select Case role.ToLower()
                    Case "cashier"
                        Return "Order placed #" & orderNumber & " (by Cashier)"
                    Case "server"
                        Return "Order served #" & orderNumber
                    Case "admin", "administrator"
                        Return "Order #" & orderNumber
                    Case Else
                        Return "Order #" & orderNumber & " (" & role & ")"
                End Select
            Else
                Return "Order #" & orderNumber
            End If
        End If

        ' Return formatted action text
        Return actionText
    End Function

    ' ==============================
    ' 🎨 ListView OwnerDraw
    ' ==============================
    Private Sub lst_userlogs_DrawColumnHeader(sender As Object, e As DrawListViewColumnHeaderEventArgs) Handles lst_userlogs.DrawColumnHeader
        e.DrawDefault = True
    End Sub

    Private Sub lst_userlogs_DrawSubItem(sender As Object, e As DrawListViewSubItemEventArgs) Handles lst_userlogs.DrawSubItem
        ' Alternating row colors for better readability
        Dim bgColor As Color = If(e.ItemIndex Mod 2 = 0, Color.LightCyan, Color.White)

        ' Highlight recent entries (less than 5 minutes old)
        If e.Item.SubItems.Count > 4 Then
            Dim timeText As String = e.Item.SubItems(4).Text
            Dim dateText As String = e.Item.SubItems(3).Text
            Try
                Dim logDateTime As DateTime = DateTime.Parse(dateText & " " & timeText)
                If (DateTime.Now - logDateTime).TotalMinutes < 5 Then
                    bgColor = Color.LightYellow
                End If
            Catch
                ' Ignore parsing errors
            End Try
        End If

        Using brush As New SolidBrush(bgColor)
            e.Graphics.FillRectangle(brush, e.Bounds)
        End Using

        TextRenderer.DrawText(e.Graphics, e.SubItem.Text, lst_userlogs.Font, e.Bounds, Color.Black, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
    End Sub

    ' ==============================
    ' 🔹 Resize Columns
    ' ==============================
    Private Sub lst_userlogs_Resize(sender As Object, e As EventArgs) Handles lst_userlogs.Resize
        ResizeAllColumns()
    End Sub

    Private Sub ResizeAllColumns()
        If lst_userlogs.Columns.Count = 0 Then Exit Sub

        Dim totalWidth As Integer = lst_userlogs.ClientSize.Width - SystemInformation.VerticalScrollBarWidth

        ' Proportional column widths
        lst_userlogs.Columns(0).Width = CInt(totalWidth * 0.1)  ' Log ID: 10%
        lst_userlogs.Columns(1).Width = CInt(totalWidth * 0.15) ' User: 15%
        lst_userlogs.Columns(2).Width = CInt(totalWidth * 0.12) ' Role: 12%
        lst_userlogs.Columns(3).Width = CInt(totalWidth * 0.13) ' Date: 13%
        lst_userlogs.Columns(4).Width = CInt(totalWidth * 0.13) ' Time: 13%
        lst_userlogs.Columns(5).Width = CInt(totalWidth * 0.37) ' Action: 37%
    End Sub

    ' ==============================
    ' 🔹 Search TextBox Handling
    ' ==============================
    Private Sub txt_search_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_search.KeyDown
        ' Prevent deletion of fixed text
        If txt_search.SelectionStart <= FixedText.Length AndAlso
           (e.KeyCode = Keys.Back OrElse e.KeyCode = Keys.Left) Then
            e.SuppressKeyPress = True
        End If

        ' Ctrl+A to select only user input
        If e.Control AndAlso e.KeyCode = Keys.A Then
            txt_search.Select(FixedText.Length, txt_search.Text.Length - FixedText.Length)
            e.Handled = True
        End If
    End Sub

    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txt_search.TextChanged
        ' Ensure fixed text always remains
        If txt_search.Text.Length < FixedText.Length OrElse Not txt_search.Text.StartsWith(FixedText) Then
            txt_search.Text = FixedText
        End If

        txt_search.SelectionStart = txt_search.Text.Length

        ' Extract user input
        Dim userText As String = ""
        If txt_search.Text.Length > FixedText.Length Then
            userText = txt_search.Text.Substring(FixedText.Length)
        End If

        ' Apply filters
        Dim roleFilter As String = If(cmb_role.Text = ROLE_PLACEHOLDER, "", cmb_role.Text)
        Dim dateFilter As Date? = If(dtp_date.Checked, dtp_date.Value.Date, Nothing)
        LoadUserLogs(userText, roleFilter, dateFilter)
    End Sub

    ' ==============================
    ' 🔹 Role ComboBox Handling
    ' ==============================
    Private Sub cmb_role_Enter(sender As Object, e As EventArgs) Handles cmb_role.Enter
        If rolePlaceholderShown Then
            cmb_role.Text = ""
            cmb_role.ForeColor = Color.Black
            rolePlaceholderShown = False
        End If
    End Sub

    Private Sub cmb_role_Leave(sender As Object, e As EventArgs) Handles cmb_role.Leave
        If String.IsNullOrWhiteSpace(cmb_role.Text) Then
            cmb_role.Text = ROLE_PLACEHOLDER
            cmb_role.ForeColor = Color.Gray
            rolePlaceholderShown = True
        End If
    End Sub

    Private Sub cmb_role_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_role.SelectedIndexChanged
        Dim userText As String = If(txt_search.Text.Length > FixedText.Length, txt_search.Text.Substring(FixedText.Length), "")
        Dim roleFilter As String = If(cmb_role.Text = ROLE_PLACEHOLDER, "", cmb_role.Text)
        Dim dateFilter As Date? = dtp_date.Value.Date ' Always use the selected date
        LoadUserLogs(userText, roleFilter, dateFilter)
    End Sub

    ' ==============================
    ' 🔹 DateTimePicker Handling
    ' ==============================
    Private Sub dtp_date_ValueChanged(sender As Object, e As EventArgs) Handles dtp_date.ValueChanged
        Dim userText As String = If(txt_search.Text.Length > FixedText.Length, txt_search.Text.Substring(FixedText.Length), "")
        Dim roleFilter As String = If(cmb_role.Text = ROLE_PLACEHOLDER, "", cmb_role.Text)
        Dim dateFilter As Date? = dtp_date.Value.Date ' Always use the selected date
        LoadUserLogs(userText, roleFilter, dateFilter)
    End Sub

    ' ==============================
    ' 🔹 Back Button
    ' ==============================
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        tmr_refresh.Stop() ' Stop timer when leaving form
        frm_admindashboard.Show()
        Me.Hide()
    End Sub

    ' ==============================
    ' 🔹 Form Closing
    ' ==============================
    Private Sub frm_userlogs_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        tmr_refresh.Stop()
        scrollResetTimer.Stop()
        If conn.State = ConnectionState.Open Then conn.Close()
    End Sub

End Class