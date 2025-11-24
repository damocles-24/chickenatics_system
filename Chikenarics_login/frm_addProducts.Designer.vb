<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_addProducts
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_addProducts))
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.btn_save = New System.Windows.Forms.Button()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.lbl_product_name = New System.Windows.Forms.Label()
        Me.txt_category = New System.Windows.Forms.TextBox()
        Me.txt_product_name = New System.Windows.Forms.TextBox()
        Me.txt_price = New System.Windows.Forms.TextBox()
        Me.lbl_price = New System.Windows.Forms.Label()
        Me.pic_product = New System.Windows.Forms.PictureBox()
        Me.btn_chooseimage = New System.Windows.Forms.Button()
        Me.lbl_category = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_product, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pic_logo
        '
        Me.pic_logo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pic_logo.BackColor = System.Drawing.Color.Transparent
        Me.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(540, 12)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(266, 218)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 87
        Me.pic_logo.TabStop = False
        '
        'btn_save
        '
        Me.btn_save.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_save.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_save.ForeColor = System.Drawing.Color.White
        Me.btn_save.Location = New System.Drawing.Point(399, 610)
        Me.btn_save.Name = "btn_save"
        Me.btn_save.Size = New System.Drawing.Size(123, 47)
        Me.btn_save.TabIndex = 90
        Me.btn_save.Text = "ADD"
        Me.btn_save.UseVisualStyleBackColor = False
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_back.ForeColor = System.Drawing.Color.White
        Me.btn_back.Location = New System.Drawing.Point(1137, 696)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(123, 47)
        Me.btn_back.TabIndex = 95
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'lbl_product_name
        '
        Me.lbl_product_name.AutoSize = True
        Me.lbl_product_name.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_product_name.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_product_name.Location = New System.Drawing.Point(323, 415)
        Me.lbl_product_name.Name = "lbl_product_name"
        Me.lbl_product_name.Size = New System.Drawing.Size(111, 16)
        Me.lbl_product_name.TabIndex = 96
        Me.lbl_product_name.Text = "Product Name"
        '
        'txt_category
        '
        Me.txt_category.Font = New System.Drawing.Font("Segoe UI", 22.0!)
        Me.txt_category.Location = New System.Drawing.Point(327, 344)
        Me.txt_category.Name = "txt_category"
        Me.txt_category.Size = New System.Drawing.Size(275, 47)
        Me.txt_category.TabIndex = 98
        '
        'txt_product_name
        '
        Me.txt_product_name.Font = New System.Drawing.Font("Segoe UI", 22.0!)
        Me.txt_product_name.Location = New System.Drawing.Point(327, 439)
        Me.txt_product_name.Name = "txt_product_name"
        Me.txt_product_name.Size = New System.Drawing.Size(275, 47)
        Me.txt_product_name.TabIndex = 99
        '
        'txt_price
        '
        Me.txt_price.Font = New System.Drawing.Font("Segoe UI", 22.0!)
        Me.txt_price.Location = New System.Drawing.Point(327, 532)
        Me.txt_price.Name = "txt_price"
        Me.txt_price.Size = New System.Drawing.Size(275, 47)
        Me.txt_price.TabIndex = 101
        '
        'lbl_price
        '
        Me.lbl_price.AutoSize = True
        Me.lbl_price.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_price.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_price.Location = New System.Drawing.Point(323, 508)
        Me.lbl_price.Name = "lbl_price"
        Me.lbl_price.Size = New System.Drawing.Size(45, 16)
        Me.lbl_price.TabIndex = 100
        Me.lbl_price.Text = "Price"
        '
        'pic_product
        '
        Me.pic_product.BackColor = System.Drawing.Color.Gray
        Me.pic_product.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pic_product.Location = New System.Drawing.Point(728, 337)
        Me.pic_product.Name = "pic_product"
        Me.pic_product.Size = New System.Drawing.Size(361, 187)
        Me.pic_product.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_product.TabIndex = 103
        Me.pic_product.TabStop = False
        '
        'btn_chooseimage
        '
        Me.btn_chooseimage.BackColor = System.Drawing.Color.Goldenrod
        Me.btn_chooseimage.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_chooseimage.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_chooseimage.ForeColor = System.Drawing.Color.White
        Me.btn_chooseimage.Location = New System.Drawing.Point(829, 532)
        Me.btn_chooseimage.Name = "btn_chooseimage"
        Me.btn_chooseimage.Size = New System.Drawing.Size(158, 47)
        Me.btn_chooseimage.TabIndex = 102
        Me.btn_chooseimage.Text = "Upload Image"
        Me.btn_chooseimage.UseVisualStyleBackColor = False
        '
        'lbl_category
        '
        Me.lbl_category.AutoSize = True
        Me.lbl_category.Font = New System.Drawing.Font("Mongolian Baiti", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_category.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lbl_category.Location = New System.Drawing.Point(323, 320)
        Me.lbl_category.Name = "lbl_category"
        Me.lbl_category.Size = New System.Drawing.Size(74, 16)
        Me.lbl_category.TabIndex = 89
        Me.lbl_category.Text = "Category"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Cooper Black", 18.0!)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(566, 248)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(218, 27)
        Me.Label1.TabIndex = 104
        Me.Label1.Text = "ADD PRODUCTS"
        '
        'frm_addProducts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.pic_product)
        Me.Controls.Add(Me.btn_chooseimage)
        Me.Controls.Add(Me.txt_price)
        Me.Controls.Add(Me.lbl_price)
        Me.Controls.Add(Me.txt_product_name)
        Me.Controls.Add(Me.txt_category)
        Me.Controls.Add(Me.lbl_product_name)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.btn_save)
        Me.Controls.Add(Me.lbl_category)
        Me.Controls.Add(Me.pic_logo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_addProducts"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_product, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents btn_save As System.Windows.Forms.Button
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents lbl_product_name As System.Windows.Forms.Label
    Friend WithEvents txt_category As System.Windows.Forms.TextBox
    Friend WithEvents txt_product_name As System.Windows.Forms.TextBox
    Friend WithEvents txt_price As System.Windows.Forms.TextBox
    Friend WithEvents lbl_price As System.Windows.Forms.Label
    Friend WithEvents pic_product As System.Windows.Forms.PictureBox
    Friend WithEvents btn_chooseimage As System.Windows.Forms.Button
    Friend WithEvents lbl_category As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
