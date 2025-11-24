<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_inventory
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_inventory))
        Me.lbl_chickenaticsproductinventory = New System.Windows.Forms.Label()
        Me.dgv_inventory = New System.Windows.Forms.DataGridView()
        Me.product_ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.product_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Price = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.current_quantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.status = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btn_stockout = New System.Windows.Forms.Button()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.txt_search = New System.Windows.Forms.TextBox()
        Me.pnl_header = New System.Windows.Forms.Panel()
        Me.pic_chickenatics = New System.Windows.Forms.PictureBox()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.btn_stockinIngredients = New System.Windows.Forms.Button()
        Me.tmr_refresh = New System.Windows.Forms.Timer(Me.components)
        Me.pic_icon = New System.Windows.Forms.PictureBox()
        CType(Me.dgv_inventory, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnl_header.SuspendLayout()
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_icon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_chickenaticsproductinventory
        '
        Me.lbl_chickenaticsproductinventory.AutoSize = True
        Me.lbl_chickenaticsproductinventory.Font = New System.Drawing.Font("Bahnschrift", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_chickenaticsproductinventory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_chickenaticsproductinventory.Location = New System.Drawing.Point(488, 170)
        Me.lbl_chickenaticsproductinventory.Name = "lbl_chickenaticsproductinventory"
        Me.lbl_chickenaticsproductinventory.Size = New System.Drawing.Size(446, 35)
        Me.lbl_chickenaticsproductinventory.TabIndex = 20
        Me.lbl_chickenaticsproductinventory.Text = "Manage Ingredients and Supplies"
        '
        'dgv_inventory
        '
        Me.dgv_inventory.AllowUserToResizeColumns = False
        Me.dgv_inventory.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgv_inventory.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgv_inventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_inventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_inventory.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.product_ID, Me.product_name, Me.Price, Me.current_quantity, Me.status})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgv_inventory.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgv_inventory.GridColor = System.Drawing.SystemColors.ControlLight
        Me.dgv_inventory.Location = New System.Drawing.Point(-2, 255)
        Me.dgv_inventory.MultiSelect = False
        Me.dgv_inventory.Name = "dgv_inventory"
        Me.dgv_inventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_inventory.Size = New System.Drawing.Size(1391, 533)
        Me.dgv_inventory.TabIndex = 17
        '
        'product_ID
        '
        Me.product_ID.HeaderText = "product_ID"
        Me.product_ID.Name = "product_ID"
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
        'btn_stockout
        '
        Me.btn_stockout.BackColor = System.Drawing.Color.Firebrick
        Me.btn_stockout.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_stockout.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btn_stockout.ForeColor = System.Drawing.Color.White
        Me.btn_stockout.Location = New System.Drawing.Point(1237, 207)
        Me.btn_stockout.Name = "btn_stockout"
        Me.btn_stockout.Size = New System.Drawing.Size(117, 42)
        Me.btn_stockout.TabIndex = 19
        Me.btn_stockout.Text = "Stock Out"
        Me.btn_stockout.UseVisualStyleBackColor = False
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.White
        Me.btn_back.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_back.Location = New System.Drawing.Point(1239, 86)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(118, 36)
        Me.btn_back.TabIndex = 22
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'txt_search
        '
        Me.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_search.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.txt_search.Location = New System.Drawing.Point(12, 222)
        Me.txt_search.Name = "txt_search"
        Me.txt_search.Size = New System.Drawing.Size(344, 27)
        Me.txt_search.TabIndex = 23
        Me.txt_search.Text = " Search:  "
        '
        'pnl_header
        '
        Me.pnl_header.BackColor = System.Drawing.Color.Black
        Me.pnl_header.Controls.Add(Me.pic_chickenatics)
        Me.pnl_header.Controls.Add(Me.pic_logo)
        Me.pnl_header.Controls.Add(Me.btn_back)
        Me.pnl_header.Location = New System.Drawing.Point(-2, -4)
        Me.pnl_header.Name = "pnl_header"
        Me.pnl_header.Size = New System.Drawing.Size(1391, 136)
        Me.pnl_header.TabIndex = 25
        '
        'pic_chickenatics
        '
        Me.pic_chickenatics.Image = CType(resources.GetObject("pic_chickenatics.Image"), System.Drawing.Image)
        Me.pic_chickenatics.Location = New System.Drawing.Point(421, 0)
        Me.pic_chickenatics.Name = "pic_chickenatics"
        Me.pic_chickenatics.Size = New System.Drawing.Size(576, 133)
        Me.pic_chickenatics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_chickenatics.TabIndex = 4
        Me.pic_chickenatics.TabStop = False
        '
        'pic_logo
        '
        Me.pic_logo.BackColor = System.Drawing.Color.Black
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(0, -6)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(180, 142)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 1
        Me.pic_logo.TabStop = False
        '
        'btn_stockinIngredients
        '
        Me.btn_stockinIngredients.BackColor = System.Drawing.Color.ForestGreen
        Me.btn_stockinIngredients.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_stockinIngredients.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btn_stockinIngredients.ForeColor = System.Drawing.Color.White
        Me.btn_stockinIngredients.Location = New System.Drawing.Point(1051, 207)
        Me.btn_stockinIngredients.Name = "btn_stockinIngredients"
        Me.btn_stockinIngredients.Size = New System.Drawing.Size(117, 42)
        Me.btn_stockinIngredients.TabIndex = 18
        Me.btn_stockinIngredients.Text = "Stock In"
        Me.btn_stockinIngredients.UseVisualStyleBackColor = False
        '
        'tmr_refresh
        '
        '
        'pic_icon
        '
        Me.pic_icon.Image = CType(resources.GetObject("pic_icon.Image"), System.Drawing.Image)
        Me.pic_icon.Location = New System.Drawing.Point(419, 162)
        Me.pic_icon.Name = "pic_icon"
        Me.pic_icon.Size = New System.Drawing.Size(70, 43)
        Me.pic_icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_icon.TabIndex = 30
        Me.pic_icon.TabStop = False
        '
        'frm_inventory
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.pic_icon)
        Me.Controls.Add(Me.pnl_header)
        Me.Controls.Add(Me.txt_search)
        Me.Controls.Add(Me.lbl_chickenaticsproductinventory)
        Me.Controls.Add(Me.dgv_inventory)
        Me.Controls.Add(Me.btn_stockout)
        Me.Controls.Add(Me.btn_stockinIngredients)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_inventory"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.dgv_inventory, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnl_header.ResumeLayout(False)
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_icon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbl_chickenaticsproductinventory As System.Windows.Forms.Label
    Friend WithEvents dgv_inventory As System.Windows.Forms.DataGridView
    Friend WithEvents btn_stockout As System.Windows.Forms.Button
    Friend WithEvents product_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents product_name As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Price As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents current_quantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents status As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents txt_search As System.Windows.Forms.TextBox
    Friend WithEvents pnl_header As System.Windows.Forms.Panel
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents pic_chickenatics As System.Windows.Forms.PictureBox
    Friend WithEvents btn_stockinIngredients As System.Windows.Forms.Button
    Friend WithEvents tmr_refresh As System.Windows.Forms.Timer
    Friend WithEvents pic_icon As System.Windows.Forms.PictureBox
End Class
