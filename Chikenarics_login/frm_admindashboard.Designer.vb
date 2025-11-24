<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_admindashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_admindashboard))
        Me.dgv_users = New System.Windows.Forms.DataGridView()
        Me.pnl_header = New System.Windows.Forms.Panel()
        Me.lbl_date = New System.Windows.Forms.Label()
        Me.pic_chickenatics = New System.Windows.Forms.PictureBox()
        Me.lbl_time = New System.Windows.Forms.Label()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.pnl_mainmenu = New System.Windows.Forms.Panel()
        Me.lbl_manageproducts = New System.Windows.Forms.Label()
        Me.lbl_manageingredients = New System.Windows.Forms.Label()
        Me.pic_products = New System.Windows.Forms.PictureBox()
        Me.pic_ingredients = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lbl_userlogs = New System.Windows.Forms.Label()
        Me.lbl_salesreport = New System.Windows.Forms.Label()
        Me.lbl_addusers = New System.Windows.Forms.Label()
        Me.pic_recipe = New System.Windows.Forms.PictureBox()
        Me.pic_userlogs = New System.Windows.Forms.PictureBox()
        Me.pic_salesreport = New System.Windows.Forms.PictureBox()
        Me.pic_addusers = New System.Windows.Forms.PictureBox()
        Me.tmr_timeanddate = New System.Windows.Forms.Timer(Me.components)
        Me.btn_logout = New System.Windows.Forms.Button()
        Me.cmb_role = New System.Windows.Forms.ComboBox()
        Me.txt_search = New System.Windows.Forms.TextBox()
        Me.lbl_role = New System.Windows.Forms.Label()
        CType(Me.dgv_users, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnl_header.SuspendLayout()
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnl_mainmenu.SuspendLayout()
        CType(Me.pic_products, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_ingredients, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_recipe, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_userlogs, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_salesreport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_addusers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgv_users
        '
        Me.dgv_users.AllowUserToResizeColumns = False
        Me.dgv_users.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightYellow
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.dgv_users.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgv_users.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_users.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(187, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgv_users.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgv_users.GridColor = System.Drawing.SystemColors.ControlLight
        Me.dgv_users.Location = New System.Drawing.Point(204, 245)
        Me.dgv_users.MultiSelect = False
        Me.dgv_users.Name = "dgv_users"
        Me.dgv_users.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_users.Size = New System.Drawing.Size(1158, 362)
        Me.dgv_users.TabIndex = 18
        '
        'pnl_header
        '
        Me.pnl_header.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.pnl_header.Controls.Add(Me.lbl_date)
        Me.pnl_header.Controls.Add(Me.pic_chickenatics)
        Me.pnl_header.Controls.Add(Me.lbl_time)
        Me.pnl_header.Controls.Add(Me.pic_logo)
        Me.pnl_header.Location = New System.Drawing.Point(-2, -3)
        Me.pnl_header.Name = "pnl_header"
        Me.pnl_header.Size = New System.Drawing.Size(1510, 157)
        Me.pnl_header.TabIndex = 19
        '
        'lbl_date
        '
        Me.lbl_date.AutoSize = True
        Me.lbl_date.Font = New System.Drawing.Font("Segoe UI Semibold", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_date.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.lbl_date.Location = New System.Drawing.Point(1091, 103)
        Me.lbl_date.Name = "lbl_date"
        Me.lbl_date.Size = New System.Drawing.Size(53, 25)
        Me.lbl_date.TabIndex = 22
        Me.lbl_date.Text = "Date"
        '
        'pic_chickenatics
        '
        Me.pic_chickenatics.Image = CType(resources.GetObject("pic_chickenatics.Image"), System.Drawing.Image)
        Me.pic_chickenatics.Location = New System.Drawing.Point(442, 3)
        Me.pic_chickenatics.Name = "pic_chickenatics"
        Me.pic_chickenatics.Size = New System.Drawing.Size(474, 147)
        Me.pic_chickenatics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_chickenatics.TabIndex = 4
        Me.pic_chickenatics.TabStop = False
        '
        'lbl_time
        '
        Me.lbl_time.AutoSize = True
        Me.lbl_time.Font = New System.Drawing.Font("Segoe UI Semibold", 45.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_time.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.lbl_time.Location = New System.Drawing.Point(975, 26)
        Me.lbl_time.Name = "lbl_time"
        Me.lbl_time.Size = New System.Drawing.Size(169, 81)
        Me.lbl_time.TabIndex = 21
        Me.lbl_time.Text = "Time"
        '
        'pic_logo
        '
        Me.pic_logo.BackColor = System.Drawing.Color.Black
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(0, 0)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(186, 150)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 1
        Me.pic_logo.TabStop = False
        '
        'pnl_mainmenu
        '
        Me.pnl_mainmenu.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pnl_mainmenu.Controls.Add(Me.lbl_manageproducts)
        Me.pnl_mainmenu.Controls.Add(Me.lbl_manageingredients)
        Me.pnl_mainmenu.Controls.Add(Me.pic_products)
        Me.pnl_mainmenu.Controls.Add(Me.pic_ingredients)
        Me.pnl_mainmenu.Controls.Add(Me.Label1)
        Me.pnl_mainmenu.Controls.Add(Me.lbl_userlogs)
        Me.pnl_mainmenu.Controls.Add(Me.lbl_salesreport)
        Me.pnl_mainmenu.Controls.Add(Me.lbl_addusers)
        Me.pnl_mainmenu.Controls.Add(Me.pic_recipe)
        Me.pnl_mainmenu.Controls.Add(Me.pic_userlogs)
        Me.pnl_mainmenu.Controls.Add(Me.pic_salesreport)
        Me.pnl_mainmenu.Controls.Add(Me.pic_addusers)
        Me.pnl_mainmenu.Location = New System.Drawing.Point(-2, 153)
        Me.pnl_mainmenu.Name = "pnl_mainmenu"
        Me.pnl_mainmenu.Size = New System.Drawing.Size(200, 615)
        Me.pnl_mainmenu.TabIndex = 20
        '
        'lbl_manageproducts
        '
        Me.lbl_manageproducts.AutoSize = True
        Me.lbl_manageproducts.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_manageproducts.ForeColor = System.Drawing.Color.White
        Me.lbl_manageproducts.Location = New System.Drawing.Point(55, 86)
        Me.lbl_manageproducts.Name = "lbl_manageproducts"
        Me.lbl_manageproducts.Size = New System.Drawing.Size(100, 15)
        Me.lbl_manageproducts.TabIndex = 84
        Me.lbl_manageproducts.Text = "Manage Products"
        '
        'lbl_manageingredients
        '
        Me.lbl_manageingredients.AutoSize = True
        Me.lbl_manageingredients.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_manageingredients.ForeColor = System.Drawing.Color.White
        Me.lbl_manageingredients.Location = New System.Drawing.Point(79, 182)
        Me.lbl_manageingredients.Name = "lbl_manageingredients"
        Me.lbl_manageingredients.Size = New System.Drawing.Size(58, 15)
        Me.lbl_manageingredients.TabIndex = 83
        Me.lbl_manageingredients.Text = "Inventory"
        '
        'pic_products
        '
        Me.pic_products.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_products.Image = CType(resources.GetObject("pic_products.Image"), System.Drawing.Image)
        Me.pic_products.Location = New System.Drawing.Point(68, 39)
        Me.pic_products.Name = "pic_products"
        Me.pic_products.Size = New System.Drawing.Size(72, 44)
        Me.pic_products.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_products.TabIndex = 81
        Me.pic_products.TabStop = False
        '
        'pic_ingredients
        '
        Me.pic_ingredients.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_ingredients.Image = CType(resources.GetObject("pic_ingredients.Image"), System.Drawing.Image)
        Me.pic_ingredients.Location = New System.Drawing.Point(68, 135)
        Me.pic_ingredients.Name = "pic_ingredients"
        Me.pic_ingredients.Size = New System.Drawing.Size(78, 44)
        Me.pic_ingredients.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_ingredients.TabIndex = 82
        Me.pic_ingredients.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(77, 272)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 15)
        Me.Label1.TabIndex = 80
        Me.Label1.Text = "Recipe"
        '
        'lbl_userlogs
        '
        Me.lbl_userlogs.AutoSize = True
        Me.lbl_userlogs.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_userlogs.ForeColor = System.Drawing.Color.White
        Me.lbl_userlogs.Location = New System.Drawing.Point(73, 449)
        Me.lbl_userlogs.Name = "lbl_userlogs"
        Me.lbl_userlogs.Size = New System.Drawing.Size(58, 15)
        Me.lbl_userlogs.TabIndex = 65
        Me.lbl_userlogs.Text = "User Logs"
        '
        'lbl_salesreport
        '
        Me.lbl_salesreport.AutoSize = True
        Me.lbl_salesreport.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_salesreport.ForeColor = System.Drawing.Color.White
        Me.lbl_salesreport.Location = New System.Drawing.Point(65, 538)
        Me.lbl_salesreport.Name = "lbl_salesreport"
        Me.lbl_salesreport.Size = New System.Drawing.Size(72, 15)
        Me.lbl_salesreport.TabIndex = 75
        Me.lbl_salesreport.Text = "Sales Report"
        '
        'lbl_addusers
        '
        Me.lbl_addusers.AutoSize = True
        Me.lbl_addusers.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_addusers.ForeColor = System.Drawing.Color.White
        Me.lbl_addusers.Location = New System.Drawing.Point(76, 360)
        Me.lbl_addusers.Name = "lbl_addusers"
        Me.lbl_addusers.Size = New System.Drawing.Size(60, 15)
        Me.lbl_addusers.TabIndex = 64
        Me.lbl_addusers.Text = "Add Users"
        '
        'pic_recipe
        '
        Me.pic_recipe.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_recipe.Image = CType(resources.GetObject("pic_recipe.Image"), System.Drawing.Image)
        Me.pic_recipe.Location = New System.Drawing.Point(68, 219)
        Me.pic_recipe.Name = "pic_recipe"
        Me.pic_recipe.Size = New System.Drawing.Size(79, 50)
        Me.pic_recipe.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_recipe.TabIndex = 78
        Me.pic_recipe.TabStop = False
        '
        'pic_userlogs
        '
        Me.pic_userlogs.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_userlogs.ErrorImage = Nothing
        Me.pic_userlogs.Image = CType(resources.GetObject("pic_userlogs.Image"), System.Drawing.Image)
        Me.pic_userlogs.InitialImage = Nothing
        Me.pic_userlogs.Location = New System.Drawing.Point(65, 402)
        Me.pic_userlogs.Name = "pic_userlogs"
        Me.pic_userlogs.Size = New System.Drawing.Size(79, 44)
        Me.pic_userlogs.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_userlogs.TabIndex = 63
        Me.pic_userlogs.TabStop = False
        '
        'pic_salesreport
        '
        Me.pic_salesreport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_salesreport.Image = CType(resources.GetObject("pic_salesreport.Image"), System.Drawing.Image)
        Me.pic_salesreport.Location = New System.Drawing.Point(65, 491)
        Me.pic_salesreport.Name = "pic_salesreport"
        Me.pic_salesreport.Size = New System.Drawing.Size(79, 44)
        Me.pic_salesreport.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_salesreport.TabIndex = 73
        Me.pic_salesreport.TabStop = False
        '
        'pic_addusers
        '
        Me.pic_addusers.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_addusers.ErrorImage = Nothing
        Me.pic_addusers.Image = CType(resources.GetObject("pic_addusers.Image"), System.Drawing.Image)
        Me.pic_addusers.InitialImage = Nothing
        Me.pic_addusers.Location = New System.Drawing.Point(68, 313)
        Me.pic_addusers.Name = "pic_addusers"
        Me.pic_addusers.Size = New System.Drawing.Size(79, 44)
        Me.pic_addusers.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_addusers.TabIndex = 62
        Me.pic_addusers.TabStop = False
        '
        'tmr_timeanddate
        '
        '
        'btn_logout
        '
        Me.btn_logout.BackColor = System.Drawing.Color.Firebrick
        Me.btn_logout.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_logout.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_logout.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btn_logout.Location = New System.Drawing.Point(1247, 715)
        Me.btn_logout.Name = "btn_logout"
        Me.btn_logout.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.btn_logout.Size = New System.Drawing.Size(107, 41)
        Me.btn_logout.TabIndex = 76
        Me.btn_logout.Text = "LOGOUT"
        Me.btn_logout.UseVisualStyleBackColor = False
        '
        'cmb_role
        '
        Me.cmb_role.DropDownHeight = 108
        Me.cmb_role.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.cmb_role.FormattingEnabled = True
        Me.cmb_role.IntegralHeight = False
        Me.cmb_role.Location = New System.Drawing.Point(773, 208)
        Me.cmb_role.Name = "cmb_role"
        Me.cmb_role.Size = New System.Drawing.Size(201, 28)
        Me.cmb_role.TabIndex = 78
        '
        'txt_search
        '
        Me.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_search.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.txt_search.Location = New System.Drawing.Point(314, 209)
        Me.txt_search.Name = "txt_search"
        Me.txt_search.Size = New System.Drawing.Size(344, 27)
        Me.txt_search.TabIndex = 77
        Me.txt_search.Text = " Search:  "
        '
        'lbl_role
        '
        Me.lbl_role.AutoSize = True
        Me.lbl_role.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_role.Location = New System.Drawing.Point(724, 211)
        Me.lbl_role.Name = "lbl_role"
        Me.lbl_role.Size = New System.Drawing.Size(44, 20)
        Me.lbl_role.TabIndex = 79
        Me.lbl_role.Text = "Role:"
        '
        'frm_admindashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.lbl_role)
        Me.Controls.Add(Me.cmb_role)
        Me.Controls.Add(Me.txt_search)
        Me.Controls.Add(Me.btn_logout)
        Me.Controls.Add(Me.pnl_mainmenu)
        Me.Controls.Add(Me.pnl_header)
        Me.Controls.Add(Me.dgv_users)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_admindashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.dgv_users, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnl_header.ResumeLayout(False)
        Me.pnl_header.PerformLayout()
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnl_mainmenu.ResumeLayout(False)
        Me.pnl_mainmenu.PerformLayout()
        CType(Me.pic_products, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_ingredients, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_recipe, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_userlogs, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_salesreport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_addusers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgv_users As System.Windows.Forms.DataGridView
    Friend WithEvents pnl_header As System.Windows.Forms.Panel
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents pic_chickenatics As System.Windows.Forms.PictureBox
    Friend WithEvents pnl_mainmenu As System.Windows.Forms.Panel
    Friend WithEvents pic_userlogs As System.Windows.Forms.PictureBox
    Friend WithEvents pic_addusers As System.Windows.Forms.PictureBox
    Friend WithEvents lbl_userlogs As System.Windows.Forms.Label
    Friend WithEvents lbl_addusers As System.Windows.Forms.Label
    Friend WithEvents tmr_timeanddate As System.Windows.Forms.Timer
    Friend WithEvents lbl_date As System.Windows.Forms.Label
    Friend WithEvents lbl_time As System.Windows.Forms.Label
    Friend WithEvents lbl_salesreport As System.Windows.Forms.Label
    Friend WithEvents pic_salesreport As System.Windows.Forms.PictureBox
    Friend WithEvents btn_logout As System.Windows.Forms.Button
    Friend WithEvents cmb_role As System.Windows.Forms.ComboBox
    Friend WithEvents txt_search As System.Windows.Forms.TextBox
    Friend WithEvents lbl_role As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pic_recipe As System.Windows.Forms.PictureBox
    Friend WithEvents lbl_manageproducts As System.Windows.Forms.Label
    Friend WithEvents lbl_manageingredients As System.Windows.Forms.Label
    Friend WithEvents pic_products As System.Windows.Forms.PictureBox
    Friend WithEvents pic_ingredients As System.Windows.Forms.PictureBox
End Class
