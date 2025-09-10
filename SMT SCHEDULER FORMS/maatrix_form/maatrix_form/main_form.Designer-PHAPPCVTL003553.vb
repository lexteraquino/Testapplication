<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class main_form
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
        Me.lblmatrix = New System.Windows.Forms.Label()
        Me.lblload = New System.Windows.Forms.Label()
        Me.lbldjmonitoring = New System.Windows.Forms.Label()
        Me.lbllogout = New System.Windows.Forms.Label()
        Me.lblloadingplan = New System.Windows.Forms.Label()
        Me.lbloutputmonitoring = New System.Windows.Forms.Label()
        Me.pboutputmonitoring = New System.Windows.Forms.PictureBox()
        Me.pbloadingplan = New System.Windows.Forms.PictureBox()
        Me.pblogout = New System.Windows.Forms.PictureBox()
        Me.pbdjmonitoring = New System.Windows.Forms.PictureBox()
        Me.pbmatrix = New System.Windows.Forms.PictureBox()
        Me.lbluser = New System.Windows.Forms.Label()
        Me.pbuser = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lbluph = New System.Windows.Forms.Label()
        Me.pbuph = New System.Windows.Forms.PictureBox()
        CType(Me.pboutputmonitoring, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbloadingplan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pblogout, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbdjmonitoring, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbmatrix, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbuser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbuph, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblmatrix
        '
        Me.lblmatrix.AutoSize = True
        Me.lblmatrix.Font = New System.Drawing.Font("Microsoft YaHei", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmatrix.ForeColor = System.Drawing.Color.Aqua
        Me.lblmatrix.Location = New System.Drawing.Point(28, 129)
        Me.lblmatrix.Name = "lblmatrix"
        Me.lblmatrix.Size = New System.Drawing.Size(119, 19)
        Me.lblmatrix.TabIndex = 2
        Me.lblmatrix.Text = "MATRIX FORM"
        '
        'lblload
        '
        Me.lblload.BackColor = System.Drawing.Color.Black
        Me.lblload.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lblload.Location = New System.Drawing.Point(282, 227)
        Me.lblload.Name = "lblload"
        Me.lblload.Size = New System.Drawing.Size(213, 34)
        Me.lblload.TabIndex = 3
        Me.lblload.Text = "loading..."
        Me.lblload.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblload.Visible = False
        '
        'lbldjmonitoring
        '
        Me.lbldjmonitoring.AutoSize = True
        Me.lbldjmonitoring.Font = New System.Drawing.Font("Microsoft YaHei", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldjmonitoring.ForeColor = System.Drawing.Color.Aqua
        Me.lbldjmonitoring.Location = New System.Drawing.Point(194, 129)
        Me.lbldjmonitoring.Name = "lbldjmonitoring"
        Me.lbldjmonitoring.Size = New System.Drawing.Size(186, 19)
        Me.lbldjmonitoring.TabIndex = 5
        Me.lbldjmonitoring.Text = "DJ MONITORING FORM"
        '
        'lbllogout
        '
        Me.lbllogout.AutoSize = True
        Me.lbllogout.Font = New System.Drawing.Font("Microsoft YaHei", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbllogout.ForeColor = System.Drawing.Color.Aqua
        Me.lbllogout.Location = New System.Drawing.Point(659, 463)
        Me.lbllogout.Name = "lbllogout"
        Me.lbllogout.Size = New System.Drawing.Size(80, 19)
        Me.lbllogout.TabIndex = 7
        Me.lbllogout.Text = "LOG_OUT"
        '
        'lblloadingplan
        '
        Me.lblloadingplan.AutoSize = True
        Me.lblloadingplan.Font = New System.Drawing.Font("Microsoft YaHei", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblloadingplan.ForeColor = System.Drawing.Color.Aqua
        Me.lblloadingplan.Location = New System.Drawing.Point(417, 131)
        Me.lblloadingplan.Name = "lblloadingplan"
        Me.lblloadingplan.Size = New System.Drawing.Size(127, 19)
        Me.lblloadingplan.TabIndex = 9
        Me.lblloadingplan.Text = "LOADING PLAN"
        '
        'lbloutputmonitoring
        '
        Me.lbloutputmonitoring.AutoSize = True
        Me.lbloutputmonitoring.Font = New System.Drawing.Font("Microsoft YaHei", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbloutputmonitoring.ForeColor = System.Drawing.Color.Aqua
        Me.lbloutputmonitoring.Location = New System.Drawing.Point(579, 131)
        Me.lbloutputmonitoring.Name = "lbloutputmonitoring"
        Me.lbloutputmonitoring.Size = New System.Drawing.Size(182, 19)
        Me.lbloutputmonitoring.TabIndex = 11
        Me.lbloutputmonitoring.Text = "OUTPUT MONITORING"
        '
        'pboutputmonitoring
        '
        Me.pboutputmonitoring.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pboutputmonitoring.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pboutputmonitoring.Image = Global.maatrix_form.My.Resources.Resources.txn
        Me.pboutputmonitoring.Location = New System.Drawing.Point(618, 38)
        Me.pboutputmonitoring.Name = "pboutputmonitoring"
        Me.pboutputmonitoring.Size = New System.Drawing.Size(104, 90)
        Me.pboutputmonitoring.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pboutputmonitoring.TabIndex = 10
        Me.pboutputmonitoring.TabStop = False
        '
        'pbloadingplan
        '
        Me.pbloadingplan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbloadingplan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbloadingplan.Image = Global.maatrix_form.My.Resources.Resources.loadingplan
        Me.pbloadingplan.Location = New System.Drawing.Point(430, 38)
        Me.pbloadingplan.Name = "pbloadingplan"
        Me.pbloadingplan.Size = New System.Drawing.Size(104, 90)
        Me.pbloadingplan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbloadingplan.TabIndex = 8
        Me.pbloadingplan.TabStop = False
        '
        'pblogout
        '
        Me.pblogout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pblogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pblogout.Image = Global.maatrix_form.My.Resources.Resources.logout
        Me.pblogout.Location = New System.Drawing.Point(647, 370)
        Me.pblogout.Name = "pblogout"
        Me.pblogout.Size = New System.Drawing.Size(104, 90)
        Me.pblogout.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pblogout.TabIndex = 6
        Me.pblogout.TabStop = False
        '
        'pbdjmonitoring
        '
        Me.pbdjmonitoring.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbdjmonitoring.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbdjmonitoring.Image = Global.maatrix_form.My.Resources.Resources.monitiring
        Me.pbdjmonitoring.Location = New System.Drawing.Point(238, 38)
        Me.pbdjmonitoring.Name = "pbdjmonitoring"
        Me.pbdjmonitoring.Size = New System.Drawing.Size(104, 90)
        Me.pbdjmonitoring.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbdjmonitoring.TabIndex = 4
        Me.pbdjmonitoring.TabStop = False
        '
        'pbmatrix
        '
        Me.pbmatrix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbmatrix.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbmatrix.Image = Global.maatrix_form.My.Resources.Resources.matrix
        Me.pbmatrix.Location = New System.Drawing.Point(32, 38)
        Me.pbmatrix.Name = "pbmatrix"
        Me.pbmatrix.Size = New System.Drawing.Size(104, 90)
        Me.pbmatrix.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbmatrix.TabIndex = 0
        Me.pbmatrix.TabStop = False
        '
        'lbluser
        '
        Me.lbluser.AutoSize = True
        Me.lbluser.Font = New System.Drawing.Font("Microsoft YaHei", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbluser.ForeColor = System.Drawing.Color.Aqua
        Me.lbluser.Location = New System.Drawing.Point(36, 463)
        Me.lbluser.Name = "lbluser"
        Me.lbluser.Size = New System.Drawing.Size(98, 19)
        Me.lbluser.TabIndex = 13
        Me.lbluser.Text = "USER FORM"
        '
        'pbuser
        '
        Me.pbuser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbuser.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbuser.Image = Global.maatrix_form.My.Resources.Resources.user1
        Me.pbuser.Location = New System.Drawing.Point(32, 370)
        Me.pbuser.Name = "pbuser"
        Me.pbuser.Size = New System.Drawing.Size(104, 90)
        Me.pbuser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbuser.TabIndex = 12
        Me.pbuser.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.Image = Global.maatrix_form.My.Resources.Resources.mainformback
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(777, 494)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 14
        Me.PictureBox1.TabStop = False
        '
        'lbluph
        '
        Me.lbluph.AutoSize = True
        Me.lbluph.Font = New System.Drawing.Font("Microsoft YaHei", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbluph.ForeColor = System.Drawing.Color.Aqua
        Me.lbluph.Location = New System.Drawing.Point(36, 285)
        Me.lbluph.Name = "lbluph"
        Me.lbluph.Size = New System.Drawing.Size(108, 38)
        Me.lbluph.TabIndex = 16
        Me.lbluph.Text = "MACHINE " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ALLOCATION"
        '
        'pbuph
        '
        Me.pbuph.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbuph.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pbuph.Image = Global.maatrix_form.My.Resources.Resources.uph
        Me.pbuph.Location = New System.Drawing.Point(40, 192)
        Me.pbuph.Name = "pbuph"
        Me.pbuph.Size = New System.Drawing.Size(104, 90)
        Me.pbuph.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbuph.TabIndex = 15
        Me.pbuph.TabStop = False
        '
        'main_form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(79, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(777, 494)
        Me.ControlBox = False
        Me.Controls.Add(Me.lbluph)
        Me.Controls.Add(Me.pbuph)
        Me.Controls.Add(Me.lbluser)
        Me.Controls.Add(Me.pbuser)
        Me.Controls.Add(Me.lbloutputmonitoring)
        Me.Controls.Add(Me.pboutputmonitoring)
        Me.Controls.Add(Me.lblloadingplan)
        Me.Controls.Add(Me.pbloadingplan)
        Me.Controls.Add(Me.lbllogout)
        Me.Controls.Add(Me.pblogout)
        Me.Controls.Add(Me.lblload)
        Me.Controls.Add(Me.lbldjmonitoring)
        Me.Controls.Add(Me.pbdjmonitoring)
        Me.Controls.Add(Me.lblmatrix)
        Me.Controls.Add(Me.pbmatrix)
        Me.Controls.Add(Me.PictureBox1)
        Me.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "main_form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MAIN FORM"
        CType(Me.pboutputmonitoring, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbloadingplan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pblogout, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbdjmonitoring, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbmatrix, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbuser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbuph, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pbmatrix As System.Windows.Forms.PictureBox
    Friend WithEvents lblmatrix As System.Windows.Forms.Label
    Friend WithEvents lblload As System.Windows.Forms.Label
    Friend WithEvents lbldjmonitoring As System.Windows.Forms.Label
    Friend WithEvents pbdjmonitoring As System.Windows.Forms.PictureBox
    Friend WithEvents lbllogout As System.Windows.Forms.Label
    Friend WithEvents pblogout As System.Windows.Forms.PictureBox
    Friend WithEvents lblloadingplan As System.Windows.Forms.Label
    Friend WithEvents pbloadingplan As System.Windows.Forms.PictureBox
    Friend WithEvents lbloutputmonitoring As System.Windows.Forms.Label
    Friend WithEvents pboutputmonitoring As System.Windows.Forms.PictureBox
    Friend WithEvents lbluser As System.Windows.Forms.Label
    Friend WithEvents pbuser As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents lbluph As System.Windows.Forms.Label
    Friend WithEvents pbuph As System.Windows.Forms.PictureBox
End Class
