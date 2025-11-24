<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_staffdashboard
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_staffdashboard))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.btn_logout = New System.Windows.Forms.Button()
        Me.pnl_ = New System.Windows.Forms.Panel()
        Me.pic_chickenatics = New System.Windows.Forms.PictureBox()
        Me.lbl_date = New System.Windows.Forms.Label()
        Me.lbl_time = New System.Windows.Forms.Label()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.pnl = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pic_recipe = New System.Windows.Forms.PictureBox()
        Me.lbl_manageingredients = New System.Windows.Forms.Label()
        Me.pic_ingredients = New System.Windows.Forms.PictureBox()
        Me.tmr_timeandDate = New System.Windows.Forms.Timer(Me.components)
        Me.tmr_bounce = New System.Windows.Forms.Timer(Me.components)
        Me.tt_ingredients = New System.Windows.Forms.ToolTip(Me.components)
        Me.tmr_stock = New System.Windows.Forms.Timer(Me.components)
        Me.pic_search = New System.Windows.Forms.PictureBox()
        Me.btn_stockin = New System.Windows.Forms.Button()
        Me.txt_search = New System.Windows.Forms.TextBox()
        Me.dgv_products = New System.Windows.Forms.DataGridView()
        Me.product_ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.category = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.product_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Price = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.current_quantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.status = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tmr_refresh = New System.Windows.Forms.Timer(Me.components)
        Me.pnl_.SuspendLayout()
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnl.SuspendLayout()
        CType(Me.pic_recipe, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_ingredients, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_search, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgv_products, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_logout
        '
        Me.btn_logout.BackColor = System.Drawing.Color.Maroon
        Me.btn_logout.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_logout.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_logout.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btn_logout.Location = New System.Drawing.Point(1238, 23)
        Me.btn_logout.Name = "btn_logout"
        Me.btn_logout.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.btn_logout.Size = New System.Drawing.Size(107, 41)
        Me.btn_logout.TabIndex = 1
        Me.btn_logout.Text = "LOGOUT"
        Me.btn_logout.UseVisualStyleBackColor = False
        '
        'pnl_
        '
        Me.pnl_.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.pnl_.Controls.Add(Me.pic_chickenatics)
        Me.pnl_.Controls.Add(Me.lbl_date)
        Me.pnl_.Controls.Add(Me.lbl_time)
        Me.pnl_.Controls.Add(Me.pic_logo)
        Me.pnl_.Location = New System.Drawing.Point(-2, -10)
        Me.pnl_.Name = "pnl_"
        Me.pnl_.Size = New System.Drawing.Size(1510, 153)
        Me.pnl_.TabIndex = 2
        '
        'pic_chickenatics
        '
        Me.pic_chickenatics.Image = CType(resources.GetObject("pic_chickenatics.Image"), System.Drawing.Image)
        Me.pic_chickenatics.Location = New System.Drawing.Point(375, 19)
        Me.pic_chickenatics.Name = "pic_chickenatics"
        Me.pic_chickenatics.Size = New System.Drawing.Size(576, 120)
        Me.pic_chickenatics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_chickenatics.TabIndex = 3
        Me.pic_chickenatics.TabStop = False
        '
        'lbl_date
        '
        Me.lbl_date.AutoSize = True
        Me.lbl_date.Font = New System.Drawing.Font("Segoe UI Semibold", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_date.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.lbl_date.Location = New System.Drawing.Point(1126, 96)
        Me.lbl_date.Name = "lbl_date"
        Me.lbl_date.Size = New System.Drawing.Size(53, 25)
        Me.lbl_date.TabIndex = 2
        Me.lbl_date.Text = "Date"
        '
        'lbl_time
        '
        Me.lbl_time.AutoSize = True
        Me.lbl_time.Font = New System.Drawing.Font("Segoe UI Semibold", 45.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_time.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.lbl_time.Location = New System.Drawing.Point(1010, 19)
        Me.lbl_time.Name = "lbl_time"
        Me.lbl_time.Size = New System.Drawing.Size(169, 81)
        Me.lbl_time.TabIndex = 1
        Me.lbl_time.Text = "Time"
        '
        'pic_logo
        '
        Me.pic_logo.BackColor = System.Drawing.Color.Black
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(39, 3)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(180, 142)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 0
        Me.pic_logo.TabStop = False
        '
        'pnl
        '
        Me.pnl.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.pnl.Controls.Add(Me.Label1)
        Me.pnl.Controls.Add(Me.pic_recipe)
        Me.pnl.Controls.Add(Me.lbl_manageingredients)
        Me.pnl.Controls.Add(Me.pic_ingredients)
        Me.pnl.Controls.Add(Me.btn_logout)
        Me.pnl.Location = New System.Drawing.Point(-2, 138)
        Me.pnl.Name = "pnl"
        Me.pnl.Size = New System.Drawing.Size(1389, 83)
        Me.pnl.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(723, 64)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 15)
        Me.Label1.TabIndex = 82
        Me.Label1.Text = "Recipe"
        '
        'pic_recipe
        '
        Me.pic_recipe.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_recipe.Image = CType(resources.GetObject("pic_recipe.Image"), System.Drawing.Image)
        Me.pic_recipe.Location = New System.Drawing.Point(714, 11)
        Me.pic_recipe.Name = "pic_recipe"
        Me.pic_recipe.Size = New System.Drawing.Size(79, 50)
        Me.pic_recipe.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_recipe.TabIndex = 81
        Me.pic_recipe.TabStop = False
        '
        'lbl_manageingredients
        '
        Me.lbl_manageingredients.AutoSize = True
        Me.lbl_manageingredients.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_manageingredients.ForeColor = System.Drawing.Color.White
        Me.lbl_manageingredients.Location = New System.Drawing.Point(612, 58)
        Me.lbl_manageingredients.Name = "lbl_manageingredients"
        Me.lbl_manageingredients.Size = New System.Drawing.Size(58, 15)
        Me.lbl_manageingredients.TabIndex = 68
        Me.lbl_manageingredients.Text = "Inventory"
        '
        'pic_ingredients
        '
        Me.pic_ingredients.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_ingredients.Image = CType(resources.GetObject("pic_ingredients.Image"), System.Drawing.Image)
        Me.pic_ingredients.Location = New System.Drawing.Point(601, 11)
        Me.pic_ingredients.Name = "pic_ingredients"
        Me.pic_ingredients.Size = New System.Drawing.Size(78, 44)
        Me.pic_ingredients.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_ingredients.TabIndex = 63
        Me.pic_ingredients.TabStop = False
        '
        'tmr_timeandDate
        '
        '
        'pic_search
        '
        Me.pic_search.Image = CType(resources.GetObject("pic_search.Image"), System.Drawing.Image)
        Me.pic_search.Location = New System.Drawing.Point(129, 258)
        Me.pic_search.Name = "pic_search"
        Me.pic_search.Size = New System.Drawing.Size(36, 27)
        Me.pic_search.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_search.TabIndex = 33
        Me.pic_search.TabStop = False
        '
        'btn_stockin
        '
        Me.btn_stockin.BackColor = System.Drawing.Color.ForestGreen
        Me.btn_stockin.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_stockin.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btn_stockin.ForeColor = System.Drawing.Color.White
        Me.btn_stockin.Location = New System.Drawing.Point(1129, 247)
        Me.btn_stockin.Name = "btn_stockin"
        Me.btn_stockin.Size = New System.Drawing.Size(112, 36)
        Me.btn_stockin.TabIndex = 32
        Me.btn_stockin.Text = "Add Product"
        Me.btn_stockin.UseVisualStyleBackColor = False
        '
        'txt_search
        '
        Me.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_search.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.txt_search.Location = New System.Drawing.Point(171, 258)
        Me.txt_search.Name = "txt_search"
        Me.txt_search.Size = New System.Drawing.Size(338, 27)
        Me.txt_search.TabIndex = 31
        Me.txt_search.Text = " Search:  "
        '
        'dgv_products
        '
        Me.dgv_products.AllowUserToResizeColumns = False
        Me.dgv_products.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgv_products.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgv_products.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgv_products.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgv_products.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_products.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.product_ID, Me.category, Me.product_name, Me.Price, Me.current_quantity, Me.status})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgv_products.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgv_products.Location = New System.Drawing.Point(101, 289)
        Me.dgv_products.MultiSelect = False
        Me.dgv_products.Name = "dgv_products"
        Me.dgv_products.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_products.Size = New System.Drawing.Size(1152, 497)
        Me.dgv_products.TabIndex = 30
        '
        'product_ID
        '
        Me.product_ID.HeaderText = "product_ID"
        Me.product_ID.Name = "product_ID"
        '
        'category
        '
        Me.category.HeaderText = "Category"
        Me.category.Name = "category"
        '
        'product_name
        '
        Me.product_name.HeaderText = "Product_name"
        Me.product_name.Name = "product_name"
        '
        'Price
        '
        Me.Price.HeaderText = "Price"
        Me.Price.Name = "Price"
        '
        'current_quantity
        '
        Me.current_quantity.HeaderText = "QTY"
        Me.current_quantity.Name = "current_quantity"
        '
        'status
        '
        Me.status.HeaderText = "Status"
        Me.status.Name = "status"
        '
        'tmr_refresh
        '
        '
        'frm_staffdashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.pic_search)
        Me.Controls.Add(Me.btn_stockin)
        Me.Controls.Add(Me.txt_search)
        Me.Controls.Add(Me.dgv_products)
        Me.Controls.Add(Me.pnl)
        Me.Controls.Add(Me.pnl_)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_staffdashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnl_.ResumeLayout(False)
        Me.pnl_.PerformLayout()
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnl.ResumeLayout(False)
        Me.pnl.PerformLayout()
        CType(Me.pic_recipe, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_ingredients, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_search, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgv_products, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_logout As System.Windows.Forms.Button
    Friend WithEvents pnl_ As System.Windows.Forms.Panel
    Friend WithEvents pnl As System.Windows.Forms.Panel
    Friend WithEvents lbl_time As System.Windows.Forms.Label
    Friend WithEvents tmr_timeandDate As System.Windows.Forms.Timer
    Friend WithEvents lbl_date As System.Windows.Forms.Label
    ' ✅ Made Public so other forms can update it
    Friend WithEvents pic_chickenatics As System.Windows.Forms.PictureBox
    Friend WithEvents tmr_bounce As System.Windows.Forms.Timer
    Friend WithEvents pic_ingredients As System.Windows.Forms.PictureBox
    Friend WithEvents tt_ingredients As System.Windows.Forms.ToolTip
    Friend WithEvents tmr_stock As System.Windows.Forms.Timer
    Friend WithEvents lbl_manageingredients As System.Windows.Forms.Label
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pic_recipe As System.Windows.Forms.PictureBox
    Friend WithEvents pic_search As System.Windows.Forms.PictureBox
    Friend WithEvents btn_stockin As System.Windows.Forms.Button
    Friend WithEvents txt_search As System.Windows.Forms.TextBox
    Friend WithEvents dgv_products As System.Windows.Forms.DataGridView
    Friend WithEvents product_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents category As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents product_name As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Price As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents current_quantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents status As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents tmr_refresh As System.Windows.Forms.Timer
End Class
