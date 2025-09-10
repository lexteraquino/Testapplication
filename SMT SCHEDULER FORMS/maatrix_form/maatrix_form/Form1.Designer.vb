<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.tsmain = New System.Windows.Forms.ToolStrip()
        Me.ToolStripSplitButton1 = New System.Windows.Forms.ToolStripSplitButton()
        Me.ASPToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DCDCToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CUSTOMToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsladdnew = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslupdate = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsldelete = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslrefresh = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslexport = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslclose = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel()
        Me.tscbsearchby = New System.Windows.Forms.ToolStripComboBox()
        Me.tstsearch = New System.Windows.Forms.ToolStripTextBox()
        Me.dgmain = New System.Windows.Forms.DataGridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AddNewToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UpdateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SearchToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.txtnocid = New System.Windows.Forms.TextBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.sfdsave = New System.Windows.Forms.SaveFileDialog()
        Me.ttaddnew = New System.Windows.Forms.ToolTip(Me.components)
        Me.HelpProvider1 = New System.Windows.Forms.HelpProvider()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.tslabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.tsmain.SuspendLayout()
        CType(Me.dgmain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'tsmain
        '
        Me.tsmain.BackColor = System.Drawing.Color.LightGray
        Me.tsmain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsmain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripSplitButton1, Me.tsladdnew, Me.ToolStripSeparator1, Me.tslupdate, Me.ToolStripSeparator2, Me.tsldelete, Me.ToolStripSeparator3, Me.tslrefresh, Me.ToolStripSeparator4, Me.tslexport, Me.ToolStripSeparator5, Me.tslclose, Me.ToolStripSeparator6, Me.ToolStripLabel1, Me.tscbsearchby, Me.tstsearch})
        Me.tsmain.Location = New System.Drawing.Point(0, 0)
        Me.tsmain.Name = "tsmain"
        Me.tsmain.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.tsmain.Size = New System.Drawing.Size(934, 34)
        Me.tsmain.TabIndex = 4
        Me.tsmain.Text = "ToolStrip1"
        '
        'ToolStripSplitButton1
        '
        Me.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripSplitButton1.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ASPToolStripMenuItem, Me.DCDCToolStripMenuItem, Me.CUSTOMToolStripMenuItem})
        Me.ToolStripSplitButton1.Image = CType(resources.GetObject("ToolStripSplitButton1.Image"), System.Drawing.Image)
        Me.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripSplitButton1.Name = "ToolStripSplitButton1"
        Me.ToolStripSplitButton1.Size = New System.Drawing.Size(32, 31)
        Me.ToolStripSplitButton1.Text = "LIST"
        Me.ToolStripSplitButton1.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolStripSplitButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.ToolStripSplitButton1.ToolTipText = "LIST" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "To choosed category user wants to view"
        '
        'ASPToolStripMenuItem
        '
        Me.ASPToolStripMenuItem.Name = "ASPToolStripMenuItem"
        Me.ASPToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.ASPToolStripMenuItem.Text = "ASP"
        '
        'DCDCToolStripMenuItem
        '
        Me.DCDCToolStripMenuItem.Name = "DCDCToolStripMenuItem"
        Me.DCDCToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.DCDCToolStripMenuItem.Text = "DCDC"
        '
        'CUSTOMToolStripMenuItem
        '
        Me.CUSTOMToolStripMenuItem.Name = "CUSTOMToolStripMenuItem"
        Me.CUSTOMToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.CUSTOMToolStripMenuItem.Text = "CUSTOM"
        '
        'tsladdnew
        '
        Me.tsladdnew.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsladdnew.Image = Global.maatrix_form.My.Resources.Resources.saves
        Me.tsladdnew.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.tsladdnew.Name = "tsladdnew"
        Me.tsladdnew.Size = New System.Drawing.Size(63, 31)
        Me.tsladdnew.Text = "ADD NEW"
        Me.tsladdnew.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tsladdnew.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 34)
        '
        'tslupdate
        '
        Me.tslupdate.Enabled = False
        Me.tslupdate.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslupdate.Image = Global.maatrix_form.My.Resources.Resources.update
        Me.tslupdate.Name = "tslupdate"
        Me.tslupdate.Size = New System.Drawing.Size(52, 31)
        Me.tslupdate.Text = "UPDATE"
        Me.tslupdate.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslupdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 34)
        '
        'tsldelete
        '
        Me.tsldelete.Enabled = False
        Me.tsldelete.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsldelete.Image = Global.maatrix_form.My.Resources.Resources.delete
        Me.tsldelete.Name = "tsldelete"
        Me.tsldelete.Size = New System.Drawing.Size(47, 31)
        Me.tsldelete.Text = "DELETE"
        Me.tsldelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tsldelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 34)
        '
        'tslrefresh
        '
        Me.tslrefresh.DoubleClickEnabled = True
        Me.tslrefresh.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslrefresh.Image = Global.maatrix_form.My.Resources.Resources.refresh
        Me.tslrefresh.Name = "tslrefresh"
        Me.tslrefresh.Size = New System.Drawing.Size(57, 31)
        Me.tslrefresh.Text = "REFRESH"
        Me.tslrefresh.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslrefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 34)
        '
        'tslexport
        '
        Me.tslexport.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslexport.Image = Global.maatrix_form.My.Resources.Resources.export
        Me.tslexport.Name = "tslexport"
        Me.tslexport.Size = New System.Drawing.Size(52, 31)
        Me.tslexport.Text = "EXPORT"
        Me.tslexport.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslexport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(6, 34)
        '
        'tslclose
        '
        Me.tslclose.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslclose.Image = Global.maatrix_form.My.Resources.Resources.close
        Me.tslclose.Name = "tslclose"
        Me.tslclose.Size = New System.Drawing.Size(42, 31)
        Me.tslclose.Text = "CLOSE"
        Me.tslclose.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslclose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator6
        '
        Me.ToolStripSeparator6.Name = "ToolStripSeparator6"
        Me.ToolStripSeparator6.Size = New System.Drawing.Size(6, 34)
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(61, 31)
        Me.ToolStripLabel1.Text = "Search By:"
        '
        'tscbsearchby
        '
        Me.tscbsearchby.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.tscbsearchby.Items.AddRange(New Object() {"MODEL", "ORACLE_ASSY"})
        Me.tscbsearchby.Name = "tscbsearchby"
        Me.tscbsearchby.Size = New System.Drawing.Size(121, 34)
        '
        'tstsearch
        '
        Me.tstsearch.Name = "tstsearch"
        Me.tstsearch.Size = New System.Drawing.Size(100, 34)
        '
        'dgmain
        '
        Me.dgmain.AllowUserToAddRows = False
        Me.dgmain.AllowUserToDeleteRows = False
        Me.dgmain.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.dgmain.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgmain.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        Me.dgmain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgmain.ContextMenuStrip = Me.ContextMenuStrip1
        Me.dgmain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgmain.EnableHeadersVisualStyles = False
        Me.dgmain.Location = New System.Drawing.Point(0, 34)
        Me.dgmain.Name = "dgmain"
        Me.dgmain.ReadOnly = True
        Me.dgmain.RightToLeft = System.Windows.Forms.RightToLeft.No
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ActiveCaption
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgmain.RowHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgmain.RowHeadersVisible = False
        Me.dgmain.Size = New System.Drawing.Size(934, 505)
        Me.dgmain.TabIndex = 5
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddNewToolStripMenuItem, Me.DeleteToolStripMenuItem, Me.UpdateToolStripMenuItem, Me.SearchToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(124, 92)
        '
        'AddNewToolStripMenuItem
        '
        Me.AddNewToolStripMenuItem.Name = "AddNewToolStripMenuItem"
        Me.AddNewToolStripMenuItem.Size = New System.Drawing.Size(123, 22)
        Me.AddNewToolStripMenuItem.Text = "Add New"
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(123, 22)
        Me.DeleteToolStripMenuItem.Text = "Delete"
        '
        'UpdateToolStripMenuItem
        '
        Me.UpdateToolStripMenuItem.Name = "UpdateToolStripMenuItem"
        Me.UpdateToolStripMenuItem.Size = New System.Drawing.Size(123, 22)
        Me.UpdateToolStripMenuItem.Text = "Update"
        '
        'SearchToolStripMenuItem
        '
        Me.SearchToolStripMenuItem.Name = "SearchToolStripMenuItem"
        Me.SearchToolStripMenuItem.Size = New System.Drawing.Size(123, 22)
        Me.SearchToolStripMenuItem.Text = "Search"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(840, 6)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(101, 20)
        Me.TextBox1.TabIndex = 7
        Me.TextBox1.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(875, 3)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(49, 23)
        Me.Button1.TabIndex = 8
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'txtnocid
        '
        Me.txtnocid.Location = New System.Drawing.Point(698, 5)
        Me.txtnocid.Name = "txtnocid"
        Me.txtnocid.Size = New System.Drawing.Size(100, 20)
        Me.txtnocid.TabIndex = 9
        Me.txtnocid.Visible = False
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(804, 6)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(49, 23)
        Me.Button2.TabIndex = 11
        Me.Button2.Text = "Button2"
        Me.Button2.UseVisualStyleBackColor = True
        Me.Button2.Visible = False
        '
        'ttaddnew
        '
        Me.ttaddnew.ToolTipTitle = "Tool Tip"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tslabel1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 539)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.StatusStrip1.Size = New System.Drawing.Size(934, 22)
        Me.StatusStrip1.TabIndex = 13
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'tslabel1
        '
        Me.tslabel1.Name = "tslabel1"
        Me.tslabel1.Size = New System.Drawing.Size(39, 17)
        Me.tslabel1.Text = "Ready"
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(153, 26)
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(934, 561)
        Me.Controls.Add(Me.dgmain)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.txtnocid)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.tsmain)
        Me.IsMdiContainer = True
        Me.Name = "Form1"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MATRIX"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.tsmain.ResumeLayout(False)
        Me.tsmain.PerformLayout()
        CType(Me.dgmain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents tsmain As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripSplitButton1 As System.Windows.Forms.ToolStripSplitButton
    Friend WithEvents ASPToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DCDCToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CUSTOMToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents dgmain As System.Windows.Forms.DataGridView
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents txtnocid As System.Windows.Forms.TextBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents sfdsave As System.Windows.Forms.SaveFileDialog
    Friend WithEvents ttaddnew As System.Windows.Forms.ToolTip
    Friend WithEvents HelpProvider1 As System.Windows.Forms.HelpProvider
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents AddNewToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeleteToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UpdateToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SearchToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents tslabel1 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tsladdnew As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tslupdate As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tsldelete As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tslrefresh As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tslexport As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tslclose As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator6 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents tscbsearchby As System.Windows.Forms.ToolStripComboBox
    Friend WithEvents tstsearch As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents ContextMenuStrip2 As System.Windows.Forms.ContextMenuStrip

End Class
