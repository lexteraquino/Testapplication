Public Class filter_form
    Dim val As String
    Private Sub Filtervalue()
        cbcategory.Items.Clear()
        cbcategory.Items.Add("REMOVE") '0
        cbcategory.Items.Add("MODEL") '1
        cbcategory.Items.Add("TLA DJ") '2
        cbcategory.Items.Add("SUB DJ") '3
        cbcategory.Items.Add("MSL STATUS") '4
        cbcategory.Items.Add("ASSY LEVEL") '5


    End Sub

    Private Sub filter_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Filtervalue()

    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        If cbcategory.SelectedIndex = 1 Then
            val = "MODEL"
        ElseIf cbcategory.SelectedIndex = 2 Then
            val = "TLADJ"
        ElseIf cbcategory.SelectedIndex = 3 Then
            val = "SUBDJ"
        ElseIf cbcategory.SelectedIndex = 4 Then
            val = "MSLSTATUS"
        ElseIf cbcategory.SelectedIndex = 5 Then
            val = "ASSYLEVEL"
        End If

        If cbcategory.SelectedIndex = -1 Then
            MsgBox("Select Category To Filter!", vbCritical, Title:="Find")
        Else
            Try
                If cbcategory.Text = "REMOVE" Then
                    txtfilter.Clear()
                    dj_monitoring_report.bs.Filter = "MODEL Like '%" & txtfilter.Text & "%'"
                    dj_monitoring_report.dgmain.DataSource = dj_monitoring_report.bs
                    MsgBox("Filtered data Cleared!", vbInformation, Title:="Find")
                Else
                    'txtfilter.Clear()
                    dj_monitoring_report.bs.Filter = val & " Like '%" & txtfilter.Text & "%'"
                    dj_monitoring_report.dgmain.DataSource = dj_monitoring_report.bs
                    If dj_monitoring_report.dgmain.Rows.Count = 0 Then
                        txtfilter.Text = ""
                        dj_monitoring_report.bs.Filter = val & " Like '%" & txtfilter.Text & "%'"
                        dj_monitoring_report.dgmain.DataSource = dj_monitoring_report.bs
                        MsgBox("No Data Found!!", vbCritical, Title:="Find")
                    Else
                        MsgBox("Data Found!", vbInformation, Title:="Find")
                    End If

                End If
            Catch ex As Exception
                txtfilter.Clear()
                dj_monitoring_report.bs.Filter = "MODEL Like '%" & txtfilter.Text & "%'"
                dj_monitoring_report.dgmain.DataSource = dj_monitoring_report.bs
                MsgBox("No Data Found!!", vbCritical, Title:="Find")
            End Try
        End If
    End Sub
    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.Close()
        cbcategory.SelectedIndex = -1
        txtfilter.Text = ""
    End Sub

    Private Sub cbcategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbcategory.SelectedIndexChanged
        If cbcategory.SelectedIndex = 0 Then
            txtfilter.Enabled = False
            txtfilter.Text = ""
        Else
            txtfilter.Enabled = True
        End If
    End Sub
End Class