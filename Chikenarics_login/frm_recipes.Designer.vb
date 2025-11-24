<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_recipes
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_recipes))
        Me.dgv_recipe_ingredients = New System.Windows.Forms.DataGridView()
        Me.product_ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.product_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Ingredients = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txt_search = New System.Windows.Forms.TextBox()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.pnl_header = New System.Windows.Forms.Panel()
        Me.pic_chickenatics = New System.Windows.Forms.PictureBox()
        Me.pic_logo = New System.Windows.Forms.PictureBox()
        Me.btn_addrecipe = New System.Windows.Forms.Button()
        CType(Me.dgv_recipe_ingredients, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnl_header.SuspendLayout()
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgv_recipe_ingredients
        '
        Me.dgv_recipe_ingredients.AllowUserToResizeColumns = False
        Me.dgv_recipe_ingredients.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgv_recipe_ingredients.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgv_recipe_ingredients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_recipe_ingredients.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgv_recipe_ingredients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_recipe_ingredients.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.product_ID, Me.product_name, Me.Ingredients})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgv_recipe_ingredients.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgv_recipe_ingredients.Location = New System.Drawing.Point(1, 221)
        Me.dgv_recipe_ingredients.MultiSelect = False
        Me.dgv_recipe_ingredients.Name = "dgv_recipe_ingredients"
        Me.dgv_recipe_ingredients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_recipe_ingredients.Size = New System.Drawing.Size(1385, 564)
        Me.dgv_recipe_ingredients.TabIndex = 18
        '
        'product_ID
        '
        Me.product_ID.HeaderText = "product_ID"
        Me.product_ID.Name = "product_ID"
        '
        'product_name
        '
        Me.product_name.HeaderText = "Product Name"
        Me.product_name.Name = "product_name"
        '
        'Ingredients
        '
        Me.Ingredients.HeaderText = "Ingredients"
        Me.Ingredients.Name = "Ingredients"
        '
        'txt_search
        '
        Me.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_search.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.txt_search.Location = New System.Drawing.Point(83, 171)
        Me.txt_search.Name = "txt_search"
        Me.txt_search.Size = New System.Drawing.Size(344, 27)
        Me.txt_search.TabIndex = 25
        Me.txt_search.Text = " Search:  "
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.White
        Me.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_back.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(1272, 100)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(84, 31)
        Me.btn_back.TabIndex = 27
        Me.btn_back.Text = "Back"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'pnl_header
        '
        Me.pnl_header.BackColor = System.Drawing.Color.Black
        Me.pnl_header.Controls.Add(Me.pic_chickenatics)
        Me.pnl_header.Controls.Add(Me.btn_back)
        Me.pnl_header.Controls.Add(Me.pic_logo)
        Me.pnl_header.ForeColor = System.Drawing.Color.Black
        Me.pnl_header.Location = New System.Drawing.Point(-2, -5)
        Me.pnl_header.Name = "pnl_header"
        Me.pnl_header.Size = New System.Drawing.Size(1510, 148)
        Me.pnl_header.TabIndex = 28
        '
        'pic_chickenatics
        '
        Me.pic_chickenatics.Image = CType(resources.GetObject("pic_chickenatics.Image"), System.Drawing.Image)
        Me.pic_chickenatics.Location = New System.Drawing.Point(495, 11)
        Me.pic_chickenatics.Name = "pic_chickenatics"
        Me.pic_chickenatics.Size = New System.Drawing.Size(474, 120)
        Me.pic_chickenatics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_chickenatics.TabIndex = 30
        Me.pic_chickenatics.TabStop = False
        '
        'pic_logo
        '
        Me.pic_logo.BackColor = System.Drawing.Color.Black
        Me.pic_logo.Image = CType(resources.GetObject("pic_logo.Image"), System.Drawing.Image)
        Me.pic_logo.Location = New System.Drawing.Point(3, 0)
        Me.pic_logo.Name = "pic_logo"
        Me.pic_logo.Size = New System.Drawing.Size(180, 148)
        Me.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_logo.TabIndex = 29
        Me.pic_logo.TabStop = False
        '
        'btn_addrecipe
        '
        Me.btn_addrecipe.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_addrecipe.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_addrecipe.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btn_addrecipe.ForeColor = System.Drawing.Color.White
        Me.btn_addrecipe.Location = New System.Drawing.Point(1248, 171)
        Me.btn_addrecipe.Name = "btn_addrecipe"
        Me.btn_addrecipe.Size = New System.Drawing.Size(106, 37)
        Me.btn_addrecipe.TabIndex = 29
        Me.btn_addrecipe.Text = "Add Recipe"
        Me.btn_addrecipe.UseVisualStyleBackColor = False
        '
        'frm_recipes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.btn_addrecipe)
        Me.Controls.Add(Me.pnl_header)
        Me.Controls.Add(Me.txt_search)
        Me.Controls.Add(Me.dgv_recipe_ingredients)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_recipes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.dgv_recipe_ingredients, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnl_header.ResumeLayout(False)
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgv_recipe_ingredients As System.Windows.Forms.DataGridView
    Friend WithEvents product_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents product_name As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Ingredients As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txt_search As System.Windows.Forms.TextBox
    Friend WithEvents btn_back As System.Windows.Forms.Button
    Friend WithEvents pnl_header As System.Windows.Forms.Panel
    Friend WithEvents pic_logo As System.Windows.Forms.PictureBox
    Friend WithEvents pic_chickenatics As System.Windows.Forms.PictureBox
    Friend WithEvents btn_addrecipe As System.Windows.Forms.Button
End Class
