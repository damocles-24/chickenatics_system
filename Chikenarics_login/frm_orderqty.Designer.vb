<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_orderqty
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_orderqty))
        Me.pic_add = New System.Windows.Forms.PictureBox()
        Me.pic_minus = New System.Windows.Forms.PictureBox()
        Me.lbl_qty = New System.Windows.Forms.Label()
        Me.pic_productimage = New System.Windows.Forms.PictureBox()
        Me.btn_confirm = New System.Windows.Forms.Button()
        Me.lbl_productname = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.pic_add, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_minus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_productimage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pic_add
        '
        Me.pic_add.Image = CType(resources.GetObject("pic_add.Image"), System.Drawing.Image)
        Me.pic_add.Location = New System.Drawing.Point(337, 240)
        Me.pic_add.Name = "pic_add"
        Me.pic_add.Size = New System.Drawing.Size(62, 27)
        Me.pic_add.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_add.TabIndex = 0
        Me.pic_add.TabStop = False
        '
        'pic_minus
        '
        Me.pic_minus.Image = CType(resources.GetObject("pic_minus.Image"), System.Drawing.Image)
        Me.pic_minus.Location = New System.Drawing.Point(167, 240)
        Me.pic_minus.Name = "pic_minus"
        Me.pic_minus.Size = New System.Drawing.Size(62, 27)
        Me.pic_minus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_minus.TabIndex = 1
        Me.pic_minus.TabStop = False
        '
        'lbl_qty
        '
        Me.lbl_qty.AutoSize = True
        Me.lbl_qty.Font = New System.Drawing.Font("Segoe UI Black", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_qty.Location = New System.Drawing.Point(269, 235)
        Me.lbl_qty.Name = "lbl_qty"
        Me.lbl_qty.Size = New System.Drawing.Size(29, 32)
        Me.lbl_qty.TabIndex = 2
        Me.lbl_qty.Text = "0"
        '
        'pic_productimage
        '
        Me.pic_productimage.Location = New System.Drawing.Point(181, 35)
        Me.pic_productimage.Name = "pic_productimage"
        Me.pic_productimage.Size = New System.Drawing.Size(209, 153)
        Me.pic_productimage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_productimage.TabIndex = 3
        Me.pic_productimage.TabStop = False
        '
        'btn_confirm
        '
        Me.btn_confirm.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_confirm.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_confirm.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_confirm.ForeColor = System.Drawing.Color.White
        Me.btn_confirm.Location = New System.Drawing.Point(474, 343)
        Me.btn_confirm.Name = "btn_confirm"
        Me.btn_confirm.Size = New System.Drawing.Size(84, 35)
        Me.btn_confirm.TabIndex = 4
        Me.btn_confirm.Text = "CONFIRM"
        Me.btn_confirm.UseVisualStyleBackColor = False
        '
        'lbl_productname
        '
        Me.lbl_productname.AutoSize = True
        Me.lbl_productname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_productname.Location = New System.Drawing.Point(251, 202)
        Me.lbl_productname.Name = "lbl_productname"
        Me.lbl_productname.Size = New System.Drawing.Size(63, 21)
        Me.lbl_productname.TabIndex = 5
        Me.lbl_productname.Text = "ORDER"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Cooper Black", 15.0!)
        Me.Label2.Location = New System.Drawing.Point(233, 286)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(101, 23)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Quantity"
        '
        'frm_orderqty
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(570, 390)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lbl_productname)
        Me.Controls.Add(Me.btn_confirm)
        Me.Controls.Add(Me.pic_productimage)
        Me.Controls.Add(Me.lbl_qty)
        Me.Controls.Add(Me.pic_minus)
        Me.Controls.Add(Me.pic_add)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_orderqty"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.pic_add, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_minus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_productimage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pic_add As System.Windows.Forms.PictureBox
    Friend WithEvents pic_minus As System.Windows.Forms.PictureBox
    Friend WithEvents lbl_qty As System.Windows.Forms.Label
    Friend WithEvents pic_productimage As System.Windows.Forms.PictureBox
    Friend WithEvents btn_confirm As System.Windows.Forms.Button
    Friend WithEvents lbl_productname As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
End Class
