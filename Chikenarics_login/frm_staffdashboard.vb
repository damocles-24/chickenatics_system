Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Threading

Public Class frm_staffdashboard

    ' ==========================================================
    ' 🔗 DATABASE CONNECTION
    ' ==========================================================
    Private conn As New MySqlConnection("server=localhost;user id=root;password=;database=db_chickenatics;")
    Private ReadOnly connectionString As String = "server=localhost;user id=root;password=;database=db_chickenatics;"

    ' ==========================================================
    ' ⚙️ CONSTANTS
    ' ==========================================================
    Private Const FixedText As String = " Search:   "
    Private hasShownLowStock As Boolean = False
    ' ==========================================================
    ' 🕒 AUTO REFRESH TIMER FOR PRODUCTS
    ' ==========================================================


    ' ==========================================================
    ' 🎬 FORM LOAD
    ' ==========================================================
    Private Sub frm_dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Date & time setup
            tmr_timeandDate.Interval = 1000
            tmr_timeandDate.Start()
            lbl_date.Text = DateTime.Now.ToString("MMMM dd, yyyy")
            lbl_time.Text = DateTime.Now.ToString("hh:mm:ss tt")
            ' Start auto-refresh timer (every 5 seconds)
            tmr_refresh.Interval = 4000
            tmr_refresh.Start()
            InitializeProductColumns()

            ' Load queue data
            LoadQueueNumber()
            LoadCompletedOrders()

            ' Enable Ctrl+A globally
            EnableCtrlAForTextBoxes(Me)

            ' Initialize search box
            txt_search.Text = FixedText
            txt_search.SelectionStart = txt_search.Text.Length

            ' Load products immediately
            LoadProducts()

        Catch ex As Exception
            MessageBox.Show("Error loading dashboard: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ==========================================================
    ' 🎬 FORM SHOWN
    ' ==========================================================
    Private Sub frm_dashboard_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            ' Low stock warning for staff
            If CurrentUserRole = "Staff" AndAlso Not hasShownLowStock Then
                hasShownLowStock = True
                CheckLowStock()
            End If

            ' Cashier view: show queue display
            If CurrentUserRole = "Cashier" Then
                frm_queuenumberingdisplay.Show()
            End If

            ' Reload products when visible
            LoadProducts()

        Catch ex As Exception
            MessageBox.Show("Error initializing dashboard: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ==========================================================
    ' 🧾 CHECK LOW STOCK
    ' ==========================================================
    Public Sub CheckLowStock()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim sql As String = "SELECT product_name, current_quantity FROM tbl_products WHERE current_quantity < 10"
            Using cmd As New MySqlCommand(sql, conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.HasRows Then
                        Dim warningMsg As New System.Text.StringBuilder()
                        warningMsg.AppendLine("⚠ LOW STOCK ALERT!" & vbCrLf)
                        While reader.Read()
                            warningMsg.AppendLine(reader("product_name").ToString() &
                                                  " (" & reader("current_quantity").ToString() & " left)")
                        End While
                        MessageBox.Show(warningMsg.ToString(), "Inventory Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking stock: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==========================================================
    ' 🔢 LOAD QUEUE NUMBER
    ' ==========================================================
    Private Sub LoadQueueNumber()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT MAX(queue_number) FROM tbl_orders", conn)
            Dim result = cmd.ExecuteScalar()
            ModuleQueue.queueNumber = If(IsDBNull(result), 0, Convert.ToInt32(result))
        Catch ex As Exception
            MessageBox.Show("Error loading queue number: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==========================================================
    ' ✅ LOAD COMPLETED ORDERS
    ' ==========================================================
    Public Sub LoadCompletedOrders()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String =
                "SELECT queue_number, order_time, finish_time, total_amount " &
                "FROM tbl_orders WHERE status = 'Completed' ORDER BY finish_time DESC"

            Using cmd As New MySqlCommand(query, conn)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading completed orders: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==========================================================
    ' 🕒 TIMER - DATE & TIME DISPLAY
    ' ==========================================================
    Private Sub tmr_timeandDate_Tick(sender As Object, e As EventArgs) Handles tmr_timeandDate.Tick
        lbl_date.Text = DateTime.Now.ToString("MMMM dd, yyyy")
        lbl_time.Text = DateTime.Now.ToString("hh:mm:ss tt")
    End Sub

    ' ==========================================================
    ' 🕒 AUTO REFRESH PRODUCTS AND STOCK QUANTITY
    ' ==========================================================
    Private Sub tmr_refresh_Tick(sender As Object, e As EventArgs) Handles tmr_refresh.Tick
        Try
            LoadProducts()
        Catch ex As Exception
            ' Optional: comment out to avoid repetitive pop-ups
            ' MessageBox.Show("Error during auto-refresh: " & ex.Message)
        End Try
    End Sub


    ' ==========================================================
    ' 🚪 LOGOUT
    ' ==========================================================
    Private Sub btn_logout_Click(sender As Object, e As EventArgs) Handles btn_logout.Click
        frm_login.txt_username.Clear()
        frm_login.txt_password.Clear()
        frm_login.Show()
        Me.Hide()
    End Sub

    ' ==========================================================
    ' 🔍 PRODUCT MANAGEMENT SECTION
    ' ==========================================================

    ' 🧭 Load Products
    Public Sub LoadProducts()
        dgv_products.SuspendLayout()
        Try
            ' ✅ Remember scroll and selected product
            Dim firstDisplayedRowIndex As Integer = If(dgv_products.FirstDisplayedScrollingRowIndex >= 0, dgv_products.FirstDisplayedScrollingRowIndex, 0)
            Dim selectedProductID As Integer = -1
            If dgv_products.CurrentRow IsNot Nothing Then
                Integer.TryParse(dgv_products.CurrentRow.Cells("ProductID").Value.ToString(), selectedProductID)
            End If

            ' ✅ Check if user is searching
            Dim keyword As String = ""
            If txt_search IsNot Nothing AndAlso txt_search.Text.Length > 8 Then ' skip "Search: "
                keyword = txt_search.Text.Substring(8).Trim()
            End If

            ' ✅ Retrieve data from database (filtered if searching)
            Dim productList As New List(Of Object())()
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                Dim query As String
                If keyword <> "" Then
                    ' 🔍 Filter by keyword
                    query = "SELECT product_id, product_name, category, price, current_quantity, status " &
                            "FROM tbl_products " &
                            "WHERE product_name LIKE @keyword " &
                            "ORDER BY product_id DESC"
                Else
                    ' 📋 Show all products
                    query = "SELECT product_id, product_name, category, price, current_quantity, status " &
                            "FROM tbl_products " &
                            "ORDER BY product_id DESC"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    If keyword <> "" Then
                        cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                    End If

                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        While dr.Read()
                            productList.Add(New Object() {
                                dr("product_id"),
                                dr("product_name"),
                                dr("category"),
                                dr("price"),
                                dr("current_quantity"),
                                dr("status")
                            })
                        End While
                    End Using
                End Using
            End Using

            ' ✅ Only clear rows (keep column setup)
            dgv_products.Rows.Clear()

            ' ✅ Add loaded rows
            For Each rowData As Object() In productList
                dgv_products.Rows.Add(rowData)
            Next

            ' ✅ Restore scroll position
            If firstDisplayedRowIndex >= 0 AndAlso firstDisplayedRowIndex < dgv_products.Rows.Count Then
                dgv_products.FirstDisplayedScrollingRowIndex = firstDisplayedRowIndex
            End If

            ' ✅ Restore selected row
            If selectedProductID <> -1 Then
                For Each row As DataGridViewRow In dgv_products.Rows
                    If CInt(row.Cells("ProductID").Value) = selectedProductID Then
                        row.Selected = True
                        Exit For
                    End If
                Next
            End If

            ' ✅ Reapply red delete button formatting
            ApplyButtonFormatting()

        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            dgv_products.ResumeLayout()
        End Try
    End Sub

    Private Sub ApplyButtonFormatting()
        For Each row As DataGridViewRow In dgv_products.Rows
            ' 🔹 Delete Button
            Dim deleteCell As DataGridViewButtonCell = TryCast(row.Cells("btnDelete"), DataGridViewButtonCell)
            If deleteCell IsNot Nothing Then
                deleteCell.Style.BackColor = Color.Red
                deleteCell.Style.ForeColor = Color.White
                deleteCell.Style.Font = New Font("Segoe UI Semibold", 9, FontStyle.Bold)
                deleteCell.Style.SelectionBackColor = Color.DarkRed
                deleteCell.Style.SelectionForeColor = Color.White
            End If

        
        Next
    End Sub

    Private Sub InitializeProductColumns()
        ' Clear existing columns just once
        dgv_products.Columns.Clear()

        ' Add columns
        dgv_products.Columns.Add("ProductID", "Product ID")
        dgv_products.Columns.Add("ProductName", "Product Name")
        dgv_products.Columns.Add("Category", "Category")
        dgv_products.Columns.Add("Price", "Price")
        dgv_products.Columns.Add("Quantity", "Quantity")
        dgv_products.Columns.Add("Status", "Status")

        ' Add action buttons
        Dim btnDelete As New DataGridViewButtonColumn With {
            .HeaderText = "Action",
            .Text = "Delete",
            .Name = "btnDelete",
            .UseColumnTextForButtonValue = True
        }
        dgv_products.Columns.Add(btnDelete)


        ' Column widths
        dgv_products.Columns("ProductID").Width = 80
        dgv_products.Columns("ProductName").Width = 150
        dgv_products.Columns("Category").Width = 120
        dgv_products.Columns("Price").Width = 100
        dgv_products.Columns("Quantity").Width = 100
        dgv_products.Columns("Status").Width = 100
        dgv_products.Columns("btnDelete").Width = 80
    End Sub




    ' 🔎 Search Products
    Private Sub SearchProducts(keyword As String)
        dgv_products.SuspendLayout()
        Try
            dgv_products.Rows.Clear()
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand("SELECT product_id, product_name, category, price, current_quantity, status FROM tbl_products WHERE product_name LIKE @name ORDER BY product_id DESC", conn)
                    cmd.Parameters.AddWithValue("@name", "%" & keyword & "%")
                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        While dr.Read()
                            dgv_products.Rows.Add(dr("product_id"), dr("product_name"), dr("category"), dr("price"), dr("current_quantity"), dr("status"))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error searching products: " & ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            dgv_products.ResumeLayout()
        End Try
    End Sub

    ' ✏ Handle search typing
    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txt_search.TextChanged
        If txt_search.Text.Length < FixedText.Length Then Exit Sub
        Dim keyword As String = txt_search.Text.Substring(FixedText.Length).Trim()
        If keyword = "" Then LoadProducts() Else SearchProducts(keyword)
    End Sub

    Private Sub dgv_products_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_products.CellContentClick
        If e.RowIndex < 0 Or e.ColumnIndex < 0 Then Exit Sub
        Dim row As DataGridViewRow = dgv_products.Rows(e.RowIndex)
        If row.IsNewRow Then Exit Sub

        Dim productID As Integer = CInt(row.Cells("ProductID").Value)
        Dim productName As String = row.Cells("ProductName").Value.ToString()

        If dgv_products.Columns(e.ColumnIndex).Name = "btnDelete" Then
            If MessageBox.Show("Delete '" & productName & "'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                Try
                    Using conn As New MySqlConnection(connectionString)
                        conn.Open()
                        Using cmd As New MySqlCommand("DELETE FROM tbl_products WHERE product_id=@id", conn)
                            cmd.Parameters.AddWithValue("@id", productID)
                            cmd.ExecuteNonQuery()
                        End Using
                    End Using
                    LoadProducts()
                    MessageBox.Show("Product deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Error deleting product: " & ex.Message)
                End Try
            End If

        End If
    End Sub

    ' 🖌 Format cells (status colors)
    Private Sub dgv_products_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgv_products.CellFormatting
        ' ✅ Color status cells (your existing code)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Try
            If dgv_products.Columns(e.ColumnIndex).Name = "Status" Then
                Dim status As String = e.Value.ToString()
                If status = "Available" Then
                    e.CellStyle.BackColor = Color.LightGreen
                    e.CellStyle.ForeColor = Color.DarkGreen
                ElseIf status = "Unavailable" OrElse status = "Out of Stock" Then
                    e.CellStyle.BackColor = Color.LightCoral
                    e.CellStyle.ForeColor = Color.DarkRed
                End If
            End If

            ' ✅ Make Delete button red
            If dgv_products.Columns(e.ColumnIndex).Name = "btnDelete" Then
                e.CellStyle.BackColor = Color.Red
                e.CellStyle.ForeColor = Color.White
                e.CellStyle.SelectionBackColor = Color.DarkRed
                e.CellStyle.SelectionForeColor = Color.White
                e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            End If

          

        Catch
            ' Ignore formatting errors
        End Try
    End Sub


    ' ==========================================================
    ' ⌨ ENABLE CTRL+A FOR TEXTBOXES
    ' ==========================================================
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

    Private Sub pic_ingredients_Click(sender As Object, e As EventArgs) Handles pic_ingredients.Click
        Dim stockForm As New frm_inventory()
        stockForm.PreviousForm = Me
        stockForm.Show()
        Me.Hide()
    End Sub

    Private Sub pic_recipe_Click(sender As Object, e As EventArgs) Handles pic_recipe.Click
       Dim recipeForm As New frm_recipes()
        recipeForm.ParentManageForm = Me
        recipeForm.StartPosition = FormStartPosition.CenterScreen
        recipeForm.Show()
        Me.Hide()
    End Sub






    Private Sub btn_stockin_Click(sender As Object, e As EventArgs) Handles btn_stockin.Click

        Dim addForm As New frm_addProducts()
        addForm.PreviousForm = Me
        addForm.IsStaffUser = True
        addForm.Show()
        Me.Hide()

    End Sub
End Class
