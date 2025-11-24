Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Public Class frm_stockinitems
    Public Property ParentManageForm As IManageStockItems

    Private ReadOnly connString As String = "server=localhost;userid=root;password=;database=db_chickenatics"

    Private existingIngredient As Boolean = False
    Private existingName As String = ""
    Private existingUnit As String = ""

    ' ============================
    ' Form Load
    ' ============================
    Private Sub frm_stockinitems_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUnitOptions()
        UpdateUIVisibility()
    End Sub

    ' ============================
    ' Load Unit Combo
    ' ============================
    Private Sub LoadUnitOptions()
        cmb_unit.Items.Clear()
        cmb_unit.Items.AddRange(New String() {"pcs", "ml", "sachet", "g"})
        If Not existingIngredient AndAlso cmb_unit.Items.Count > 0 Then
            cmb_unit.SelectedIndex = 0
        End If
    End Sub

    ' ============================
    ' Load Existing Ingredient (Without Category)
    ' ============================
    Public Sub LoadExistingIngredient(ingredientName As String, unit As String)
        existingIngredient = True
        existingName = ingredientName
        existingUnit = unit

        txt_ingredients.Text = ingredientName
        txt_ingredients.ReadOnly = True

        cmb_unit.Items.Clear()
        cmb_unit.Items.Add(unit)
        cmb_unit.SelectedIndex = 0
        cmb_unit.Enabled = False
    End Sub

    ' ============================
    ' Check if ingredient already exists
    ' ============================
    Private Function IngredientExists(name As String) As Boolean
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim query As String = "SELECT COUNT(*) FROM tbl_rawproducts WHERE LOWER(ingredients) = LOWER(@name)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@name", name.Trim())
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking for duplicate: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ============================
    ' Update UI Visibility
    ' ============================
    Private Sub UpdateUIVisibility()
        If existingIngredient Then
            txt_ingredients.ReadOnly = True
            cmb_unit.Enabled = False
        Else
            txt_ingredients.ReadOnly = False
            cmb_unit.Enabled = True
        End If
    End Sub

    ' ============================
    ' Stock-In Button
    ' ============================
    Private Sub btn_stockin_Click(sender As Object, e As EventArgs) Handles btn_stockin.Click
        ' Validate quantity
        Dim quantity As Decimal
        If Not Decimal.TryParse(txt_quantity.Text, quantity) OrElse quantity <= 0 Then
            MessageBox.Show("Enter a valid quantity greater than zero.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_quantity.Focus()
            Exit Sub
        End If

        Dim name As String = If(existingIngredient, existingName, txt_ingredients.Text.Trim())
        Dim unit As String = If(existingIngredient, existingUnit, cmb_unit.SelectedItem.ToString())

        ' Validate ingredient name for new items
        If Not existingIngredient Then
            If String.IsNullOrWhiteSpace(name) Then
                MessageBox.Show("Please enter an ingredient name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txt_ingredients.Focus()
                Exit Sub
            End If

            If IngredientExists(name) Then
                MessageBox.Show("An item with this name already exists." & vbCrLf &
                                "Please use the existing item or choose a different name.",
                                "Duplicate Item", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txt_ingredients.Focus()
                txt_ingredients.SelectAll()
                Exit Sub
            End If
        End If

        ' ============================
        ' Insert or Update Ingredient
        ' ============================
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim query As String

                If existingIngredient Then
                    query = "UPDATE tbl_rawproducts SET quantity = quantity + @qty, last_updated = NOW(), status='Available' WHERE ingredients=@name"
                Else
                    query = "INSERT INTO tbl_rawproducts(ingredients, quantity, unit, status, date_added, last_updated) " &
                            "VALUES(@name,@qty,@unit,'Available',NOW(),NOW())"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@name", name)
                    cmd.Parameters.AddWithValue("@qty", quantity)
                    If Not existingIngredient Then cmd.Parameters.AddWithValue("@unit", unit)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' ============================
            ' Log user action
            ' ============================
            Dim details As String = "Stocked in {quantity} {unit} of {name}"
            mod_userlogs.AddUserLog(mod_session.currentUserId, mod_session.currentUsername, mod_session.currentUserRole, "Stock-in", details)

            MessageBox.Show("Stocked in " & quantity & " " & unit & " of " & name & "!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Refresh parent inventory
            If ParentManageForm IsNot Nothing Then
                ParentManageForm.LoadIngredients()
                ParentManageForm.RecalculateProductStock()
            End If

            ' Reset form for new ingredient
            If Not existingIngredient Then
                txt_ingredients.Clear()
                txt_quantity.Clear()
                txt_ingredients.Focus()
                cmb_unit.SelectedIndex = 0
            Else
                Me.Close()
                If ParentManageForm IsNot Nothing Then
                    CType(ParentManageForm, Form).Show()
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Error during stock-in: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================
    ' Back Button
    ' ============================
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        If ParentManageForm IsNot Nothing Then
            CType(ParentManageForm, Form).Show()
        End If
        Me.Close()
    End Sub
End Class
