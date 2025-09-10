<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dj_monitoring_report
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(dj_monitoring_report))
        Me.dgmain = New System.Windows.Forms.DataGridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RELEASEDToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UnreleasedToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClosedToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CompleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClosedToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.tslopen = New System.Windows.Forms.ToolStripDropDownButton()
        Me.ASPToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CUSTOMToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DCDCToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator9 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslimport = New System.Windows.Forms.ToolStripLabel()
        Me.tsopen = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsladd = New System.Windows.Forms.ToolStripLabel()
        Me.tsdjcomplet = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator8 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslrefresh = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslupload = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslnpi = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslmsl = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslexport = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator7 = New System.Windows.Forms.ToolStripSeparator()
        Me.tslclose = New System.Windows.Forms.ToolStripLabel()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.tststatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel2 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel3 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ssusername = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel6 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel4 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel5 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ssdate = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.txtremarks = New System.Windows.Forms.TextBox()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.txts = New System.Windows.Forms.TextBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.dgmain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgmain
        '
        Me.dgmain.AllowUserToAddRows = False
        Me.dgmain.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.dgmain.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgmain.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgmain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgmain.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgmain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgmain.Location = New System.Drawing.Point(0, 38)
        Me.dgmain.MultiSelect = False
        Me.dgmain.Name = "dgmain"
        Me.dgmain.ReadOnly = True
        Me.dgmain.RowHeadersVisible = False
        Me.dgmain.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal
        Me.dgmain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgmain.Size = New System.Drawing.Size(934, 501)
        Me.dgmain.TabIndex = 1
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RELEASEDToolStripMenuItem, Me.UnreleasedToolStripMenuItem, Me.ClosedToolStripMenuItem, Me.CompleteToolStripMenuItem, Me.ClosedToolStripMenuItem1, Me.DeleteToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(153, 158)
        '
        'RELEASEDToolStripMenuItem
        '
        Me.RELEASEDToolStripMenuItem.Name = "RELEASEDToolStripMenuItem"
        Me.RELEASEDToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.RELEASEDToolStripMenuItem.Text = "Released"
        '
        'UnreleasedToolStripMenuItem
        '
        Me.UnreleasedToolStripMenuItem.Name = "UnreleasedToolStripMenuItem"
        Me.UnreleasedToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.UnreleasedToolStripMenuItem.Text = "Unreleased"
        '
        'ClosedToolStripMenuItem
        '
        Me.ClosedToolStripMenuItem.Name = "ClosedToolStripMenuItem"
        Me.ClosedToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.ClosedToolStripMenuItem.Text = "Cancel"
        '
        'CompleteToolStripMenuItem
        '
        Me.CompleteToolStripMenuItem.Name = "CompleteToolStripMenuItem"
        Me.CompleteToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.CompleteToolStripMenuItem.Text = "Completed"
        '
        'ClosedToolStripMenuItem1
        '
        Me.ClosedToolStripMenuItem1.Name = "ClosedToolStripMenuItem1"
        Me.ClosedToolStripMenuItem1.Size = New System.Drawing.Size(152, 22)
        Me.ClosedToolStripMenuItem1.Text = "Closed"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.Color.LightGray
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tslopen, Me.ToolStripSeparator9, Me.tslimport, Me.tsopen, Me.ToolStripSeparator3, Me.tsladd, Me.tsdjcomplet, Me.ToolStripSeparator8, Me.tslrefresh, Me.ToolStripSeparator4, Me.tslupload, Me.ToolStripSeparator5, Me.tslnpi, Me.ToolStripSeparator1, Me.tslmsl, Me.ToolStripSeparator6, Me.tslexport, Me.ToolStripSeparator7, Me.tslclose})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.ToolStrip1.Size = New System.Drawing.Size(934, 38)
        Me.ToolStrip1.TabIndex = 2
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'tslopen
        '
        Me.tslopen.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ASPToolStripMenuItem, Me.CUSTOMToolStripMenuItem, Me.DCDCToolStripMenuItem})
        Me.tslopen.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslopen.Image = Global.maatrix_form.My.Resources.Resources.list
        Me.tslopen.Name = "tslopen"
        Me.tslopen.Size = New System.Drawing.Size(51, 35)
        Me.tslopen.Text = "OPEN"
        Me.tslopen.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslopen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ASPToolStripMenuItem
        '
        Me.ASPToolStripMenuItem.Name = "ASPToolStripMenuItem"
        Me.ASPToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.ASPToolStripMenuItem.Text = "ASP"
        '
        'CUSTOMToolStripMenuItem
        '
        Me.CUSTOMToolStripMenuItem.Name = "CUSTOMToolStripMenuItem"
        Me.CUSTOMToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.CUSTOMToolStripMenuItem.Text = "CUSTOM"
        '
        'DCDCToolStripMenuItem
        '
        Me.DCDCToolStripMenuItem.Name = "DCDCToolStripMenuItem"
        Me.DCDCToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.DCDCToolStripMenuItem.Text = "DCDC"
        '
        'ToolStripSeparator9
        '
        Me.ToolStripSeparator9.Name = "ToolStripSeparator9"
        Me.ToolStripSeparator9.Size = New System.Drawing.Size(6, 38)
        '
        'tslimport
        '
        Me.tslimport.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslimport.Image = Global.maatrix_form.My.Resources.Resources.import
        Me.tslimport.Name = "tslimport"
        Me.tslimport.Size = New System.Drawing.Size(53, 35)
        Me.tslimport.Text = "IMPORT"
        Me.tslimport.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslimport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'tsopen
        '
        Me.tsopen.BackgroundImage = CType(resources.GetObject("tsopen.BackgroundImage"), System.Drawing.Image)
        Me.tsopen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsopen.Image = CType(resources.GetObject("tsopen.Image"), System.Drawing.Image)
        Me.tsopen.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsopen.Name = "tsopen"
        Me.tsopen.Size = New System.Drawing.Size(23, 35)
        Me.tsopen.Text = "ToolStripButton1"
        Me.tsopen.ToolTipText = "OPEN"
        Me.tsopen.Visible = False
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 38)
        '
        'tsladd
        '
        Me.tsladd.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsladd.Image = Global.maatrix_form.My.Resources.Resources.saves
        Me.tsladd.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.tsladd.Name = "tsladd"
        Me.tsladd.Size = New System.Drawing.Size(63, 35)
        Me.tsladd.Text = "ADD NEW"
        Me.tsladd.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tsladd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'tsdjcomplet
        '
        Me.tsdjcomplet.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsdjcomplet.Image = Global.maatrix_form.My.Resources.Resources.other
        Me.tsdjcomplet.Name = "tsdjcomplet"
        Me.tsdjcomplet.Size = New System.Drawing.Size(126, 35)
        Me.tsdjcomplet.Text = "View Other DJ Status"
        Me.tsdjcomplet.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tsdjcomplet.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator8
        '
        Me.ToolStripSeparator8.Name = "ToolStripSeparator8"
        Me.ToolStripSeparator8.Size = New System.Drawing.Size(6, 38)
        '
        'tslrefresh
        '
        Me.tslrefresh.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslrefresh.Image = Global.maatrix_form.My.Resources.Resources.refresh
        Me.tslrefresh.Name = "tslrefresh"
        Me.tslrefresh.Size = New System.Drawing.Size(57, 35)
        Me.tslrefresh.Text = "REFRESH"
        Me.tslrefresh.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslrefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 38)
        '
        'tslupload
        '
        Me.tslupload.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslupload.Image = Global.maatrix_form.My.Resources.Resources.upload
        Me.tslupload.Name = "tslupload"
        Me.tslupload.Size = New System.Drawing.Size(55, 35)
        Me.tslupload.Text = "UPLOAD"
        Me.tslupload.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslupload.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.tslupload.Visible = False
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(6, 38)
        Me.ToolStripSeparator5.Visible = False
        '
        'tslnpi
        '
        Me.tslnpi.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslnpi.Image = Global.maatrix_form.My.Resources.Resources.npi
        Me.tslnpi.Name = "tslnpi"
        Me.tslnpi.Size = New System.Drawing.Size(56, 35)
        Me.tslnpi.Text = "ADD NPI"
        Me.tslnpi.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslnpi.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 38)
        '
        'tslmsl
        '
        Me.tslmsl.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslmsl.Image = Global.maatrix_form.My.Resources.Resources.msl
        Me.tslmsl.Name = "tslmsl"
        Me.tslmsl.Size = New System.Drawing.Size(86, 35)
        Me.tslmsl.Text = "MSL TRACKER"
        Me.tslmsl.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslmsl.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator6
        '
        Me.ToolStripSeparator6.Name = "ToolStripSeparator6"
        Me.ToolStripSeparator6.Size = New System.Drawing.Size(6, 38)
        '
        'tslexport
        '
        Me.tslexport.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslexport.Image = Global.maatrix_form.My.Resources.Resources.export
        Me.tslexport.Name = "tslexport"
        Me.tslexport.Size = New System.Drawing.Size(52, 35)
        Me.tslexport.Text = "EXPORT"
        Me.tslexport.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslexport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator7
        '
        Me.ToolStripSeparator7.Name = "ToolStripSeparator7"
        Me.ToolStripSeparator7.Size = New System.Drawing.Size(6, 38)
        '
        'tslclose
        '
        Me.tslclose.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tslclose.Image = Global.maatrix_form.My.Resources.Resources.close
        Me.tslclose.Name = "tslclose"
        Me.tslclose.Size = New System.Drawing.Size(42, 35)
        Me.tslclose.Text = "CLOSE"
        Me.tslclose.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tslclose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(640, 363)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(125, 32)
        Me.Panel1.TabIndex = 3
        Me.Panel1.Visible = False
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Gray
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.Control
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(125, 32)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Waiting....."
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tststatus, Me.ToolStripStatusLabel2, Me.ToolStripStatusLabel3, Me.ssusername, Me.ToolStripStatusLabel6, Me.ToolStripStatusLabel4, Me.ToolStripStatusLabel5, Me.ssdate})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 539)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(934, 22)
        Me.StatusStrip1.TabIndex = 5
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'tststatus
        '
        Me.tststatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tststatus.Name = "tststatus"
        Me.tststatus.Size = New System.Drawing.Size(41, 17)
        Me.tststatus.Text = "Ready"
        '
        'ToolStripStatusLabel2
        '
        Me.ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        Me.ToolStripStatusLabel2.Size = New System.Drawing.Size(301, 17)
        Me.ToolStripStatusLabel2.Text = "                                                                                 " & _
    "                 "
        '
        'ToolStripStatusLabel3
        '
        Me.ToolStripStatusLabel3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripStatusLabel3.Name = "ToolStripStatusLabel3"
        Me.ToolStripStatusLabel3.Size = New System.Drawing.Size(36, 17)
        Me.ToolStripStatusLabel3.Text = "User:"
        '
        'ssusername
        '
        Me.ssusername.Name = "ssusername"
        Me.ssusername.Size = New System.Drawing.Size(119, 17)
        Me.ssusername.Text = "ToolStripStatusLabel4"
        '
        'ToolStripStatusLabel6
        '
        Me.ToolStripStatusLabel6.Name = "ToolStripStatusLabel6"
        Me.ToolStripStatusLabel6.Size = New System.Drawing.Size(214, 17)
        Me.ToolStripStatusLabel6.Text = "                                                                     "
        '
        'ToolStripStatusLabel4
        '
        Me.ToolStripStatusLabel4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripStatusLabel4.Name = "ToolStripStatusLabel4"
        Me.ToolStripStatusLabel4.Size = New System.Drawing.Size(11, 17)
        Me.ToolStripStatusLabel4.Text = "|"
        '
        'ToolStripStatusLabel5
        '
        Me.ToolStripStatusLabel5.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripStatusLabel5.Name = "ToolStripStatusLabel5"
        Me.ToolStripStatusLabel5.Size = New System.Drawing.Size(37, 17)
        Me.ToolStripStatusLabel5.Text = "Date:"
        '
        'ssdate
        '
        Me.ssdate.Name = "ssdate"
        Me.ssdate.Size = New System.Drawing.Size(119, 17)
        Me.ssdate.Text = "ToolStripStatusLabel6"
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(61, 4)
        '
        'txtremarks
        '
        Me.txtremarks.Location = New System.Drawing.Point(905, 9)
        Me.txtremarks.Name = "txtremarks"
        Me.txtremarks.Size = New System.Drawing.Size(12, 20)
        Me.txtremarks.TabIndex = 7
        Me.txtremarks.Visible = False
        '
        'txtsearch
        '
        Me.txtsearch.Location = New System.Drawing.Point(923, 8)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(11, 20)
        Me.txtsearch.TabIndex = 9
        Me.txtsearch.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(901, 9)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(33, 23)
        Me.Button1.TabIndex = 10
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'txts
        '
        Me.txts.Location = New System.Drawing.Point(718, 8)
        Me.txts.Name = "txts"
        Me.txts.Size = New System.Drawing.Size(100, 20)
        Me.txts.TabIndex = 12
        Me.txts.Visible = False
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(839, 6)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(33, 23)
        Me.Button2.TabIndex = 13
        Me.Button2.Text = "Button2"
        Me.Button2.UseVisualStyleBackColor = True
        Me.Button2.Visible = False
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.DeleteToolStripMenuItem.Text = "Delete"
        '
        'dj_monitoring_report
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(934, 561)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.txts)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtsearch)
        Me.Controls.Add(Me.txtremarks)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.dgmain)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.IsMdiContainer = True
        Me.Name = "dj_monitoring_report"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "DJ MONITORING FORM"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgmain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgmain As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents tsladd As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tslrefresh As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tslupload As System.Windows.Forms.ToolStripLabel
    Friend WithEvents tslmsl As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator6 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tslexport As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator7 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tslnpi As System.Windows.Forms.ToolStripLabel
    Friend WithEvents tslimport As System.Windows.Forms.ToolStripLabel
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents tststatus As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel2 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel3 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ssusername As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel4 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel5 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ssdate As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel6 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents RELEASEDToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ContextMenuStrip2 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ClosedToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CompleteToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ClosedToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsdjcomplet As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator8 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents txtremarks As System.Windows.Forms.TextBox
    Friend WithEvents txtsearch As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents txts As System.Windows.Forms.TextBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents UnreleasedToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tslclose As System.Windows.Forms.ToolStripLabel
    Friend WithEvents tsopen As System.Windows.Forms.ToolStripButton
    Friend WithEvents tslopen As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents ASPToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CUSTOMToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DCDCToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator9 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents DeleteToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
End Class
