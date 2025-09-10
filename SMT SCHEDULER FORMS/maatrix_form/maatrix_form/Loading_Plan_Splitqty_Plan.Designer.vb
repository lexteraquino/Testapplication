<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Loading_Plan_Splitqty_Plan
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
        Me.btnsplit = New System.Windows.Forms.Button()
        Me.txtqty = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtremainqtyrun = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtqtyplan = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtwip = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnsplit
        '
        Me.btnsplit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnsplit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsplit.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsplit.Location = New System.Drawing.Point(126, 123)
        Me.btnsplit.Name = "btnsplit"
        Me.btnsplit.Size = New System.Drawing.Size(77, 23)
        Me.btnsplit.TabIndex = 5
        Me.btnsplit.Text = "Split"
        Me.btnsplit.UseVisualStyleBackColor = True
        '
        'txtqty
        '
        Me.txtqty.Location = New System.Drawing.Point(126, 97)
        Me.txtqty.Name = "txtqty"
        Me.txtqty.Size = New System.Drawing.Size(77, 20)
        Me.txtqty.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 100)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(57, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Enter Qty :"
        '
        'txtremainqtyrun
        '
        Me.txtremainqtyrun.Enabled = False
        Me.txtremainqtyrun.Location = New System.Drawing.Point(126, 12)
        Me.txtremainqtyrun.Name = "txtremainqtyrun"
        Me.txtremainqtyrun.Size = New System.Drawing.Size(77, 20)
        Me.txtremainqtyrun.TabIndex = 7
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(117, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Remaining Qty to Run :"
        '
        'txtqtyplan
        '
        Me.txtqtyplan.Enabled = False
        Me.txtqtyplan.Location = New System.Drawing.Point(126, 42)
        Me.txtqtyplan.Name = "txtqtyplan"
        Me.txtqtyplan.Size = New System.Drawing.Size(77, 20)
        Me.txtqtyplan.TabIndex = 9
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(9, 45)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Qty Planned :"
        '
        'txtwip
        '
        Me.txtwip.Enabled = False
        Me.txtwip.Location = New System.Drawing.Point(126, 71)
        Me.txtwip.Name = "txtwip"
        Me.txtwip.Size = New System.Drawing.Size(77, 20)
        Me.txtwip.TabIndex = 10
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(9, 74)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(58, 13)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Total WIP:"
        '
        'Loading_Plan_Splitqty_Plan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(231, 159)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtwip)
        Me.Controls.Add(Me.txtqtyplan)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtremainqtyrun)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnsplit)
        Me.Controls.Add(Me.txtqty)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "Loading_Plan_Splitqty_Plan"
        Me.Text = "SPLIT QTY LOAD"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnsplit As System.Windows.Forms.Button
    Friend WithEvents txtqty As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtremainqtyrun As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtqtyplan As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtwip As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
End Class
