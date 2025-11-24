<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_salesreport
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_salesreport))
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series2 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnl_header = New System.Windows.Forms.Panel()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.pic_salesreport = New System.Windows.Forms.PictureBox()
        Me.lbl_salesreport = New System.Windows.Forms.Label()
        Me.cmb_reportType = New System.Windows.Forms.ComboBox()
        Me.lbl_reportType = New System.Windows.Forms.Label()
        Me.dtp_from = New System.Windows.Forms.DateTimePicker()
        Me.lbl_from = New System.Windows.Forms.Label()
        Me.lbl_to = New System.Windows.Forms.Label()
        Me.dtp_to = New System.Windows.Forms.DateTimePicker()
        Me.btn_loadreport = New System.Windows.Forms.Button()
        Me.chart_sales = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.lbl_grossSales = New System.Windows.Forms.Label()
        Me.lbl_totalVAT = New System.Windows.Forms.Label()
        Me.lbl_totalQty = New System.Windows.Forms.Label()
        Me.dgv_salesreport = New System.Windows.Forms.DataGridView()
        Me.lbl_category = New System.Windows.Forms.Label()
        Me.cmb_category = New System.Windows.Forms.ComboBox()
        Me.lbl_cashier = New System.Windows.Forms.Label()
        Me.cmb_cashier = New System.Windows.Forms.ComboBox()
        Me.grp_summary = New System.Windows.Forms.GroupBox()
        Me.pnl_header.SuspendLayout()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_salesreport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chart_sales, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgv_salesreport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grp_summary.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnl_header
        '
        Me.pnl_header.BackColor = System.Drawing.Color.Black
        Me.pnl_header.Controls.Add(Me.btn_back)
        Me.pnl_header.Controls.Add(Me.pic_logo)
        Me.pnl_header.Controls.Add(Me.pic_salesreport)
        Me.pnl_header.Controls.Add(Me.lbl_salesreport)
        Me.pnl_header.Location = New System.Drawing.Point(-2, 0)
        Me.pnl_header.Name = "pnl_header"
        Me.pnl_header.Size = New System.Drawing.Size(1369, 123)
        Me.pnl_header.TabIndex = 1
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.White
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btn_back.ForeColor = System.Drawing.Color.Black
        Me.btn_back.Location = New System.Drawing.Point(1247, 76)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(109, 33)
        Me.btn_back.TabIndex = 31
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'pic_logo
        '
        Me.pic_logo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pic_logo.BackColor = System.Drawing.Color.Transparent
        Me.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(0, 0)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(186, 120)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 75
        Me.pic_logo.TabStop = False
        '
        'pic_salesreport
        '
        Me.pic_salesreport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_salesreport.Image = CType(resources.GetObject("pic_salesreport.Image"), System.Drawing.Image)
        Me.pic_salesreport.Location = New System.Drawing.Point(597, 41)
        Me.pic_salesreport.Name = "pic_salesreport"
        Me.pic_salesreport.Size = New System.Drawing.Size(79, 44)
        Me.pic_salesreport.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_salesreport.TabIndex = 74
        Me.pic_salesreport.TabStop = False
        '
        'lbl_salesreport
        '
        Me.lbl_salesreport.AutoSize = True
        Me.lbl_salesreport.Font = New System.Drawing.Font("Cooper Black", 18.0!)
        Me.lbl_salesreport.ForeColor = System.Drawing.Color.Goldenrod
        Me.lbl_salesreport.Location = New System.Drawing.Point(682, 58)
        Me.lbl_salesreport.Name = "lbl_salesreport"
        Me.lbl_salesreport.Size = New System.Drawing.Size(207, 27)
        Me.lbl_salesreport.TabIndex = 0
        Me.lbl_salesreport.Text = "SALES REPORT"
        '
        'cmb_reportType
        '
        Me.cmb_reportType.FormattingEnabled = True
        Me.cmb_reportType.Location = New System.Drawing.Point(106, 132)
        Me.cmb_reportType.Name = "cmb_reportType"
        Me.cmb_reportType.Size = New System.Drawing.Size(164, 21)
        Me.cmb_reportType.TabIndex = 2
        '
        'lbl_reportType
        '
        Me.lbl_reportType.AutoSize = True
        Me.lbl_reportType.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_reportType.Location = New System.Drawing.Point(16, 132)
        Me.lbl_reportType.Name = "lbl_reportType"
        Me.lbl_reportType.Size = New System.Drawing.Size(87, 19)
        Me.lbl_reportType.TabIndex = 3
        Me.lbl_reportType.Text = "Report Type:"
        '
        'dtp_from
        '
        Me.dtp_from.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.dtp_from.Location = New System.Drawing.Point(351, 130)
        Me.dtp_from.Name = "dtp_from"
        Me.dtp_from.Size = New System.Drawing.Size(200, 23)
        Me.dtp_from.TabIndex = 4
        '
        'lbl_from
        '
        Me.lbl_from.AutoSize = True
        Me.lbl_from.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_from.Location = New System.Drawing.Point(302, 132)
        Me.lbl_from.Name = "lbl_from"
        Me.lbl_from.Size = New System.Drawing.Size(44, 19)
        Me.lbl_from.TabIndex = 5
        Me.lbl_from.Text = "From:"
        '
        'lbl_to
        '
        Me.lbl_to.AutoSize = True
        Me.lbl_to.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_to.Location = New System.Drawing.Point(584, 132)
        Me.lbl_to.Name = "lbl_to"
        Me.lbl_to.Size = New System.Drawing.Size(27, 19)
        Me.lbl_to.TabIndex = 7
        Me.lbl_to.Text = "To:"
        '
        'dtp_to
        '
        Me.dtp_to.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.dtp_to.Location = New System.Drawing.Point(615, 130)
        Me.dtp_to.Name = "dtp_to"
        Me.dtp_to.Size = New System.Drawing.Size(200, 23)
        Me.dtp_to.TabIndex = 6
        '
        'btn_loadreport
        '
        Me.btn_loadreport.BackColor = System.Drawing.Color.SteelBlue
        Me.btn_loadreport.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_loadreport.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btn_loadreport.ForeColor = System.Drawing.Color.White
        Me.btn_loadreport.Location = New System.Drawing.Point(878, 143)
        Me.btn_loadreport.Name = "btn_loadreport"
        Me.btn_loadreport.Size = New System.Drawing.Size(110, 42)
        Me.btn_loadreport.TabIndex = 8
        Me.btn_loadreport.Text = "Load Report"
        Me.btn_loadreport.UseVisualStyleBackColor = False
        '
        'chart_sales
        '
        Me.chart_sales.BackColor = System.Drawing.Color.Transparent
        ChartArea2.Name = "ChartArea1"
        Me.chart_sales.ChartAreas.Add(ChartArea2)
        Legend2.Name = "Legend1"
        Me.chart_sales.Legends.Add(Legend2)
        Me.chart_sales.Location = New System.Drawing.Point(777, 207)
        Me.chart_sales.Name = "chart_sales"
        Me.chart_sales.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel
        Series2.ChartArea = "ChartArea1"
        Series2.Legend = "Legend1"
        Series2.Name = "Series1"
        Me.chart_sales.Series.Add(Series2)
        Me.chart_sales.Size = New System.Drawing.Size(590, 327)
        Me.chart_sales.TabIndex = 10
        Me.chart_sales.Text = "Chart1"
        '
        'lbl_grossSales
        '
        Me.lbl_grossSales.AutoSize = True
        Me.lbl_grossSales.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_grossSales.Location = New System.Drawing.Point(1, 16)
        Me.lbl_grossSales.Name = "lbl_grossSales"
        Me.lbl_grossSales.Size = New System.Drawing.Size(101, 20)
        Me.lbl_grossSales.TabIndex = 11
        Me.lbl_grossSales.Text = "Gross Sales: ₱"
        '
        'lbl_totalVAT
        '
        Me.lbl_totalVAT.AutoSize = True
        Me.lbl_totalVAT.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_totalVAT.Location = New System.Drawing.Point(275, 16)
        Me.lbl_totalVAT.Name = "lbl_totalVAT"
        Me.lbl_totalVAT.Size = New System.Drawing.Size(89, 20)
        Me.lbl_totalVAT.TabIndex = 12
        Me.lbl_totalVAT.Text = "Total VAT: ₱"
        '
        'lbl_totalQty
        '
        Me.lbl_totalQty.AutoSize = True
        Me.lbl_totalQty.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_totalQty.Location = New System.Drawing.Point(509, 16)
        Me.lbl_totalQty.Name = "lbl_totalQty"
        Me.lbl_totalQty.Size = New System.Drawing.Size(121, 20)
        Me.lbl_totalQty.TabIndex = 13
        Me.lbl_totalQty.Text = "Total Qty Sold: ₱"
        '
        'dgv_salesreport
        '
        Me.dgv_salesreport.AllowUserToResizeColumns = False
        Me.dgv_salesreport.AllowUserToResizeRows = False
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(187, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.dgv_salesreport.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgv_salesreport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_salesreport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(187, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgv_salesreport.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgv_salesreport.GridColor = System.Drawing.SystemColors.ControlLight
        Me.dgv_salesreport.Location = New System.Drawing.Point(-2, 207)
        Me.dgv_salesreport.MultiSelect = False
        Me.dgv_salesreport.Name = "dgv_salesreport"
        Me.dgv_salesreport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_salesreport.Size = New System.Drawing.Size(773, 327)
        Me.dgv_salesreport.TabIndex = 18
        '
        'lbl_category
        '
        Me.lbl_category.AutoSize = True
        Me.lbl_category.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_category.Location = New System.Drawing.Point(16, 178)
        Me.lbl_category.Name = "lbl_category"
        Me.lbl_category.Size = New System.Drawing.Size(69, 19)
        Me.lbl_category.TabIndex = 20
        Me.lbl_category.Text = "Category:"
        '
        'cmb_category
        '
        Me.cmb_category.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb_category.FormattingEnabled = True
        Me.cmb_category.Location = New System.Drawing.Point(106, 178)
        Me.cmb_category.Name = "cmb_category"
        Me.cmb_category.Size = New System.Drawing.Size(164, 23)
        Me.cmb_category.TabIndex = 19
        '
        'lbl_cashier
        '
        Me.lbl_cashier.AutoSize = True
        Me.lbl_cashier.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_cashier.Location = New System.Drawing.Point(289, 179)
        Me.lbl_cashier.Name = "lbl_cashier"
        Me.lbl_cashier.Size = New System.Drawing.Size(59, 19)
        Me.lbl_cashier.TabIndex = 22
        Me.lbl_cashier.Text = "Cashier:"
        '
        'cmb_cashier
        '
        Me.cmb_cashier.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb_cashier.FormattingEnabled = True
        Me.cmb_cashier.Location = New System.Drawing.Point(351, 178)
        Me.cmb_cashier.Name = "cmb_cashier"
        Me.cmb_cashier.Size = New System.Drawing.Size(200, 23)
        Me.cmb_cashier.TabIndex = 21
        '
        'grp_summary
        '
        Me.grp_summary.Controls.Add(Me.lbl_totalVAT)
        Me.grp_summary.Controls.Add(Me.lbl_grossSales)
        Me.grp_summary.Controls.Add(Me.lbl_totalQty)
        Me.grp_summary.Location = New System.Drawing.Point(-2, 540)
        Me.grp_summary.Name = "grp_summary"
        Me.grp_summary.Size = New System.Drawing.Size(773, 100)
        Me.grp_summary.TabIndex = 23
        Me.grp_summary.TabStop = False
        '
        'frm_salesreport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.grp_summary)
        Me.Controls.Add(Me.lbl_cashier)
        Me.Controls.Add(Me.cmb_cashier)
        Me.Controls.Add(Me.lbl_category)
        Me.Controls.Add(Me.cmb_category)
        Me.Controls.Add(Me.dgv_salesreport)
        Me.Controls.Add(Me.chart_sales)
        Me.Controls.Add(Me.btn_loadreport)
        Me.Controls.Add(Me.lbl_to)
        Me.Controls.Add(Me.dtp_to)
        Me.Controls.Add(Me.lbl_from)
        Me.Controls.Add(Me.dtp_from)
        Me.Controls.Add(Me.lbl_reportType)
        Me.Controls.Add(Me.cmb_reportType)
        Me.Controls.Add(Me.pnl_header)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_salesreport"
        Me.pnl_header.ResumeLayout(False)
        Me.pnl_header.PerformLayout()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_salesreport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chart_sales, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgv_salesreport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grp_summary.ResumeLayout(False)
        Me.grp_summary.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnl_header As System.Windows.Forms.Panel
    Friend WithEvents cmb_reportType As System.Windows.Forms.ComboBox
    Friend WithEvents lbl_reportType As System.Windows.Forms.Label
    Friend WithEvents dtp_from As System.Windows.Forms.DateTimePicker
    Friend WithEvents lbl_from As System.Windows.Forms.Label
    Friend WithEvents lbl_to As System.Windows.Forms.Label
    Friend WithEvents dtp_to As System.Windows.Forms.DateTimePicker
    Friend WithEvents btn_loadreport As System.Windows.Forms.Button
    Friend WithEvents chart_sales As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents lbl_grossSales As System.Windows.Forms.Label
    Friend WithEvents lbl_totalVAT As System.Windows.Forms.Label
    Friend WithEvents lbl_totalQty As System.Windows.Forms.Label
    Friend WithEvents dgv_salesreport As System.Windows.Forms.DataGridView
    Friend WithEvents lbl_salesreport As System.Windows.Forms.Label
    Friend WithEvents pic_salesreport As System.Windows.Forms.PictureBox
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents lbl_category As System.Windows.Forms.Label
    Friend WithEvents cmb_category As System.Windows.Forms.ComboBox
    Friend WithEvents lbl_cashier As System.Windows.Forms.Label
    Friend WithEvents cmb_cashier As System.Windows.Forms.ComboBox
    Friend WithEvents grp_summary As System.Windows.Forms.GroupBox
    Friend WithEvents btn_back As System.Windows.Forms.Button
End Class
