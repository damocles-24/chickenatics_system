<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_forgotpass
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_forgotpass))
        Me.btn_back2 = New System.Windows.Forms.Button()
        Me.btn_confirm = New System.Windows.Forms.Button()
        Me.txt_conpass = New System.Windows.Forms.TextBox()
        Me.txt_newpass = New System.Windows.Forms.TextBox()
        Me.lbl_conpass = New System.Windows.Forms.Label()
        Me.lbl_newpass = New System.Windows.Forms.Label()
        Me.pnl_forgotpass = New System.Windows.Forms.Panel()
        Me.pic_conpass = New System.Windows.Forms.PictureBox()
        Me.btn_finduser = New System.Windows.Forms.Button()
        Me.pic_logo1 = New System.Windows.Forms.PictureBox()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.btn_verify = New System.Windows.Forms.Button()
        Me.txt_answer = New System.Windows.Forms.TextBox()
        Me.cmb_secquestion = New System.Windows.Forms.ComboBox()
        Me.txt_username = New System.Windows.Forms.TextBox()
        Me.lbl_answer = New System.Windows.Forms.Label()
        Me.lbl_secquestion = New System.Windows.Forms.Label()
        Me.lbl_username = New System.Windows.Forms.Label()
        Me.pic_newpass = New System.Windows.Forms.PictureBox()
        Me.pnl_forgotpass.SuspendLayout()
        CType(Me.pic_conpass, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_logo1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_newpass, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_back2
        '
        Me.btn_back2.BackColor = System.Drawing.Color.Maroon
        Me.btn_back2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_back2.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_back2.ForeColor = System.Drawing.Color.White
        Me.btn_back2.Location = New System.Drawing.Point(1199, 682)
        Me.btn_back2.Name = "btn_back2"
        Me.btn_back2.Size = New System.Drawing.Size(108, 48)
        Me.btn_back2.TabIndex = 23
        Me.btn_back2.Text = "BACK"
        Me.btn_back2.UseVisualStyleBackColor = False
        Me.btn_back2.Visible = False
        '
        'btn_confirm
        '
        Me.btn_confirm.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_confirm.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_confirm.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btn_confirm.ForeColor = System.Drawing.Color.White
        Me.btn_confirm.Location = New System.Drawing.Point(598, 519)
        Me.btn_confirm.Name = "btn_confirm"
        Me.btn_confirm.Size = New System.Drawing.Size(123, 47)
        Me.btn_confirm.TabIndex = 24
        Me.btn_confirm.Text = "CONFIRM"
        Me.btn_confirm.UseVisualStyleBackColor = False
        Me.btn_confirm.Visible = False
        '
        'txt_conpass
        '
        Me.txt_conpass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_conpass.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.txt_conpass.Location = New System.Drawing.Point(474, 435)
        Me.txt_conpass.Name = "txt_conpass"
        Me.txt_conpass.Size = New System.Drawing.Size(369, 34)
        Me.txt_conpass.TabIndex = 23
        Me.txt_conpass.UseSystemPasswordChar = True
        Me.txt_conpass.Visible = False
        '
        'txt_newpass
        '
        Me.txt_newpass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_newpass.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.txt_newpass.Location = New System.Drawing.Point(475, 344)
        Me.txt_newpass.Name = "txt_newpass"
        Me.txt_newpass.Size = New System.Drawing.Size(369, 34)
        Me.txt_newpass.TabIndex = 22
        Me.txt_newpass.UseSystemPasswordChar = True
        Me.txt_newpass.Visible = False
        '
        'lbl_conpass
        '
        Me.lbl_conpass.AutoSize = True
        Me.lbl_conpass.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_conpass.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_conpass.Location = New System.Drawing.Point(472, 409)
        Me.lbl_conpass.Name = "lbl_conpass"
        Me.lbl_conpass.Size = New System.Drawing.Size(144, 16)
        Me.lbl_conpass.TabIndex = 9
        Me.lbl_conpass.Text = "Confirm Password:"
        Me.lbl_conpass.Visible = False
        '
        'lbl_newpass
        '
        Me.lbl_newpass.AutoSize = True
        Me.lbl_newpass.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_newpass.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_newpass.Location = New System.Drawing.Point(472, 319)
        Me.lbl_newpass.Name = "lbl_newpass"
        Me.lbl_newpass.Size = New System.Drawing.Size(117, 16)
        Me.lbl_newpass.TabIndex = 8
        Me.lbl_newpass.Text = "New Password:"
        Me.lbl_newpass.Visible = False
        '
        'pnl_forgotpass
        '
        Me.pnl_forgotpass.BackColor = System.Drawing.Color.LightGray
        Me.pnl_forgotpass.Controls.Add(Me.pic_newpass)
        Me.pnl_forgotpass.Controls.Add(Me.pic_conpass)
        Me.pnl_forgotpass.Controls.Add(Me.btn_back2)
        Me.pnl_forgotpass.Controls.Add(Me.btn_finduser)
        Me.pnl_forgotpass.Controls.Add(Me.txt_conpass)
        Me.pnl_forgotpass.Controls.Add(Me.lbl_newpass)
        Me.pnl_forgotpass.Controls.Add(Me.pic_logo1)
        Me.pnl_forgotpass.Controls.Add(Me.btn_confirm)
        Me.pnl_forgotpass.Controls.Add(Me.btn_back)
        Me.pnl_forgotpass.Controls.Add(Me.lbl_conpass)
        Me.pnl_forgotpass.Controls.Add(Me.btn_verify)
        Me.pnl_forgotpass.Controls.Add(Me.txt_newpass)
        Me.pnl_forgotpass.Controls.Add(Me.txt_answer)
        Me.pnl_forgotpass.Controls.Add(Me.cmb_secquestion)
        Me.pnl_forgotpass.Controls.Add(Me.txt_username)
        Me.pnl_forgotpass.Controls.Add(Me.lbl_answer)
        Me.pnl_forgotpass.Controls.Add(Me.lbl_secquestion)
        Me.pnl_forgotpass.Controls.Add(Me.lbl_username)
        Me.pnl_forgotpass.ForeColor = System.Drawing.Color.Black
        Me.pnl_forgotpass.Location = New System.Drawing.Point(2, 1)
        Me.pnl_forgotpass.Name = "pnl_forgotpass"
        Me.pnl_forgotpass.Size = New System.Drawing.Size(1386, 781)
        Me.pnl_forgotpass.TabIndex = 9
        '
        'pic_conpass
        '
        Me.pic_conpass.Image = CType(resources.GetObject("pic_conpass.Image"), System.Drawing.Image)
        Me.pic_conpass.Location = New System.Drawing.Point(850, 442)
        Me.pic_conpass.Name = "pic_conpass"
        Me.pic_conpass.Size = New System.Drawing.Size(27, 27)
        Me.pic_conpass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_conpass.TabIndex = 26
        Me.pic_conpass.TabStop = False
        '
        'btn_finduser
        '
        Me.btn_finduser.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_finduser.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_finduser.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_finduser.ForeColor = System.Drawing.Color.White
        Me.btn_finduser.Location = New System.Drawing.Point(850, 343)
        Me.btn_finduser.Name = "btn_finduser"
        Me.btn_finduser.Size = New System.Drawing.Size(113, 33)
        Me.btn_finduser.TabIndex = 22
        Me.btn_finduser.Text = "FIND"
        Me.btn_finduser.UseVisualStyleBackColor = False
        '
        'pic_logo1
        '
        Me.pic_logo1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pic_logo1.BackColor = System.Drawing.Color.Transparent
        Me.pic_logo1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pic_logo1.Image = CType(resources.GetObject("pic_logo1.Image"), System.Drawing.Image)
        Me.pic_logo1.Location = New System.Drawing.Point(541, 36)
        Me.pic_logo1.Name = "pic_logo1"
        Me.pic_logo1.Size = New System.Drawing.Size(266, 218)
        Me.pic_logo1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo1.TabIndex = 21
        Me.pic_logo1.TabStop = False
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.Maroon
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_back.ForeColor = System.Drawing.Color.White
        Me.btn_back.Location = New System.Drawing.Point(1199, 682)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(108, 48)
        Me.btn_back.TabIndex = 7
        Me.btn_back.Text = "Back"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'btn_verify
        '
        Me.btn_verify.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_verify.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_verify.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_verify.ForeColor = System.Drawing.Color.White
        Me.btn_verify.Location = New System.Drawing.Point(598, 606)
        Me.btn_verify.Name = "btn_verify"
        Me.btn_verify.Size = New System.Drawing.Size(123, 47)
        Me.btn_verify.TabIndex = 6
        Me.btn_verify.Text = "VERIFY"
        Me.btn_verify.UseVisualStyleBackColor = False
        '
        'txt_answer
        '
        Me.txt_answer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_answer.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.txt_answer.Location = New System.Drawing.Point(475, 519)
        Me.txt_answer.Name = "txt_answer"
        Me.txt_answer.Size = New System.Drawing.Size(369, 34)
        Me.txt_answer.TabIndex = 5
        Me.txt_answer.Visible = False
        '
        'cmb_secquestion
        '
        Me.cmb_secquestion.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.cmb_secquestion.FormattingEnabled = True
        Me.cmb_secquestion.Location = New System.Drawing.Point(475, 433)
        Me.cmb_secquestion.Name = "cmb_secquestion"
        Me.cmb_secquestion.Size = New System.Drawing.Size(369, 36)
        Me.cmb_secquestion.TabIndex = 4
        Me.cmb_secquestion.Visible = False
        '
        'txt_username
        '
        Me.txt_username.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_username.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.txt_username.Location = New System.Drawing.Point(475, 343)
        Me.txt_username.Name = "txt_username"
        Me.txt_username.Size = New System.Drawing.Size(369, 34)
        Me.txt_username.TabIndex = 3
        '
        'lbl_answer
        '
        Me.lbl_answer.AutoSize = True
        Me.lbl_answer.BackColor = System.Drawing.Color.Transparent
        Me.lbl_answer.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_answer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_answer.Location = New System.Drawing.Point(471, 500)
        Me.lbl_answer.Name = "lbl_answer"
        Me.lbl_answer.Size = New System.Drawing.Size(67, 16)
        Me.lbl_answer.TabIndex = 2
        Me.lbl_answer.Text = "Answer:"
        Me.lbl_answer.Visible = False
        '
        'lbl_secquestion
        '
        Me.lbl_secquestion.AutoSize = True
        Me.lbl_secquestion.BackColor = System.Drawing.Color.Transparent
        Me.lbl_secquestion.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_secquestion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_secquestion.Location = New System.Drawing.Point(471, 409)
        Me.lbl_secquestion.Name = "lbl_secquestion"
        Me.lbl_secquestion.Size = New System.Drawing.Size(141, 16)
        Me.lbl_secquestion.TabIndex = 1
        Me.lbl_secquestion.Text = "Security Question:"
        Me.lbl_secquestion.Visible = False
        '
        'lbl_username
        '
        Me.lbl_username.AutoSize = True
        Me.lbl_username.BackColor = System.Drawing.Color.Transparent
        Me.lbl_username.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_username.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_username.Location = New System.Drawing.Point(472, 319)
        Me.lbl_username.Name = "lbl_username"
        Me.lbl_username.Size = New System.Drawing.Size(84, 16)
        Me.lbl_username.TabIndex = 0
        Me.lbl_username.Text = "Username:"
        '
        'pic_newpass
        '
        Me.pic_newpass.Image = CType(resources.GetObject("pic_newpass.Image"), System.Drawing.Image)
        Me.pic_newpass.Location = New System.Drawing.Point(850, 353)
        Me.pic_newpass.Name = "pic_newpass"
        Me.pic_newpass.Size = New System.Drawing.Size(27, 27)
        Me.pic_newpass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_newpass.TabIndex = 27
        Me.pic_newpass.TabStop = False
        '
        'frm_forgotpass
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1386, 788)
        Me.Controls.Add(Me.pnl_forgotpass)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_forgotpass"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnl_forgotpass.ResumeLayout(False)
        Me.pnl_forgotpass.PerformLayout()
        CType(Me.pic_conpass, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_logo1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_newpass, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnl_forgotpass As System.Windows.Forms.Panel
    Friend WithEvents txt_answer As System.Windows.Forms.TextBox
    Friend WithEvents cmb_secquestion As System.Windows.Forms.ComboBox
    Friend WithEvents txt_username As System.Windows.Forms.TextBox
    Friend WithEvents lbl_answer As System.Windows.Forms.Label
    Friend WithEvents lbl_secquestion As System.Windows.Forms.Label
    Friend WithEvents lbl_username As System.Windows.Forms.Label
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents btn_verify As System.Windows.Forms.Button
    Friend WithEvents lbl_conpass As System.Windows.Forms.Label
    Friend WithEvents lbl_newpass As System.Windows.Forms.Label
    Friend WithEvents pic_logo1 As System.Windows.Forms.PictureBox
    Friend WithEvents btn_confirm As System.Windows.Forms.Button
    Friend WithEvents txt_conpass As System.Windows.Forms.TextBox
    Friend WithEvents txt_newpass As System.Windows.Forms.TextBox
    Friend WithEvents btn_finduser As System.Windows.Forms.Button
    Friend WithEvents btn_back2 As System.Windows.Forms.Button
    Friend WithEvents pic_conpass As System.Windows.Forms.PictureBox
    Friend WithEvents pic_newpass As System.Windows.Forms.PictureBox
End Class
