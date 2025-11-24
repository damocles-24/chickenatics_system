<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_userlogs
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_userlogs))
        Me.pnl_header = New System.Windows.Forms.Panel()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.pic_chickenatics = New System.Windows.Forms.PictureBox()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.txt_search = New System.Windows.Forms.TextBox()
        Me.cmb_role = New System.Windows.Forms.ComboBox()
        Me.lst_userlogs = New System.Windows.Forms.ListView()
        Me.lbl_role = New System.Windows.Forms.Label()
        Me.lbl_date = New System.Windows.Forms.Label()
        Me.dtp_date = New System.Windows.Forms.DateTimePicker()
        Me.tmr_refresh = New System.Windows.Forms.Timer(Me.components)
        Me.pnl_header.SuspendLayout
        CType(Me.pic_chickenatics,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.pic_logo,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'pnl_header
        '
        Me.pnl_header.BackColor = System.Drawing.Color.Black
        Me.pnl_header.Controls.Add(Me.btn_back)
        Me.pnl_header.Controls.Add(Me.pic_chickenatics)
        Me.pnl_header.Controls.Add(Me.pic_logo)
        Me.pnl_header.Location = New System.Drawing.Point(0, -2)
        Me.pnl_header.Name = "pnl_header"
        Me.pnl_header.Size = New System.Drawing.Size(1367, 144)
        Me.pnl_header.TabIndex = 1
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.White
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btn_back.ForeColor = System.Drawing.Color.Black
        Me.btn_back.Location = New System.Drawing.Point(1265, 104)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(99, 37)
        Me.btn_back.TabIndex = 30
        Me.btn_back.Text = "Back"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'pic_chickenatics
        '
        Me.pic_chickenatics.Image = CType(resources.GetObject("pic_chickenatics.Image"), System.Drawing.Image)
        Me.pic_chickenatics.Location = New System.Drawing.Point(411, 12)
        Me.pic_chickenatics.Name = "pic_chickenatics"
        Me.pic_chickenatics.Size = New System.Drawing.Size(474, 120)
        Me.pic_chickenatics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_chickenatics.TabIndex = 6
        Me.pic_chickenatics.TabStop = False
        '
        'pic_logo
        '
        Me.pic_logo.BackColor = System.Drawing.Color.Black
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(0, 0)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(180, 142)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 3
        Me.pic_logo.TabStop = False
        '
        'txt_search
        '
        Me.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_search.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.txt_search.Location = New System.Drawing.Point(12, 175)
        Me.txt_search.Name = "txt_search"
        Me.txt_search.Size = New System.Drawing.Size(344, 27)
        Me.txt_search.TabIndex = 25
        Me.txt_search.Text = " Search:  "
        '
        'cmb_role
        '
        Me.cmb_role.DropDownHeight = 108
        Me.cmb_role.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.cmb_role.FormattingEnabled = True
        Me.cmb_role.IntegralHeight = False
        Me.cmb_role.Location = New System.Drawing.Point(493, 174)
        Me.cmb_role.Name = "cmb_role"
        Me.cmb_role.Size = New System.Drawing.Size(146, 28)
        Me.cmb_role.TabIndex = 28
        '
        'lst_userlogs
        '
        Me.lst_userlogs.BackColor = System.Drawing.Color.White
        Me.lst_userlogs.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lst_userlogs.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lst_userlogs.ForeColor = System.Drawing.Color.Black
        Me.lst_userlogs.FullRowSelect = True
        Me.lst_userlogs.GridLines = True
        Me.lst_userlogs.HideSelection = False
        Me.lst_userlogs.Location = New System.Drawing.Point(12, 217)
        Me.lst_userlogs.MultiSelect = False
        Me.lst_userlogs.Name = "lst_userlogs"
        Me.lst_userlogs.OwnerDraw = True
        Me.lst_userlogs.Size = New System.Drawing.Size(1342, 562)
        Me.lst_userlogs.TabIndex = 29
        Me.lst_userlogs.UseCompatibleStateImageBehavior = False
        Me.lst_userlogs.View = System.Windows.Forms.View.Details
        '
        'lbl_role
        '
        Me.lbl_role.AutoSize = True
        Me.lbl_role.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_role.Location = New System.Drawing.Point(443, 179)
        Me.lbl_role.Name = "lbl_role"
        Me.lbl_role.Size = New System.Drawing.Size(44, 20)
        Me.lbl_role.TabIndex = 30
        Me.lbl_role.Text = "Role:"
        '
        'lbl_date
        '
        Me.lbl_date.AutoSize = True
        Me.lbl_date.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_date.Location = New System.Drawing.Point(741, 177)
        Me.lbl_date.Name = "lbl_date"
        Me.lbl_date.Size = New System.Drawing.Size(46, 20)
        Me.lbl_date.TabIndex = 32
        Me.lbl_date.Text = "Date:"
        '
        'dtp_date
        '
        Me.dtp_date.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtp_date.Location = New System.Drawing.Point(793, 177)
        Me.dtp_date.Name = "dtp_date"
        Me.dtp_date.Size = New System.Drawing.Size(200, 23)
        Me.dtp_date.TabIndex = 35
        '
        'tmr_refresh
        '
        '
        'frm_userlogs
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.dtp_date)
        Me.Controls.Add(Me.lbl_date)
        Me.Controls.Add(Me.lbl_role)
        Me.Controls.Add(Me.lst_userlogs)
        Me.Controls.Add(Me.cmb_role)
        Me.Controls.Add(Me.txt_search)
        Me.Controls.Add(Me.pnl_header)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.Name = "frm_userlogs"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnl_header.ResumeLayout(false)
        CType(Me.pic_chickenatics,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.pic_logo,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
    Friend WithEvents pnl_header As System.Windows.Forms.Panel
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents pic_chickenatics As System.Windows.Forms.PictureBox
    Friend WithEvents txt_search As System.Windows.Forms.TextBox
    Friend WithEvents cmb_role As System.Windows.Forms.ComboBox
    Friend WithEvents lst_userlogs As System.Windows.Forms.ListView
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents lbl_role As System.Windows.Forms.Label
    Friend WithEvents lbl_date As System.Windows.Forms.Label
    Friend WithEvents dtp_date As System.Windows.Forms.DateTimePicker
    Friend WithEvents tmr_refresh As System.Windows.Forms.Timer
End Class
