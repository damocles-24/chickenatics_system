<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_stockoutitems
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_stockoutitems))
        Me.lbl_reason = New System.Windows.Forms.Label()
        Me.cmb_unit = New System.Windows.Forms.ComboBox()
        Me.cmb_ingredients = New System.Windows.Forms.ComboBox()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.lbl_unit = New System.Windows.Forms.Label()
        Me.txt_quantity = New System.Windows.Forms.TextBox()
        Me.lbl_stockinqty = New System.Windows.Forms.Label()
        Me.btn_stockout = New System.Windows.Forms.Button()
        Me.lbl_ingredients = New System.Windows.Forms.Label()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.txt_reason = New System.Windows.Forms.TextBox()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_reason
        '
        Me.lbl_reason.AutoSize = True
        Me.lbl_reason.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_reason.ForeColor = System.Drawing.Color.Black
        Me.lbl_reason.Location = New System.Drawing.Point(469, 553)
        Me.lbl_reason.Name = "lbl_reason"
        Me.lbl_reason.Size = New System.Drawing.Size(66, 16)
        Me.lbl_reason.TabIndex = 84
        Me.lbl_reason.Text = "Reason:"
        '
        'cmb_unit
        '
        Me.cmb_unit.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.cmb_unit.FormattingEnabled = True
        Me.cmb_unit.Location = New System.Drawing.Point(541, 457)
        Me.cmb_unit.Name = "cmb_unit"
        Me.cmb_unit.Size = New System.Drawing.Size(275, 36)
        Me.cmb_unit.TabIndex = 82
        '
        'cmb_ingredients
        '
        Me.cmb_ingredients.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.cmb_ingredients.FormattingEnabled = True
        Me.cmb_ingredients.Location = New System.Drawing.Point(542, 299)
        Me.cmb_ingredients.Name = "cmb_ingredients"
        Me.cmb_ingredients.Size = New System.Drawing.Size(275, 36)
        Me.cmb_ingredients.Sorted = True
        Me.cmb_ingredients.TabIndex = 81
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.Maroon
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_back.ForeColor = System.Drawing.Color.White
        Me.btn_back.Location = New System.Drawing.Point(1215, 682)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(123, 47)
        Me.btn_back.TabIndex = 78
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'lbl_unit
        '
        Me.lbl_unit.AutoSize = True
        Me.lbl_unit.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_unit.ForeColor = System.Drawing.Color.Black
        Me.lbl_unit.Location = New System.Drawing.Point(489, 470)
        Me.lbl_unit.Name = "lbl_unit"
        Me.lbl_unit.Size = New System.Drawing.Size(45, 16)
        Me.lbl_unit.TabIndex = 80
        Me.lbl_unit.Text = "Unit:"
        '
        'txt_quantity
        '
        Me.txt_quantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_quantity.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.txt_quantity.Location = New System.Drawing.Point(541, 376)
        Me.txt_quantity.Name = "txt_quantity"
        Me.txt_quantity.Size = New System.Drawing.Size(275, 34)
        Me.txt_quantity.TabIndex = 75
        '
        'lbl_stockinqty
        '
        Me.lbl_stockinqty.AutoSize = True
        Me.lbl_stockinqty.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_stockinqty.ForeColor = System.Drawing.Color.Black
        Me.lbl_stockinqty.Location = New System.Drawing.Point(459, 388)
        Me.lbl_stockinqty.Name = "lbl_stockinqty"
        Me.lbl_stockinqty.Size = New System.Drawing.Size(76, 16)
        Me.lbl_stockinqty.TabIndex = 79
        Me.lbl_stockinqty.Text = "Quantity:"
        '
        'btn_stockout
        '
        Me.btn_stockout.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_stockout.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_stockout.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btn_stockout.ForeColor = System.Drawing.Color.White
        Me.btn_stockout.Location = New System.Drawing.Point(624, 627)
        Me.btn_stockout.Name = "btn_stockout"
        Me.btn_stockout.Size = New System.Drawing.Size(117, 41)
        Me.btn_stockout.TabIndex = 77
        Me.btn_stockout.Text = "STOCK OUT"
        Me.btn_stockout.UseVisualStyleBackColor = False
        '
        'lbl_ingredients
        '
        Me.lbl_ingredients.AutoSize = True
        Me.lbl_ingredients.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_ingredients.ForeColor = System.Drawing.Color.Black
        Me.lbl_ingredients.Location = New System.Drawing.Point(448, 312)
        Me.lbl_ingredients.Name = "lbl_ingredients"
        Me.lbl_ingredients.Size = New System.Drawing.Size(83, 16)
        Me.lbl_ingredients.TabIndex = 76
        Me.lbl_ingredients.Text = "Inventory:"
        '
        'pic_logo
        '
        Me.pic_logo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pic_logo.BackColor = System.Drawing.Color.Transparent
        Me.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(550, 55)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(266, 218)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 85
        Me.pic_logo.TabStop = False
        '
        'txt_reason
        '
        Me.txt_reason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_reason.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.txt_reason.Location = New System.Drawing.Point(542, 541)
        Me.txt_reason.Name = "txt_reason"
        Me.txt_reason.Size = New System.Drawing.Size(275, 34)
        Me.txt_reason.TabIndex = 83
        '
        'frm_stockoutitems
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1386, 788)
        Me.Controls.Add(Me.pic_logo)
        Me.Controls.Add(Me.txt_reason)
        Me.Controls.Add(Me.lbl_reason)
        Me.Controls.Add(Me.cmb_unit)
        Me.Controls.Add(Me.cmb_ingredients)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.lbl_unit)
        Me.Controls.Add(Me.txt_quantity)
        Me.Controls.Add(Me.lbl_stockinqty)
        Me.Controls.Add(Me.btn_stockout)
        Me.Controls.Add(Me.lbl_ingredients)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_stockoutitems"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbl_reason As System.Windows.Forms.Label
    Friend WithEvents cmb_unit As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_ingredients As System.Windows.Forms.ComboBox
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents lbl_unit As System.Windows.Forms.Label
    Friend WithEvents txt_quantity As System.Windows.Forms.TextBox
    Friend WithEvents lbl_stockinqty As System.Windows.Forms.Label
    Friend WithEvents btn_stockout As System.Windows.Forms.Button
    Friend WithEvents lbl_ingredients As System.Windows.Forms.Label
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents txt_reason As System.Windows.Forms.TextBox
End Class
