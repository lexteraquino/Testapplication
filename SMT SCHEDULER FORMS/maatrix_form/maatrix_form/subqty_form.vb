Public Class subqty_form

    Private Sub subqty_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtnewqty.Text = dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(6).Value
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'declare variable
        dj_monitoring_report.datemod = Date.Now.ToShortDateString
        'dj_monitoring_report.datecreate = Date.Now.ToString
        'dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(13).Value = dj_monitoring_report.datemod
        'dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(9).Value = "Released"
        'dj_monitoring_report.datecreate = MonthName(Month(dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(13).Value)).ToUpper
        'dj_monitoring_report.yearmod = Year(dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(13).Value)
        'dj_monitoring_report.djstat = "Released"

        'dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(9).Value = "Released"
        'dj_monitoring_report.datemod = Date.Now.ToShortDateString
        'declare variable
        dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(13).Value = dj_monitoring_report.datemod
        dj_monitoring_report.datecreate = Date.Now.ToString
        dj_monitoring_report.monthmod = MonthName(Month(dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(13).Value)).ToUpper
        dj_monitoring_report.yearmod = Year(dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(13).Value)
        dj_monitoring_report.djstat = "Released"
        dj_monitoring_report.subqty = dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(6).Value
        dj_monitoring_report.datetimerel = Date.Now.ToString
        dj_monitoring_report.daterel = Date.Now.ToShortDateString
        dj_monitoring_report.subqty = txtnewqty.Text
        dj_monitoring_report.dgmain.Rows(dj_monitoring_report.index).Cells(6).Value = txtnewqty.Text
        Me.Hide()
        txtnewqty.Text = ""
        'MsgBox(dj_monitoring_report.datecreate & dj_monitoring_report.yearmod & dj_monitoring_report.datemod & dj_monitoring_report.djstat & dj_monitoring_report.subqty)
    End Sub
End Class