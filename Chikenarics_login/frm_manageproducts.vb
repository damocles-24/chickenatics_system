Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Public Class frm_manageproducts

    Private Const FixedText As String = " Search:   "
    Private ReadOnly connectionString As String = "server=localhost;user id=root;password=;database=db_chickenatics;"

    ' Track user role
    Public Property IsAdminUser As Boolean = False

    ' Track if currently editing a cell
    Private isEditingCell As Boolean = False

    ' ==============================
    ' 🔹 FORM LOAD
    ' ==============================
    Private Sub frm_manageproducts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Start refresh timer
        tmr_refresh.Interval = 4000
        tmr_refresh.Start()

        ' Setup columns and load products
        InitializeProductColumns()
        LoadProducts()

        ' Initialize search box
        txt_search.Text = FixedText
        txt_search.SelectionStart = txt_search.Text.Length

        ' Make DataGridView editable except ProductID
        dgv_products.ReadOnly = False
    End Sub

    ' ==============================
    ' 🔹 TIMER TICK – AUTO REFRESH
    ' ==============================
    Private Sub tmr_refresh_Tick(sender As Object, e As EventArgs) Handles tmr_refresh.Tick
        Try
            If Not isEditingCell Then
                LoadProducts()
            End If
        Catch ex As Exception
            ' Silent fail
        End Try
    End Sub

    ' ==============================
    ' 🔹 PREVENT PREFIX DELETION
    ' ==============================
    Private Sub txt_search_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_search.KeyDown
        If txt_search.SelectionStart <= FixedText.Length AndAlso
           (e.KeyCode = Keys.Back OrElse e.KeyCode = Keys.Left) Then
            e.SuppressKeyPress = True
        End If
    End Sub

    ' ==============================
    ' 🔹 LIVE SEARCH
    ' ==============================
    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txt_search.TextChanged
        If txt_search.Text.Length < FixedText.Length Then Exit Sub
        Dim keyword As String = txt_search.Text.Substring(FixedText.Length).Trim()
        If keyword = "" Then
            LoadProducts()
        Else
            SearchProducts(keyword)
        End If
    End Sub

    ' ==============================
    ' 🔹 LOAD PRODUCTS
    ' ==============================
    Public Sub LoadProducts()
        dgv_products.SuspendLayout()
        Try
            ' Preserve scroll & selection
            Dim firstDisplayedRowIndex As Integer = If(dgv_products.FirstDisplayedScrollingRowIndex >= 0, dgv_products.FirstDisplayedScrollingRowIndex, 0)
            Dim selectedProductID As Integer = -1
            If dgv_products.CurrentRow IsNot Nothing Then
                Integer.TryParse(dgv_products.CurrentRow.Cells("ProductID").Value.ToString(), selectedProductID)
            End If

            Dim keyword As String = ""
            If txt_search IsNot Nothing AndAlso txt_search.Text.Length > FixedText.Length Then
                keyword = txt_search.Text.Substring(FixedText.Length).Trim()
            End If

            ' Load products from DB
            Dim productList As New List(Of Object())()
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String
                If keyword <> "" Then
                    query = "SELECT product_id, product_name, category, price, current_quantity, status " &
                            "FROM tbl_products WHERE product_name LIKE @keyword ORDER BY product_id DESC"
                Else
                    query = "SELECT product_id, product_name, category, price, current_quantity, status " &
                            "FROM tbl_products ORDER BY product_id DESC"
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

            ' Clear rows & add new
            dgv_products.Rows.Clear()
            For Each rowData As Object() In productList
                dgv_products.Rows.Add(rowData)
            Next

            ' Restore scroll
            If firstDisplayedRowIndex >= 0 AndAlso firstDisplayedRowIndex < dgv_products.Rows.Count Then
                dgv_products.FirstDisplayedScrollingRowIndex = firstDisplayedRowIndex
            End If

            ' Restore selection
            If selectedProductID <> -1 Then
                For Each row As DataGridViewRow In dgv_products.Rows
                    If CInt(row.Cells("ProductID").Value) = selectedProductID Then
                        row.Selected = True
                        Exit For
                    End If
                Next
            End If

            ApplyButtonFormatting()
        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            dgv_products.ResumeLayout()
        End Try
    End Sub

    ' ==============================
    ' 🔹 APPLY DELETE BUTTON STYLE
    ' ==============================
    Private Sub ApplyButtonFormatting()
        For Each row As DataGridViewRow In dgv_products.Rows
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
    ' ==============================
    ' 🔹 HANDLE DELETE BUTTON CLICK
    ' ==============================
    Private Sub dgv_products_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_products.CellClick
        ' Ensure valid row & column
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        ' Check if Delete button clicked
        If dgv_products.Columns(e.ColumnIndex).Name = "btnDelete" Then
            Dim row As DataGridViewRow = dgv_products.Rows(e.RowIndex)
            Dim productID As Integer = CInt(row.Cells("ProductID").Value)
            Dim productName As String = row.Cells("ProductName").Value.ToString()

            ' Confirm deletion
            If MessageBox.Show("Are you sure you want to delete '{productName}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                Try
                    ' Delete from database
                    Using conn As New MySqlConnection(connectionString)
                        conn.Open()
                        Using cmd As New MySqlCommand("DELETE FROM tbl_products WHERE product_id=@id", conn)
                            cmd.Parameters.AddWithValue("@id", productID)
                            cmd.ExecuteNonQuery()
                        End Using
                    End Using

                    ' Remove row from DataGridView
                    dgv_products.Rows.RemoveAt(e.RowIndex)

                    ' Add user log
                    Dim details As String = "Deleted Product ID: {productID} | Name: {productName}"
                    AddUserLog(mod_session.currentUserId, mod_session.currentUsername, mod_session.currentUserRole, "PRODUCT DELETED", details)

                    MessageBox.Show("Product deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Catch ex As Exception
                    AddUserLog(mod_session.currentUserId, mod_session.currentUsername, mod_session.currentUserRole, "PRODUCT DELETE FAILED", ex.Message)
                    MessageBox.Show("Error deleting product: " & ex.Message, "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End If
    End Sub

    ' ==============================
    ' 🔹 INITIALIZE COLUMNS
    ' ==============================
    Private Sub InitializeProductColumns()
        dgv_products.Columns.Clear()
        dgv_products.Columns.Add("ProductID", "Product ID")
        dgv_products.Columns.Add("ProductName", "Product Name")
        dgv_products.Columns.Add("Category", "Category")
        dgv_products.Columns.Add("Price", "Price")
        dgv_products.Columns.Add("Quantity", "Quantity")
        dgv_products.Columns.Add("Status", "Status")

        Dim btnDelete As New DataGridViewButtonColumn With {
            .HeaderText = "Action",
            .Text = "Delete",
            .Name = "btnDelete",
            .UseColumnTextForButtonValue = True
        }
        dgv_products.Columns.Add(btnDelete)

        dgv_products.Columns("ProductID").ReadOnly = True
        dgv_products.Columns("ProductID").DefaultCellStyle.BackColor = Color.LightGray
        dgv_products.Columns("btnDelete").ReadOnly = True

        dgv_products.Columns("ProductID").Width = 80
        dgv_products.Columns("ProductName").Width = 150
        dgv_products.Columns("Category").Width = 120
        dgv_products.Columns("Price").Width = 100
        dgv_products.Columns("Quantity").Width = 100
        dgv_products.Columns("Status").Width = 100
        dgv_products.Columns("btnDelete").Width = 80
    End Sub

    ' ==============================
    ' 🔹 BEGIN EDIT HANDLER
    ' ==============================
    Private Sub dgv_products_CellBeginEdit(sender As Object, e As DataGridViewCellCancelEventArgs) Handles dgv_products.CellBeginEdit
        isEditingCell = True
    End Sub

    ' ==============================
    ' 🔹 END EDIT HANDLER
    ' ==============================
    Private Sub dgv_products_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_products.CellEndEdit
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        isEditingCell = False

        Try
            Dim row As DataGridViewRow = dgv_products.Rows(e.RowIndex)
            Dim productID As Integer = CInt(row.Cells("ProductID").Value)
            Dim columnName As String = dgv_products.Columns(e.ColumnIndex).Name
            Dim newValue As Object = row.Cells(e.ColumnIndex).Value

            ' Map column to DB
            Dim dbColumnName As String = ""
            Select Case columnName
                Case "ProductName" : dbColumnName = "product_name"
                Case "Category" : dbColumnName = "category"
                Case "Price" : dbColumnName = "price"
                Case "Quantity" : dbColumnName = "current_quantity"
                Case "Status" : dbColumnName = "status"
            End Select

            If String.IsNullOrEmpty(dbColumnName) Then Exit Sub

            ' Get old value
            Dim oldValue As String = ""
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand("SELECT " & dbColumnName & " FROM tbl_products WHERE product_id=@id", conn)
                    cmd.Parameters.AddWithValue("@id", productID)
                    Dim result = cmd.ExecuteScalar()
                    oldValue = If(result IsNot Nothing, result.ToString(), "")
                End Using
            End Using

            ' Exit if no change
            If oldValue = newValue.ToString() Then Exit Sub

            ' Update DB
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand("UPDATE tbl_products SET " & dbColumnName & "=@value WHERE product_id=@id", conn)
                    cmd.Parameters.AddWithValue("@id", productID)
                    cmd.Parameters.AddWithValue("@value", newValue)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' ✅ Add user log
            Dim changeDetail As String = "Product ID: {productID} | Field: {columnName} | Old: '{oldValue}' | New: '{newValue}'"
            AddUserLog(mod_session.currentUserId, mod_session.currentUsername, mod_session.currentUserRole, "PRODUCT UPDATED", changeDetail)

            ' Flash green
            row.Cells(e.ColumnIndex).Style.BackColor = Color.LightGreen
            Dim resetTimer As New Timer() With {.Interval = 2000}
            AddHandler resetTimer.Tick, Sub()
                                            row.Cells(e.ColumnIndex).Style.BackColor = Color.White
                                            resetTimer.Stop()
                                            resetTimer.Dispose()
                                        End Sub
            resetTimer.Start()

        Catch ex As Exception
            ' Log failure
            AddUserLog(mod_session.currentUserId, mod_session.currentUsername, mod_session.currentUserRole, "PRODUCT UPDATE FAILED", ex.Message)
            MessageBox.Show("Error updating product: " & ex.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            LoadProducts()
        End Try
    End Sub


    ' ==============================
    ' 🔹 SEARCH PRODUCTS
    ' ==============================
    Private Sub SearchProducts(keyword As String)
        dgv_products.SuspendLayout()
        Try
            dgv_products.Rows.Clear()
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand("SELECT product_id, product_name, category, price, current_quantity, status " &
                                               "FROM tbl_products WHERE product_name LIKE @name ORDER BY product_id DESC", conn)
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

    ' ==============================
    ' 🔹 NAVIGATION
    ' ==============================
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_admindashboard.Show()
        Me.Hide()
    End Sub

    Private Sub btn_stockin_Click(sender As Object, e As EventArgs) Handles btn_stockin.Click
        Dim addForm As New frm_addProducts()
        addForm.PreviousForm = Me
        addForm.IsStaffUser = False
        addForm.Show()
        Me.Hide()
    End Sub

    
End Class
