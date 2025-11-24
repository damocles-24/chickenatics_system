Imports MySql.Data.MySqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class frm_salesreport

    Private conn As New MySqlConnection("server=localhost;user id=root;password=;database=db_chickenatics;")
    Private isInitializing As Boolean = True ' Flag to prevent early event firing

    Private Sub frm_salesreport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmb_reporttype.Items.AddRange({"Daily", "Weekly", "Monthly"})
        cmb_reporttype.SelectedIndex = 0
        dtp_from.Value = Date.Now
        dtp_to.Value = Date.Now
        SetupDataGridView()
        SetupChart()
        LoadCategories()
        LoadCashiers()

        isInitializing = False ' Now combo events can safely call LoadSalesReport
    End Sub

    Private Sub SetupDataGridView()
        dgv_salesreport.Columns.Clear()
        dgv_salesreport.Columns.Add("col_productname", "Product Name")
        dgv_salesreport.Columns.Add("col_category", "Category")
        dgv_salesreport.Columns.Add("col_price", "Price")
        dgv_salesreport.Columns.Add("col_qty", "Quantity Sold")
        dgv_salesreport.Columns.Add("col_total", "Total Sales")
        dgv_salesreport.Columns.Add("col_cashier", "Cashier")
    End Sub

    Private Sub LoadCategories()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String = "SELECT DISTINCT category FROM tbl_products ORDER BY category ASC"
            Dim cmd As New MySqlCommand(query, conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            cmb_category.Items.Clear()
            cmb_category.Items.Add("All Categories")
            While reader.Read()
                If reader("category") IsNot DBNull.Value Then
                    cmb_category.Items.Add(reader("category").ToString())
                End If
            End While
            cmb_category.SelectedIndex = 0

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading categories: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub LoadCashiers()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String = "SELECT DISTINCT CONCAT(fname, ' ', lname) AS fullname FROM tbl_users WHERE role = 'Cashier'"
            Dim cmd As New MySqlCommand(query, conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            cmb_cashier.Items.Clear()
            cmb_cashier.Items.Add("All Cashiers")
            While reader.Read()
                If reader("fullname") IsNot DBNull.Value Then
                    cmb_cashier.Items.Add(reader("fullname").ToString())
                End If
            End While
            cmb_cashier.SelectedIndex = 0

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading cashiers: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub LoadSalesReport()
        ' Ensure combo boxes are initialized
        If cmb_category.SelectedItem Is Nothing Then cmb_category.SelectedIndex = 0
        If cmb_cashier.SelectedItem Is Nothing Then cmb_cashier.SelectedIndex = 0

        Dim query As String = "SELECT " &
     "p.product_name, " &
     "p.category, " &
     "COALESCE(v.sizes, '') AS size, " &
     "IF(p.category IN ('Fruit Soda', 'Fruit Tea'), COALESCE(v.price, p.price), p.price) AS price, " &
     "SUM(oi.quantity) AS total_qty, " &
     "SUM(oi.quantity * IF(p.category IN ('Fruit Soda', 'Fruit Tea'), COALESCE(v.price, p.price), p.price)) AS total_sales, " &
     "CONCAT(COALESCE(u.fname, 'Deleted'), ' ', " &
     "IF(COALESCE(u.mname,'') = '', '', CONCAT(LEFT(u.mname,1),'. ')), " &
     "COALESCE(u.lname, 'User'), " &
     "IF(COALESCE(u.suffix,'') = '', '', CONCAT(' ', u.suffix))) AS cashier " &
     "FROM tbl_order_items oi " &
     "INNER JOIN tbl_products p ON oi.product_id = p.product_id " &
     "LEFT JOIN tbl_product_variants v ON oi.variant_id = v.variant_id " &
     "INNER JOIN tbl_orders o ON oi.order_id = o.order_id " &
     "LEFT JOIN tbl_users u ON o.user_id = u.user_id " &
     "WHERE o.status = 'Completed' " &
     "AND DATE(o.order_time) BETWEEN @from AND @to"

        If cmb_category.SelectedItem IsNot Nothing AndAlso cmb_category.SelectedItem.ToString() <> "All Categories" Then
            query &= " AND p.category = @category"
        End If

        If cmb_cashier.SelectedItem IsNot Nothing AndAlso cmb_cashier.SelectedItem.ToString() <> "All Cashiers" Then
            query &= " AND CONCAT(COALESCE(u.fname, 'Deleted'), ' ', COALESCE(u.lname, 'User')) = @cashier"
        End If

        query &= " GROUP BY p.product_id, v.variant_id, COALESCE(u.user_id, 0) ORDER BY total_qty DESC"

        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@from", dtp_from.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@to", dtp_to.Value.ToString("yyyy-MM-dd"))

            If cmb_category.SelectedItem IsNot Nothing AndAlso cmb_category.SelectedItem.ToString() <> "All Categories" Then
                cmd.Parameters.AddWithValue("@category", cmb_category.SelectedItem.ToString())
            End If

            If cmb_cashier.SelectedItem IsNot Nothing AndAlso cmb_cashier.SelectedItem.ToString() <> "All Cashiers" Then
                cmd.Parameters.AddWithValue("@cashier", cmb_cashier.SelectedItem.ToString())
            End If

            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            dgv_salesreport.Rows.Clear()
            chart_sales.Series("Quantity Sold").Points.Clear()

            Dim grossSales As Decimal = 0
            Dim totalQty As Integer = 0
            Dim chartCounter As Integer = 0

            While reader.Read()
                Dim productName As String = If(reader("product_name") Is DBNull.Value, "", reader("product_name").ToString())
                Dim category As String = If(reader("category") Is DBNull.Value, "", reader("category").ToString())
                Dim size As String = If(reader("size") Is DBNull.Value, "", reader("size").ToString())
                Dim price As Decimal = If(reader("price") Is DBNull.Value, 0D, Convert.ToDecimal(reader("price")))
                Dim qty As Integer = If(reader("total_qty") Is DBNull.Value, 0, Convert.ToInt32(reader("total_qty")))
                Dim totalSales As Decimal = If(reader("total_sales") Is DBNull.Value, 0D, Convert.ToDecimal(reader("total_sales")))
                Dim cashier As String = If(reader("cashier") Is DBNull.Value, "", reader("cashier").ToString())

                Dim displayName As String = If(String.IsNullOrWhiteSpace(size), productName, productName & " (" & size & ")")

                ' Add rows to DataGridView
                dgv_salesreport.Rows.Add(displayName, category, "₱" & Format(price, "N2"), qty, "₱" & Format(totalSales, "N2"), cashier)

       
                If chartCounter < 10 Then
                    ' Add point
                    Dim pointIndex As Integer = chart_sales.Series("Quantity Sold").Points.AddXY(displayName, qty)
                    Dim dp As DataPoint = chart_sales.Series("Quantity Sold").Points(pointIndex)

                    ' Remove label inside the bar
                    dp.Label = ""

                    ' Keep tooltip for hover
                    dp.ToolTip = displayName & ": " & qty.ToString()

                    chartCounter += 1
                End If



                grossSales += totalSales
                totalQty += qty
            End While

            reader.Close()

            Dim vatAmount As Decimal = grossSales * (12D / 112D)
            lbl_grossSales.Text = "Gross Sales: ₱" & Format(grossSales, "N2")
            lbl_totalVAT.Text = "Total VAT: ₱" & Format(vatAmount, "N2")
            lbl_totalQty.Text = "Total Qty Sold: " & totalQty.ToString()

        Catch ex As Exception
            MessageBox.Show("Error loading sales report: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub SetupChart()
        chart_sales.Series.Clear()
        chart_sales.Titles.Clear()
        chart_sales.ChartAreas.Clear()

        Dim area As New ChartArea()
        area.AxisX.Title = "Product Name"
        area.AxisY.Title = "Quantity Sold"
        area.AxisX.TitleFont = New Font("Segoe UI", 10, FontStyle.Bold)
        area.AxisY.TitleFont = New Font("Segoe UI", 10, FontStyle.Bold)

        ' Make product names fully vertical
        area.AxisX.LabelStyle.Angle = -90
        area.AxisX.Interval = 1
        chart_sales.ChartAreas.Add(area)

        Dim series As New Series("Quantity Sold")
        series.ChartType = SeriesChartType.Column ' Vertical bars
        series.IsValueShownAsLabel = False ' Remove labels inside bars
        series.Color = Color.FromArgb(52, 152, 219)
        chart_sales.Series.Add(series)

        Dim title As New Title("Top 10 Best Selling Products")
        title.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        chart_sales.Titles.Add(title)

        chart_sales.BackColor = Color.White
        area.BackColor = Color.WhiteSmoke
    End Sub





    Private Sub cmb_reporttype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_reporttype.SelectedIndexChanged
        Select Case cmb_reporttype.SelectedItem.ToString()
            Case "Daily"
                dtp_from.Value = Date.Today
                dtp_to.Value = Date.Today
            Case "Weekly"
                dtp_from.Value = Date.Today.AddDays(-6)
                dtp_to.Value = Date.Today
            Case "Monthly"
                dtp_from.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
                dtp_to.Value = Date.Today
        End Select
    End Sub

    Private Sub btn_loadreport_Click(sender As Object, e As EventArgs) Handles btn_loadreport.Click
        LoadSalesReport()
    End Sub

    Private Sub cmb_category_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_category.SelectedIndexChanged
        If Not isInitializing Then LoadSalesReport()
    End Sub

    Private Sub cmb_cashier_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_cashier.SelectedIndexChanged
        If Not isInitializing Then LoadSalesReport()
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        frm_admindashboard.Show()
        Me.Hide()
    End Sub

  
End Class
