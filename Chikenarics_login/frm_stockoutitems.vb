Imports MySql.Data.MySqlClient

Public Class frm_stockoutitems
    Public Property ParentManageForm As IManageStockItems

    ' ==========================
    ' 1. Database connection
    ' ==========================
    Private connectionString As String = "Server=localhost;user id=root;password=;database=db_chickenatics;"

    ' ==========================
    ' 2. Ingredient item class
    ' ==========================
    Private Class IngredientItem
        Public Property RawID As Integer
        Public Property Name As String
        Public Property Unit As String
        Public Overrides Function ToString() As String
            Return Name
        End Function
    End Class

    ' ==========================
    ' 3. Load ingredients for ComboBox
    ' ==========================
    Private Sub LoadIngredientsCombo()
        cmb_ingredients.Items.Clear()
        Using conn As New MySqlConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT raw_id, ingredients, unit FROM tbl_rawproducts ORDER BY date_added ASC"
            Using cmd As New MySqlCommand(query, conn)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim item As New IngredientItem With {
                            .RawID = Convert.ToInt32(rdr("raw_id")),
                            .Name = rdr("ingredients").ToString(),
                            .Unit = If(IsDBNull(rdr("unit")), "", rdr("unit").ToString())
                        }
                        cmb_ingredients.Items.Add(item)
                    End While
                End Using
            End Using
        End Using
    End Sub

    ' ==========================
    ' 4. Refresh parent DataGridView
    ' ==========================
    Public Sub RefreshParentIngredients()
        If ParentManageForm IsNot Nothing Then
        End If
    End Sub

    ' ==========================
    ' 5. Form Load
    ' ==========================
    Private Sub frm_stockoutingredients_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadIngredientsCombo()
        RefreshParentIngredients()

        cmb_ingredients.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        cmb_ingredients.AutoCompleteSource = AutoCompleteSource.ListItems

        EnableCtrlAForTextBoxes(Me) ' Optional: enable Ctrl+A for textboxes
    End Sub



    ' ==========================
    ' 6. Ingredient selection
    ' ==========================
    Private Sub cmb_ingredients_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_ingredients.SelectedIndexChanged
        Dim selectedItem As IngredientItem = TryCast(cmb_ingredients.SelectedItem, IngredientItem)
        If selectedItem IsNot Nothing Then
            cmb_unit.Items.Clear()
            cmb_unit.Items.Add(selectedItem.Unit)
            cmb_unit.SelectedIndex = 0
            txt_quantity.Clear()
        End If
    End Sub

    ' ==========================
    ' 7. Stock-out button
    ' ==========================
    Private Sub btn_stockout_Click(sender As Object, e As EventArgs) Handles btn_stockout.Click
        Dim selectedItem As IngredientItem = TryCast(cmb_ingredients.SelectedItem, IngredientItem)
        If selectedItem Is Nothing Then
            MessageBox.Show("Please select an ingredient first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim deductQty As Decimal
        If Not Decimal.TryParse(txt_quantity.Text, deductQty) OrElse deductQty <= 0 Then
            MessageBox.Show("Please enter a valid quantity to stock out.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Default reason
        If String.IsNullOrWhiteSpace(txt_reason.Text) Then
            txt_reason.Text = "Used"
        End If

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                ' --- Get current stock ---
                Dim currentQty As Decimal = 0
                Dim checkQuery As String = "SELECT quantity FROM tbl_rawproducts WHERE raw_id = @raw_id"
                Using checkCmd As New MySqlCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@raw_id", selectedItem.RawID)
                    Dim result = checkCmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        currentQty = Convert.ToDecimal(result)
                    End If
                End Using

                ' --- Check stock ---
                If currentQty < deductQty Then
                    MessageBox.Show("Insufficient stock! Current stock: " & currentQty & " " & selectedItem.Unit, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' --- Deduct stock ---
                Dim updateQuery As String = "UPDATE tbl_rawproducts SET quantity = quantity - @deductQty, last_updated = NOW() WHERE raw_id = @raw_id"
                Using updateCmd As New MySqlCommand(updateQuery, conn)
                    updateCmd.Parameters.AddWithValue("@deductQty", deductQty)
                    updateCmd.Parameters.AddWithValue("@raw_id", selectedItem.RawID)
                    updateCmd.ExecuteNonQuery()
                End Using

                ' --- Compute remaining stock ---
                Dim remainingQty As Decimal = currentQty - deductQty

                ' --- Insert into tbl_stockout ---
                Dim insertQuery As String = "INSERT INTO tbl_stockout (raw_id, quantity, reason, performed_by, stockout_date) VALUES (@raw_id, @qty, @reason, @performed_by, NOW())"
                Using insertCmd As New MySqlCommand(insertQuery, conn)
                    insertCmd.Parameters.AddWithValue("@raw_id", selectedItem.RawID)
                    insertCmd.Parameters.AddWithValue("@qty", deductQty)
                    insertCmd.Parameters.AddWithValue("@reason", txt_reason.Text)
                    insertCmd.Parameters.AddWithValue("@performed_by", currentUsername)
                    insertCmd.ExecuteNonQuery()
                End Using

                ' --- ✅ Log user activity ---
                Dim action As String = "Stock-Out Ingredient"
                Dim details As String = "Deducted {deductQty} {selectedItem.Unit} of {selectedItem.Name}. Remaining: {remainingQty} {selectedItem.Unit}. Reason: {txt_reason.Text}."
                AddUserLog(currentUserId, currentUsername, currentUserRole, action, details)

                ' --- Show confirmation ---
                MessageBox.Show("Stock-out successful!" & vbCrLf &
                                "Deducted: " & deductQty & " " & selectedItem.Unit & vbCrLf &
                                "Remaining: " & remainingQty & " " & selectedItem.Unit & vbCrLf &
                                "Handled by: " & currentUsername,
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' 🔁 Refresh dashboard immediately if open
                If Application.OpenForms().OfType(Of frm_staffdashboard).Any() Then
                    Dim dashboard = Application.OpenForms().OfType(Of frm_staffdashboard).First()
                    dashboard.LoadProducts()
                End If

            End Using

            ' --- Refresh UI ---
            RefreshParentIngredients()
            LoadIngredientsCombo()
            cmb_ingredients.SelectedIndex = -1
            cmb_unit.Items.Clear()
            txt_quantity.Clear()
            txt_reason.Clear()

        Catch ex As Exception
            MessageBox.Show("Error during stock-out: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' --- Return to parent form ---
        If ParentManageForm IsNot Nothing Then
            CType(ParentManageForm, Form).Show()
        End If
        Me.Hide()
    End Sub

    ' ==========================
    ' 8. Back button
    ' ==========================
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
  If ParentManageForm IsNot Nothing Then
            CType(ParentManageForm, Form).Show()
        End If
        Me.Hide()
    End Sub
    ' --- Recalculate product quantities based on recipes ---
    Private Sub RecalculateProducts()
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                Dim query As String = "UPDATE db_chickenatics.tbl_products p " & _
                                      "LEFT JOIN ( " & _
                                      "    SELECT r.product_id, " & _
                                      "           MIN(FLOOR(COALESCE(rp.quantity,0)/r.QuantityNeeded)) AS possible_servings " & _
                                      "    FROM db_chickenatics.tbl_recipes r " & _
                                      "    LEFT JOIN db_chickenatics.tbl_rawproducts rp ON r.raw_id = rp.raw_id " & _
                                      "    GROUP BY r.product_id " & _
                                      ") x ON p.product_id = x.product_id " & _
                                      "SET p.current_quantity = IFNULL(x.possible_servings,0), " & _
                                      "    p.status = CASE WHEN IFNULL(x.possible_servings,0) > 0 THEN 'Available' ELSE 'Out of Stock' END;"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error recalculating product quantities: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
