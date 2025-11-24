<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_createorder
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_createorder))
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnl_transaction = New System.Windows.Forms.Panel()
        Me.btn_logout = New System.Windows.Forms.Button()
        Me.btn_voidall = New System.Windows.Forms.Button()
        Me.grp_ordertype = New System.Windows.Forms.GroupBox()
        Me.rbtn_takeout = New System.Windows.Forms.RadioButton()
        Me.rbtn_dinein = New System.Windows.Forms.RadioButton()
        Me.btn_placeorder = New System.Windows.Forms.Button()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.lbl_change = New System.Windows.Forms.Label()
        Me.txt_change = New System.Windows.Forms.TextBox()
        Me.lbl_cash = New System.Windows.Forms.Label()
        Me.txt_cash = New System.Windows.Forms.TextBox()
        Me.lbl_total = New System.Windows.Forms.Label()
        Me.dgv_transaction = New System.Windows.Forms.DataGridView()
        Me.txt_total = New System.Windows.Forms.TextBox()
        Me.dgv_waitingorders = New System.Windows.Forms.DataGridView()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.flp_neworder = New System.Windows.Forms.FlowLayoutPanel()
        Me.flp_categories = New System.Windows.Forms.FlowLayoutPanel()
        Me.dgv_completedorders = New System.Windows.Forms.DataGridView()
        Me.lbl_waitingorders = New System.Windows.Forms.Label()
        Me.lbl_completedorders = New System.Windows.Forms.Label()
        Me.pnl_transaction.SuspendLayout()
        Me.grp_ordertype.SuspendLayout()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgv_transaction, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgv_waitingorders, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgv_completedorders, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnl_transaction
        '
        Me.pnl_transaction.BackColor = System.Drawing.Color.LightGray
        Me.pnl_transaction.Controls.Add(Me.btn_logout)
        Me.pnl_transaction.Controls.Add(Me.btn_voidall)
        Me.pnl_transaction.Controls.Add(Me.grp_ordertype)
        Me.pnl_transaction.Controls.Add(Me.btn_placeorder)
        Me.pnl_transaction.Controls.Add(Me.pic_logo)
        Me.pnl_transaction.Controls.Add(Me.lbl_change)
        Me.pnl_transaction.Controls.Add(Me.txt_change)
        Me.pnl_transaction.Controls.Add(Me.lbl_cash)
        Me.pnl_transaction.Controls.Add(Me.txt_cash)
        Me.pnl_transaction.Controls.Add(Me.lbl_total)
        Me.pnl_transaction.Controls.Add(Me.dgv_transaction)
        Me.pnl_transaction.Controls.Add(Me.txt_total)
        Me.pnl_transaction.ForeColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(47, Byte), Integer))
        Me.pnl_transaction.Location = New System.Drawing.Point(945, 0)
        Me.pnl_transaction.Name = "pnl_transaction"
        Me.pnl_transaction.Size = New System.Drawing.Size(420, 766)
        Me.pnl_transaction.TabIndex = 1
        '
        'btn_logout
        '
        Me.btn_logout.BackColor = System.Drawing.Color.Maroon
        Me.btn_logout.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_logout.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btn_logout.Location = New System.Drawing.Point(310, 722)
        Me.btn_logout.Name = "btn_logout"
        Me.btn_logout.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.btn_logout.Size = New System.Drawing.Size(107, 41)
        Me.btn_logout.TabIndex = 74
        Me.btn_logout.Text = "LOGOUT"
        Me.btn_logout.UseVisualStyleBackColor = False
        '
        'btn_voidall
        '
        Me.btn_voidall.BackColor = System.Drawing.Color.DarkRed
        Me.btn_voidall.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_voidall.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_voidall.ForeColor = System.Drawing.Color.White
        Me.btn_voidall.Location = New System.Drawing.Point(342, 412)
        Me.btn_voidall.Name = "btn_voidall"
        Me.btn_voidall.Size = New System.Drawing.Size(75, 31)
        Me.btn_voidall.TabIndex = 73
        Me.btn_voidall.Text = "Void All"
        Me.btn_voidall.UseVisualStyleBackColor = False
        '
        'grp_ordertype
        '
        Me.grp_ordertype.Controls.Add(Me.rbtn_takeout)
        Me.grp_ordertype.Controls.Add(Me.rbtn_dinein)
        Me.grp_ordertype.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grp_ordertype.Location = New System.Drawing.Point(135, 472)
        Me.grp_ordertype.Name = "grp_ordertype"
        Me.grp_ordertype.Size = New System.Drawing.Size(197, 52)
        Me.grp_ordertype.TabIndex = 72
        Me.grp_ordertype.TabStop = False
        '
        'rbtn_takeout
        '
        Me.rbtn_takeout.AutoSize = True
        Me.rbtn_takeout.BackColor = System.Drawing.Color.Transparent
        Me.rbtn_takeout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rbtn_takeout.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rbtn_takeout.Location = New System.Drawing.Point(94, 13)
        Me.rbtn_takeout.Name = "rbtn_takeout"
        Me.rbtn_takeout.Size = New System.Drawing.Size(94, 25)
        Me.rbtn_takeout.TabIndex = 1
        Me.rbtn_takeout.TabStop = True
        Me.rbtn_takeout.Text = "Take Out"
        Me.rbtn_takeout.UseVisualStyleBackColor = False
        '
        'rbtn_dinein
        '
        Me.rbtn_dinein.AutoSize = True
        Me.rbtn_dinein.BackColor = System.Drawing.Color.Transparent
        Me.rbtn_dinein.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rbtn_dinein.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.rbtn_dinein.Location = New System.Drawing.Point(6, 13)
        Me.rbtn_dinein.Name = "rbtn_dinein"
        Me.rbtn_dinein.Size = New System.Drawing.Size(82, 25)
        Me.rbtn_dinein.TabIndex = 0
        Me.rbtn_dinein.TabStop = True
        Me.rbtn_dinein.Text = "Dine In"
        Me.rbtn_dinein.UseVisualStyleBackColor = False
        '
        'btn_placeorder
        '
        Me.btn_placeorder.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_placeorder.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_placeorder.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_placeorder.ForeColor = System.Drawing.Color.Black
        Me.btn_placeorder.Location = New System.Drawing.Point(186, 652)
        Me.btn_placeorder.Name = "btn_placeorder"
        Me.btn_placeorder.Size = New System.Drawing.Size(111, 37)
        Me.btn_placeorder.TabIndex = 4
        Me.btn_placeorder.Text = "Checkout"
        Me.btn_placeorder.UseVisualStyleBackColor = False
        '
        'pic_logo
        '
        Me.pic_logo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pic_logo.BackColor = System.Drawing.Color.Transparent
        Me.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(4, 12)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(408, 140)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 71
        Me.pic_logo.TabStop = False
        '
        'lbl_change
        '
        Me.lbl_change.AutoSize = True
        Me.lbl_change.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_change.ForeColor = System.Drawing.Color.Black
        Me.lbl_change.Location = New System.Drawing.Point(89, 612)
        Me.lbl_change.Name = "lbl_change"
        Me.lbl_change.Size = New System.Drawing.Size(58, 17)
        Me.lbl_change.TabIndex = 68
        Me.lbl_change.Text = "Change:"
        '
        'txt_change
        '
        Me.txt_change.BackColor = System.Drawing.Color.White
        Me.txt_change.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_change.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_change.Location = New System.Drawing.Point(153, 604)
        Me.txt_change.Name = "txt_change"
        Me.txt_change.ReadOnly = True
        Me.txt_change.Size = New System.Drawing.Size(168, 31)
        Me.txt_change.TabIndex = 2
        Me.txt_change.TabStop = False
        '
        'lbl_cash
        '
        Me.lbl_cash.AutoSize = True
        Me.lbl_cash.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_cash.ForeColor = System.Drawing.Color.Black
        Me.lbl_cash.Location = New System.Drawing.Point(106, 575)
        Me.lbl_cash.Name = "lbl_cash"
        Me.lbl_cash.Size = New System.Drawing.Size(41, 17)
        Me.lbl_cash.TabIndex = 66
        Me.lbl_cash.Text = "Cash:"
        '
        'txt_cash
        '
        Me.txt_cash.BackColor = System.Drawing.Color.White
        Me.txt_cash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_cash.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_cash.Location = New System.Drawing.Point(153, 567)
        Me.txt_cash.Name = "txt_cash"
        Me.txt_cash.Size = New System.Drawing.Size(168, 31)
        Me.txt_cash.TabIndex = 1
        '
        'lbl_total
        '
        Me.lbl_total.AutoSize = True
        Me.lbl_total.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_total.ForeColor = System.Drawing.Color.Black
        Me.lbl_total.Location = New System.Drawing.Point(104, 538)
        Me.lbl_total.Name = "lbl_total"
        Me.lbl_total.Size = New System.Drawing.Size(43, 17)
        Me.lbl_total.TabIndex = 63
        Me.lbl_total.Text = "Total:"
        '
        'dgv_transaction
        '
        Me.dgv_transaction.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical
        Me.dgv_transaction.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_transaction.Location = New System.Drawing.Point(3, 158)
        Me.dgv_transaction.Name = "dgv_transaction"
        Me.dgv_transaction.ReadOnly = True
        Me.dgv_transaction.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_transaction.Size = New System.Drawing.Size(412, 248)
        Me.dgv_transaction.TabIndex = 62
        '
        'txt_total
        '
        Me.txt_total.BackColor = System.Drawing.Color.White
        Me.txt_total.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_total.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_total.Location = New System.Drawing.Point(153, 530)
        Me.txt_total.Name = "txt_total"
        Me.txt_total.ReadOnly = True
        Me.txt_total.Size = New System.Drawing.Size(168, 31)
        Me.txt_total.TabIndex = 60
        Me.txt_total.TabStop = False
        '
        'dgv_waitingorders
        '
        Me.dgv_waitingorders.AllowUserToDeleteRows = False
        Me.dgv_waitingorders.AllowUserToResizeColumns = False
        Me.dgv_waitingorders.AllowUserToResizeRows = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgv_waitingorders.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgv_waitingorders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_waitingorders.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgv_waitingorders.BackgroundColor = System.Drawing.Color.LightGray
        Me.dgv_waitingorders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgv_waitingorders.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgv_waitingorders.GridColor = System.Drawing.SystemColors.ControlLight
        Me.dgv_waitingorders.Location = New System.Drawing.Point(568, 31)
        Me.dgv_waitingorders.MultiSelect = False
        Me.dgv_waitingorders.Name = "dgv_waitingorders"
        Me.dgv_waitingorders.RowHeadersVisible = False
        Me.dgv_waitingorders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_waitingorders.Size = New System.Drawing.Size(375, 354)
        Me.dgv_waitingorders.TabIndex = 72
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Cooper Black", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label17.Location = New System.Drawing.Point(301, 1565)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(73, 14)
        Me.Label17.TabIndex = 276
        Me.Label17.Text = "Grapefruit"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Cooper Black", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(50, 1711)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(14, 14)
        Me.Label11.TabIndex = 284
        Me.Label11.Text = "0"
        '
        'PictureBox4
        '
        Me.PictureBox4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox4.ErrorImage = Nothing
        Me.PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), System.Drawing.Image)
        Me.PictureBox4.InitialImage = Nothing
        Me.PictureBox4.Location = New System.Drawing.Point(98, 1620)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(70, 60)
        Me.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox4.TabIndex = 287
        Me.PictureBox4.TabStop = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Cooper Black", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(97, 1683)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(71, 14)
        Me.Label9.TabIndex = 286
        Me.Label9.Text = "Calamansi"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Cooper Black", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(237, 1711)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(14, 14)
        Me.Label3.TabIndex = 294
        Me.Label3.Text = "0"
        '
        'flp_neworder
        '
        Me.flp_neworder.AutoScroll = True
        Me.flp_neworder.BackColor = System.Drawing.Color.LightGray
        Me.flp_neworder.Location = New System.Drawing.Point(0, 0)
        Me.flp_neworder.Name = "flp_neworder"
        Me.flp_neworder.Size = New System.Drawing.Size(451, 766)
        Me.flp_neworder.TabIndex = 73
        '
        'flp_categories
        '
        Me.flp_categories.BackColor = System.Drawing.Color.LightGray
        Me.flp_categories.Location = New System.Drawing.Point(457, 0)
        Me.flp_categories.Name = "flp_categories"
        Me.flp_categories.Size = New System.Drawing.Size(105, 763)
        Me.flp_categories.TabIndex = 74
        '
        'dgv_completedorders
        '
        Me.dgv_completedorders.AllowUserToDeleteRows = False
        Me.dgv_completedorders.AllowUserToResizeColumns = False
        Me.dgv_completedorders.AllowUserToResizeRows = False
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgv_completedorders.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgv_completedorders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_completedorders.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgv_completedorders.BackgroundColor = System.Drawing.Color.LightGray
        Me.dgv_completedorders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgv_completedorders.DefaultCellStyle = DataGridViewCellStyle8
        Me.dgv_completedorders.GridColor = System.Drawing.SystemColors.ControlLight
        Me.dgv_completedorders.Location = New System.Drawing.Point(568, 419)
        Me.dgv_completedorders.MultiSelect = False
        Me.dgv_completedorders.Name = "dgv_completedorders"
        Me.dgv_completedorders.RowHeadersVisible = False
        Me.dgv_completedorders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_completedorders.Size = New System.Drawing.Size(375, 342)
        Me.dgv_completedorders.TabIndex = 75
        '
        'lbl_waitingorders
        '
        Me.lbl_waitingorders.AutoSize = True
        Me.lbl_waitingorders.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_waitingorders.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbl_waitingorders.Location = New System.Drawing.Point(687, 0)
        Me.lbl_waitingorders.Name = "lbl_waitingorders"
        Me.lbl_waitingorders.Size = New System.Drawing.Size(146, 25)
        Me.lbl_waitingorders.TabIndex = 76
        Me.lbl_waitingorders.Text = "Waiting Orders"
        '
        'lbl_completedorders
        '
        Me.lbl_completedorders.AutoSize = True
        Me.lbl_completedorders.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_completedorders.ForeColor = System.Drawing.Color.DarkGreen
        Me.lbl_completedorders.Location = New System.Drawing.Point(668, 388)
        Me.lbl_completedorders.Name = "lbl_completedorders"
        Me.lbl_completedorders.Size = New System.Drawing.Size(174, 25)
        Me.lbl_completedorders.TabIndex = 77
        Me.lbl_completedorders.Text = "Completed Orders"
        '
        'frm_createorder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.lbl_completedorders)
        Me.Controls.Add(Me.lbl_waitingorders)
        Me.Controls.Add(Me.dgv_completedorders)
        Me.Controls.Add(Me.flp_categories)
        Me.Controls.Add(Me.flp_neworder)
        Me.Controls.Add(Me.dgv_waitingorders)
        Me.Controls.Add(Me.pnl_transaction)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_createorder"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnl_transaction.ResumeLayout(False)
        Me.pnl_transaction.PerformLayout()
        Me.grp_ordertype.ResumeLayout(False)
        Me.grp_ordertype.PerformLayout()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgv_transaction, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgv_waitingorders, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgv_completedorders, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnl_transaction As System.Windows.Forms.Panel
    Friend WithEvents lbl_change As System.Windows.Forms.Label
    Friend WithEvents txt_change As System.Windows.Forms.TextBox
    Friend WithEvents lbl_cash As System.Windows.Forms.Label
    Friend WithEvents txt_cash As System.Windows.Forms.TextBox
    Friend WithEvents lbl_total As System.Windows.Forms.Label
    Friend WithEvents dgv_transaction As System.Windows.Forms.DataGridView
    Friend WithEvents txt_total As System.Windows.Forms.TextBox
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents btn_placeorder As System.Windows.Forms.Button
    Friend WithEvents dgv_waitingorders As System.Windows.Forms.DataGridView
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents PictureBox4 As System.Windows.Forms.PictureBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents flp_neworder As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flp_categories As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents grp_ordertype As System.Windows.Forms.GroupBox
    Friend WithEvents rbtn_takeout As System.Windows.Forms.RadioButton
    Friend WithEvents rbtn_dinein As System.Windows.Forms.RadioButton
    Friend WithEvents dgv_completedorders As System.Windows.Forms.DataGridView
    Friend WithEvents lbl_waitingorders As System.Windows.Forms.Label
    Friend WithEvents lbl_completedorders As System.Windows.Forms.Label
    Friend WithEvents btn_voidall As System.Windows.Forms.Button
    Friend WithEvents btn_logout As System.Windows.Forms.Button
End Class
