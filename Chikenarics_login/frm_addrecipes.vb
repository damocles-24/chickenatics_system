Imports MySql.Data.MySqlClient
Imports System.Data

Public Class frm_addrecipes
    Public Property PreviousForm As Form
    Public Property UserRole As String
    Public Property ParentRecipesForm As frm_recipes

    ' ===========================================================
    ' 🔗 DATABASE CONNECTION
    ' ===========================================================
    Private ReadOnly connString As String = "server=localhost;user id=root;password=;database=db_chickenatics;"

    ' ===========================================================
    ' 🧠 DATA STORAGE
    ' ===========================================================
    Private productsTable As DataTable
    Private ingredientsTable As DataTable
    Private dvProducts As DataView
    Private dvIngredients As DataView

    ' Cache for already-used ingredients per product
    Private usedIngredientsCache As New Dictionary(Of Integer, List(Of Integer))

    ' Flags to prevent recursive calls and text bugs
    Private suppressProductEvents As Boolean = False
    Private suppressIngredientEvents As Boolean = False

    ' ===========================================================
    ' 🧩 FORM LOAD
    ' ===========================================================
    Private Sub frm_addrecipes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LoadProducts()
            LoadIngredients()

            ' Optimize combo box settings
            cmb_product_id.DropDownStyle = ComboBoxStyle.DropDown
            cmb_raw_id.DropDownStyle = ComboBoxStyle.DropDown

            ' Disable autocomplete for better performance
            cmb_product_id.AutoCompleteMode = AutoCompleteMode.None
            cmb_raw_id.AutoCompleteMode = AutoCompleteMode.None

            ' Set dropdown height for better visibility
            cmb_product_id.MaxDropDownItems = 10
            cmb_raw_id.MaxDropDownItems = 10
        Catch ex As Exception
            MessageBox.Show("Error during form load: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===========================================================
    ' 📦 LOAD PRODUCTS INTO COMBOBOX
    ' ===========================================================
    Private Sub LoadProducts()
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()

                Dim query As String = "SELECT product_id, product_name FROM tbl_products ORDER BY product_name ASC"
                Dim da As New MySqlDataAdapter(query, conn)
                productsTable = New DataTable()
                da.Fill(productsTable)

                dvProducts = New DataView(productsTable)

                suppressProductEvents = True
                With cmb_product_id
                    .DataSource = dvProducts
                    .DisplayMember = "product_name"
                    .ValueMember = "product_id"
                    .SelectedIndex = -1
                End With
                suppressProductEvents = False
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===========================================================
    ' 🧄 LOAD INGREDIENTS INTO COMBOBOX
    ' ===========================================================
    Private Sub LoadIngredients()
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()

                Dim query As String = "SELECT raw_id, ingredients, unit FROM tbl_rawproducts ORDER BY ingredients ASC"
                Dim da As New MySqlDataAdapter(query, conn)
                ingredientsTable = New DataTable()
                da.Fill(ingredientsTable)

                dvIngredients = New DataView(ingredientsTable)

                suppressIngredientEvents = True
                With cmb_raw_id
                    .DataSource = dvIngredients
                    .DisplayMember = "ingredients"
                    .ValueMember = "raw_id"
                    .SelectedIndex = -1
                End With
                suppressIngredientEvents = False
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading ingredients: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===========================================================
    ' 🔍 LOAD USED INGREDIENTS FOR PRODUCT (WITH CACHING)
    ' ===========================================================
    Private Function GetUsedIngredients(productId As Integer) As List(Of Integer)
        ' Return from cache if available
        If usedIngredientsCache.ContainsKey(productId) Then
            Return usedIngredientsCache(productId)
        End If

        Dim rawIds As New List(Of Integer)
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim query As String = "SELECT raw_id FROM tbl_recipes WHERE product_id = @pid"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@pid", productId)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            rawIds.Add(Convert.ToInt32(reader("raw_id")))
                        End While
                    End Using
                End Using
            End Using

            ' Cache the result
            usedIngredientsCache(productId) = rawIds
        Catch ex As Exception
            ' Return empty list on error
        End Try

        Return rawIds
    End Function

    ' ===========================================================
    ' 🔍 APPLY INGREDIENT FILTER FOR SELECTED PRODUCT
    ' ===========================================================
    Private Sub ApplyIngredientFilter(Optional searchText As String = "")
        If dvIngredients Is Nothing Then Return

        Try
            suppressIngredientEvents = True

            Dim filters As New List(Of String)

            ' Filter 1: Exclude ingredients already in recipe
            If cmb_product_id.SelectedValue IsNot Nothing Then
                Dim productId As Integer
                If Integer.TryParse(cmb_product_id.SelectedValue.ToString(), productId) Then
                    Dim usedIds = GetUsedIngredients(productId)
                    If usedIds.Count > 0 Then
                        filters.Add("raw_id NOT IN (" & String.Join(",", usedIds) & ")")
                    End If
                End If
            End If

            ' Filter 2: Search by ingredient name
            If Not String.IsNullOrWhiteSpace(searchText) Then
                Dim escapedText As String = searchText.Replace("'", "''")
                filters.Add("ingredients LIKE '%" & escapedText & "%'")
            End If

            ' Apply combined filter
            If filters.Count > 0 Then
                dvIngredients.RowFilter = String.Join(" AND ", filters)
            Else
                dvIngredients.RowFilter = ""
            End If

        Catch
            dvIngredients.RowFilter = ""
        Finally
            suppressIngredientEvents = False
        End Try
    End Sub

    ' ===========================================================
    ' ⚙️ PRODUCT SELECTION CHANGE
    ' ===========================================================
    Private Sub cmb_product_id_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_product_id.SelectedIndexChanged
        If suppressProductEvents Then Return

        Try
            suppressIngredientEvents = True
            ApplyIngredientFilter()
            cmb_raw_id.SelectedIndex = -1
        Finally
            suppressIngredientEvents = False
        End Try
    End Sub

    ' ===========================================================
    ' ⚙️ AUTO-FILL UNIT WHEN INGREDIENT SELECTED
    ' ===========================================================
    Private Sub cmb_raw_id_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_raw_id.SelectedIndexChanged
        If suppressIngredientEvents Then Return

        Try
            If cmb_raw_id.SelectedIndex <> -1 AndAlso cmb_raw_id.SelectedItem IsNot Nothing Then
                Dim drv As DataRowView = DirectCast(cmb_raw_id.SelectedItem, DataRowView)
                cmb_units.Text = drv("unit").ToString()
                cmb_units.Enabled = False
            Else
                cmb_units.Text = ""
                cmb_units.Enabled = True
            End If
        Catch
        End Try
    End Sub

    ' ===========================================================
    ' 🔍 PRODUCT SEARCH - FIXED NO MORE TEXT JUMPING
    ' ===========================================================
    Private Sub cmb_product_id_TextChanged(sender As Object, e As EventArgs) Handles cmb_product_id.TextChanged
        ' Only filter when user is actively typing
        If dvProducts Is Nothing OrElse suppressProductEvents OrElse Not cmb_product_id.Focused Then Return

        Try
            ' Save current text and cursor position BEFORE any changes
            Dim currentText As String = cmb_product_id.Text
            Dim cursorPos As Integer = cmb_product_id.SelectionStart

            ' Prevent events during filter
            suppressProductEvents = True

            ' Apply filter
            If String.IsNullOrWhiteSpace(currentText) Then
                dvProducts.RowFilter = ""
            Else
                Dim escapedText As String = currentText.Replace("'", "''")
                dvProducts.RowFilter = "product_name LIKE '%" & escapedText & "%'"
            End If

            ' Restore the exact text user typed
            suppressProductEvents = False
            cmb_product_id.Text = currentText
            cmb_product_id.SelectionStart = cursorPos
            cmb_product_id.SelectionLength = 0

            ' Auto-open dropdown if has results
            If dvProducts.Count > 0 AndAlso currentText.Length > 0 Then
                If Not cmb_product_id.DroppedDown Then
                    cmb_product_id.DroppedDown = True
                End If
            End If

        Catch ex As Exception
            ' Silently handle errors
        Finally
            suppressProductEvents = False
        End Try
    End Sub

    ' ===========================================================
    ' 🔍 INGREDIENT SEARCH - FIXED NO MORE TEXT JUMPING
    ' ===========================================================
    Private Sub cmb_raw_id_TextChanged(sender As Object, e As EventArgs) Handles cmb_raw_id.TextChanged
        ' Only filter when user is actively typing
        If dvIngredients Is Nothing OrElse suppressIngredientEvents OrElse Not cmb_raw_id.Focused Then Return

        Try
            ' Save current text and cursor position BEFORE any changes
            Dim currentText As String = cmb_raw_id.Text
            Dim cursorPos As Integer = cmb_raw_id.SelectionStart

            ' Apply filter with current text
            ApplyIngredientFilter(currentText)

            ' Restore the exact text user typed (CRITICAL FIX)
            cmb_raw_id.Text = currentText
            cmb_raw_id.SelectionStart = cursorPos
            cmb_raw_id.SelectionLength = 0

            ' Auto-open dropdown if has results
            If dvIngredients.Count > 0 AndAlso currentText.Length > 0 Then
                If Not cmb_raw_id.DroppedDown Then
                    cmb_raw_id.DroppedDown = True
                End If
            End If

        Catch ex As Exception
            ' Silently handle errors
        End Try
    End Sub

    ' ===========================================================
    ' 🔽 RESET FILTERS WHEN DROPDOWN OPENS
    ' ===========================================================
    Private Sub cmb_product_id_DropDown(sender As Object, e As EventArgs) Handles cmb_product_id.DropDown
        Try
            suppressProductEvents = True
            If dvProducts IsNot Nothing AndAlso String.IsNullOrWhiteSpace(cmb_product_id.Text) Then
                dvProducts.RowFilter = ""
            End If
        Finally
            suppressProductEvents = False
        End Try
    End Sub

    Private Sub cmb_raw_id_DropDown(sender As Object, e As EventArgs) Handles cmb_raw_id.DropDown
        Try
            If String.IsNullOrWhiteSpace(cmb_raw_id.Text) Then
                ApplyIngredientFilter()
            End If
        Catch
        End Try
    End Sub

    ' ===========================================================
    ' 💾 SAVE RECIPE
    ' ===========================================================
    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        ' Validate fields
        If cmb_product_id.SelectedIndex = -1 OrElse cmb_raw_id.SelectedIndex = -1 OrElse String.IsNullOrWhiteSpace(txt_qtyneeded.Text) Then
            MessageBox.Show("Please fill all fields before saving.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate numeric quantity
        Dim quantity As Decimal
        If Not Decimal.TryParse(txt_qtyneeded.Text, quantity) OrElse quantity <= 0 Then
            MessageBox.Show("Quantity must be a positive number.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim productId As Integer = Convert.ToInt32(cmb_product_id.SelectedValue)
            Dim rawId As Integer = Convert.ToInt32(cmb_raw_id.SelectedValue)

            Using conn As New MySqlConnection(connString)
                conn.Open()

                ' Check duplicate
                Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_recipes WHERE product_id=@pid AND raw_id=@rid"
                Using checkCmd As New MySqlCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@pid", productId)
                    checkCmd.Parameters.AddWithValue("@rid", rawId)
                    Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                    If exists > 0 Then
                        MessageBox.Show("This ingredient is already added to the selected product.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Insert recipe
                Dim insertQuery As String = _
                    "INSERT INTO tbl_recipes (product_id, raw_id, QuantityNeeded, Unit) " & _
                    "VALUES (@pid, @rid, @qty, @unit)"

                Using insertCmd As New MySqlCommand(insertQuery, conn)
                    insertCmd.Parameters.AddWithValue("@pid", productId)
                    insertCmd.Parameters.AddWithValue("@rid", rawId)
                    insertCmd.Parameters.AddWithValue("@qty", quantity)
                    insertCmd.Parameters.AddWithValue("@unit", cmb_units.Text.Trim())

                    insertCmd.ExecuteNonQuery()
                End Using

                ' Recalculate product stock
                Using recalcCmd As New MySqlCommand("CALL sp_calculate_product_stock()", conn)
                    recalcCmd.ExecuteNonQuery()
                End Using
            End Using

            ' Log activity
            Dim logDetails As String = "ProductID=" & productId & ", RawID=" & rawId & ", Quantity=" & quantity.ToString() & " " & cmb_units.Text
            mod_userlogs.AddUserLog(mod_session.currentUserId, mod_session.currentUsername, mod_session.currentUserRole, "Added recipe", logDetails)

            MessageBox.Show("Recipe added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Clear cache for this product to force refresh
            If usedIngredientsCache.ContainsKey(productId) Then
                usedIngredientsCache.Remove(productId)
            End If

            ' Refresh ingredient filter
            ApplyIngredientFilter()

            ' Reset ingredient input
            suppressIngredientEvents = True
            cmb_raw_id.SelectedIndex = -1
            suppressIngredientEvents = False
            txt_qtyneeded.Clear()
            cmb_units.Text = ""
            cmb_raw_id.Focus()

        Catch ex As Exception
            MessageBox.Show("Error saving recipe: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===========================================================
    ' 🔙 BACK BUTTON
    ' ===========================================================
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Try
            ' Return to the Recipes form first
            If ParentRecipesForm IsNot Nothing Then
                ParentRecipesForm.Show()
            Else
                frm_recipes.Show()
            End If

            ' Then, open the correct dashboard depending on role
            If UserRole = "Admin" Then
                frm_admindashboard.Show()
            ElseIf UserRole = "Staff" Then
                frm_staffdashboard.Show()
            End If

            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Error returning to previous form: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class