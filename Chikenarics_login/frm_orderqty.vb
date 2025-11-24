Imports MySql.Data.MySqlClient

Public Class frm_orderqty

    ' Properties to pass data
    Public Property SelectedQuantity As Integer = 1
    Public Property MaxQuantity As Integer = 1
    Public Property MyProductName As String = ""
    Public Property ProductImage As Image = Nothing




    ' Form load
    Private Sub frm_orderqty_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lbl_productname.Text = MyProductName

        ' Show product image
        If ProductImage IsNot Nothing Then
            pic_productimage.Image = ProductImage
            pic_productimage.SizeMode = PictureBoxSizeMode.StretchImage
        End If

        ' Initialize quantity
        SelectedQuantity = 1
        lbl_qty.Text = SelectedQuantity.ToString()


    End Sub

    ' "+" button clicked
    ' "+" button clicked
    Private Sub pic_add_Click(sender As Object, e As EventArgs) Handles pic_add.Click
        If SelectedQuantity < MaxQuantity Then
            SelectedQuantity += 1
            lbl_qty.Text = SelectedQuantity.ToString()
        End If
    End Sub


    ' "-" button clicked
    Private Sub pic_minus_Click(sender As Object, e As EventArgs) Handles pic_minus.Click
        If SelectedQuantity > 1 Then
            SelectedQuantity -= 1
            lbl_qty.Text = SelectedQuantity.ToString()
        End If
    End Sub

    ' Confirm button clicked
    Private Sub btn_confirm_Click(sender As Object, e As EventArgs) Handles btn_confirm.Click
        ' Return the selected quantity to the main form
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

  
    Private Sub Label1_Click(sender As Object, e As EventArgs)






    End Sub
End Class
