Public Class search_form
    Dim valint As Integer = 0
    Private Sub SearchCellValue()
        valint = 0
        Try
            For Each row As DataGridViewRow In dj_monitoring_report.dgmain.Rows
                For Each cell As DataGridViewCell In row.Cells
                    If cell.Value IsNot DBNull.Value And cell.Value IsNot Nothing Then 'you also need to check for the "Nothing" value
                        If cell.Value.ToString().Equals(txtfind.Text) Then
                            'dj_monitoring_report.MultiSelect = False
                            dj_monitoring_report.dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect 'add this to only select a cell, not the entire row
                            cell.Selected = True
                            valint += 1
                            MsgBox("Data Found!!", vbInformation)
                            Exit Sub
                        End If

                    End If
                Next
            Next
            If valint = 0 Then
                MsgBox("No Data Found!", vbCritical)
            End If
            valint = 0
        Catch ex As Exception

        End Try

    End Sub
    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.Close()
    End Sub

    Private Sub btnfind_Click(sender As Object, e As EventArgs) Handles btnfind.Click
        If txtfind.Text <> "" Then
            SearchCellValue()
        Else
            MsgBox("Input Value To search!", vbCritical, Title:="ERROR")
        End If
    End Sub

    Private Sub search_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class