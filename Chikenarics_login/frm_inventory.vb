Imports MySql.Data.MySqlClient

Public Class frm_inventory
    Implements IManageStockItems

    Public Property PreviousForm As Form

    Private Const FixedText As String = " Search:   "
    Private connectionString As String = "Server=localhost;user id=root;password=;database=db_chickenatics;"

    Private isRefreshing As Boolean = False
    Private lastScrollOffset As Integer = 0

    Private Sub frm_inventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupDataGridView()
        LoadIngredients()
        txt_search.Text = FixedText
        txt_search.SelectionStart = txt_search.Text.Length

        tmr_refresh.Interval = 3000
        tmr_refresh.Start()
    End Sub

    Private Sub SetupDataGridView()
        dgv_inventory.Columns.Clear()

        dgv_inventory.Columns.Add("col_raw_id", "ID")
        dgv_inventory.Columns.Add("col_ingredient_name", "Ingredients/Supply")
        dgv_inventory.Columns.Add("col_quantity", "Stock Quantity")
        dgv_inventory.Columns.Add("col_unit", "Unit")
        dgv_inventory.Columns.Add("col_status", "Status")
        dgv_inventory.Columns.Add("col_date_added", "Date Added")
        dgv_inventory.Columns.Add("col_last_updated", "Last Updated")

        ' STOCK-IN BUTTON
        Dim btnStockIn As New DataGridViewButtonColumn()
        btnStockIn.HeaderText = "Stock-In"
        btnStockIn.Text = "Stock-In"
        btnStockIn.Name = "col_stockin"
        btnStockIn.UseColumnTextForButtonValue = True
        dgv_inventory.Columns.Add(btnStockIn)

        ' DELETE BUTTON
        Dim btnDelete As New DataGridViewButtonColumn()
        btnDelete.HeaderText = "Delete"
        btnDelete.Text = "Delete"
        btnDelete.Name = "col_delete"
        btnDelete.UseColumnTextForButtonValue = True
        dgv_inventory.Columns.Add(btnDelete)

        dgv_inventory.Columns("col_raw_id").Visible = False
        dgv_inventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv_inventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv_inventory.MultiSelect = False
        dgv_inventory.ReadOnly = True
    End Sub

    Private Sub dgv_inventory_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgv_inventory.CellFormatting
        If dgv_inventory.Columns(e.ColumnIndex).Name = "col_stockin" Then
            e.CellStyle.BackColor = Color.Green
            e.CellStyle.ForeColor = Color.White
            e.CellStyle.SelectionForeColor = Color.White
        End If

        If dgv_inventory.Columns(e.ColumnIndex).Name = "col_delete" Then
            e.CellStyle.BackColor = Color.Red
            e.CellStyle.ForeColor = Color.White
            e.CellStyle.SelectionForeColor = Color.White
        End If
    End Sub

    Public Sub LoadIngredients(Optional searchText As String = "") Implements IManageStockItems.LoadIngredients
        Try
            If isRefreshing = False Then
                dgv_inventory.Rows.Clear()
            Else
                dgv_inventory.SuspendLayout()
                dgv_inventory.Rows.Clear()
            End If

            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String =
                    "SELECT raw_id, ingredients, quantity, unit, status, date_added, last_updated " &
                    "FROM tbl_rawproducts " &
                    "WHERE ingredients LIKE @search ORDER BY raw_id DESC"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@search", "%" & searchText & "%")

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            dgv_inventory.Rows.Add(
                                reader("raw_id"),
                                reader("ingredients"),
                                reader("quantity"),
                                reader("unit"),
                                reader("status"),
                                reader("date_added"),
                                reader("last_updated")
                            )
                        End While
                    End Using

                    If isRefreshing Then
                        dgv_inventory.ResumeLayout()
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading ingredients: " & ex.Message)
        End Try
    End Sub

    Public Sub RecalculateProductStock() Implements IManageStockItems.RecalculateProductStock
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand("CALL sp_calculate_product_stock()", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            RefreshProductForms()
        Catch ex As Exception
            MessageBox.Show("Error recalculating stock: " & ex.Message)
        End Try
    End Sub

    Private Sub RefreshProductForms()
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is frm_manageproducts Then
                DirectCast(frm, frm_manageproducts).LoadProducts()
                Exit For
            End If
        Next
    End Sub

    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txt_search.TextChanged
        If txt_search.Text.Length > FixedText.Length Then
            Dim searchQuery As String = txt_search.Text.Substring(FixedText.Length).Trim()
            LoadIngredients(searchQuery)
        ElseIf txt_search.Text = FixedText Then
            LoadIngredients()
        End If
    End Sub

    Private Sub txt_search_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_search.KeyDown
        If txt_search.SelectionStart <= FixedText.Length AndAlso
           (e.KeyCode = Keys.Back OrElse e.KeyCode = Keys.Left) Then
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub dgv_inventory_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_inventory.CellContentClick
        If e.RowIndex < 0 Then Exit Sub

        ' STOCK-IN CLICK
        If dgv_inventory.Columns(e.ColumnIndex).Name = "col_stockin" Then
            Dim name As String = dgv_inventory.Rows(e.RowIndex).Cells("col_ingredient_name").Value.ToString()
            Dim unit As String = dgv_inventory.Rows(e.RowIndex).Cells("col_unit").Value.ToString()

            Dim stockForm As New frm_stockinitems()
            stockForm.ParentManageForm = Me
            stockForm.LoadExistingIngredient(name, unit)
            stockForm.StartPosition = FormStartPosition.CenterScreen
            stockForm.ShowDialog()

            LoadIngredients()
            RecalculateProductStock()
            Exit Sub
        End If

        ' DELETE CLICK
        If dgv_inventory.Columns(e.ColumnIndex).Name = "col_delete" Then
            Dim rawID As Integer = dgv_inventory.Rows(e.RowIndex).Cells("col_raw_id").Value
            Dim ingredientName As String = dgv_inventory.Rows(e.RowIndex).Cells("col_ingredient_name").Value.ToString()

            Dim confirm As DialogResult =
                MessageBox.Show("Are you sure you want to delete '" & ingredientName & "'?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning)

            If confirm = DialogResult.Yes Then
                Try
                    Using conn As New MySqlConnection(connectionString)
                        conn.Open()
                        Dim deleteQuery As String = "DELETE FROM tbl_rawproducts WHERE raw_id = @id"
                        Using cmd As New MySqlCommand(deleteQuery, conn)
                            cmd.Parameters.AddWithValue("@id", rawID)
                            cmd.ExecuteNonQuery()
                        End Using
                    End Using

                    MessageBox.Show("Ingredient deleted successfully!", "Deleted")
                    LoadIngredients()
                    RecalculateProductStock()
                Catch ex As Exception
                    MessageBox.Show("Error deleting ingredient: " & ex.Message)
                End Try
            End If
            Exit Sub
        End If
    End Sub

    Private Function GetScrollOffset() As Integer
        If dgv_inventory.FirstDisplayedScrollingRowIndex > 0 Then
            Return dgv_inventory.FirstDisplayedScrollingRowIndex
        End If
        Return 0
    End Function

    Private Sub RestoreScrollOffset(offset As Integer)
        Try
            If offset >= 0 AndAlso offset < dgv_inventory.Rows.Count Then
                dgv_inventory.FirstDisplayedScrollingRowIndex = offset
            End If
        Catch
        End Try
    End Sub

    Private Sub btn_stockinIngredients_Click(sender As Object, e As EventArgs) Handles btn_stockinIngredients.Click
        Dim stockForm As New frm_stockinitems()
        stockForm.ParentManageForm = Me
        stockForm.StartPosition = FormStartPosition.CenterScreen
        stockForm.Show()
        Me.Hide()
    End Sub

    Private Sub btn_stockout_Click(sender As Object, e As EventArgs) Handles btn_stockout.Click
        Dim stockOutForm As New frm_stockoutitems()
        stockOutForm.ParentManageForm = Me
        stockOutForm.StartPosition = FormStartPosition.CenterScreen
        stockOutForm.Show()
        Me.Hide()
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Try
            If PreviousForm IsNot Nothing Then
                PreviousForm.Show()
            ElseIf TypeOf Application.OpenForms().OfType(Of frm_admindashboard).FirstOrDefault() Is frm_admindashboard Then
                frm_admindashboard.Show()
            Else
                frm_staffdashboard.Show()
            End If
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show("Error returning to previous screen: " & ex.Message)
        End Try
    End Sub

    Private Sub tmr_refresh_Tick(sender As Object, e As EventArgs) Handles tmr_refresh.Tick
        If dgv_inventory.CurrentCell IsNot Nothing AndAlso dgv_inventory.IsCurrentCellDirty Then Exit Sub
        If dgv_inventory.IsCurrentCellInEditMode Then Exit Sub

        For Each f As Form In Application.OpenForms
            If TypeOf f Is frm_stockinitems OrElse TypeOf f Is frm_stockoutitems Then
                Return
            End If
        Next

        lastScrollOffset = GetScrollOffset()
        isRefreshing = True

        Dim currentSearch As String = ""
        If txt_search.Text.Length > FixedText.Length Then
            currentSearch = txt_search.Text.Substring(FixedText.Length).Trim()
        End If

        LoadIngredients(currentSearch)
        RecalculateProductStock()
        RestoreScrollOffset(lastScrollOffset)
        isRefreshing = False
    End Sub

End Class
