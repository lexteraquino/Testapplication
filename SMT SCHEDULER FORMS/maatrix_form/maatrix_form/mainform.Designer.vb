<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class mainform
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
        Me.dgmatrix = New System.Windows.Forms.DataGridView()
        Me.cbxsearch = New System.Windows.Forms.ComboBox()
        CType(Me.dgmatrix, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgmatrix
        '
        Me.dgmatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgmatrix.Location = New System.Drawing.Point(46, 88)
        Me.dgmatrix.Name = "dgmatrix"
        Me.dgmatrix.Size = New System.Drawing.Size(535, 150)
        Me.dgmatrix.TabIndex = 0
        '
        'cbxsearch
        '
        Me.cbxsearch.FormattingEnabled = True
        Me.cbxsearch.Location = New System.Drawing.Point(450, 33)
        Me.cbxsearch.Name = "cbxsearch"
        Me.cbxsearch.Size = New System.Drawing.Size(121, 21)
        Me.cbxsearch.TabIndex = 1
        '
        'mainform
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(665, 363)
        Me.Controls.Add(Me.cbxsearch)
        Me.Controls.Add(Me.dgmatrix)
        Me.Name = "mainform"
        Me.Text = "mainform"
        CType(Me.dgmatrix, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents dgmatrix As System.Windows.Forms.DataGridView
    Friend WithEvents cbxsearch As System.Windows.Forms.ComboBox
End Class
