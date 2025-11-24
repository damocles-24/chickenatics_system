Imports MySql.Data.MySqlClient
Imports System.IO

Public Class frm_addProducts
    ' ✅ Holds the previous form reference
    Public Property PreviousForm As Form
    Public Property IsStaffUser As Boolean = False   ' Set this when opened from staff dashboard

    Private conn As New MySqlConnection("server=localhost;user id=root;password=;database=db_chickenatics;")

    ' ======================================================
    ' ✅ Check if product already exists (case-insensitive)
    ' ======================================================
    Private Function ProductExists(productName As String) As Boolean
        Try
            Using connection As New MySqlConnection(conn.ConnectionString)
                connection.Open()
                Dim query As String = "SELECT COUNT(*) FROM tbl_products WHERE LOWER(product_name) = LOWER(@name)"
                Using cmd As New MySqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@name", productName.Trim())
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking for duplicate product: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ======================================================
    ' ✅ Choose Product Image
    ' ======================================================
    Private Sub btn_chooseimage_Click(sender As Object, e As EventArgs) Handles btn_chooseimage.Click
        Try
            Dim openFileDialog As New OpenFileDialog()
            openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png, *.gif, *.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp"
            openFileDialog.Title = "Select Product Image"

            If openFileDialog.ShowDialog() = DialogResult.OK Then
                Dim sourcePath As String = openFileDialog.FileName
                Dim fileName As String = Path.GetFileName(sourcePath)
                Dim uploadFolder As String = Path.Combine(Application.StartupPath, "uploads")

                If Not Directory.Exists(uploadFolder) Then
                    Directory.CreateDirectory(uploadFolder)
                End If

                Dim destPath As String = Path.Combine(uploadFolder, fileName)
                File.Copy(sourcePath, destPath, True)

                pic_product.Image = Image.FromFile(destPath)
                pic_product.Tag = destPath ' ✅ Save image path in Tag for later use
            End If
        Catch ex As Exception
            MessageBox.Show("Error uploading image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ======================================================
    ' ✅ Back Button
    ' ======================================================
    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Try
            If PreviousForm IsNot Nothing Then
                PreviousForm.Show() ' Go back to the previous form
            Else
                ' Fallback options
                If IsStaffUser Then
                    frm_staffdashboard.Show()
                Else
                    frm_manageproducts.Show()
                End If
            End If
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show("Error returning to previous form: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ======================================================
    ' ✅ Save Product Button with Duplicate Check
    ' ======================================================
    Private Sub btn_save_Click_1(sender As Object, e As EventArgs) Handles btn_save.Click
        Try
            ' 🔍 Validation - Product Name
            If String.IsNullOrWhiteSpace(txt_product_name.Text) Then
                MessageBox.Show("Please enter a product name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txt_product_name.Focus()
                Return
            End If

            ' 🔍 Check for duplicate product (case-insensitive)
            If ProductExists(txt_product_name.Text) Then
                MessageBox.Show("A product with this name already exists in the system." & vbCrLf & vbCrLf &
                              "Please use a different product name.",
                              "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txt_product_name.Focus()
                txt_product_name.SelectAll()
                Return
            End If

            ' 🔍 Validation - Category
            If String.IsNullOrWhiteSpace(txt_category.Text) Then
                MessageBox.Show("Please enter a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txt_category.Focus()
                Return
            End If

            ' 🔍 Validation - Price
            Dim price As Decimal
            If Not Decimal.TryParse(txt_price.Text, price) OrElse price <= 0 Then
                MessageBox.Show("Please enter a valid price greater than zero.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txt_price.Focus()
                Return
            End If

            ' ✅ Get image path safely
            Dim imagePath As String = If(pic_product.Tag IsNot Nothing, pic_product.Tag.ToString(), "")

            ' ✅ Insert into database with image_path
            conn.Open()
            Dim query As String = "INSERT INTO tbl_products (product_name, category, price, image_path, current_quantity, status) VALUES (@name, @category, @price, @image_path, 0, 'Available')"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@name", txt_product_name.Text.Trim())
                cmd.Parameters.AddWithValue("@category", txt_category.Text.Trim())
                cmd.Parameters.AddWithValue("@price", price)
                cmd.Parameters.AddWithValue("@image_path", imagePath)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' ✅ Log user activity
            AddUserLog(currentUserId, currentUsername, currentUserRole, "Add Product",
                      "Added new product: {txt_product_name.Text.Trim()} - Category: {txt_category.Text.Trim()} - Price: ₱{price:N2}")

            ' ✅ Auto refresh open forms
            If Application.OpenForms().OfType(Of frm_manageproducts).Any() Then
                Application.OpenForms().OfType(Of frm_manageproducts).First().LoadProducts()
            End If

            If Application.OpenForms().OfType(Of frm_staffdashboard).Any() Then
                Application.OpenForms().OfType(Of frm_staffdashboard).First().LoadProducts()
            End If

            ' ✅ Clear fields
            txt_product_name.Clear()
            txt_category.Clear()
            txt_price.Clear()
            pic_product.Image = Nothing
            pic_product.Tag = Nothing

            ' ✅ Return to previous or default form
            If PreviousForm IsNot Nothing Then
                PreviousForm.Show()
            ElseIf IsStaffUser Then
                frm_staffdashboard.Show()
            Else
                frm_manageproducts.Show()
            End If

            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Error adding product: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub
End Class