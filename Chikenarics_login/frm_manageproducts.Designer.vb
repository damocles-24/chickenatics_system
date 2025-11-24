<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_manageproducts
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_manageproducts))
        Me.lbl_chickenaticsproductinventory = New System.Windows.Forms.Label()
        Me.dgv_products = New System.Windows.Forms.DataGridView()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.txt_search = New System.Windows.Forms.TextBox()
        Me.tt_search = New System.Windows.Forms.ToolTip(Me.components)
        Me.pn_header = New System.Windows.Forms.Panel()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.btn_stockin = New System.Windows.Forms.Button()
        Me.tmr_refresh = New System.Windows.Forms.Timer(Me.components)
        Me.pic_icon = New System.Windows.Forms.PictureBox()
        Me.pic_chickenatics = New System.Windows.Forms.PictureBox()
        CType(Me.dgv_products, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pn_header.SuspendLayout()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_icon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_chickenaticsproductinventory
        '
        Me.lbl_chickenaticsproductinventory.AutoSize = True
        Me.lbl_chickenaticsproductinventory.Font = New System.Drawing.Font("Bahnschrift", 21.75!, System.Drawing.FontStyle.Bold)
        Me.lbl_chickenaticsproductinventory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_chickenaticsproductinventory.Location = New System.Drawing.Point(626, 172)
        Me.lbl_chickenaticsproductinventory.Name = "lbl_chickenaticsproductinventory"
        Me.lbl_chickenaticsproductinventory.Size = New System.Drawing.Size(239, 35)
        Me.lbl_chickenaticsproductinventory.TabIndex = 20
        Me.lbl_chickenaticsproductinventory.Text = "Manage Products"
        '
        'dgv_products
        '
        Me.dgv_products.AllowUserToResizeColumns = False
        Me.dgv_products.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.dgv_products.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgv_products.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgv_products.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgv_products.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgv_products.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgv_products.Location = New System.Drawing.Point(99, 238)
        Me.dgv_products.MultiSelect = False
        Me.dgv_products.Name = "dgv_products"
        Me.dgv_products.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_products.Size = New System.Drawing.Size(1180, 497)
        Me.dgv_products.TabIndex = 17
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.White
        Me.btn_back.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(1272, 101)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(84, 31)
        Me.btn_back.TabIndex = 21
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'txt_search
        '
        Me.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_search.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.txt_search.Location = New System.Drawing.Point(127, 189)
        Me.txt_search.Name = "txt_search"
        Me.txt_search.Size = New System.Drawing.Size(302, 27)
        Me.txt_search.TabIndex = 25
        Me.txt_search.Text = " Search:  "
        '
        'pn_header
        '
        Me.pn_header.BackColor = System.Drawing.Color.Black
        Me.pn_header.Controls.Add(Me.pic_chickenatics)
        Me.pn_header.Controls.Add(Me.pic_logo)
        Me.pn_header.Controls.Add(Me.btn_back)
        Me.pn_header.Location = New System.Drawing.Point(-2, -2)
        Me.pn_header.Name = "pn_header"
        Me.pn_header.Size = New System.Drawing.Size(1393, 144)
        Me.pn_header.TabIndex = 27
        '
        'pic_logo
        '
        Me.pic_logo.BackColor = System.Drawing.Color.Black
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(49, 0)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(180, 142)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 2
        Me.pic_logo.TabStop = False
        '
        'btn_stockin
        '
        Me.btn_stockin.BackColor = System.Drawing.Color.ForestGreen
        Me.btn_stockin.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_stockin.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_stockin.ForeColor = System.Drawing.Color.White
        Me.btn_stockin.Location = New System.Drawing.Point(1140, 174)
        Me.btn_stockin.Name = "btn_stockin"
        Me.btn_stockin.Size = New System.Drawing.Size(117, 42)
        Me.btn_stockin.TabIndex = 28
        Me.btn_stockin.Text = "Add Product"
        Me.btn_stockin.UseVisualStyleBackColor = False
        '
        'tmr_refresh
        '
        '
        'pic_icon
        '
        Me.pic_icon.Image = CType(resources.GetObject("pic_icon.Image"), System.Drawing.Image)
        Me.pic_icon.Location = New System.Drawing.Point(550, 164)
        Me.pic_icon.Name = "pic_icon"
        Me.pic_icon.Size = New System.Drawing.Size(70, 43)
        Me.pic_icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_icon.TabIndex = 29
        Me.pic_icon.TabStop = False
        '
        'pic_chickenatics
        '
        Me.pic_chickenatics.Image = CType(resources.GetObject("pic_chickenatics.Image"), System.Drawing.Image)
        Me.pic_chickenatics.Location = New System.Drawing.Point(486, 3)
        Me.pic_chickenatics.Name = "pic_chickenatics"
        Me.pic_chickenatics.Size = New System.Drawing.Size(576, 133)
        Me.pic_chickenatics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_chickenatics.TabIndex = 22
        Me.pic_chickenatics.TabStop = False
        '
        'frm_manageproducts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.pic_icon)
        Me.Controls.Add(Me.btn_stockin)
        Me.Controls.Add(Me.pn_header)
        Me.Controls.Add(Me.lbl_chickenaticsproductinventory)
        Me.Controls.Add(Me.txt_search)
        Me.Controls.Add(Me.dgv_products)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_manageproducts"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.dgv_products, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pn_header.ResumeLayout(False)
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_icon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbl_chickenaticsproductinventory As System.Windows.Forms.Label
    Friend WithEvents dgv_products As System.Windows.Forms.DataGridView
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents txt_search As System.Windows.Forms.TextBox
    Friend WithEvents tt_search As System.Windows.Forms.ToolTip
    Friend WithEvents pn_header As System.Windows.Forms.Panel
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents btn_stockin As System.Windows.Forms.Button
    Friend WithEvents tmr_refresh As System.Windows.Forms.Timer
    Friend WithEvents pic_icon As System.Windows.Forms.PictureBox
    Friend WithEvents pic_chickenatics As System.Windows.Forms.PictureBox
End Class
