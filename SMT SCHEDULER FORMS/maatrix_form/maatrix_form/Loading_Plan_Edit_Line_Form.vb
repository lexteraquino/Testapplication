Public Class Loading_Plan_Edit_Line_Form

    Public sql As New dataclass

    Private Sub clears()
        'txtbrdtype.Text = ""
        ' txtmodel.Text = ""
        txtprogramname.Text = ""
        txtuph.Text = ""
    End Sub

    Private Sub LoadData()
        'MsgBox(Loading_Plan_Add_Machine_Alloc_Form.dgmain.Rows(Loading_Plan_Add_Machine_Alloc_Form.index).Cells(0).Value)
        Try
            sql.executequery("SELECT * FROM MACHINE_ALLOCATION WHERE ID='" & Loading_Plan_Add_Machine_Alloc_Form.dgmain.Rows(Loading_Plan_Add_Machine_Alloc_Form.index).Cells(10).Value & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrmachine As DataRow In sql.dbdt.Rows
                    txtbrdtype.Text = Loading_Plan_Add_Machine_Alloc_Form.cbbrdtype.Text
                    txtmodel.Text = Loading_Plan_Add_Machine_Alloc_Form.cbmodel.Text
                    txtuph.Text = ctrmachine("UPH_THEORITICAL")
                    txtprogramname.Text = ctrmachine("PROGRAM_NAME")
                    cbprogramstat.Text = ctrmachine("PROGRAM_STATUS").ToString
                    cbstatus.Text = ctrmachine("Active_inactive").ToString
                Next
            End If
        Catch ex As Exception

        End Try
        
    End Sub

    Private Sub UpdateData()
        sql.executequery("UPDATE MACHINE_ALLOCATION SET UPH_THEORITICAL='" & txtuph.Text & "', PROGRAM_NAME='" & txtprogramname.Text & "',PROGRAM_STATUS = '" & cbprogramstat.Text & "', Active_inactive='" & cbstatus.Text & "'" & _
                         "WHERE ID='" & Loading_Plan_Add_Machine_Alloc_Form.dgmain.Rows(Loading_Plan_Add_Machine_Alloc_Form.index).Cells(10).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        MsgBox("Successfully Update!", MsgBoxStyle.Information, Title:="Update")
    End Sub


    Private Sub Loading_Plan_Edit_Line_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        UpdateData()
        clears()
        Loading_Plan_Add_Machine_Alloc_Form.RefreshToolStripMenuItem.PerformClick()
    End Sub
End Class