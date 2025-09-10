<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class add_maatrix_form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(add_maatrix_form))
        Me.btnsave = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cbmodel = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbcategory = New System.Windows.Forms.ComboBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtoracleassem = New System.Windows.Forms.TextBox()
        Me.txtdesc = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cbaismt = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cbprocess = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cbboardtype = New System.Windows.Forms.ComboBox()
        Me.txtpcb = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtboardpp = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.cbseq = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.cbpaste = New System.Windows.Forms.ComboBox()
        Me.txtnoc = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtlcm = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtvalue = New System.Windows.Forms.TextBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnsave
        '
        Me.btnsave.Cursor = System.Windows.Forms.Cursors.Hand
        resources.ApplyResources(Me.btnsave, "btnsave")
        Me.btnsave.Name = "btnsave"
        Me.btnsave.UseVisualStyleBackColor = True
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.Name = "Label2"
        '
        'cbmodel
        '
        Me.cbmodel.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cbmodel.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbmodel.FormattingEnabled = True
        resources.ApplyResources(Me.cbmodel, "cbmodel")
        Me.cbmodel.Name = "cbmodel"
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.Name = "Label1"
        '
        'cbcategory
        '
        Me.cbcategory.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbcategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbcategory.FormattingEnabled = True
        Me.cbcategory.Items.AddRange(New Object() {resources.GetString("cbcategory.Items"), resources.GetString("cbcategory.Items1"), resources.GetString("cbcategory.Items2")})
        resources.ApplyResources(Me.cbcategory, "cbcategory")
        Me.cbcategory.Name = "cbcategory"
        '
        'Button1
        '
        resources.ApplyResources(Me.Button1, "Button1")
        Me.Button1.Name = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.Name = "Label3"
        '
        'txtoracleassem
        '
        Me.txtoracleassem.Cursor = System.Windows.Forms.Cursors.IBeam
        resources.ApplyResources(Me.txtoracleassem, "txtoracleassem")
        Me.txtoracleassem.Name = "txtoracleassem"
        '
        'txtdesc
        '
        Me.txtdesc.Cursor = System.Windows.Forms.Cursors.IBeam
        resources.ApplyResources(Me.txtdesc, "txtdesc")
        Me.txtdesc.Name = "txtdesc"
        '
        'Label4
        '
        resources.ApplyResources(Me.Label4, "Label4")
        Me.Label4.Name = "Label4"
        '
        'Label5
        '
        resources.ApplyResources(Me.Label5, "Label5")
        Me.Label5.Name = "Label5"
        '
        'cbaismt
        '
        Me.cbaismt.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbaismt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbaismt.FormattingEnabled = True
        Me.cbaismt.Items.AddRange(New Object() {resources.GetString("cbaismt.Items"), resources.GetString("cbaismt.Items1")})
        resources.ApplyResources(Me.cbaismt, "cbaismt")
        Me.cbaismt.Name = "cbaismt"
        '
        'Label6
        '
        resources.ApplyResources(Me.Label6, "Label6")
        Me.Label6.Name = "Label6"
        '
        'cbprocess
        '
        Me.cbprocess.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cbprocess.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbprocess.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.cbprocess.FormattingEnabled = True
        resources.ApplyResources(Me.cbprocess, "cbprocess")
        Me.cbprocess.Name = "cbprocess"
        '
        'Label7
        '
        resources.ApplyResources(Me.Label7, "Label7")
        Me.Label7.Name = "Label7"
        '
        'cbboardtype
        '
        Me.cbboardtype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cbboardtype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbboardtype.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.cbboardtype.FormattingEnabled = True
        resources.ApplyResources(Me.cbboardtype, "cbboardtype")
        Me.cbboardtype.Name = "cbboardtype"
        Me.cbboardtype.Sorted = True
        '
        'txtpcb
        '
        Me.txtpcb.Cursor = System.Windows.Forms.Cursors.IBeam
        resources.ApplyResources(Me.txtpcb, "txtpcb")
        Me.txtpcb.Name = "txtpcb"
        '
        'Label8
        '
        resources.ApplyResources(Me.Label8, "Label8")
        Me.Label8.Name = "Label8"
        '
        'txtboardpp
        '
        Me.txtboardpp.Cursor = System.Windows.Forms.Cursors.IBeam
        resources.ApplyResources(Me.txtboardpp, "txtboardpp")
        Me.txtboardpp.Name = "txtboardpp"
        '
        'Label9
        '
        resources.ApplyResources(Me.Label9, "Label9")
        Me.Label9.Name = "Label9"
        '
        'Label10
        '
        resources.ApplyResources(Me.Label10, "Label10")
        Me.Label10.Name = "Label10"
        '
        'cbseq
        '
        Me.cbseq.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbseq.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbseq.FormattingEnabled = True
        resources.ApplyResources(Me.cbseq, "cbseq")
        Me.cbseq.Name = "cbseq"
        '
        'Label11
        '
        resources.ApplyResources(Me.Label11, "Label11")
        Me.Label11.Name = "Label11"
        '
        'cbpaste
        '
        Me.cbpaste.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbpaste.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbpaste.FormattingEnabled = True
        resources.ApplyResources(Me.cbpaste, "cbpaste")
        Me.cbpaste.Items.AddRange(New Object() {resources.GetString("cbpaste.Items"), resources.GetString("cbpaste.Items1"), resources.GetString("cbpaste.Items2")})
        Me.cbpaste.Name = "cbpaste"
        '
        'txtnoc
        '
        Me.txtnoc.Cursor = System.Windows.Forms.Cursors.IBeam
        resources.ApplyResources(Me.txtnoc, "txtnoc")
        Me.txtnoc.Name = "txtnoc"
        '
        'Label12
        '
        resources.ApplyResources(Me.Label12, "Label12")
        Me.Label12.Name = "Label12"
        '
        'txtlcm
        '
        Me.txtlcm.Cursor = System.Windows.Forms.Cursors.IBeam
        resources.ApplyResources(Me.txtlcm, "txtlcm")
        Me.txtlcm.Name = "txtlcm"
        '
        'Label13
        '
        resources.ApplyResources(Me.Label13, "Label13")
        Me.Label13.Name = "Label13"
        '
        'txtvalue
        '
        resources.ApplyResources(Me.txtvalue, "txtvalue")
        Me.txtvalue.Name = "txtvalue"
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.SystemColors.ButtonHighlight
        resources.ApplyResources(Me.Button2, "Button2")
        Me.Button2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Button2.Name = "Button2"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        resources.ApplyResources(Me.PictureBox1, "PictureBox1")
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.TabStop = False
        Me.ToolTip1.SetToolTip(Me.PictureBox1, resources.GetString("PictureBox1.ToolTip"))
        '
        'PictureBox2
        '
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        resources.ApplyResources(Me.PictureBox2, "PictureBox2")
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.TabStop = False
        Me.ToolTip1.SetToolTip(Me.PictureBox2, resources.GetString("PictureBox2.ToolTip"))
        '
        'PictureBox3
        '
        Me.PictureBox3.Cursor = System.Windows.Forms.Cursors.Hand
        resources.ApplyResources(Me.PictureBox3, "PictureBox3")
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.TabStop = False
        Me.ToolTip1.SetToolTip(Me.PictureBox3, resources.GetString("PictureBox3.ToolTip"))
        '
        'add_maatrix_form
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Controls.Add(Me.PictureBox3)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.txtvalue)
        Me.Controls.Add(Me.txtlcm)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txtnoc)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.cbpaste)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.cbseq)
        Me.Controls.Add(Me.txtboardpp)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtpcb)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.cbboardtype)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.cbprocess)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.cbaismt)
        Me.Controls.Add(Me.txtdesc)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtoracleassem)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cbmodel)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cbcategory)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "add_maatrix_form"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnsave As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cbmodel As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cbcategory As System.Windows.Forms.ComboBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtoracleassem As System.Windows.Forms.TextBox
    Friend WithEvents txtdesc As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cbaismt As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cbprocess As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cbboardtype As System.Windows.Forms.ComboBox
    Friend WithEvents txtpcb As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtboardpp As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents cbseq As System.Windows.Forms.ComboBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents cbpaste As System.Windows.Forms.ComboBox
    Friend WithEvents txtnoc As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtlcm As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtvalue As System.Windows.Forms.TextBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
End Class
