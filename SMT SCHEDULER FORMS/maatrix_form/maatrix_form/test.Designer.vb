<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class test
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
        Me.txtval1 = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.txtval2 = New System.Windows.Forms.TextBox()
        Me.lblhrs = New System.Windows.Forms.Label()
        Me.txtval3 = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'txtval1
        '
        Me.txtval1.Location = New System.Drawing.Point(124, 80)
        Me.txtval1.Name = "txtval1"
        Me.txtval1.Size = New System.Drawing.Size(118, 20)
        Me.txtval1.TabIndex = 1
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(124, 222)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(125, 23)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'txtval2
        '
        Me.txtval2.Location = New System.Drawing.Point(124, 175)
        Me.txtval2.Name = "txtval2"
        Me.txtval2.Size = New System.Drawing.Size(118, 20)
        Me.txtval2.TabIndex = 3
        '
        'lblhrs
        '
        Me.lblhrs.AutoSize = True
        Me.lblhrs.Location = New System.Drawing.Point(308, 80)
        Me.lblhrs.Name = "lblhrs"
        Me.lblhrs.Size = New System.Drawing.Size(13, 13)
        Me.lblhrs.TabIndex = 4
        Me.lblhrs.Text = "0"
        '
        'txtval3
        '
        Me.txtval3.Location = New System.Drawing.Point(124, 118)
        Me.txtval3.Name = "txtval3"
        Me.txtval3.Size = New System.Drawing.Size(118, 20)
        Me.txtval3.TabIndex = 5
        '
        'test
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(753, 371)
        Me.Controls.Add(Me.txtval3)
        Me.Controls.Add(Me.lblhrs)
        Me.Controls.Add(Me.txtval2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtval1)
        Me.Name = "test"
        Me.Text = "test"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtval1 As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents txtval2 As System.Windows.Forms.TextBox
    Friend WithEvents lblhrs As System.Windows.Forms.Label
    Friend WithEvents txtval3 As System.Windows.Forms.TextBox
End Class
