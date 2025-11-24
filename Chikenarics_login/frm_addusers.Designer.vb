<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_addusers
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_addusers))
        Me.lbl_createacc = New System.Windows.Forms.Label()
        Me.lbl_username = New System.Windows.Forms.Label()
        Me.lbl_barangay = New System.Windows.Forms.Label()
        Me.txt_confirmpass = New System.Windows.Forms.TextBox()
        Me.cmb_prov = New System.Windows.Forms.ComboBox()
        Me.lbl_lname = New System.Windows.Forms.Label()
        Me.lbl_password = New System.Windows.Forms.Label()
        Me.lbl_mname = New System.Windows.Forms.Label()
        Me.lbl_municipality = New System.Windows.Forms.Label()
        Me.cmb_mun = New System.Windows.Forms.ComboBox()
        Me.lbl_province = New System.Windows.Forms.Label()
        Me.txt_lname = New System.Windows.Forms.TextBox()
        Me.txt_username = New System.Windows.Forms.TextBox()
        Me.txt_mname = New System.Windows.Forms.TextBox()
        Me.cmb_brgy = New System.Windows.Forms.ComboBox()
        Me.txt_fname = New System.Windows.Forms.TextBox()
        Me.btn_adduser = New System.Windows.Forms.Button()
        Me.txt_password = New System.Windows.Forms.TextBox()
        Me.lbl_confirmpass = New System.Windows.Forms.Label()
        Me.lbl_fname = New System.Windows.Forms.Label()
        Me.lbl_role = New System.Windows.Forms.Label()
        Me.cmb_role = New System.Windows.Forms.ComboBox()
        Me.pnl_main = New System.Windows.Forms.Panel()
        Me.pic_conpass = New System.Windows.Forms.PictureBox()
        Me.pic_showpass = New System.Windows.Forms.PictureBox()
        Me.cmb_suffix = New System.Windows.Forms.ComboBox()
        Me.lbl_suffix = New System.Windows.Forms.Label()
        Me.pnl_header = New System.Windows.Forms.Panel()
        Me.pic_chickenatics = New System.Windows.Forms.PictureBox()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.pnl_main.SuspendLayout()
        CType(Me.pic_conpass, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_showpass, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnl_header.SuspendLayout()
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_createacc
        '
        Me.lbl_createacc.AutoSize = True
        Me.lbl_createacc.Font = New System.Drawing.Font("Cooper Black", 18.0!)
        Me.lbl_createacc.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_createacc.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lbl_createacc.Location = New System.Drawing.Point(610, 168)
        Me.lbl_createacc.Name = "lbl_createacc"
        Me.lbl_createacc.Size = New System.Drawing.Size(255, 27)
        Me.lbl_createacc.TabIndex = 3
        Me.lbl_createacc.Text = "CREATE ACCOUNT"
        Me.lbl_createacc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbl_username
        '
        Me.lbl_username.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_username.AutoSize = True
        Me.lbl_username.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_username.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_username.Location = New System.Drawing.Point(746, 257)
        Me.lbl_username.Name = "lbl_username"
        Me.lbl_username.Size = New System.Drawing.Size(85, 16)
        Me.lbl_username.TabIndex = 276
        Me.lbl_username.Text = "Username:"
        '
        'lbl_barangay
        '
        Me.lbl_barangay.AutoSize = True
        Me.lbl_barangay.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_barangay.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_barangay.Location = New System.Drawing.Point(332, 647)
        Me.lbl_barangay.Name = "lbl_barangay"
        Me.lbl_barangay.Size = New System.Drawing.Size(81, 16)
        Me.lbl_barangay.TabIndex = 292
        Me.lbl_barangay.Text = "Barangay:"
        '
        'txt_confirmpass
        '
        Me.txt_confirmpass.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txt_confirmpass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_confirmpass.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.txt_confirmpass.Location = New System.Drawing.Point(839, 385)
        Me.txt_confirmpass.Name = "txt_confirmpass"
        Me.txt_confirmpass.Size = New System.Drawing.Size(221, 25)
        Me.txt_confirmpass.TabIndex = 286
        Me.txt_confirmpass.UseSystemPasswordChar = True
        '
        'cmb_prov
        '
        Me.cmb_prov.DropDownHeight = 100
        Me.cmb_prov.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb_prov.FormattingEnabled = True
        Me.cmb_prov.IntegralHeight = False
        Me.cmb_prov.Location = New System.Drawing.Point(419, 525)
        Me.cmb_prov.MaxDropDownItems = 4
        Me.cmb_prov.Name = "cmb_prov"
        Me.cmb_prov.Size = New System.Drawing.Size(228, 25)
        Me.cmb_prov.TabIndex = 281
        '
        'lbl_lname
        '
        Me.lbl_lname.AutoSize = True
        Me.lbl_lname.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_lname.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_lname.Location = New System.Drawing.Point(324, 365)
        Me.lbl_lname.Name = "lbl_lname"
        Me.lbl_lname.Size = New System.Drawing.Size(89, 16)
        Me.lbl_lname.TabIndex = 288
        Me.lbl_lname.Text = "Last Name:"
        '
        'lbl_password
        '
        Me.lbl_password.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_password.AutoSize = True
        Me.lbl_password.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_password.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_password.Location = New System.Drawing.Point(751, 314)
        Me.lbl_password.Name = "lbl_password"
        Me.lbl_password.Size = New System.Drawing.Size(82, 16)
        Me.lbl_password.TabIndex = 277
        Me.lbl_password.Text = "Password:"
        '
        'lbl_mname
        '
        Me.lbl_mname.AutoSize = True
        Me.lbl_mname.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_mname.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_mname.Location = New System.Drawing.Point(304, 307)
        Me.lbl_mname.Name = "lbl_mname"
        Me.lbl_mname.Size = New System.Drawing.Size(109, 16)
        Me.lbl_mname.TabIndex = 290
        Me.lbl_mname.Text = "Middle Name:"
        '
        'lbl_municipality
        '
        Me.lbl_municipality.AutoSize = True
        Me.lbl_municipality.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_municipality.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_municipality.Location = New System.Drawing.Point(309, 587)
        Me.lbl_municipality.Name = "lbl_municipality"
        Me.lbl_municipality.Size = New System.Drawing.Size(104, 16)
        Me.lbl_municipality.TabIndex = 293
        Me.lbl_municipality.Text = "Municipality:"
        '
        'cmb_mun
        '
        Me.cmb_mun.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb_mun.FormattingEnabled = True
        Me.cmb_mun.Location = New System.Drawing.Point(419, 583)
        Me.cmb_mun.Name = "cmb_mun"
        Me.cmb_mun.Size = New System.Drawing.Size(228, 25)
        Me.cmb_mun.TabIndex = 282
        '
        'lbl_province
        '
        Me.lbl_province.AutoSize = True
        Me.lbl_province.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_province.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_province.Location = New System.Drawing.Point(337, 529)
        Me.lbl_province.Name = "lbl_province"
        Me.lbl_province.Size = New System.Drawing.Size(76, 16)
        Me.lbl_province.TabIndex = 291
        Me.lbl_province.Text = "Province:"
        '
        'txt_lname
        '
        Me.txt_lname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_lname.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_lname.Location = New System.Drawing.Point(419, 358)
        Me.txt_lname.Name = "txt_lname"
        Me.txt_lname.Size = New System.Drawing.Size(226, 25)
        Me.txt_lname.TabIndex = 280
        '
        'txt_username
        '
        Me.txt_username.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_username.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.txt_username.Location = New System.Drawing.Point(837, 254)
        Me.txt_username.Name = "txt_username"
        Me.txt_username.Size = New System.Drawing.Size(221, 25)
        Me.txt_username.TabIndex = 284
        '
        'txt_mname
        '
        Me.txt_mname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_mname.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_mname.Location = New System.Drawing.Point(419, 304)
        Me.txt_mname.Name = "txt_mname"
        Me.txt_mname.Size = New System.Drawing.Size(226, 25)
        Me.txt_mname.TabIndex = 278
        '
        'cmb_brgy
        '
        Me.cmb_brgy.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb_brgy.FormattingEnabled = True
        Me.cmb_brgy.Location = New System.Drawing.Point(419, 638)
        Me.cmb_brgy.Name = "cmb_brgy"
        Me.cmb_brgy.Size = New System.Drawing.Size(226, 25)
        Me.cmb_brgy.TabIndex = 283
        '
        'txt_fname
        '
        Me.txt_fname.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txt_fname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_fname.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_fname.Location = New System.Drawing.Point(417, 247)
        Me.txt_fname.Name = "txt_fname"
        Me.txt_fname.Size = New System.Drawing.Size(228, 25)
        Me.txt_fname.TabIndex = 275
        '
        'btn_adduser
        '
        Me.btn_adduser.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btn_adduser.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_adduser.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_adduser.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_adduser.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_adduser.ForeColor = System.Drawing.Color.White
        Me.btn_adduser.Location = New System.Drawing.Point(865, 433)
        Me.btn_adduser.Name = "btn_adduser"
        Me.btn_adduser.Size = New System.Drawing.Size(174, 36)
        Me.btn_adduser.TabIndex = 287
        Me.btn_adduser.Text = "SIGNUP"
        Me.btn_adduser.UseVisualStyleBackColor = False
        '
        'txt_password
        '
        Me.txt_password.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_password.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.txt_password.Location = New System.Drawing.Point(839, 311)
        Me.txt_password.Name = "txt_password"
        Me.txt_password.Size = New System.Drawing.Size(221, 25)
        Me.txt_password.TabIndex = 285
        Me.txt_password.UseSystemPasswordChar = True
        '
        'lbl_confirmpass
        '
        Me.lbl_confirmpass.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_confirmpass.AutoSize = True
        Me.lbl_confirmpass.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_confirmpass.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_confirmpass.Location = New System.Drawing.Point(686, 388)
        Me.lbl_confirmpass.Name = "lbl_confirmpass"
        Me.lbl_confirmpass.Size = New System.Drawing.Size(147, 16)
        Me.lbl_confirmpass.TabIndex = 279
        Me.lbl_confirmpass.Text = "Confirm Password:"
        '
        'lbl_fname
        '
        Me.lbl_fname.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_fname.AutoSize = True
        Me.lbl_fname.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_fname.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_fname.Location = New System.Drawing.Point(322, 250)
        Me.lbl_fname.Name = "lbl_fname"
        Me.lbl_fname.Size = New System.Drawing.Size(91, 16)
        Me.lbl_fname.TabIndex = 274
        Me.lbl_fname.Text = "First Name:"
        '
        'lbl_role
        '
        Me.lbl_role.AutoSize = True
        Me.lbl_role.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_role.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_role.Location = New System.Drawing.Point(367, 471)
        Me.lbl_role.Name = "lbl_role"
        Me.lbl_role.Size = New System.Drawing.Size(46, 16)
        Me.lbl_role.TabIndex = 296
        Me.lbl_role.Text = "Role:"
        '
        'cmb_role
        '
        Me.cmb_role.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb_role.FormattingEnabled = True
        Me.cmb_role.Location = New System.Drawing.Point(419, 466)
        Me.cmb_role.Name = "cmb_role"
        Me.cmb_role.Size = New System.Drawing.Size(228, 25)
        Me.cmb_role.TabIndex = 297
        '
        'pnl_main
        '
        Me.pnl_main.BackColor = System.Drawing.Color.LightGray
        Me.pnl_main.Controls.Add(Me.pic_conpass)
        Me.pnl_main.Controls.Add(Me.pic_showpass)
        Me.pnl_main.Controls.Add(Me.cmb_suffix)
        Me.pnl_main.Controls.Add(Me.lbl_suffix)
        Me.pnl_main.Controls.Add(Me.lbl_createacc)
        Me.pnl_main.Controls.Add(Me.pnl_header)
        Me.pnl_main.Controls.Add(Me.cmb_role)
        Me.pnl_main.Controls.Add(Me.lbl_role)
        Me.pnl_main.Controls.Add(Me.lbl_fname)
        Me.pnl_main.Controls.Add(Me.lbl_confirmpass)
        Me.pnl_main.Controls.Add(Me.txt_password)
        Me.pnl_main.Controls.Add(Me.btn_adduser)
        Me.pnl_main.Controls.Add(Me.txt_fname)
        Me.pnl_main.Controls.Add(Me.cmb_brgy)
        Me.pnl_main.Controls.Add(Me.txt_mname)
        Me.pnl_main.Controls.Add(Me.txt_username)
        Me.pnl_main.Controls.Add(Me.txt_lname)
        Me.pnl_main.Controls.Add(Me.lbl_province)
        Me.pnl_main.Controls.Add(Me.cmb_mun)
        Me.pnl_main.Controls.Add(Me.lbl_municipality)
        Me.pnl_main.Controls.Add(Me.lbl_mname)
        Me.pnl_main.Controls.Add(Me.lbl_password)
        Me.pnl_main.Controls.Add(Me.btn_back)
        Me.pnl_main.Controls.Add(Me.lbl_lname)
        Me.pnl_main.Controls.Add(Me.cmb_prov)
        Me.pnl_main.Controls.Add(Me.txt_confirmpass)
        Me.pnl_main.Controls.Add(Me.lbl_barangay)
        Me.pnl_main.Controls.Add(Me.lbl_username)
        Me.pnl_main.Location = New System.Drawing.Point(-2, -3)
        Me.pnl_main.Name = "pnl_main"
        Me.pnl_main.Size = New System.Drawing.Size(1390, 791)
        Me.pnl_main.TabIndex = 2
        '
        'pic_conpass
        '
        Me.pic_conpass.Image = CType(resources.GetObject("pic_conpass.Image"), System.Drawing.Image)
        Me.pic_conpass.Location = New System.Drawing.Point(1066, 385)
        Me.pic_conpass.Name = "pic_conpass"
        Me.pic_conpass.Size = New System.Drawing.Size(27, 27)
        Me.pic_conpass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_conpass.TabIndex = 303
        Me.pic_conpass.TabStop = False
        '
        'pic_showpass
        '
        Me.pic_showpass.Image = CType(resources.GetObject("pic_showpass.Image"), System.Drawing.Image)
        Me.pic_showpass.Location = New System.Drawing.Point(1066, 311)
        Me.pic_showpass.Name = "pic_showpass"
        Me.pic_showpass.Size = New System.Drawing.Size(27, 27)
        Me.pic_showpass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_showpass.TabIndex = 302
        Me.pic_showpass.TabStop = False
        '
        'cmb_suffix
        '
        Me.cmb_suffix.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb_suffix.FormattingEnabled = True
        Me.cmb_suffix.Location = New System.Drawing.Point(421, 408)
        Me.cmb_suffix.Name = "cmb_suffix"
        Me.cmb_suffix.Size = New System.Drawing.Size(228, 25)
        Me.cmb_suffix.TabIndex = 301
        '
        'lbl_suffix
        '
        Me.lbl_suffix.AutoSize = True
        Me.lbl_suffix.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_suffix.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_suffix.Location = New System.Drawing.Point(356, 413)
        Me.lbl_suffix.Name = "lbl_suffix"
        Me.lbl_suffix.Size = New System.Drawing.Size(57, 16)
        Me.lbl_suffix.TabIndex = 300
        Me.lbl_suffix.Text = "Suffix:"
        '
        'pnl_header
        '
        Me.pnl_header.BackColor = System.Drawing.Color.Black
        Me.pnl_header.Controls.Add(Me.pic_chickenatics)
        Me.pnl_header.Location = New System.Drawing.Point(0, 0)
        Me.pnl_header.Name = "pnl_header"
        Me.pnl_header.Size = New System.Drawing.Size(1408, 133)
        Me.pnl_header.TabIndex = 298
        '
        'pic_chickenatics
        '
        Me.pic_chickenatics.Image = CType(resources.GetObject("pic_chickenatics.Image"), System.Drawing.Image)
        Me.pic_chickenatics.Location = New System.Drawing.Point(337, 3)
        Me.pic_chickenatics.Name = "pic_chickenatics"
        Me.pic_chickenatics.Size = New System.Drawing.Size(781, 127)
        Me.pic_chickenatics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_chickenatics.TabIndex = 5
        Me.pic_chickenatics.TabStop = False
        '
        'btn_back
        '
        Me.btn_back.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btn_back.BackColor = System.Drawing.Color.Maroon
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_back.ForeColor = System.Drawing.Color.White
        Me.btn_back.Location = New System.Drawing.Point(1241, 709)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(110, 51)
        Me.btn_back.TabIndex = 289
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'frm_addusers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1386, 788)
        Me.Controls.Add(Me.pnl_main)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_addusers"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnl_main.ResumeLayout(False)
        Me.pnl_main.PerformLayout()
        CType(Me.pic_conpass, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_showpass, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnl_header.ResumeLayout(False)
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lbl_createacc As System.Windows.Forms.Label
    Friend WithEvents lbl_username As System.Windows.Forms.Label
    Friend WithEvents lbl_barangay As System.Windows.Forms.Label
    Friend WithEvents txt_confirmpass As System.Windows.Forms.TextBox
    Friend WithEvents cmb_prov As System.Windows.Forms.ComboBox
    Friend WithEvents lbl_lname As System.Windows.Forms.Label
    Friend WithEvents lbl_password As System.Windows.Forms.Label
    Friend WithEvents lbl_mname As System.Windows.Forms.Label
    Friend WithEvents lbl_municipality As System.Windows.Forms.Label
    Friend WithEvents cmb_mun As System.Windows.Forms.ComboBox
    Friend WithEvents lbl_province As System.Windows.Forms.Label
    Friend WithEvents txt_lname As System.Windows.Forms.TextBox
    Friend WithEvents txt_username As System.Windows.Forms.TextBox
    Friend WithEvents txt_mname As System.Windows.Forms.TextBox
    Friend WithEvents cmb_brgy As System.Windows.Forms.ComboBox
    Friend WithEvents txt_fname As System.Windows.Forms.TextBox
    Friend WithEvents btn_adduser As System.Windows.Forms.Button
    Friend WithEvents txt_password As System.Windows.Forms.TextBox
    Friend WithEvents lbl_confirmpass As System.Windows.Forms.Label
    Friend WithEvents lbl_fname As System.Windows.Forms.Label
    Friend WithEvents lbl_role As System.Windows.Forms.Label
    Friend WithEvents cmb_role As System.Windows.Forms.ComboBox
    Friend WithEvents pnl_main As System.Windows.Forms.Panel
    Friend WithEvents pnl_header As System.Windows.Forms.Panel
    Friend WithEvents pic_chickenatics As System.Windows.Forms.PictureBox
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents lbl_suffix As System.Windows.Forms.Label
    Friend WithEvents cmb_suffix As System.Windows.Forms.ComboBox
    Friend WithEvents pic_conpass As System.Windows.Forms.PictureBox
    Friend WithEvents pic_showpass As System.Windows.Forms.PictureBox
End Class
