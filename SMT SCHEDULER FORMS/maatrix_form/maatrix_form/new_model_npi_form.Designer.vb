<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class new_model_npi_form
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cbcategory = New System.Windows.Forms.ComboBox()
        Me.cbmodel = New System.Windows.Forms.ComboBox()
        Me.btninput_save = New System.Windows.Forms.Button()
        Me.btncancel = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(26, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Category :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(39, 55)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(42, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Model :"
        '
        'cbcategory
        '
        Me.cbcategory.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cbcategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbcategory.FormattingEnabled = True
        Me.cbcategory.Items.AddRange(New Object() {"ASP", "CUSTOM", "DCDC"})
        Me.cbcategory.Location = New System.Drawing.Point(87, 19)
        Me.cbcategory.Name = "cbcategory"
        Me.cbcategory.Size = New System.Drawing.Size(102, 21)
        Me.cbcategory.TabIndex = 3
        '
        'cbmodel
        '
        Me.cbmodel.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cbmodel.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbmodel.FormattingEnabled = True
        Me.cbmodel.Location = New System.Drawing.Point(87, 55)
        Me.cbmodel.Name = "cbmodel"
        Me.cbmodel.Size = New System.Drawing.Size(174, 21)
        Me.cbmodel.TabIndex = 4
        '
        'btninput_save
        '
        Me.btninput_save.BackColor = System.Drawing.Color.LightGray
        Me.btninput_save.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btninput_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btninput_save.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btninput_save.Location = New System.Drawing.Point(80, 82)
        Me.btninput_save.Name = "btninput_save"
        Me.btninput_save.Size = New System.Drawing.Size(93, 31)
        Me.btninput_save.TabIndex = 5
        Me.btninput_save.Text = "Input/Save"
        Me.btninput_save.UseVisualStyleBackColor = False
        '
        'btncancel
        '
        Me.btncancel.BackColor = System.Drawing.Color.LightGray
        Me.btncancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btncancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btncancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncancel.Location = New System.Drawing.Point(179, 82)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(82, 31)
        Me.btncancel.TabIndex = 6
        Me.btncancel.Text = "Cancel"
        Me.btncancel.UseVisualStyleBackColor = False
        '
        'new_model_npi_form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gainsboro
        Me.ClientSize = New System.Drawing.Size(296, 125)
        Me.ControlBox = False
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.btninput_save)
        Me.Controls.Add(Me.cbmodel)
        Me.Controls.Add(Me.cbcategory)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "new_model_npi_form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Enter Model/Add New Model"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cbcategory As System.Windows.Forms.ComboBox
    Friend WithEvents cbmodel As System.Windows.Forms.ComboBox
    Friend WithEvents btninput_save As System.Windows.Forms.Button
    Friend WithEvents btncancel As System.Windows.Forms.Button
End Class
