<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class loading_plan_category_form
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.tscbai = New System.Windows.Forms.ToolStripDropDownButton()
        Me.tscbsmt = New System.Windows.Forms.ToolStripDropDownButton()
        Me.tscbdb = New System.Windows.Forms.ToolStripDropDownButton()
        Me.tscbsubcon = New System.Windows.Forms.ToolStripDropDownButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tscbstatus = New System.Windows.Forms.ToolStripDropDownButton()
        Me.ForPlanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ForUpdateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.tscbreports = New System.Windows.Forms.ToolStripDropDownButton()
        Me.tscbmachine = New System.Windows.Forms.ToolStripDropDownButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.dgmain = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnopen = New System.Windows.Forms.Button()
        Me.btncancel = New System.Windows.Forms.Button()
        Me.lblwait = New System.Windows.Forms.Label()
        Me.ToolStrip1.SuspendLayout()
        CType(Me.dgmain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ToolStrip1
        '
        Me.ToolStrip1.AutoSize = False
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Left
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tscbai, Me.tscbsmt, Me.tscbdb, Me.tscbsubcon, Me.ToolStripSeparator1, Me.tscbstatus, Me.tscbreports, Me.tscbmachine, Me.ToolStripSeparator2})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(160, 369)
        Me.ToolStrip1.TabIndex = 0
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'tscbai
        '
        Me.tscbai.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tscbai.Image = Global.maatrix_form.My.Resources.Resources.insert
        Me.tscbai.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tscbai.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.tscbai.Name = "tscbai"
        Me.tscbai.Size = New System.Drawing.Size(158, 27)
        Me.tscbai.Text = "AI           "
        '
        'tscbsmt
        '
        Me.tscbsmt.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tscbsmt.Image = Global.maatrix_form.My.Resources.Resources.insert
        Me.tscbsmt.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tscbsmt.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.tscbsmt.Name = "tscbsmt"
        Me.tscbsmt.Size = New System.Drawing.Size(158, 27)
        Me.tscbsmt.Text = "SMT          "
        '
        'tscbdb
        '
        Me.tscbdb.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tscbdb.Image = Global.maatrix_form.My.Resources.Resources.insert
        Me.tscbdb.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tscbdb.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.tscbdb.Name = "tscbdb"
        Me.tscbdb.Size = New System.Drawing.Size(158, 27)
        Me.tscbdb.Text = "DB            "
        '
        'tscbsubcon
        '
        Me.tscbsubcon.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tscbsubcon.Image = Global.maatrix_form.My.Resources.Resources.insert
        Me.tscbsubcon.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tscbsubcon.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.tscbsubcon.Name = "tscbsubcon"
        Me.tscbsubcon.Size = New System.Drawing.Size(158, 27)
        Me.tscbsubcon.Text = "SUBCON    "
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(158, 6)
        '
        'tscbstatus
        '
        Me.tscbstatus.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ForPlanToolStripMenuItem, Me.ForUpdateToolStripMenuItem})
        Me.tscbstatus.Enabled = False
        Me.tscbstatus.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tscbstatus.Image = Global.maatrix_form.My.Resources.Resources.insert
        Me.tscbstatus.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tscbstatus.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.tscbstatus.Name = "tscbstatus"
        Me.tscbstatus.Size = New System.Drawing.Size(158, 20)
        Me.tscbstatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ForPlanToolStripMenuItem
        '
        Me.ForPlanToolStripMenuItem.Name = "ForPlanToolStripMenuItem"
        Me.ForPlanToolStripMenuItem.Size = New System.Drawing.Size(173, 28)
        Me.ForPlanToolStripMenuItem.Text = "Final"
        '
        'ForUpdateToolStripMenuItem
        '
        Me.ForUpdateToolStripMenuItem.Name = "ForUpdateToolStripMenuItem"
        Me.ForUpdateToolStripMenuItem.Size = New System.Drawing.Size(173, 28)
        Me.ForUpdateToolStripMenuItem.Text = "For Update"
        '
        'tscbreports
        '
        Me.tscbreports.Enabled = False
        Me.tscbreports.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tscbreports.Image = Global.maatrix_form.My.Resources.Resources.insert
        Me.tscbreports.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tscbreports.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.tscbreports.Name = "tscbreports"
        Me.tscbreports.Size = New System.Drawing.Size(158, 27)
        Me.tscbreports.Text = "Reports    "
        '
        'tscbmachine
        '
        Me.tscbmachine.DoubleClickEnabled = True
        Me.tscbmachine.Enabled = False
        Me.tscbmachine.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tscbmachine.Image = Global.maatrix_form.My.Resources.Resources.insert
        Me.tscbmachine.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tscbmachine.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.tscbmachine.Name = "tscbmachine"
        Me.tscbmachine.Size = New System.Drawing.Size(158, 20)
        Me.tscbmachine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(158, 6)
        '
        'dgmain
        '
        Me.dgmain.AllowUserToAddRows = False
        Me.dgmain.AllowUserToDeleteRows = False
        Me.dgmain.AllowUserToResizeColumns = False
        Me.dgmain.AllowUserToResizeRows = False
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(79, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgmain.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgmain.ColumnHeadersHeight = 35
        Me.dgmain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgmain.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column4, Me.Column2, Me.Column3, Me.Column5})
        Me.dgmain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgmain.EnableHeadersVisualStyles = False
        Me.dgmain.GridColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(151, Byte), Integer), CType(CType(234, Byte), Integer))
        Me.dgmain.Location = New System.Drawing.Point(160, 0)
        Me.dgmain.MultiSelect = False
        Me.dgmain.Name = "dgmain"
        Me.dgmain.ReadOnly = True
        Me.dgmain.RowHeadersVisible = False
        Me.dgmain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgmain.Size = New System.Drawing.Size(331, 369)
        Me.dgmain.TabIndex = 2
        '
        'Column1
        '
        Me.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Column1.HeaderText = "ID"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Visible = False
        '
        'Column4
        '
        Me.Column4.HeaderText = "LINE"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Column2.HeaderText = "MACHINE NAME"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.Column3.HeaderText = "STATUS"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.HeaderText = "AI_SMT"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Visible = False
        Me.Column5.Width = 65
        '
        'StatusStrip1
        '
        Me.StatusStrip1.AutoSize = False
        Me.StatusStrip1.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.StatusStrip1.Enabled = False
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 369)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(491, 35)
        Me.StatusStrip1.TabIndex = 4
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.Label1.Enabled = False
        Me.Label1.Location = New System.Drawing.Point(-3, 369)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(163, 42)
        Me.Label1.TabIndex = 5
        '
        'btnopen
        '
        Me.btnopen.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnopen.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnopen.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnopen.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnopen.Location = New System.Drawing.Point(307, 375)
        Me.btnopen.Name = "btnopen"
        Me.btnopen.Size = New System.Drawing.Size(75, 23)
        Me.btnopen.TabIndex = 6
        Me.btnopen.Text = "Open"
        Me.btnopen.UseVisualStyleBackColor = False
        '
        'btncancel
        '
        Me.btncancel.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btncancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btncancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btncancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncancel.Location = New System.Drawing.Point(404, 375)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(75, 23)
        Me.btncancel.TabIndex = 7
        Me.btncancel.Text = "Cancel"
        Me.btncancel.UseVisualStyleBackColor = False
        '
        'lblwait
        '
        Me.lblwait.AutoSize = True
        Me.lblwait.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.lblwait.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblwait.ForeColor = System.Drawing.Color.Maroon
        Me.lblwait.Location = New System.Drawing.Point(12, 382)
        Me.lblwait.Name = "lblwait"
        Me.lblwait.Size = New System.Drawing.Size(178, 16)
        Me.lblwait.TabIndex = 9
        Me.lblwait.Text = "Opening Please wait......."
        Me.lblwait.Visible = False
        '
        'loading_plan_category_form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Brown
        Me.ClientSize = New System.Drawing.Size(491, 404)
        Me.ControlBox = False
        Me.Controls.Add(Me.lblwait)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.btnopen)
        Me.Controls.Add(Me.dgmain)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.IsMdiContainer = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "loading_plan_category_form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "   "
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        CType(Me.dgmain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents tscbdb As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents tscbsubcon As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents tscbai As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents tscbsmt As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tscbstatus As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents tscbreports As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents tscbmachine As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents dgmain As System.Windows.Forms.DataGridView
    Friend WithEvents ForPlanToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ForUpdateToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnopen As System.Windows.Forms.Button
    Friend WithEvents btncancel As System.Windows.Forms.Button
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents lblwait As System.Windows.Forms.Label
End Class
