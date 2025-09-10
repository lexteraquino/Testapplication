Public Class dj_cancel_complete_form
    Public sql As New dataclass
    Public index As Integer
    Public filtval As String
    Dim yearcomp As String
    Dim curdate As String
    Dim montcomp As String

    Private Sub LoadData()
        sql.executequery("SELECT * FROM LISTING_REPORT_TEST WHERE sessionID = 'cancelled';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                curdate = ctr("datemodified")
                Dim converted As DateTime = Convert.ToDateTime(curdate)
                Dim changedate As Date
                changedate = converted.AddDays(1083)
                changedate = changedate.ToString
                'MsgBox(changedate)
                If changedate > Date.Now.ToShortDateString.ToString Then
                    dgmain.Rows.Add(ctr("ID"), ctr("prod"), ctr("model"), ctr("tla_dj"), ctr("tla_qty").ToString, ctr("dj_no"), ctr("start_qty"), ctr("assy_no"), ctr("Description"), ctr("status"), ctr("remarks"), _
                                ctr("dateandtimereleased"), ctr("MSLStatus"), ctr("datemodified"))
                Else
                    sql.executequery("DELETE FROM LISTING_REPORT_TEST WHERE ID='" & ctr("ID") & "';")
                End If
            Next
        Else
            'MsgBox("No Data To Show!", vbOK + vbCritical)
        End If
    End Sub

    Private Sub unrel()
        dgmain.Rows(index).Cells(10).Value = "Unreleased"

        sql.executequery("SELECT TOP 1* FROM LISTING_REPORT_TEST WHERE ID='" & dgmain.Rows(index).Cells(0).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            sql.executequery("UPDATE LISTING_REPORT_TEST SET datemodified='" & Date.Now.ToShortDateString & "',date='" & Date.Now & "',Yearmodified='" & Year(Date.Now) & "',Monthmodified='" & MonthName(Month(Date.Now)) & "',MSLStatus='MSL Not Found',status='Unreleased',sessionID='newadd'" & _
                             "WHERE ID='" & dgmain.Rows(index).Cells(0).Value & "';")
            If sql.hasexception(True) Then Exit Sub
        End If

        sql.executequery("SELECT * FROM IMPORTED WHERE SUB_DJ='" & dgmain.Rows(index).Cells(5).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            sql.executequery("UPDATE IMPORTED SET DJ_STATUS='Unreleased',SET_ID='1'" & _
                             "WHERE SUB_DJ='" & dgmain.Rows(index).Cells(5).Value & "';")
        End If

        sql.executequery("SELECT TOP 1* FROM LISTING_REPORT_TEST WHERE ID='" & dgmain.Rows(index).Cells(0).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT TOP 1* FROM MODELS WHERE ID='" & ctr("ID_Models") & "';")
                If sql.hasexception(True) Then Exit Sub
                For Each x As DataRow In sql.dbdt.Rows
                    sql.executequery("SELECT TOP 1* FROM MATRIX WHERE ID='" & ctr("ID_Models") & "' AND ORACLE_ASSY='" & ctr("assy_no") & "';")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        For Each q As DataRow In sql.dbdt.Rows
                            dj_monitoring_report.dgmain.Rows.Add(x("ID"), ctr("prod"), ctr("Model"), ctr("tla_dj"), ctr("tla_qty"), ctr("dj_no"), ctr("start_qty"), ctr("assy_no"), ctr("Description"), "Unreleased", _
                                                                 ctr("remarks"), "", ctr("MSLStatus"), Date.Now.ToString, x("PROMODEL"), q("PROCESS"), x("PROCAT"), "", x("MODEL_TYPE"), ctr("ID"), ctr("sessionID"))
                        Next
                    Else
                        dj_monitoring_report.dgmain.Rows.Add(x("ID"), ctr("prod"), ctr("Model"), ctr("tla_dj"), ctr("tla_qty"), ctr("dj_no"), ctr("start_qty"), ctr("assy_no"), ctr("Description"), "Unreleased", _
                                                                 ctr("remarks"), "", ctr("MSLStatus"), Date.Now.ToString, x("PROMODEL"), "No Data Found In Database", x("PROCAT"), "", x("MODEL_TYPE"), ctr("ID"), ctr("sessionID"))
                    End If
                Next
            Next
        End If
    End Sub

    Private Sub dj_cancel_complete_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub


    Private Sub dgmain_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgmain.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub StatusStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles StatusStrip1.ItemClicked

    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click

        dgmain.Rows.Clear()
        Me.Close()

    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick
        Try
            index = e.RowIndex
            Dim selectedrow As DataGridViewRow
            selectedrow = dgmain.Rows(index)

        Catch ex As Exception
            'MsgBox("ERROR")
        End Try
    End Sub

    Private Sub UnreleasedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UnreleasedToolStripMenuItem.Click
        Dim valint As Integer
        valint = dgmain.Rows(index).Cells(0).Value
        Dim val As Integer = 0
        Dim result As MsgBoxResult = MsgBox("Do You Really Want To Unreleased Selected DJ?", vbYesNo + vbQuestion, Title:="Unreleased DJ")
        If result = MsgBoxResult.Yes Then
            unrel()
            dgmain.Rows.RemoveAt(index)
            MsgBox("Successfully Unreleased!", vbInformation)
        End If
    End Sub

End Class