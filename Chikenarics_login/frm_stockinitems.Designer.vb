<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_stockinitems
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_stockinitems))
        Me.cmb_unit = New System.Windows.Forms.ComboBox()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.lbl_unit = New System.Windows.Forms.Label()
        Me.txt_quantity = New System.Windows.Forms.TextBox()
        Me.lbl_stockinqty = New System.Windows.Forms.Label()
        Me.btn_stockin = New System.Windows.Forms.Button()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.txt_supply = New System.Windows.Forms.TextBox()
        Me.lbl_ingredients = New System.Windows.Forms.Label()
        Me.txt_ingredients = New System.Windows.Forms.TextBox()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmb_unit
        '
        Me.cmb_unit.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.cmb_unit.FormattingEnabled = True
        Me.cmb_unit.Location = New System.Drawing.Point(542, 467)
        Me.cmb_unit.Name = "cmb_unit"
        Me.cmb_unit.Size = New System.Drawing.Size(266, 36)
        Me.cmb_unit.TabIndex = 34
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.Maroon
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_back.ForeColor = System.Drawing.Color.White
        Me.btn_back.Location = New System.Drawing.Point(1229, 716)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(123, 47)
        Me.btn_back.TabIndex = 30
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'lbl_unit
        '
        Me.lbl_unit.AutoSize = True
        Me.lbl_unit.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_unit.ForeColor = System.Drawing.Color.Black
        Me.lbl_unit.Location = New System.Drawing.Point(488, 480)
        Me.lbl_unit.Name = "lbl_unit"
        Me.lbl_unit.Size = New System.Drawing.Size(45, 16)
        Me.lbl_unit.TabIndex = 32
        Me.lbl_unit.Text = "Unit:"
        '
        'txt_quantity
        '
        Me.txt_quantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_quantity.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.txt_quantity.Location = New System.Drawing.Point(542, 382)
        Me.txt_quantity.Name = "txt_quantity"
        Me.txt_quantity.Size = New System.Drawing.Size(266, 34)
        Me.txt_quantity.TabIndex = 27
        '
        'lbl_stockinqty
        '
        Me.lbl_stockinqty.AutoSize = True
        Me.lbl_stockinqty.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_stockinqty.ForeColor = System.Drawing.Color.Black
        Me.lbl_stockinqty.Location = New System.Drawing.Point(460, 394)
        Me.lbl_stockinqty.Name = "lbl_stockinqty"
        Me.lbl_stockinqty.Size = New System.Drawing.Size(76, 16)
        Me.lbl_stockinqty.TabIndex = 31
        Me.lbl_stockinqty.Text = "Quantity:"
        '
        'btn_stockin
        '
        Me.btn_stockin.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_stockin.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_stockin.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btn_stockin.ForeColor = System.Drawing.Color.White
        Me.btn_stockin.Location = New System.Drawing.Point(622, 540)
        Me.btn_stockin.Name = "btn_stockin"
        Me.btn_stockin.Size = New System.Drawing.Size(123, 47)
        Me.btn_stockin.TabIndex = 29
        Me.btn_stockin.Text = "STOCK IN"
        Me.btn_stockin.UseVisualStyleBackColor = False
        '
        'pic_logo
        '
        Me.pic_logo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pic_logo.BackColor = System.Drawing.Color.Transparent
        Me.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(542, 0)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(266, 218)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 86
        Me.pic_logo.TabStop = False
        '
        'txt_supply
        '
        Me.txt_supply.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_supply.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.txt_supply.Location = New System.Drawing.Point(542, 302)
        Me.txt_supply.Name = "txt_supply"
        Me.txt_supply.Size = New System.Drawing.Size(266, 34)
        Me.txt_supply.TabIndex = 89
        '
        'lbl_ingredients
        '
        Me.lbl_ingredients.AutoSize = True
        Me.lbl_ingredients.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_ingredients.ForeColor = System.Drawing.Color.Black
        Me.lbl_ingredients.Location = New System.Drawing.Point(453, 314)
        Me.lbl_ingredients.Name = "lbl_ingredients"
        Me.lbl_ingredients.Size = New System.Drawing.Size(83, 16)
        Me.lbl_ingredients.TabIndex = 91
        Me.lbl_ingredients.Text = "Inventory:"
        '
        'txt_ingredients
        '
        Me.txt_ingredients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_ingredients.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Bold)
        Me.txt_ingredients.Location = New System.Drawing.Point(542, 302)
        Me.txt_ingredients.Name = "txt_ingredients"
        Me.txt_ingredients.Size = New System.Drawing.Size(266, 34)
        Me.txt_ingredients.TabIndex = 92
        '
        'frm_stockinitems
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1386, 788)
        Me.Controls.Add(Me.txt_ingredients)
        Me.Controls.Add(Me.lbl_ingredients)
        Me.Controls.Add(Me.txt_supply)
        Me.Controls.Add(Me.pic_logo)
        Me.Controls.Add(Me.cmb_unit)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.lbl_unit)
        Me.Controls.Add(Me.txt_quantity)
        Me.Controls.Add(Me.lbl_stockinqty)
        Me.Controls.Add(Me.btn_stockin)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_stockinitems"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmb_unit As System.Windows.Forms.ComboBox
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents lbl_unit As System.Windows.Forms.Label
    Friend WithEvents txt_quantity As System.Windows.Forms.TextBox
    Friend WithEvents lbl_stockinqty As System.Windows.Forms.Label
    Friend WithEvents btn_stockin As System.Windows.Forms.Button
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents txt_supply As System.Windows.Forms.TextBox
    Friend WithEvents lbl_ingredients As System.Windows.Forms.Label
    Friend WithEvents txt_ingredients As System.Windows.Forms.TextBox
End Class
