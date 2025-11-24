<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_login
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_login))
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.btn_login = New System.Windows.Forms.Button()
        Me.lbl_forgotpass = New System.Windows.Forms.LinkLabel()
        Me.txt_username = New System.Windows.Forms.TextBox()
        Me.lbl_password = New System.Windows.Forms.Label()
        Me.lbl_username = New System.Windows.Forms.Label()
        Me.txt_password = New System.Windows.Forms.TextBox()
        Me.pic_showpass = New System.Windows.Forms.PictureBox()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_showpass, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pic_logo
        '
        Me.pic_logo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pic_logo.BackColor = System.Drawing.Color.Transparent
        Me.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pic_logo.Enabled = False
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(106, 12)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(187, 159)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 20
        Me.pic_logo.TabStop = False
        '
        'btn_login
        '
        Me.btn_login.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btn_login.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_login.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_login.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_login.ForeColor = System.Drawing.Color.White
        Me.btn_login.Location = New System.Drawing.Point(139, 349)
        Me.btn_login.Name = "btn_login"
        Me.btn_login.Size = New System.Drawing.Size(132, 33)
        Me.btn_login.TabIndex = 17
        Me.btn_login.Text = "LOGIN"
        Me.btn_login.UseVisualStyleBackColor = False
        '
        'lbl_forgotpass
        '
        Me.lbl_forgotpass.ActiveLinkColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbl_forgotpass.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_forgotpass.AutoSize = True
        Me.lbl_forgotpass.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_forgotpass.LinkColor = System.Drawing.Color.RoyalBlue
        Me.lbl_forgotpass.Location = New System.Drawing.Point(158, 314)
        Me.lbl_forgotpass.Name = "lbl_forgotpass"
        Me.lbl_forgotpass.Size = New System.Drawing.Size(95, 15)
        Me.lbl_forgotpass.TabIndex = 18
        Me.lbl_forgotpass.TabStop = True
        Me.lbl_forgotpass.Text = "Forgot Password"
        Me.lbl_forgotpass.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'txt_username
        '
        Me.txt_username.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txt_username.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_username.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_username.Location = New System.Drawing.Point(119, 196)
        Me.txt_username.Name = "txt_username"
        Me.txt_username.Size = New System.Drawing.Size(165, 25)
        Me.txt_username.TabIndex = 12
        '
        'lbl_password
        '
        Me.lbl_password.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_password.AutoSize = True
        Me.lbl_password.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_password.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_password.Location = New System.Drawing.Point(31, 273)
        Me.lbl_password.Name = "lbl_password"
        Me.lbl_password.Size = New System.Drawing.Size(82, 16)
        Me.lbl_password.TabIndex = 14
        Me.lbl_password.Text = "Password:"
        '
        'lbl_username
        '
        Me.lbl_username.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_username.AutoSize = True
        Me.lbl_username.BackColor = System.Drawing.Color.Transparent
        Me.lbl_username.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_username.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_username.Location = New System.Drawing.Point(31, 199)
        Me.lbl_username.Name = "lbl_username"
        Me.lbl_username.Size = New System.Drawing.Size(85, 16)
        Me.lbl_username.TabIndex = 13
        Me.lbl_username.Text = "Username:"
        '
        'txt_password
        '
        Me.txt_password.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txt_password.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_password.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.txt_password.Location = New System.Drawing.Point(119, 268)
        Me.txt_password.Name = "txt_password"
        Me.txt_password.Size = New System.Drawing.Size(165, 25)
        Me.txt_password.TabIndex = 15
        Me.txt_password.UseSystemPasswordChar = True
        '
        'pic_showpass
        '
        Me.pic_showpass.Image = CType(resources.GetObject("pic_showpass.Image"), System.Drawing.Image)
        Me.pic_showpass.Location = New System.Drawing.Point(290, 266)
        Me.pic_showpass.Name = "pic_showpass"
        Me.pic_showpass.Size = New System.Drawing.Size(27, 27)
        Me.pic_showpass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_showpass.TabIndex = 21
        Me.pic_showpass.TabStop = False
        '
        'frm_login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(396, 430)
        Me.Controls.Add(Me.pic_showpass)
        Me.Controls.Add(Me.pic_logo)
        Me.Controls.Add(Me.btn_login)
        Me.Controls.Add(Me.lbl_forgotpass)
        Me.Controls.Add(Me.txt_username)
        Me.Controls.Add(Me.lbl_password)
        Me.Controls.Add(Me.lbl_username)
        Me.Controls.Add(Me.txt_password)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(5, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_showpass, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents btn_login As System.Windows.Forms.Button
    Friend WithEvents lbl_forgotpass As System.Windows.Forms.LinkLabel
    Friend WithEvents txt_username As System.Windows.Forms.TextBox
    Friend WithEvents lbl_password As System.Windows.Forms.Label
    Friend WithEvents lbl_username As System.Windows.Forms.Label
    Friend WithEvents txt_password As System.Windows.Forms.TextBox
    Friend WithEvents pic_showpass As System.Windows.Forms.PictureBox

End Class
