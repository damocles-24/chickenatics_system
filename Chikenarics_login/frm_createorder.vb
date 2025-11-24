Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Drawing

Public Class frm_createorder


    Private connString As String = "server=localhost;userid=root;password=;database=db_chickenatics"
    Private conn As New MySqlConnection(connString)

    Private dbProducts As New List(Of Product)
    Private orderType As String = ""
    Private WithEvents refreshTimer As New Timer()

    Private Sub frm_createorder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Setup auto-refresh timer (every 2 seconds)
        refreshTimer.Interval = 2000
        refreshTimer.Start()

        SetupTransactionGrid()
        LoadCategories()
        LoadProducts()
        LoadWaitingOrders()
        LoadServedOrders()
        txt_change.Text = "₱0.00"

    End Sub

    Private Sub frm_createorder_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.ActiveControl = btn_placeorder
    End Sub

    Private Function GenerateUniqueQueueNumber() As Integer
        Dim rand As New Random()
        Dim queueNumber As Integer = 0
        Dim isUnique As Boolean = False

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            Do While Not isUnique
                queueNumber = rand.Next(1000, 10000)

                ' ✅ Check uniqueness for TODAY only
                Using cmd As New MySqlCommand(
                    "SELECT COUNT(*) FROM tbl_orders " & _
                    "WHERE queue_number = @queue AND DATE(order_time) = CURDATE()", conn)
                    cmd.Parameters.AddWithValue("@queue", queueNumber)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    If count = 0 Then
                        isUnique = True
                    End If
                End Using
            Loop

        Catch ex As Exception
            MessageBox.Show("Error generating queue number: " & ex.Message)
        End Try

        Return queueNumber
    End Function

    Private Sub Product_Click(sender As Object, e As EventArgs)
        Dim pic As PictureBox = TryCast(sender, PictureBox)
        If pic Is Nothing OrElse pic.Tag Is Nothing Then Exit Sub

        Dim displayID As Integer = Convert.ToInt32(pic.Tag)

        ' Find product instance from list
        Dim prodItem As Product = Nothing
        For Each p As Product In dbProducts
            If p.ID = displayID Then
                prodItem = p
                Exit For
            End If
        Next

        If prodItem Is Nothing Then Exit Sub

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            ' ✅ FIXED: Check variant stock if product has variants, otherwise check product stock
            Dim currentQty As Decimal = 0
            If prodItem.VariantID <> 0 Then
                ' Has variant - check variant stock
                Using cmd As New MySqlCommand("SELECT current_quantity FROM tbl_product_variants WHERE variant_id=@vid", conn)
                    cmd.Parameters.AddWithValue("@vid", prodItem.VariantID)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        currentQty = Convert.ToDecimal(result)
                    End If
                End Using
            Else
                ' No variant - check product stock
                Using cmd As New MySqlCommand("SELECT current_quantity FROM tbl_products WHERE product_id=@pid", conn)
                    cmd.Parameters.AddWithValue("@pid", prodItem.ProductID)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        currentQty = Convert.ToDecimal(result)
                    End If
                End Using
            End If

            ' Already in cart - count by variant_id if exists, otherwise by product_id
            Dim alreadyInCart As Integer = 0
            For Each row As DataGridViewRow In dgv_transaction.Rows
                If Not row.IsNewRow AndAlso row.Cells("product_id").Value IsNot Nothing Then
                    If prodItem.VariantID <> 0 Then
                        ' Check by variant_id for sized products
                        If row.Cells("variant_id").Value IsNot Nothing AndAlso _
                           Convert.ToInt32(row.Cells("variant_id").Value) = prodItem.VariantID Then
                            alreadyInCart += If(row.Cells("quantity").Value IsNot Nothing,
                                              Convert.ToInt32(row.Cells("quantity").Value), 0)
                        End If
                    Else
                        ' Check by product_id for non-sized products
                        If Convert.ToInt32(row.Cells("product_id").Value) = prodItem.ProductID Then
                            alreadyInCart += If(row.Cells("quantity").Value IsNot Nothing,
                                              Convert.ToInt32(row.Cells("quantity").Value), 0)
                        End If
                    End If
                End If
            Next

            ' Max available
            Dim maxAvailable As Integer = Math.Floor(currentQty - alreadyInCart)
            If maxAvailable <= 0 Then
                MessageBox.Show("Cannot add more. Stock limit reached.", "Stock Limit",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
                UpdateProductColorsForItem(pic, prodItem, True, False)
                Return
            End If

            ' Open quantity popup
            Using frm As New frm_orderqty()
                frm.MyProductName = prodItem.ProductName
                frm.MaxQuantity = maxAvailable
                frm.ProductImage = pic.Image

                If frm.ShowDialog() = DialogResult.OK Then
                    Dim quantityToAdd As Integer = frm.SelectedQuantity
                    AddToTransaction(prodItem, quantityToAdd)

                    ' Update colors
                    Dim remainingQty As Integer = Math.Floor(currentQty - alreadyInCart - quantityToAdd)
                    UpdateProductColorsForItem(pic, prodItem, remainingQty <= 0,
                                             remainingQty > 0 AndAlso remainingQty < 3)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error checking stock: " & ex.Message, "Error",
                           MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub






    ' =========================================
    ' Transaction grid setup
    ' =========================================
    Private Sub SetupTransactionGrid()
        dgv_transaction.Columns.Clear()

        dgv_transaction.Columns.Add("product_id", "Product ID")
        dgv_transaction.Columns("product_id").Visible = False

        dgv_transaction.Columns.Add("variant_id", "Variant ID")
        dgv_transaction.Columns("variant_id").Visible = False




        dgv_transaction.Columns.Add("product_name", "Product Name")
        dgv_transaction.Columns.Add("price", "Price")
        dgv_transaction.Columns.Add("quantity", "Qty")
        dgv_transaction.Columns.Add("subtotal", "Subtotal")

        dgv_transaction.Columns("price").DefaultCellStyle.Format = "₱#,##0.00"
        dgv_transaction.Columns("subtotal").DefaultCellStyle.Format = "₱#,##0.00"
        dgv_transaction.Columns("price").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv_transaction.Columns("subtotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv_transaction.Columns("quantity").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        If Not dgv_transaction.Columns.Contains("btnVoid") Then
            Dim btnVoid As New DataGridViewButtonColumn() With {
                .HeaderText = "Action",
                .Name = "btnVoid",
                .Text = "Void",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat
            }
            btnVoid.DefaultCellStyle.BackColor = Color.FromArgb(220, 53, 69)
            btnVoid.DefaultCellStyle.ForeColor = Color.White
            dgv_transaction.Columns.Add(btnVoid)
        End If

        dgv_transaction.RowHeadersVisible = False
        dgv_transaction.AllowUserToAddRows = False
        dgv_transaction.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv_transaction.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub dgv_transaction_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_transaction.CellContentClick
        If e.RowIndex < 0 Then Return
        If dgv_transaction.Columns(e.ColumnIndex).Name = "btnVoid" Then
            dgv_transaction.Rows.RemoveAt(e.RowIndex)
            CalculateTotal()
        End If
    End Sub


    Private Sub LoadCategories()
        flp_categories.Controls.Clear()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Using cmd As New MySqlCommand("SELECT DISTINCT category FROM db_chickenatics.tbl_products ORDER BY category", conn)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    AddCategoryButton("All", "ALL", Color.Gold, AddressOf ShowAllProducts)
                    While rdr.Read()
                        Dim cat As String = If(IsDBNull(rdr("category")), "", rdr("category").ToString())
                        AddCategoryButton(cat, cat, Color.Gold, AddressOf FilterByCategory)
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading categories: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub AddCategoryButton(text As String, tag As String, backColor As Color, handler As EventHandler)
        Dim btn As New Button() With {
            .Text = text,
            .Tag = tag,
            .Width = 95,
            .Height = 45,
            .BackColor = backColor,
            .ForeColor = Color.Black,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .Margin = New Padding(5)
        }
        AddHandler btn.Click, handler
        flp_categories.Controls.Add(btn)
    End Sub

    Private Sub ShowAllProducts(sender As Object, e As EventArgs)
        LoadProducts()
    End Sub

    Private Sub FilterByCategory(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        LoadProducts(btn.Tag.ToString())
    End Sub


    Private Sub LoadProducts(Optional categoryFilter As String = "")
        flp_neworder.Controls.Clear()
        dbProducts.Clear()

        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String = "SELECT p.product_id, p.product_name, p.current_quantity, v.variant_id, v.sizes AS variant_name, " &
                                  "COALESCE(v.price, p.price) AS final_price, p.category, p.image_path, " &
                                  "COALESCE(v.multiplier, 1) AS multiplier, COALESCE(v.current_quantity, p.current_quantity) AS display_quantity " &
                                  "FROM db_chickenatics.tbl_products AS p " &
                                  "LEFT JOIN db_chickenatics.tbl_product_variants AS v ON p.product_id = v.product_id"

            If categoryFilter <> "" AndAlso categoryFilter <> "ALL" Then
                query &= " WHERE p.category = @cat"
            End If

            Using cmd As New MySqlCommand(query, conn)
                If categoryFilter <> "" AndAlso categoryFilter <> "ALL" Then
                    cmd.Parameters.AddWithValue("@cat", categoryFilter)
                End If

                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim p As New Product With {
                            .ProductID = If(IsDBNull(rdr("product_id")), 0, CInt(rdr("product_id"))),
                            .VariantID = If(IsDBNull(rdr("variant_id")), 0, CInt(rdr("variant_id"))),
                            .VariantName = If(IsDBNull(rdr("variant_name")), "", rdr("variant_name").ToString()),
                            .ProductName = If(IsDBNull(rdr("product_name")), "", rdr("product_name").ToString()),
                            .Price = If(IsDBNull(rdr("final_price")), 0D, CDec(rdr("final_price"))),
                            .Category = If(IsDBNull(rdr("category")), "", rdr("category").ToString()),
                            .ImagePath = If(IsDBNull(rdr("image_path")), "", rdr("image_path").ToString()),
                            .Multiplier = If(IsDBNull(rdr("multiplier")), 1D, CDec(rdr("multiplier"))),
                            .CurrentQuantity = If(IsDBNull(rdr("display_quantity")), 0D, CDec(rdr("display_quantity")))
                        }

                        p.ID = If(p.VariantID <> 0, p.VariantID, -p.ProductID)
                        If p.VariantName <> "" Then p.ProductName &= " (" & p.VariantName & ")"

                        dbProducts.Add(p)

                        Dim img As Image = LoadProductImage(p.ImagePath, 110, 100)

                        Dim isOutOfStock As Boolean = (p.CurrentQuantity <= 0)
                        Dim isLowStock As Boolean = (p.CurrentQuantity > 0 AndAlso p.CurrentQuantity < 5)

                        Dim lblNameColor As Color = If(isOutOfStock, Color.Red, Color.Black)
                        Dim lblPriceColor As Color = If(isOutOfStock, Color.Red, Color.ForestGreen)
                        Dim picBackColor As Color = If(isLowStock, Color.LightYellow, Color.White)

                        If isOutOfStock Then
                            img = MakeDarkGray(img)
                        End If

                        Dim panel As New Panel() With {
                            .Width = 120,
                            .Height = 178,
                            .BackColor = Color.White,
                            .Margin = New Padding(6),
                            .BorderStyle = BorderStyle.FixedSingle
                        }

                        Dim pic As New PictureBox() With {
                            .Width = 110,
                            .Height = 100,
                            .Top = 5,
                            .Left = 5,
                            .SizeMode = PictureBoxSizeMode.Zoom,
                            .BorderStyle = BorderStyle.FixedSingle,
                            .Cursor = If(isOutOfStock, Cursors.No, Cursors.Hand),
                            .Tag = p.ID,
                            .Image = img,
                            .BackColor = picBackColor
                        }

                        Dim lblName As New Label() With {
                            .Text = p.ProductName,
                            .Top = pic.Bottom + 3,
                            .Left = 5,
                            .Width = 110,
                            .TextAlign = ContentAlignment.MiddleCenter,
                            .Font = New Font("Segoe UI", 8.5, FontStyle.Bold),
                            .ForeColor = lblNameColor,
                            .AutoSize = False
                        }
                        lblName.Height = TextRenderer.MeasureText(p.ProductName, lblName.Font, New Size(lblName.Width, Integer.MaxValue), TextFormatFlags.WordBreak).Height
                        lblName.TextAlign = ContentAlignment.TopCenter

                        Dim lblPrice As New Label() With {
                            .Text = "₱" & p.Price.ToString("0.00"),
                            .Top = lblName.Bottom,
                            .Left = 5,
                            .Width = 110,
                            .Height = 20,
                            .TextAlign = ContentAlignment.MiddleCenter,
                            .ForeColor = lblPriceColor,
                            .Font = New Font("Segoe UI", 8, FontStyle.Regular)
                        }

                        ' Add quantity label below price
                        Dim lblQty As New Label() With {
                            .Text = "Qty: " & Math.Floor(p.CurrentQuantity).ToString(),
                            .Top = lblPrice.Bottom,
                            .Left = 5,
                            .Width = 110,
                            .Height = 18,
                            .TextAlign = ContentAlignment.MiddleCenter,
                            .ForeColor = If(isOutOfStock, Color.Red, If(isLowStock, Color.Orange, Color.Gray)),
                            .Font = New Font("Segoe UI", 7.5, FontStyle.Regular)
                        }

                        ' Only add click handler if not out of stock
                        If Not isOutOfStock Then
                            AddHandler pic.Click, AddressOf Product_Click
                        End If

                        panel.Controls.Add(pic)
                        panel.Controls.Add(lblName)
                        panel.Controls.Add(lblPrice)
                        panel.Controls.Add(lblQty)
                        flp_neworder.Controls.Add(panel)
                    End While
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub



    Private Function MakeDarkGray(ByVal original As Image) As Image
        Dim bmp As New Bitmap(original.Width, original.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            Dim cm As New Imaging.ColorMatrix(New Single()() {
                New Single() {0.3, 0.3, 0.3, 0, 0},
                New Single() {0.59, 0.59, 0.59, 0, 0},
                New Single() {0.11, 0.11, 0.11, 0, 0},
                New Single() {0, 0, 0, 1, 0},
                New Single() {0, 0, 0, 0, 1}
            })
            Using ia As New Imaging.ImageAttributes()
                ia.SetColorMatrix(cm)
                g.DrawImage(original, New Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, original.Width, original.Height, GraphicsUnit.Pixel, ia)
            End Using
        End Using
        Return bmp
    End Function


    Private Function LoadProductImage(imageFile As String, width As Integer, height As Integer) As Image
        Try
            Dim uploadedFolder As String = Path.Combine(Application.StartupPath, "uploads")
            Dim fullImagePath As String = If(String.IsNullOrEmpty(imageFile), "", Path.Combine(uploadedFolder, imageFile))

            If Not String.IsNullOrEmpty(fullImagePath) AndAlso File.Exists(fullImagePath) Then
                Using tmp As Image = Image.FromFile(fullImagePath)
                    Return New Bitmap(tmp)
                End Using
            End If
        Catch
        End Try

        Return CreatePlaceholderBitmap(width, height)
    End Function

    Private Function CreatePlaceholderBitmap(width As Integer, height As Integer) As Bitmap
        Dim bmp As New Bitmap(width, height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.Clear(Color.LightGray)
            Using f As New Font("Arial", 8, FontStyle.Italic)
                Dim text As String = "No Image"
                Dim sz As SizeF = g.MeasureString(text, f)
                g.DrawString(text, f, Brushes.Black, (width - sz.Width) / 2, (height - sz.Height) / 2)
            End Using
        End Using
        Return bmp
    End Function


    Private Sub LoadWaitingOrders()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String =
                "SELECT order_id, queue_number, order_type, IFNULL(total_amount,0) AS total_amount, status, order_time " &
                "FROM tbl_orders WHERE status = 'Waiting' ORDER BY queue_number ASC"

            Dim dt As New DataTable()
            Using cmd As New MySqlCommand(query, conn)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    dt.Load(rdr)
                End Using
            End Using

            dgv_waitingorders.Columns.Clear()
            dgv_waitingorders.DataSource = dt

            If dgv_waitingorders.Columns.Contains("order_id") Then dgv_waitingorders.Columns("order_id").Visible = False
            If dgv_waitingorders.Columns.Contains("queue_number") Then dgv_waitingorders.Columns("queue_number").HeaderText = "Queue No."
            If dgv_waitingorders.Columns.Contains("order_type") Then dgv_waitingorders.Columns("order_type").HeaderText = "Order Type"
            If dgv_waitingorders.Columns.Contains("total_amount") Then
                dgv_waitingorders.Columns("total_amount").HeaderText = "Total"
                dgv_waitingorders.Columns("total_amount").DefaultCellStyle.Format = "₱#,##0.00"
                dgv_waitingorders.Columns("total_amount").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
            If dgv_waitingorders.Columns.Contains("status") Then dgv_waitingorders.Columns("status").HeaderText = "Status"
            If dgv_waitingorders.Columns.Contains("order_time") Then
                dgv_waitingorders.Columns("order_time").HeaderText = "Ordered At"
                dgv_waitingorders.Columns("order_time").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
            End If

            AddButtonColumn(dgv_waitingorders, "Complete", "Complete", Color.FromArgb(40, 167, 69))

        Catch ex As Exception
            MessageBox.Show("Error loading waiting orders: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub AddButtonColumn(dgv As DataGridView, name As String, text As String, backColor As Color)
        If dgv.Columns(name) Is Nothing Then
            Dim btn As New DataGridViewButtonColumn() With {
                .HeaderText = text,
                .Name = name,
                .Text = text,
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat
            }
            btn.DefaultCellStyle.BackColor = backColor
            btn.DefaultCellStyle.ForeColor = Color.White
            btn.DefaultCellStyle.SelectionBackColor = backColor
            btn.DefaultCellStyle.SelectionForeColor = Color.White
            btn.DefaultCellStyle.Font = New Font("Segoe UI", 8, FontStyle.Bold)
            dgv.Columns.Add(btn)
        End If
    End Sub


    Private Sub LoadServedOrders()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String = "SELECT o.order_id, q.queue_id, o.queue_number AS order_queue_number, o.order_type, " & _
                        "IFNULL(o.total_amount,0) AS total_amount, o.status, o.finish_time " & _
                        "FROM tbl_orders o " & _
                        "INNER JOIN tbl_queue q ON o.order_id = q.order_id " & _
                        "WHERE o.status = 'Completed' " & _
                        "ORDER BY o.finish_time DESC"



            Dim dt As New DataTable()
            Using cmd As New MySqlCommand(query, conn)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    dt.Load(rdr)
                End Using
            End Using

            ' Clear existing data source but keep columns to avoid duplicate buttons
            dgv_completedorders.DataSource = Nothing
            dgv_completedorders.Columns.Clear()
            dgv_completedorders.DataSource = dt

            ' Hide internal IDs
            If dgv_completedorders.Columns.Contains("order_id") Then dgv_completedorders.Columns("order_id").Visible = False
            If dgv_completedorders.Columns.Contains("queue_id") Then dgv_completedorders.Columns("queue_id").Visible = False

            ' Rename headers & format
            If dgv_completedorders.Columns.Contains("order_queue_number") Then
                dgv_completedorders.Columns("order_queue_number").HeaderText = "Queue No."
            End If
            If dgv_completedorders.Columns.Contains("order_type") Then dgv_completedorders.Columns("order_type").HeaderText = "Order Type"
            If dgv_completedorders.Columns.Contains("total_amount") Then
                dgv_completedorders.Columns("total_amount").HeaderText = "Total"
                dgv_completedorders.Columns("total_amount").DefaultCellStyle.Format = "₱#,##0.00"
                dgv_completedorders.Columns("total_amount").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
            If dgv_completedorders.Columns.Contains("status") Then dgv_completedorders.Columns("status").HeaderText = "Status"
            If dgv_completedorders.Columns.Contains("finish_time") Then
                dgv_completedorders.Columns("finish_time").HeaderText = "Completed At"
                dgv_completedorders.Columns("finish_time").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
            End If

            ' Add Served button safely
            AddButtonColumn(dgv_completedorders, "Served", "Served", Color.FromArgb(40, 167, 69))

        Catch ex As Exception
            MessageBox.Show("Error loading served orders: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub


    Private Sub dgv_waitingorders_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_waitingorders.CellContentClick
        If e.RowIndex < 0 Then Return
        Dim orderId As Integer = CInt(dgv_waitingorders.Rows(e.RowIndex).Cells("order_id").Value)
        Dim columnName As String = dgv_waitingorders.Columns(e.ColumnIndex).HeaderText

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
            Select Case columnName
                Case "Complete"
                    ApproveOrder(orderId)
                    AddUserLog(mod_session.currentUserId, mod_session.currentUsername, mod_session.currentUserRole, orderId)
            End Select
        Catch ex As Exception
            MessageBox.Show("Error updating order: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub rbtn_dinein_CheckedChanged(sender As Object, e As EventArgs) Handles rbtn_dinein.CheckedChanged
        If rbtn_dinein.Checked Then
            orderType = "Dine In"
        End If
    End Sub

    Private Sub rbtn_takeout_CheckedChanged(sender As Object, e As EventArgs) Handles rbtn_takeout.CheckedChanged
        If rbtn_takeout.Checked Then
            orderType = "Take Out"
        End If
    End Sub


    Private Sub ApproveOrder(orderId As Integer)
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            Using cmd As New MySqlCommand("UPDATE tbl_orders SET status='Completed', finish_time=NOW() WHERE order_id=@id", conn)
                cmd.Parameters.AddWithValue("@id", orderId)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New MySqlCommand("UPDATE tbl_queue SET status='Completed' WHERE order_id=@oid", conn)
                cmd.Parameters.AddWithValue("@oid", orderId)
                cmd.ExecuteNonQuery()
            End Using

            ' Refresh grids
            LoadWaitingOrders()
            LoadServedOrders()

            ' Refresh queue display
            Dim queueForm = Application.OpenForms.OfType(Of frm_queuenumberingdisplay)().FirstOrDefault()
            If queueForm IsNot Nothing Then
                queueForm.LoadQueues()
                queueForm.BringToFront()
                queueForm.Refresh()
            End If

        Catch ex As Exception
            MessageBox.Show("Error approving order: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub UpdateAllProductColors()
        For Each ctrl As Control In flp_neworder.Controls
            If TypeOf ctrl Is Panel Then
                Dim pnl As Panel = CType(ctrl, Panel)
                Dim pic As PictureBox = pnl.Controls.OfType(Of PictureBox)().FirstOrDefault()
                If pic IsNot Nothing Then
                    Dim id As Integer = CInt(pic.Tag)
                    Dim prod As Product = dbProducts.FirstOrDefault(Function(x) x.ID = id)
                    If prod IsNot Nothing Then
                        ' Get current qty
                        Dim currentQty As Decimal = 0
                        Try
                            If conn.State = ConnectionState.Closed Then conn.Open()
                            Using cmd As New MySqlCommand("SELECT current_quantity FROM db_chickenatics.tbl_products WHERE product_id = @pid", conn)
                                cmd.Parameters.AddWithValue("@pid", prod.ProductID)
                                Dim result = cmd.ExecuteScalar()
                                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                                    currentQty = Convert.ToDecimal(result)
                                End If
                            End Using
                        Catch ex As Exception
                        Finally
                            If conn.State = ConnectionState.Open Then conn.Close()
                        End Try

                        Dim isOutOfStock As Boolean = (currentQty <= 0)
                        Dim isLowStock As Boolean = (currentQty > 0 AndAlso currentQty <= 2)
                        UpdateProductColorsForItem(pic, prod, isOutOfStock, isLowStock)
                    End If
                End If
            End If
        Next
    End Sub

    ' Update specific products that were just ordered
    Private Sub UpdateSpecificProductColors(orderedProductIds As List(Of Integer))
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            For Each ctrl As Control In flp_neworder.Controls
                If TypeOf ctrl Is Panel Then
                    Dim pnl As Panel = CType(ctrl, Panel)
                    Dim pic As PictureBox = pnl.Controls.OfType(Of PictureBox)().FirstOrDefault()
                    If pic IsNot Nothing Then
                        Dim id As Integer = CInt(pic.Tag)
                        Dim prod As Product = dbProducts.FirstOrDefault(Function(x) x.ID = id)

                        ' Only update if this product was in the order
                        If prod IsNot Nothing AndAlso orderedProductIds.Contains(prod.ProductID) Then
                            ' Get current qty
                            Dim currentQty As Decimal = 0
                            Using cmd As New MySqlCommand("SELECT current_quantity FROM db_chickenatics.tbl_products WHERE product_id = @pid", conn)
                                cmd.Parameters.AddWithValue("@pid", prod.ProductID)
                                Dim result = cmd.ExecuteScalar()
                                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                                    currentQty = Convert.ToDecimal(result)
                                End If
                            End Using

                            Dim isOutOfStock As Boolean = (currentQty <= 0)
                            Dim isLowStock As Boolean = (currentQty > 0 AndAlso currentQty <= 2)
                            UpdateProductColorsForItem(pic, prod, isOutOfStock, isLowStock)
                        End If
                    End If
                End If
            Next
        Catch ex As Exception
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub





    Private Sub UpdateProductColorsForItem(pic As PictureBox, product As Product, isOutOfStock As Boolean, Optional isLowStock As Boolean = False)
        Dim pnl As Panel = CType(pic.Parent, Panel)
        Dim lblName As Label = pnl.Controls.OfType(Of Label)().FirstOrDefault(Function(l) l.Text = product.ProductName)
        Dim lblPrice As Label = pnl.Controls.OfType(Of Label)().Where(Function(l) l.Text.Contains("₱")).FirstOrDefault()

        ' Update label colors
        If lblName IsNot Nothing Then
            lblName.ForeColor = If(isOutOfStock, Color.Red, Color.Black)
        End If

        If lblPrice IsNot Nothing Then
            lblPrice.ForeColor = If(isOutOfStock, Color.Red, Color.ForestGreen)
        End If

        ' Update picture background color
        pic.BackColor = If(isLowStock, Color.LightYellow, If(isOutOfStock, Color.Gray, Color.White))

        ' Update image - gray if out of stock, original if not
        If isOutOfStock Then
            If pic.Image IsNot Nothing Then
                pic.Image = MakeDarkGray(pic.Image)
            End If
        Else
            ' Revert to original image
            pic.Image = LoadProductImage(product.ImagePath, pic.Width, pic.Height)
        End If
    End Sub





    Private Sub txt_cash_TextChanged(sender As Object, e As EventArgs) Handles txt_cash.TextChanged
        CalculateChange()
    End Sub

    Private Sub CalculateChange()
        Dim total As Decimal = 0D
        Dim cash As Decimal = 0D
        Dim totalText As String = txt_total.Text.Replace("₱", "").Replace(",", "").Trim()
        Dim cashText As String = txt_cash.Text.Replace("₱", "").Replace(",", "").Trim()

        If Not Decimal.TryParse(totalText, total) Then
            txt_change.Text = "₱0.00"
            Return
        End If

        If String.IsNullOrWhiteSpace(cashText) OrElse Not Decimal.TryParse(cashText, cash) Then
            txt_change.Text = "₱0.00"
            Return
        End If

        Dim change As Decimal = cash - total
        txt_change.Text = "₱" & change.ToString("0.00")
    End Sub


    Private Sub AddToTransaction(prod As Product, qty As Integer)
        If prod Is Nothing OrElse dgv_transaction Is Nothing Then Exit Sub

        ' ✅ FIXED: Check by variant_id for sized products, product_id for others
        Dim row As DataGridViewRow = Nothing
        For Each r As DataGridViewRow In dgv_transaction.Rows
            If Not r.IsNewRow AndAlso r.Cells("product_id").Value IsNot Nothing Then
                If prod.VariantID <> 0 Then
                    ' Compare by variant_id for beverages with sizes
                    If r.Cells("variant_id").Value IsNot Nothing AndAlso _
                       Convert.ToInt32(r.Cells("variant_id").Value) = prod.VariantID Then
                        row = r
                        Exit For
                    End If
                Else
                    ' Compare by product_id for regular products
                    If Convert.ToInt32(r.Cells("product_id").Value) = prod.ProductID Then
                        row = r
                        Exit For
                    End If
                End If
            End If
        Next

        If row IsNot Nothing Then
            ' Update quantity & subtotal
            Dim currentQty As Integer = If(row.Cells("quantity").Value IsNot Nothing,
                                          Convert.ToInt32(row.Cells("quantity").Value), 0)
            row.Cells("quantity").Value = currentQty + qty
            row.Cells("subtotal").Value = (currentQty + qty) * prod.Price
        Else
            ' Add new row
            Dim index As Integer = dgv_transaction.Rows.Add()
            dgv_transaction.Rows(index).Cells("product_id").Value = prod.ProductID
            dgv_transaction.Rows(index).Cells("variant_id").Value = If(prod.VariantID <> 0, prod.VariantID, DBNull.Value)
            dgv_transaction.Rows(index).Cells("product_name").Value = prod.ProductName
            dgv_transaction.Rows(index).Cells("price").Value = prod.Price
            dgv_transaction.Rows(index).Cells("quantity").Value = qty
            dgv_transaction.Rows(index).Cells("subtotal").Value = prod.Price * qty
        End If

        CalculateTotal()
    End Sub




    Private Sub CalculateTotal()
        Dim total As Decimal = 0D
        For Each row As DataGridViewRow In dgv_transaction.Rows
            total += Convert.ToDecimal(row.Cells("subtotal").Value)
        Next
        txt_total.Text = "₱" & total.ToString("#,##0.00")
    End Sub

    ' =========================================
    ' PLACE ORDER - SINGLE METHOD ONLY
    ' =========================================




    Private Sub btn_back_Click(sender As Object, e As EventArgs)
        frm_login.Show()
        Me.Close()
    End Sub



    Private Sub dgv_completedorders_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_completedorders.CellContentClick
        If e.RowIndex < 0 Then Return

        Dim orderIdCell = dgv_completedorders.Rows(e.RowIndex).Cells("order_id")
        Dim queueIdCell = dgv_completedorders.Rows(e.RowIndex).Cells("queue_id")
        Dim queueNumberCell = dgv_completedorders.Rows(e.RowIndex).Cells("order_queue_number")

        If orderIdCell Is Nothing OrElse IsDBNull(orderIdCell.Value) Then Return
        If queueIdCell Is Nothing OrElse IsDBNull(queueIdCell.Value) Then Return
        If queueNumberCell Is Nothing OrElse IsDBNull(queueNumberCell.Value) Then Return

        Dim orderId As Integer = CInt(orderIdCell.Value)
        Dim queueId As Integer = CInt(queueIdCell.Value)
        Dim queueNumber As Integer = CInt(queueNumberCell.Value)
        Dim columnName As String = dgv_completedorders.Columns(e.ColumnIndex).HeaderText

        If columnName = "Served" Then
            Try
                If conn.State = ConnectionState.Closed Then conn.Open()

                Dim actionText As String = "Order served #" & queueNumber

                ' ✅ FIRST: Check if this order has ALREADY been logged as served
                Using cmdCheck As New MySqlCommand("SELECT COUNT(*) FROM tbl_userlogs WHERE action = @action", conn)
                    cmdCheck.Parameters.AddWithValue("@action", actionText)
                    Dim logExists As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())

                    If logExists > 0 Then
                        ' Order already logged, just clean up the queue without logging again
                        Using cmdDelete As New MySqlCommand("DELETE FROM tbl_queue WHERE queue_id = @qid", conn)
                            cmdDelete.Parameters.AddWithValue("@qid", queueId)
                            cmdDelete.ExecuteNonQuery()
                        End Using

                        LoadServedOrders()
                        If Application.OpenForms.OfType(Of frm_queuenumberingdisplay)().Any() Then
                            Application.OpenForms.OfType(Of frm_queuenumberingdisplay)().First().LoadQueues()
                        End If
                        Return
                    End If
                End Using

                ' ✅ SECOND: Delete ALL queue entries for this order_id (not just this queue_id)
                Using cmd As New MySqlCommand("DELETE FROM tbl_queue WHERE order_id = @oid", conn)
                    cmd.Parameters.AddWithValue("@oid", orderId)
                    cmd.ExecuteNonQuery()
                End Using

                ' ✅ THIRD: Log the served action ONLY ONCE
                Using cmdLog As New MySqlCommand("INSERT INTO tbl_userlogs (`user`, action, `role`, log_time) VALUES (@user, @action, @role, NOW())", conn)
                    cmdLog.Parameters.AddWithValue("@user", mod_session.currentUsername)
                    cmdLog.Parameters.AddWithValue("@action", actionText)
                    cmdLog.Parameters.AddWithValue("@role", mod_session.currentUserRole)
                    cmdLog.ExecuteNonQuery()
                End Using

                ' Refresh grids
                LoadServedOrders()
                If Application.OpenForms.OfType(Of frm_queuenumberingdisplay)().Any() Then
                    Application.OpenForms.OfType(Of frm_queuenumberingdisplay)().First().LoadQueues()
                End If


            Catch ex As Exception
                MessageBox.Show("Error marking order as served: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If conn.State = ConnectionState.Open Then conn.Close()
            End Try
        End If
    End Sub




    Private Sub btn_voidall_Click(sender As Object, e As EventArgs) Handles btn_voidall.Click
        ' Confirm before clearing
        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to void all items in the transaction?",
                                                      "Confirm Void All",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Warning)

        If confirm = DialogResult.Yes Then
            dgv_transaction.Rows.Clear()
            CalculateTotal()
            MessageBox.Show("All items have been voided.", "Transaction Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub

    Private Sub btn_logout_Click(sender As Object, e As EventArgs) Handles btn_logout.Click
        frm_login.txt_username.Clear()
        frm_login.txt_password.Clear()
        frm_login.Show()
        Me.Hide()
    End Sub

    Private Sub btn_placeorder_Click(sender As Object, e As EventArgs) Handles btn_placeorder.Click
        ' 1️⃣ Check if there are items
        If dgv_transaction.Rows.Count = 0 Then
            MessageBox.Show("No items in the order.", "Empty Order", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2️⃣ Check order type
        If Not rbtn_dinein.Checked AndAlso Not rbtn_takeout.Checked Then
            MessageBox.Show("Please select an order type.", "Order Type Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 3️⃣ Validate cash
        Dim cashReceivedValue As Decimal
        If Not Decimal.TryParse(txt_cash.Text.Replace("₱", "").Replace(",", ""), cashReceivedValue) Then
            MessageBox.Show("Invalid cash amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 4️⃣ Calculate total
        Dim totalAmountValue As Decimal = 0
        For Each row As DataGridViewRow In dgv_transaction.Rows
            If Not row.IsNewRow Then
                totalAmountValue += Convert.ToDecimal(row.Cells("subtotal").Value)
            End If
        Next

        ' 5️⃣ Check if cash is enough
        If cashReceivedValue < totalAmountValue Then
            MessageBox.Show("Insufficient cash.", "Insufficient Cash", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 6️⃣ Prepare order items WITH variant_id
        Dim orderItems As New List(Of OrderItem)
        For Each row As DataGridViewRow In dgv_transaction.Rows
            If Not row.IsNewRow Then
                Dim item As New OrderItem With {
                    .ProductID = Convert.ToInt32(row.Cells("product_id").Value),
                    .VariantID = If(row.Cells("variant_id").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("variant_id").Value),
                                   Convert.ToInt32(row.Cells("variant_id").Value), 0),
                    .Quantity = Convert.ToInt32(row.Cells("quantity").Value),
                    .Price = Convert.ToDecimal(row.Cells("price").Value),
                    .Subtotal = Convert.ToDecimal(row.Cells("subtotal").Value)
                }
                orderItems.Add(item)
            End If
        Next

        Dim currentOrderType As String = If(rbtn_dinein.Checked, "Dine In", "Take Out")
        Dim userId As Integer = mod_session.currentUserId
        Dim orderId As Integer
        Dim queueNumber As Integer = 1

        ' 7️⃣ Database transaction
        Using conn As New MySqlConnection("server=localhost;userid=root;password=;database=db_chickenatics")
            conn.Open()
            Dim transaction = conn.BeginTransaction()
            Try
                ' Generate queue number
                ' Get the highest queue number for TODAY only
                ' Generate queue number (resets daily)
                Using cmd As New MySqlCommand(
                    "SELECT IFNULL(MAX(queue_number),0)+1 FROM tbl_orders " & _
                    "WHERE DATE(order_time) = CURDATE()", conn, transaction)
                    queueNumber = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                ' Insert order
                Dim insertOrder As String = "INSERT INTO tbl_orders (total_amount, order_type, status, user_id, order_time, queue_number) " &
                                            "VALUES (@totalAmount, @orderType, 'Waiting', @userId, NOW(), @queueNumber); SELECT LAST_INSERT_ID();"
                Using cmd As New MySqlCommand(insertOrder, conn, transaction)
                    cmd.Parameters.AddWithValue("@totalAmount", totalAmountValue)
                    cmd.Parameters.AddWithValue("@orderType", currentOrderType)
                    cmd.Parameters.AddWithValue("@userId", userId)
                    cmd.Parameters.AddWithValue("@queueNumber", queueNumber)
                    orderId = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                ' ✅ FIXED: Insert order items & update stock (handles variants correctly)
                For Each item As OrderItem In orderItems
                    ' Insert order item
                    Using cmd As New MySqlCommand("INSERT INTO tbl_order_items (order_id, product_id, quantity, price, subtotal) " &
                                                "VALUES (@orderId,@productId,@qty,@price,@subtotal)", conn, transaction)
                        cmd.Parameters.AddWithValue("@orderId", orderId)
                        cmd.Parameters.AddWithValue("@productId", item.ProductID)
                        cmd.Parameters.AddWithValue("@qty", item.Quantity)
                        cmd.Parameters.AddWithValue("@price", item.Price)
                        cmd.Parameters.AddWithValue("@subtotal", item.Subtotal)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' ✅ FIXED: Check and update stock based on whether product has variants
                    If item.VariantID <> 0 Then
                        ' Product has variants (Fruit Soda/Tea) - check variant stock
                        Using cmdCheck As New MySqlCommand("SELECT current_quantity FROM tbl_product_variants WHERE variant_id=@variantId", conn, transaction)
                            cmdCheck.Parameters.AddWithValue("@variantId", item.VariantID)
                            Dim currentStock As Decimal = Convert.ToDecimal(cmdCheck.ExecuteScalar())
                            If currentStock < item.Quantity Then
                                Throw New Exception("Insufficient stock for product ID: " & item.ProductID)
                            End If
                        End Using

                        ' Update variant stock
                        Using cmdUpdate As New MySqlCommand("UPDATE tbl_product_variants SET current_quantity = current_quantity - @qty WHERE variant_id=@variantId", conn, transaction)
                            cmdUpdate.Parameters.AddWithValue("@qty", item.Quantity)
                            cmdUpdate.Parameters.AddWithValue("@variantId", item.VariantID)
                            cmdUpdate.ExecuteNonQuery()
                        End Using

                        ' Also update main product total (sum of all variants)
                        Using cmdUpdateProduct As New MySqlCommand(
                            "UPDATE tbl_products p SET p.current_quantity = (" &
                            "  SELECT COALESCE(SUM(v.current_quantity), 0) " &
                            "  FROM tbl_product_variants v WHERE v.product_id = p.product_id" &
                            ") WHERE p.product_id = @productId", conn, transaction)
                            cmdUpdateProduct.Parameters.AddWithValue("@productId", item.ProductID)
                            cmdUpdateProduct.ExecuteNonQuery()
                        End Using
                    Else
                        ' Regular product without variants - check product stock
                        Using cmdCheck As New MySqlCommand("SELECT current_quantity FROM tbl_products WHERE product_id=@productId", conn, transaction)
                            cmdCheck.Parameters.AddWithValue("@productId", item.ProductID)
                            Dim currentStock As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())
                            If currentStock < item.Quantity Then
                                Throw New Exception("Insufficient stock for product ID: " & item.ProductID)
                            End If
                        End Using

                        ' Update product stock
                        Using cmdUpdate As New MySqlCommand("UPDATE tbl_products SET current_quantity = current_quantity - @qty WHERE product_id=@productId", conn, transaction)
                            cmdUpdate.Parameters.AddWithValue("@qty", item.Quantity)
                            cmdUpdate.Parameters.AddWithValue("@productId", item.ProductID)
                            cmdUpdate.ExecuteNonQuery()
                        End Using
                    End If
                Next

                ' Add to queue
                Using cmd As New MySqlCommand("INSERT INTO tbl_queue (order_id, status, queue_number) VALUES (@orderId, 'Waiting', @queueNumber)", conn, transaction)
                    cmd.Parameters.AddWithValue("@orderId", orderId)
                    cmd.Parameters.AddWithValue("@queueNumber", queueNumber)
                    cmd.ExecuteNonQuery()
                End Using

                ' Log who placed the order along with queue number
                ' Log who placed the order along with queue number AND ROLE
                Using cmd As New MySqlCommand("INSERT INTO tbl_userlogs (`user`, action, `role`, log_time) VALUES (@user, @action, @role, NOW())", conn, transaction)
                    cmd.Parameters.AddWithValue("@user", mod_session.currentUsername)
                    cmd.Parameters.AddWithValue("@action", queueNumber.ToString()) ' Just the number
                    cmd.Parameters.AddWithValue("@role", mod_session.currentUserRole) ' Add the role!
                    cmd.ExecuteNonQuery()
                End Using




                transaction.Commit()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("Failed to place order: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try
        End Using

        ' Refresh UI
        LoadWaitingOrders()
        UpdateSpecificProductColors(orderItems.Select(Function(x) x.ProductID).ToList())

        MessageBox.Show("Order placed successfully! Queue Number: " & queueNumber, "Success",
                       MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' [Keep your existing printing code]
        Try
            Dim queueNum As String = queueNumber.ToString()
            Dim cashierName As String = mod_session.currentUsername
            Dim orderDateTime As DateTime = DateTime.Now
            Dim changeAmount As Decimal = cashReceivedValue - totalAmountValue
            Dim vatAmount As Decimal = Math.Round(totalAmountValue * 0.12D, 2)
            Dim orderType As String = If(rbtn_dinein.Checked, "Dine In", "Take Out")


            PrinterModule.PrintReceiptBluetooth(queueNum, cashierName, orderDateTime, dgv_transaction,
                                                  totalAmountValue, cashReceivedValue, changeAmount,
                                                  vatAmount, orderType, "COM13")

        Catch ex As Exception
            MessageBox.Show("Failed to print receipt: " & ex.Message, "Printing Error",
                           MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' Clear transaction
        dgv_transaction.Rows.Clear()
        txt_cash.Clear()
        txt_total.Text = "₱0.00"
        txt_change.Text = "₱0.00"
        rbtn_dinein.Checked = True
    End Sub

    Private Sub txt_cash_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_cash.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btn_placeorder.PerformClick()
        End If
    End Sub

    Private Sub refreshTimer_Tick(sender As Object, e As EventArgs) Handles refreshTimer.Tick
        ' Live refresh product quantities without reloading images
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            For Each ctrl As Control In flp_neworder.Controls
                If TypeOf ctrl Is Panel Then
                    Dim pnl As Panel = CType(ctrl, Panel)
                    Dim pic As PictureBox = pnl.Controls.OfType(Of PictureBox)().FirstOrDefault()

                    If pic IsNot Nothing AndAlso pic.Tag IsNot Nothing Then
                        Dim id As Integer = CInt(pic.Tag)
                        Dim prod As Product = dbProducts.FirstOrDefault(Function(x) x.ID = id)

                        If prod IsNot Nothing Then
                            ' Get current quantity from database
                            Dim currentQty As Decimal = 0
                            If prod.VariantID <> 0 Then
                                ' Check variant stock
                                Using cmd As New MySqlCommand("SELECT current_quantity FROM tbl_product_variants WHERE variant_id=@vid", conn)
                                    cmd.Parameters.AddWithValue("@vid", prod.VariantID)
                                    Dim result = cmd.ExecuteScalar()
                                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                                        currentQty = Convert.ToDecimal(result)
                                    End If
                                End Using
                            Else
                                ' Check product stock
                                Using cmd As New MySqlCommand("SELECT current_quantity FROM tbl_products WHERE product_id=@pid", conn)
                                    cmd.Parameters.AddWithValue("@pid", prod.ProductID)
                                    Dim result = cmd.ExecuteScalar()
                                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                                        currentQty = Convert.ToDecimal(result)
                                    End If
                                End Using
                            End If

                            ' Update product object
                            prod.CurrentQuantity = currentQty

                            ' Update labels
                            Dim lblQty As Label = pnl.Controls.OfType(Of Label)().FirstOrDefault(Function(l) l.Text.StartsWith("Qty:"))
                            Dim lblName As Label = pnl.Controls.OfType(Of Label)().FirstOrDefault(Function(l) l.Text = prod.ProductName)
                            Dim lblPrice As Label = pnl.Controls.OfType(Of Label)().Where(Function(l) l.Text.Contains("₱")).FirstOrDefault()

                            If lblQty IsNot Nothing Then
                                lblQty.Text = "Qty: " & Math.Floor(currentQty).ToString()

                                Dim isOutOfStock As Boolean = (currentQty <= 0)
                                Dim isLowStock As Boolean = (currentQty > 0 AndAlso currentQty < 5)

                                ' Update colors
                                lblQty.ForeColor = If(isOutOfStock, Color.Red, If(isLowStock, Color.Orange, Color.Gray))

                                If lblName IsNot Nothing Then
                                    lblName.ForeColor = If(isOutOfStock, Color.Red, Color.Black)
                                End If

                                If lblPrice IsNot Nothing Then
                                    lblPrice.ForeColor = If(isOutOfStock, Color.Red, Color.ForestGreen)
                                End If

                                ' Update picture box
                                pic.BackColor = If(isLowStock, Color.LightYellow, If(isOutOfStock, Color.Gray, Color.White))
                                pic.Cursor = If(isOutOfStock, Cursors.No, Cursors.Hand)

                                ' Update click handler
                                RemoveHandler pic.Click, AddressOf Product_Click
                                If Not isOutOfStock Then
                                    AddHandler pic.Click, AddressOf Product_Click
                                End If
                            End If
                        End If
                    End If
                End If
            Next

        Catch ex As Exception
            ' Silent fail - don't interrupt user experience
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        refreshTimer.Stop()
        refreshTimer.Dispose()
        MyBase.OnFormClosing(e)
    End Sub

    Private Sub pic_logo_Click(sender As Object, e As EventArgs) Handles pic_logo.Click

    End Sub
End Class

' =========================================
' Supporting classes
' =========================================
Public Class Product
    Public Property ID As Integer
    Public Property ProductID As Integer
    Public Property VariantID As Integer
    Public Property VariantName As String
    Public Property ProductName As String
    Public Property Category As String
    Public Property Price As Decimal
    Public Property Multiplier As Decimal = 1D
    Public Property ImagePath As String
    Public Property CurrentQuantity As Decimal = 0
End Class


Public Class OrderItem
    Public Property ProductID As Integer
    Public Property VariantID As Integer  ' ✅ ADDED
    Public Property Quantity As Integer
    Public Property Price As Decimal
    Public Property Subtotal As Decimal
End Class