Public Class filter_form
    Public sql As New dataclass
    Dim val As String
    Private Sub Filtervalue()
        cbcategory.Items.Clear()
        cbcategory.Items.Add("REMOVE") '0
        cbcategory.Items.Add("MODEL") '1
        cbcategory.Items.Add("TLA DJ") '2
        cbcategory.Items.Add("SUB DJ") '3
        cbcategory.Items.Add("MSL STATUS") '4
        cbcategory.Items.Add("ASSY LEVEL") '5
        cbcategory.Items.Add("PMC NAME") '6


    End Sub

    Private Sub filter_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Filtervalue()

    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        If cbcategory.SelectedIndex = 1 Then
            'sql.executequery("SELECT * FROM IMPORTED INNER JOIN MODELS ON IMPORTED.MODEL=MODELS.MODEL WHERE MODELS.PROMODEL='ASP' AND IMPORTED.MODELS='" & txtfilter.Text & "'")
            
            val = "MODEL"
        ElseIf cbcategory.SelectedIndex = 2 Then
            val = "TLA_DJ"
        ElseIf cbcategory.SelectedIndex = 3 Then
            val = "SUB_DJ"
        ElseIf cbcategory.SelectedIndex = 4 Then
            val = "MSL_STATUS"
        ElseIf cbcategory.SelectedIndex = 5 Then
            val = "ASSY_LEVEL"
        ElseIf cbcategory.SelectedIndex = 6 Then
            val = "PMC_NAME"
        End If
        sql.executequery("SELECT * FROM IMPORTED WHERE " & val & "='" & txtfilter.Text & "'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            dj_monitoring_report.table.Rows.Clear()
            For Each ctrimport As DataRow In sql.dbdt.Rows
                dj_monitoring_report.table.Rows.Add(ctrimport("ID_CODE"), "", ctrimport("MODEL"), ctrimport("TLA_DJ"), ctrimport("TLA_QTY"), ctrimport("SUB_DJ"), ctrimport("SUB_QTY"), ctrimport("ASSY_LEVEL"), _
                               ctrimport("DESCRIPTION"), ctrimport("DJ_STATUS"), ctrimport("REMARKS"), ctrimport("DATE_RELEASED"), ctrimport("MSL_STATUS"), ctrimport("DATE_MODIFIED"), _
                               ctrimport("MODEL_TYPE"), ctrimport("PROCESS_TYPE"), ctrimport("PROMODEL"), ctrimport("PMC_NAME"), ctrimport("ACTIVE"), ctrimport("ID_LISTING"), ctrimport("SESSION"), ctrimport("COMBINED"), ctrimport("SET_ID"), ctrimport("RE_UPDATE"))
            Next
            dj_monitoring_report.dgmain.Sort(dj_monitoring_report.dgmain.Columns(13), System.ComponentModel.ListSortDirection.Descending)
        Else
            MsgBox("No Data Found!", MsgBoxStyle.Critical, Title:="Find")
        End If
       

        'If cbcategory.SelectedIndex = 1 Then
        '    val = "MODEL"

        'ElseIf cbcategory.SelectedIndex = 2 Then
        '    val = "TLADJ"
        'ElseIf cbcategory.SelectedIndex = 3 Then
        '    val = "SUBDJ"
        'ElseIf cbcategory.SelectedIndex = 4 Then
        '    val = "MSLSTATUS"
        'ElseIf cbcategory.SelectedIndex = 5 Then
        '    val = "ASSYLEVEL"
        'ElseIf cbcategory.SelectedIndex = 6 Then
        '    val = "PMC_NAME"
        'End If


        'If cbcategory.SelectedIndex = -1 Then
        '    MsgBox("Select Category To Filter!", vbCritical, Title:="Find")
        'Else
        '    If txtfilter.Text <> "" Then
        '        Try
        '            If cbcategory.Text = "REMOVE" Then
        '                txtfilter.Clear()
        '                dj_monitoring_report.bs.Filter = "MODEL Like '%" & txtfilter.Text & "%'"
        '                dj_monitoring_report.dgmain.DataSource = dj_monitoring_report.bs
        '                MsgBox("Filtered data Cleared!", vbInformation, Title:="Find")
        '            Else
        '                'txtfilter.Clear()
        '                dj_monitoring_report.bs.Filter = val & " Like '%" & txtfilter.Text & "%'"
        '                dj_monitoring_report.dgmain.DataSource = dj_monitoring_report.bs
        '                If dj_monitoring_report.dgmain.Rows.Count = 0 Then
        '                    txtfilter.Text = ""
        '                    dj_monitoring_report.bs.Filter = val & " Like '%" & txtfilter.Text & "%'"
        '                    dj_monitoring_report.dgmain.DataSource = dj_monitoring_report.bs
        '                    MsgBox("No Data Found!!", vbCritical, Title:="Find")
        '                Else
        '                    MsgBox("Data Found!", vbInformation, Title:="Find")
        '                End If

        '            End If
        '        Catch ex As Exception
        '            txtfilter.Clear()
        '            dj_monitoring_report.bs.Filter = "MODEL Like '%" & txtfilter.Text & "%'"
        '            dj_monitoring_report.dgmain.DataSource = dj_monitoring_report.bs
        '            MsgBox("No Data Found!!", vbCritical, Title:="Find")
        '        End Try
        '    Else
        '        If cbcategory.Text = "REMOVE" Then
        '            txtfilter.Clear()
        '            dj_monitoring_report.bs.Filter = "MODEL Like '%" & txtfilter.Text & "%'"
        '            dj_monitoring_report.dgmain.DataSource = dj_monitoring_report.bs
        '            MsgBox("Filtered data Cleared!", vbInformation, Title:="Find")
        '        Else
        '            MsgBox("Input Data to Search!", vbExclamation, Title:="Search")
        '        End If

        '        End If

        'End If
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

    Private Sub txtfilter_TextChanged(sender As Object, e As EventArgs) Handles txtfilter.TextChanged

    End Sub
End Class