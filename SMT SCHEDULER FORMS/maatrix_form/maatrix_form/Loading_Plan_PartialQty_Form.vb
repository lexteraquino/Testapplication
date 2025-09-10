Public Class Loading_Plan_PartialQty_Form
    Dim balqty As Integer
    Dim baltorun As Integer
    Private Sub Loading_Plan_PartialQty_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        balqty = Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(12).Value
        txtqty.Text = Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(12).Value
    End Sub

    Private Sub txtqty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtqty.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub btnok_Click(sender As Object, e As EventArgs) Handles btnok.Click
        baltorun = txtqty.Text
        Loading_Plan_Addnew_Form.qtytorun = baltorun
        If baltorun <= balqty Then
            Loading_Plan_Addnew_Form.remainval = balqty - baltorun
            'MsgBox(Loading_Plan_Addnew_Form.qtytorun)
            Me.Hide()
            txtqty.Text = ""
            Loading_Plan_Select_Machine_Form.ShowDialog()
        ElseIf txtqty.Text = "" Then
            MsgBox("Please Input Qty!", vbCritical, Title:="Qty To Run")
        Else
            MsgBox("Partial Qty To Run Must Not be Greater Than Remaining Qty!", vbCritical, Title:="Qty To Run")
        End If

    End Sub

    Private Sub txtqty_MouseClick(sender As Object, e As MouseEventArgs) Handles txtqty.MouseClick
        txtqty.Text = ""
    End Sub

    Private Sub txtqty_TextChanged(sender As Object, e As EventArgs) Handles txtqty.TextChanged

    End Sub
End Class