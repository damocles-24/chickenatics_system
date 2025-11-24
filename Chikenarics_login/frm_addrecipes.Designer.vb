<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_addrecipes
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_addrecipes))
        Me.cmb_product_id = New System.Windows.Forms.ComboBox()
        Me.cmb_raw_id = New System.Windows.Forms.ComboBox()
        Me.txt_qtyneeded = New System.Windows.Forms.TextBox()
        Me.cmb_units = New System.Windows.Forms.ComboBox()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.lbl_products = New System.Windows.Forms.Label()
        Me.lbl_ingredients = New System.Windows.Forms.Label()
        Me.lbl_quantity = New System.Windows.Forms.Label()
        Me.lbl_unit = New System.Windows.Forms.Label()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btn_save = New System.Windows.Forms.Button()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmb_product_id
        '
        Me.cmb_product_id.BackColor = System.Drawing.Color.White
        Me.cmb_product_id.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.cmb_product_id.FormattingEnabled = True
        Me.cmb_product_id.Location = New System.Drawing.Point(535, 328)
        Me.cmb_product_id.Name = "cmb_product_id"
        Me.cmb_product_id.Size = New System.Drawing.Size(287, 45)
        Me.cmb_product_id.TabIndex = 0
        '
        'cmb_raw_id
        '
        Me.cmb_raw_id.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.cmb_raw_id.FormattingEnabled = True
        Me.cmb_raw_id.Location = New System.Drawing.Point(535, 428)
        Me.cmb_raw_id.Name = "cmb_raw_id"
        Me.cmb_raw_id.Size = New System.Drawing.Size(287, 45)
        Me.cmb_raw_id.TabIndex = 1
        '
        'txt_qtyneeded
        '
        Me.txt_qtyneeded.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_qtyneeded.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.txt_qtyneeded.Location = New System.Drawing.Point(535, 529)
        Me.txt_qtyneeded.Name = "txt_qtyneeded"
        Me.txt_qtyneeded.Size = New System.Drawing.Size(287, 43)
        Me.txt_qtyneeded.TabIndex = 2
        '
        'cmb_units
        '
        Me.cmb_units.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.cmb_units.FormattingEnabled = True
        Me.cmb_units.Location = New System.Drawing.Point(534, 626)
        Me.cmb_units.Name = "cmb_units"
        Me.cmb_units.Size = New System.Drawing.Size(287, 45)
        Me.cmb_units.TabIndex = 3
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.Firebrick
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_back.ForeColor = System.Drawing.Color.White
        Me.btn_back.Location = New System.Drawing.Point(1237, 694)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(117, 50)
        Me.btn_back.TabIndex = 33
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'lbl_products
        '
        Me.lbl_products.AutoSize = True
        Me.lbl_products.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_products.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_products.Location = New System.Drawing.Point(531, 309)
        Me.lbl_products.Name = "lbl_products"
        Me.lbl_products.Size = New System.Drawing.Size(71, 16)
        Me.lbl_products.TabIndex = 33
        Me.lbl_products.Text = "Products"
        '
        'lbl_ingredients
        '
        Me.lbl_ingredients.AutoSize = True
        Me.lbl_ingredients.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_ingredients.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_ingredients.Location = New System.Drawing.Point(531, 409)
        Me.lbl_ingredients.Name = "lbl_ingredients"
        Me.lbl_ingredients.Size = New System.Drawing.Size(89, 16)
        Me.lbl_ingredients.TabIndex = 34
        Me.lbl_ingredients.Text = "Ingredients"
        '
        'lbl_quantity
        '
        Me.lbl_quantity.AutoSize = True
        Me.lbl_quantity.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_quantity.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_quantity.Location = New System.Drawing.Point(531, 510)
        Me.lbl_quantity.Name = "lbl_quantity"
        Me.lbl_quantity.Size = New System.Drawing.Size(131, 16)
        Me.lbl_quantity.TabIndex = 35
        Me.lbl_quantity.Text = "Quantity Needed"
        '
        'lbl_unit
        '
        Me.lbl_unit.AutoSize = True
        Me.lbl_unit.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_unit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_unit.Location = New System.Drawing.Point(532, 607)
        Me.lbl_unit.Name = "lbl_unit"
        Me.lbl_unit.Size = New System.Drawing.Size(40, 16)
        Me.lbl_unit.TabIndex = 36
        Me.lbl_unit.Text = "Unit"
        '
        'pic_logo
        '
        Me.pic_logo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pic_logo.BackColor = System.Drawing.Color.Transparent
        Me.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(535, 2)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(266, 218)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 87
        Me.pic_logo.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 13)
        Me.Label1.TabIndex = 88
        Me.Label1.Text = "Label1"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Cooper Black", 18.0!)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(578, 240)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(186, 27)
        Me.Label2.TabIndex = 89
        Me.Label2.Text = "ADD RECIPES"
        '
        'btn_save
        '
        Me.btn_save.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_save.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_save.ForeColor = System.Drawing.Color.White
        Me.btn_save.Location = New System.Drawing.Point(629, 697)
        Me.btn_save.Name = "btn_save"
        Me.btn_save.Size = New System.Drawing.Size(118, 49)
        Me.btn_save.TabIndex = 4
        Me.btn_save.Text = "SAVE"
        Me.btn_save.UseVisualStyleBackColor = False
        '
        'frm_addrecipes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.pic_logo)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.lbl_unit)
        Me.Controls.Add(Me.lbl_quantity)
        Me.Controls.Add(Me.lbl_ingredients)
        Me.Controls.Add(Me.lbl_products)
        Me.Controls.Add(Me.btn_save)
        Me.Controls.Add(Me.cmb_units)
        Me.Controls.Add(Me.txt_qtyneeded)
        Me.Controls.Add(Me.cmb_raw_id)
        Me.Controls.Add(Me.cmb_product_id)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_addrecipes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmb_product_id As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_raw_id As System.Windows.Forms.ComboBox
    Friend WithEvents txt_qtyneeded As System.Windows.Forms.TextBox
    Friend WithEvents cmb_units As System.Windows.Forms.ComboBox
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents lbl_products As System.Windows.Forms.Label
    Friend WithEvents lbl_ingredients As System.Windows.Forms.Label
    Friend WithEvents lbl_quantity As System.Windows.Forms.Label
    Friend WithEvents lbl_unit As System.Windows.Forms.Label
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btn_save As System.Windows.Forms.Button
End Class
