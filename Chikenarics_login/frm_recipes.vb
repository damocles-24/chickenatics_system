Imports MySql.Data.MySqlClient

Public Class frm_recipes
    ' 🧩 PROPERTIES
    Public Property UserRole As String
    Public Property ParentManageForm As Form

    ' ===========================================================
    ' 🔗 DATABASE CONNECTION
    ' ===========================================================
    Private ReadOnly conn As New MySqlConnection("server=localhost;user id=root;password=;database=db_chickenatics;")

    ' ===========================================================
    ' 🧩 CONSTANT
    ' ===========================================================
    Private Const FixedText As String = " Search: "

    ' ===========================================================
    ' 🧩 FORM LOAD
    ' ===========================================================
    Private Sub frm_recipes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadProducts()
        txt_search.Text = FixedText
        txt_search.SelectionStart = txt_search.Text.Length
        EnableCtrlAForTextBoxes(Me)
    End Sub

    ' ===========================================================
    ' 🔍 SEARCH BOX CONTROL
    ' ===========================================================
    Private Sub txt_search_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_search.KeyDown
        If txt_search.SelectionStart <= FixedText.Length AndAlso
           (e.KeyCode = Keys.Back OrElse e.KeyCode = Keys.Left) Then
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txt_search.TextChanged
        If txt_search.Text.Length > FixedText.Length Then
            Dim keyword As String = txt_search.Text.Substring(FixedText.Length).Trim()
            LoadProducts(keyword)
        Else
            LoadProducts()
        End If
    End Sub

    ' ===========================================================
    ' 📦 LOAD RECIPES
    ' ===========================================================
    Public Sub LoadProducts(Optional searchKeyword As String = "")
        Try
            dgv_recipe_ingredients.Rows.Clear()
            dgv_recipe_ingredients.Columns.Clear()

            dgv_recipe_ingredients.Columns.Add("ProductID", "Product ID")
            dgv_recipe_ingredients.Columns.Add("ProductName", "Product Name")
            dgv_recipe_ingredients.Columns.Add("Category", "Category")
            dgv_recipe_ingredients.Columns.Add("Ingredients", "Ingredients")

            Dim sql As String =
                "SELECT p.product_id, p.product_name, p.category, " &
                "GROUP_CONCAT(CONCAT(rp.ingredients, ' (', r.QuantityNeeded, ' ', rp.unit, ')') " &
                "ORDER BY rp.ingredients ASC SEPARATOR ', ') AS ingredients " &
                "FROM tbl_products p " &
                "LEFT JOIN tbl_recipes r ON p.product_id = r.product_id " &
                "LEFT JOIN tbl_rawproducts rp ON r.raw_id = rp.raw_id " &
                If(String.IsNullOrEmpty(searchKeyword), "", "WHERE p.product_name LIKE @search OR p.category LIKE @search OR rp.ingredients LIKE @search ") &
                "GROUP BY p.product_id, p.product_name, p.category " &
                "ORDER BY p.product_id ASC"

            Using cmd As New MySqlCommand(sql, conn)
                If Not String.IsNullOrEmpty(searchKeyword) Then
                    cmd.Parameters.AddWithValue("@search", "%" & searchKeyword & "%")
                End If

                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        dgv_recipe_ingredients.Rows.Add(reader("product_id"), reader("product_name"), reader("category"), reader("ingredients"))
                    End While
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading recipes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ===========================================================
    ' 🔙 BACK BUTTON
    ' ===========================================================
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Try
            ' ✅ Show the correct dashboard based on the logged-in role
            If UserRole = "Admin" OrElse currentUserRole = "Admin" Then
                frm_admindashboard.Show()
            ElseIf UserRole = "Staff" OrElse currentUserRole = "Staff" Then
                frm_staffdashboard.Show()
            Else
                MessageBox.Show("User role not recognized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Error returning to previous form: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===========================================================
    ' ➕ ADD RECIPE BUTTON
    ' ===========================================================
    Private Sub btn_addrecipe_Click(sender As Object, e As EventArgs) Handles btn_addrecipe.Click
        Dim addRecipes As New frm_addrecipes()
        addRecipes.UserRole = If(String.IsNullOrEmpty(UserRole), currentUserRole, UserRole)
        addRecipes.ParentRecipesForm = Me
        addRecipes.StartPosition = FormStartPosition.CenterScreen
        addRecipes.Show()
        Me.Hide()
    End Sub

    ' ===========================================================
    ' 🧠 ENABLE CTRL + A FOR ALL TEXTBOXES
    ' ===========================================================
    Private Sub EnableCtrlAForTextBoxes(container As Control)
        For Each ctrl As Control In container.Controls
            If TypeOf ctrl Is TextBox Then
                AddHandler CType(ctrl, TextBox).KeyDown,
                    Sub(sender As Object, e As KeyEventArgs)
                        If e.Control AndAlso e.KeyCode = Keys.A Then
                            CType(sender, TextBox).SelectAll()
                            e.SuppressKeyPress = True
                        End If
                    End Sub
            ElseIf ctrl.HasChildren Then
                EnableCtrlAForTextBoxes(ctrl)
            End If
        Next
    End Sub

End Class
