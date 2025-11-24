<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_queuenumberingdisplay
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_queuenumberingdisplay))
        Me.flp_waitingqueue = New System.Windows.Forms.FlowLayoutPanel()
        Me.flp_completedqueue = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnl_header = New System.Windows.Forms.Panel()
        Me.pic_chickenatics = New System.Windows.Forms.PictureBox()
        Me.pnl_header.SuspendLayout()
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'flp_waitingqueue
        '
        Me.flp_waitingqueue.Location = New System.Drawing.Point(0, 143)
        Me.flp_waitingqueue.Name = "flp_waitingqueue"
        Me.flp_waitingqueue.Size = New System.Drawing.Size(681, 558)
        Me.flp_waitingqueue.TabIndex = 0
        '
        'flp_completedqueue
        '
        Me.flp_completedqueue.Location = New System.Drawing.Point(687, 143)
        Me.flp_completedqueue.Name = "flp_completedqueue"
        Me.flp_completedqueue.Size = New System.Drawing.Size(679, 558)
        Me.flp_completedqueue.TabIndex = 1
        '
        'pnl_header
        '
        Me.pnl_header.BackColor = System.Drawing.Color.Black
        Me.pnl_header.Controls.Add(Me.pic_chickenatics)
        Me.pnl_header.Location = New System.Drawing.Point(0, -2)
        Me.pnl_header.Name = "pnl_header"
        Me.pnl_header.Size = New System.Drawing.Size(1366, 146)
        Me.pnl_header.TabIndex = 2
        '
        'pic_chickenatics
        '
        Me.pic_chickenatics.Image = CType(resources.GetObject("pic_chickenatics.Image"), System.Drawing.Image)
        Me.pic_chickenatics.Location = New System.Drawing.Point(414, 3)
        Me.pic_chickenatics.Name = "pic_chickenatics"
        Me.pic_chickenatics.Size = New System.Drawing.Size(576, 133)
        Me.pic_chickenatics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_chickenatics.TabIndex = 4
        Me.pic_chickenatics.TabStop = False
        '
        'frm_queuenumberingdisplay
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.pnl_header)
        Me.Controls.Add(Me.flp_completedqueue)
        Me.Controls.Add(Me.flp_waitingqueue)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_queuenumberingdisplay"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnl_header.ResumeLayout(False)
        CType(Me.pic_chickenatics, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents flp_waitingqueue As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flp_completedqueue As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents pnl_header As System.Windows.Forms.Panel
    Friend WithEvents pic_chickenatics As System.Windows.Forms.PictureBox
End Class
