Imports Microsoft.Office.Core
Imports Excel = Microsoft.Office.Interop.Excel
Imports ExcelAutoFormat = Microsoft.Office.Interop.Excel.XlRangeAutoFormat
Imports Microsoft.Office.Interop
Imports System.IO
Imports System.Xml.XPath
Imports System.Data
Imports System.Xml

Public Class Output_Monitoring_Form
    Public sql As New dataclass
    Public val As String
    Public table As New DataTable
    Public bs As New BindingSource
    Public searchval As String

    Private Sub LoadDataCb()
        cbline.Items.Add("ALL")
        sql.executequery("SELECT DISTINCT LINE FROM LINE_TYPE WHERE LINE_TYPE='" & val & "' AND LOCATION='" & login_form.loc & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrline As DataRow In sql.dbdt.Rows
                cbline.Items.Add(ctrline("LINE").ToString)
            Next
        End If
    End Sub


    Private Sub LoadDate()
        If cbline.SelectedIndex = 0 Then
            cbdate.Items.Clear()
            sql.executequery("SELECT DISTINCT YEARMODIFIED FROM WIP_TEST ;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    cbdate.Items.Add(ctrwip("YEARMODIFIED"))
                Next
            End If
        Else
            cbdate.Items.Clear()
            sql.executequery("SELECT DISTINCT YEARMODIFIED FROM WIP_TEST WHERE line='" & cbline.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    cbdate.Items.Add(ctrwip("YEARMODIFIED"))
                Next
            End If
        End If
        
    End Sub

    Private Sub loadDateSearch()
        If cbline.SelectedIndex = 0 Then
            dgmain.Rows.Clear()
            sql.executequery("SELECT * FROM WIP_TEST WHERE YEARMODIFIED='" & cbdate.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                    'If sql.hasexception(True) Then Exit Sub
                    'For Each ctrplan As DataRow In sql.dbdt.Rows
                    dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                     ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                     ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                    'Next
                Next
            Else
                MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")
            End If
        Else
            dgmain.Rows.Clear()
            sql.executequery("SELECT * FROM WIP_TEST WHERE YEARMODIFIED='" & cbdate.Text & "' AND line='" & cbline.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                    'If sql.hasexception(True) Then Exit Sub
                    'For Each ctrplan As DataRow In sql.dbdt.Rows
                    dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                     ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                     ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                    'Nextc
                Next
            Else
                MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")
            End If
        End If
       
    End Sub

    Private Sub LoadDataPerMonth()
        If cbline.SelectedIndex = 0 Then
            dgmain.Rows.Clear()
            sql.executequery("SELECT * FROM WIP_TEST WHERE YEARMODIFIED='" & cbdate.Text & "' AND MONTHMODIFIED='" & cbfrom.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                    'If sql.hasexception(True) Then Exit Sub
                    'For Each ctrplan As DataRow In sql.dbdt.Rows
                    dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                     ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                     ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                    'Next
                Next
                cbdays.Visible = True
                LoadDateVal()
            Else
                MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")
                cbdays.Visible = False
            End If
        Else
            dgmain.Rows.Clear()
            sql.executequery("SELECT * FROM WIP_TEST WHERE YEARMODIFIED='" & cbdate.Text & "' AND line='" & cbline.Text & "' AND MONTHMODIFIED='" & cbfrom.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                    'If sql.hasexception(True) Then Exit Sub
                    'For Each ctrplan As DataRow In sql.dbdt.Rows
                    dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                     ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                     ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                    'Next
                Next
                cbdays.Visible = True
                LoadDateVal()
            Else
                MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")
                cbdays.Visible = False
            End If
        End If
       
    End Sub

    Private Sub LoadDataPerDay()
        If cbline.SelectedIndex = 0 Then
            dgmain.Rows.Clear()
            sql.executequery("SELECT * FROM WIP_TEST WHERE YEARMODIFIED='" & cbdate.Text & "' AND MONTHMODIFIED='" & cbfrom.Text & "' AND DAYMODIFIED='" & cbdays.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                    'If sql.hasexception(True) Then Exit Sub
                    'For Each ctrplan As DataRow In sql.dbdt.Rows
                    dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                     ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                     ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                    'Next
                Next

            Else
                MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")

            End If
        Else
            dgmain.Rows.Clear()
            sql.executequery("SELECT * FROM WIP_TEST WHERE YEARMODIFIED='" & cbdate.Text & "' AND line='" & cbline.Text & "' AND MONTHMODIFIED='" & cbfrom.Text & "' AND DAYMODIFIED='" & cbdays.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                    'If sql.hasexception(True) Then Exit Sub
                    'For Each ctrplan As DataRow In sql.dbdt.Rows
                    dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                     ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                     ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                    ' Next
                Next

            Else
                MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")

            End If
        End If
      
    End Sub

    Private Sub LoadDataPerCat()
        dgmain.Rows.Clear()
        sql.executequery("SELECT * FROM WIP_TEST WHERE " & searchval & "='" & cbseacrh.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrwip As DataRow In sql.dbdt.Rows
                'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                'If sql.hasexception(True) Then Exit Sub
                'For Each ctrplan As DataRow In sql.dbdt.Rows
                dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                 ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                 ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                'Next
            Next
        Else
            MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")
        End If
    End Sub

    Private Sub LoadDataCbCat()
        If cbline.SelectedIndex = 0 Then
            cbseacrh.Items.Clear()
            sql.executequery("SELECT DISTINCT " & searchval & " FROM WIP_TEST ;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    cbseacrh.Items.Add(ctrwip("" & searchval & ""))
                Next
            End If
        Else
            cbseacrh.Items.Clear()
            sql.executequery("SELECT DISTINCT " & searchval & " FROM WIP_TEST WHERE line='" & cbline.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    cbseacrh.Items.Add(ctrwip("" & searchval & ""))
                Next
            End If
        End If
       

    End Sub

    Private Sub LoadDateVal()
        If cbline.SelectedIndex = 0 Then
            cbdays.Items.Clear()
            cbdays.Items.Add("Days")
            cbdays.SelectedIndex = 0
            sql.executequery("SELECT DISTINCT DAYMODIFIED FROM WIP_TEST WHERE YEARMODIFIED='" & cbdate.Text & "' AND MONTHMODIFIED='" & cbfrom.Text & "' ORDER BY DAYMODIFIED ASC;")
            If sql.hasexception(True) Then Exit Sub
            For Each ctrday As DataRow In sql.dbdt.Rows
                cbdays.Items.Add(ctrday("DAYMODIFIED"))
            Next
        Else
            cbdays.Items.Clear()
            cbdays.Items.Add("Days")
            cbdays.SelectedIndex = 0
            sql.executequery("SELECT DISTINCT DAYMODIFIED FROM WIP_TEST WHERE YEARMODIFIED='" & cbdate.Text & "' AND line='" & cbline.Text & "' AND MONTHMODIFIED='" & cbfrom.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            For Each ctrday As DataRow In sql.dbdt.Rows
                cbdays.Items.Add(ctrday("DAYMODIFIED"))
            Next
        End If
       
    End Sub

    'Private Sub LoadData()
    '    'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE LINE ='" & cbline.Text & "';")
    '    'If sql.hasexception(True) Then Exit Sub
    '    'If sql.recordcount > 0 Then
    '    '    For Each ctrload As DataRow In sql.dbdt.Rows
    '    '        sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & ctrload("ID_LIST") & "';")
    '    '        If sql.hasexception(True) Then Exit Sub
    '    '        For Each ctrrecord As DataRow In sql.dbdt.Rows
    '    '            dgmain.Rows.Add(ctrload("ID_code"), ctrload("ID_LIST"), "1", ctrload("LINE"), ctrload("RUNDATE"), ctrload("datemodified"), ctrload("datemodified"), ctrload("dayshift"), ctrload("MODEL"), _
    '    '                            ctrload("BRD_TYPE"), ctrload("SUBASSY"), ctrload("tla_dj"), ctrload("dj_no"), ctrload("sub_qty"), ctrrecord("OUTPUT"), ctrload("WIPBALANCE"), ctrload("UPH"), )
    '    '        Next
    '    '    Next
    '    'Else
    '    '    MsgBox("No Data Found For Line :" & cbline.Text & "", MsgBoxStyle.Critical, Title:="Load Data")
    '    'End If
    'End Sub

    Public Sub TableCol()
        table.Columns.Add("ID") '0
        table.Columns.Add("ID_LINE") '1
        table.Columns.Add("OTHERS") '2
        table.Columns.Add("LINE") '3
        table.Columns.Add("RUN_DATE") '4
        table.Columns.Add("TIME_MODIFIED") '5
        table.Columns.Add("DATE/TIME_MODIFIED") '6
        table.Columns.Add("SHIFT") '7
        table.Columns.Add("MODEL") '8
        table.Columns.Add("BRD_TYPE") '9
        table.Columns.Add("SUB_ASSY") '10
        table.Columns.Add("TLA_DJ_NO") '11
        table.Columns.Add("SUB_DJ_NO") '12
        table.Columns.Add("SUB_QTY") '13
        table.Columns.Add("QTY_TRANSACTED") '14
        table.Columns.Add("OUTPUT") '15
        table.Columns.Add("BALANCE") '16
        table.Columns.Add("PRODUCTION_UPD") '17
        table.Columns.Add("ACTUAL_UPH") '18
        table.Columns.Add("NOC") '19
        table.Columns.Add("USERNAME") '20
        table.Columns.Add("START_TIME") '21
        table.Columns.Add("END_TIME_PROCESS") '22
        table.Columns.Add("TTL_HOUR") '23
        table.Columns.Add("ENDORSE_TO") '24
        table.Columns.Add("UPH_REMARKS") '25
        table.Columns.Add("PROGRAM_NAME") '26
        table.Columns.Add("PROGRAM_CPH") '27
        table.Columns.Add("ACTUAL_PLACEMENT") '28

        bs.DataSource = table
        dgmain.DataSource = bs


    End Sub

    Private Sub DataAccess()
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND output_monitoring_edit='ACCESS'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount = 0 Then
            tsladdnew.Enabled = False
            tsledit.Enabled = False
            tsldelete.Enabled = False
        End If

        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND Output_monitoring_delete='ACCESS'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            tsldelete.Enabled = True
        Else
            tsldelete.Enabled = False
        End If
    End Sub

    Private Sub Delete()
        Try
            For Each ctrdel As DataGridViewRow In dgmain.SelectedRows
                sql.executequery("DELETE FROM WIP_TEST WHERE ID_WIP='" & ctrdel.Cells(0).Value & "'")
                If sql.hasexception(True) Then Exit Sub
                dgmain.Rows.Remove(ctrdel)
            Next
            MsgBox("Successfully Delete!", MsgBoxStyle.Information, Title:="Delete")
        Catch ex As Exception

        End Try
       
    End Sub

    Private Sub Output_Monitoring_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TableCol()


        tsusername.Text = login_form.username
        tstime.Text = login_form.logintime
        tsdate.Text = Date.Now
        cbdays.Items.Clear()
        cbdays.Items.Add("Day")
        DataAccess()
    End Sub

    Private Sub cbsearchopt_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbsearchopt.SelectedIndexChanged

        If cbsearchopt.SelectedIndex = 3 Then
            cbseacrh.SelectedIndex = -1
            cbdate.SelectedIndex = -1
            cbdays.SelectedIndex = 0
            cbfrom.SelectedIndex = 0

            cbseacrh.Visible = False
            cbdate.Visible = True
            'cbdays.Visible = True
            cbfrom.Visible = True

        ElseIf cbsearchopt.SelectedIndex = 2 Then
            cbseacrh.SelectedIndex = -1
            cbdate.SelectedIndex = -1
            cbdays.SelectedIndex = -1
            cbfrom.SelectedIndex = 0

            cbseacrh.Visible = True
            cbdate.Visible = False
            cbdays.Visible = False
            cbfrom.Visible = False
            searchval = "SUBASSY"
            LoadDataCbCat()

        ElseIf cbsearchopt.SelectedIndex = 1 Then
            cbseacrh.SelectedIndex = -1
            cbdate.SelectedIndex = -1
            cbdays.SelectedIndex = -1
            cbfrom.SelectedIndex = 0

            cbseacrh.Visible = True
            cbdate.Visible = False
            cbdays.Visible = False
            cbfrom.Visible = False
            searchval = "MODEL"
            LoadDataCbCat()
        ElseIf cbsearchopt.SelectedIndex = 4 Then
            cbseacrh.SelectedIndex = -1
            cbdate.SelectedIndex = -1
            cbdays.SelectedIndex = -1
            cbfrom.SelectedIndex = 0

            cbseacrh.Visible = True
            cbdate.Visible = False
            cbdays.Visible = False
            cbfrom.Visible = False
            searchval = "USERNAME"
            LoadDataCbCat()
        ElseIf cbsearchopt.SelectedIndex = 5 Then
            cbseacrh.SelectedIndex = -1
            cbdate.SelectedIndex = -1
            cbdays.SelectedIndex = -1
            cbfrom.SelectedIndex = 0

            cbseacrh.Visible = True
            cbdate.Visible = False
            cbdays.Visible = False
            cbfrom.Visible = False
            searchval = "TLA_DJ"
            LoadDataCbCat()
        ElseIf cbsearchopt.SelectedIndex = 6 Then
            cbseacrh.SelectedIndex = -1
            cbdate.SelectedIndex = -1
            cbdays.SelectedIndex = -1
            cbfrom.SelectedIndex = 0

            cbseacrh.Visible = True
            cbdate.Visible = False
            cbdays.Visible = False
            cbfrom.Visible = False
            searchval = "DJ_NO"
            LoadDataCbCat()
        Else
            cbseacrh.SelectedIndex = -1
            cbdate.SelectedIndex = -1
            cbfrom.SelectedIndex = 0
            cbdate.SelectedIndex = -1

            cbseacrh.Visible = False
            cbdate.Visible = False
            cbfrom.Visible = False
            cbdays.Visible = False

        End If
    End Sub

    Private Sub AIToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AIToolStripMenuItem.Click
        val = "AI"
        cbline.Items.Clear()
        dgmain.Rows.Clear()
        LoadDataCb()
    End Sub

    Private Sub SMTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SMTToolStripMenuItem.Click
        val = "SMT"
        cbline.Items.Clear()
        dgmain.Rows.Clear()
        LoadDataCb()
    End Sub

    Private Sub SearchModel()

    End Sub

    Private Sub cbline_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbline.SelectedIndexChanged
        dgmain.Rows.Clear()
        cbsearchopt.SelectedIndex = -1
        LoadDate()
        If cbline.SelectedIndex = 0 Then
            dgmain.Rows.Clear()
            sql.executequery("SELECT * FROM WIP_TEST ;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                    'If sql.hasexception(True) Then Exit Sub
                    'For Each ctrplan As DataRow In sql.dbdt.Rows
                    dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                     ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                     ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                    'Next
                Next
            Else
                MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")
            End If
        Else
            sql.executequery("SELECT * FROM WIP_TEST WHERE line='" & cbline.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                    'If sql.hasexception(True) Then Exit Sub
                    'For Each ctrplan As DataRow In sql.dbdt.Rows
                    dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                     ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                     ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                    'Next
                Next
            Else
                MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")
            End If
        End If
        'LoadDataCb()
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click

    End Sub

    Private Sub tslopen_MouseEnter(sender As Object, e As EventArgs) Handles tslopen.MouseEnter
        tslopen.BackColor = Color.DeepSkyBlue
        tslopen.ForeColor = Color.White
    End Sub

    Private Sub tslopen_MouseLeave(sender As Object, e As EventArgs) Handles tslopen.MouseLeave
        tslopen.BackColor = Color.LightGray
        tslopen.ForeColor = Color.Black
    End Sub

    Private Sub tslclose_Click(sender As Object, e As EventArgs) Handles tslclose.Click
        If MsgBox("Do you Really Want To Close this Form?", vbYesNo + vbQuestion, Title:="Close") = vbYes Then
            val = ""
            dgmain.Rows.Clear()
            cbline.SelectedIndex = -1
            cbsearchopt.SelectedIndex = -1
            cbline.Items.Clear()
            Me.Close()
            main_form.Show()
        End If
       
    End Sub


    Private Sub tsladdnew_MouseEnter(sender As Object, e As EventArgs) Handles tsladdnew.MouseEnter
        tsladdnew.BackColor = Color.DeepSkyBlue
        tsladdnew.ForeColor = Color.White
    End Sub

    Private Sub tsladdnew_MouseLeave(sender As Object, e As EventArgs) Handles tsladdnew.MouseLeave
        tsladdnew.BackColor = Color.LightGray
        tsladdnew.ForeColor = Color.Black
    End Sub

    Private Sub tsledit_MouseEnter(sender As Object, e As EventArgs) Handles tsledit.MouseEnter
        tsledit.BackColor = Color.DeepSkyBlue
        tsledit.ForeColor = Color.White
    End Sub

    Private Sub tsledit_MouseLeave(sender As Object, e As EventArgs) Handles tsledit.MouseLeave
        tsledit.BackColor = Color.LightGray
        tsledit.ForeColor = Color.Black
    End Sub

    Private Sub tslrefresh_MouseEnter(sender As Object, e As EventArgs) Handles tslrefresh.MouseEnter
        tslrefresh.BackColor = Color.DeepSkyBlue
        tslrefresh.ForeColor = Color.White
    End Sub

    Private Sub tslrefresh_MouseLeave(sender As Object, e As EventArgs) Handles tslrefresh.MouseLeave
        tslrefresh.BackColor = Color.LightGray
        tslrefresh.ForeColor = Color.Black
    End Sub

    Private Sub tslexport_MouseEnter(sender As Object, e As EventArgs) Handles tslexport.MouseEnter
        tslexport.BackColor = Color.DeepSkyBlue
        tslexport.ForeColor = Color.White
    End Sub

    Private Sub tslexport_MouseLeave(sender As Object, e As EventArgs) Handles tslexport.MouseLeave
        tslexport.BackColor = Color.LightGray
        tslexport.ForeColor = Color.Black
    End Sub

    Private Sub tsldelete_MouseEnter(sender As Object, e As EventArgs) Handles tsldelete.MouseEnter
        tsldelete.BackColor = Color.DeepSkyBlue
        tsldelete.ForeColor = Color.White
    End Sub

    Private Sub tsldelete_MouseLeave(sender As Object, e As EventArgs) Handles tsldelete.MouseLeave
        tsldelete.BackColor = Color.LightGray
        tsldelete.ForeColor = Color.Black
    End Sub

    Private Sub tslclose_MouseEnter(sender As Object, e As EventArgs) Handles tslclose.MouseEnter
        tslclose.BackColor = Color.DeepSkyBlue
        tslclose.ForeColor = Color.White
    End Sub

    Private Sub tslclose_MouseLeave(sender As Object, e As EventArgs) Handles tslclose.MouseLeave
        tslclose.BackColor = Color.LightGray
        tslclose.ForeColor = Color.Black
    End Sub



    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick

    End Sub

    Private Sub dgmain_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgmain.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub
    Private Sub tsladdnew_Click(sender As Object, e As EventArgs) Handles tsladdnew.Click
        Output_Monitoring_Add_New_Form.ShowDialog()
    End Sub

    Private Sub cbdate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cbdate.KeyPress
        'If Asc(e.KeyChar) < 47 Or Asc(e.KeyChar) > 57 Then
        '    e.Handled = True
        '    If Asc(e.KeyChar) = 8 Then
        '        e.Handled = False
        '    End If
        'End If
    End Sub

    Private Sub cbdate_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbdate.SelectedIndexChanged
        dgmain.Rows.Clear()
        If cbdate.SelectedIndex > -1 Then
            loadDateSearch()
        End If
    End Sub


    Private Sub cbfrom_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbfrom.SelectedIndexChanged
        dgmain.Rows.Clear()
        If cbfrom.SelectedIndex > 0 Then
            dgmain.Rows.Clear()
            LoadDataPerMonth()
        End If

    End Sub

    Private Sub cbseacrh_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbseacrh.SelectedIndexChanged
        dgmain.Rows.Clear()
        If cbseacrh.SelectedIndex > -1 Then
            LoadDataPerCat()
        End If
    End Sub

    Private Sub tslexport_Click(sender As Object, e As EventArgs) Handles tslexport.Click
        Try
            If dgmain.Rows.Count > 0 Then
                ExportData()
            Else
                MsgBox("No Data Display To Import!", MsgBoxStyle.Critical, Title:="Export")
            End If
        Catch ex As Exception
            MsgBox("EXEC QUERY ERROR:" & vbNewLine & ex.Message, MsgBoxStyle.Critical, "EXCEPTION")
        End Try
        
    End Sub

    Private Sub tsledit_Click(sender As Object, e As EventArgs) Handles tsledit.Click
        Output_Monitoring_Edit_Form.ShowDialog()
    End Sub

    Private Sub cbdays_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbdays.SelectedIndexChanged
        If cbline.SelectedIndex = 0 Then
            dgmain.Rows.Clear()
            If cbdays.SelectedIndex > 0 Then
                dgmain.Rows.Clear()
                LoadDataPerDay()
            ElseIf cbdays.SelectedIndex = 0 Then
                dgmain.Rows.Clear()
                sql.executequery("SELECT * FROM WIP_TEST WHERE YEARMODIFIED='" & cbdate.Text & "' AND MONTHMODIFIED='" & cbfrom.Text & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrwip As DataRow In sql.dbdt.Rows
                        'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                        'If sql.hasexception(True) Then Exit Sub
                        'For Each ctrplan As DataRow In sql.dbdt.Rows
                        dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                         ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                         ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                        'Next
                    Next
                Else
                    'MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")
                End If
            End If
        Else
            dgmain.Rows.Clear()
            If cbdays.SelectedIndex > 0 Then
                dgmain.Rows.Clear()
                LoadDataPerDay()
            ElseIf cbdays.SelectedIndex = 0 Then
                dgmain.Rows.Clear()
                sql.executequery("SELECT * FROM WIP_TEST WHERE YEARMODIFIED='" & cbdate.Text & "' AND line='" & cbline.Text & "' AND MONTHMODIFIED='" & cbfrom.Text & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrwip As DataRow In sql.dbdt.Rows
                        'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrwip("ID_LOADING_PLAN") & "';")
                        'If sql.hasexception(True) Then Exit Sub
                        'For Each ctrplan As DataRow In sql.dbdt.Rows
                        dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_LOADING_PLAN"), ctrwip("ID_MATRIX"), "", ctrwip("line"), ctrwip("planrundate"), ctrwip("TIMEMODIFIED"), ctrwip("DATETIMEMODIFIED"), _
                                         ctrwip("DAYSHIFT"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), ctrwip("SUBASSY"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("OUTPUT"), ctrwip("OUTPUT"), ctrwip("WIPBALANCE"), _
                                         ctrwip("Plan_UPH"), ctrwip("ACTUAL_UPH"), ctrwip("NOC"), ctrwip("USERNAME"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), ctrwip("TTLHRS"), ctrwip("ENDORSEDTO"), ctrwip("REMARKSUPH"), ctrwip("PROGRAM_NAME"), ctrwip("PROGRAM_CPH"), ctrwip("actualmountedparts"))
                        'Next
                    Next
                Else
                    'MsgBox("No Data To Display!", MsgBoxStyle.Critical, Title:="Search")
                End If
            End If
        End If
        

    End Sub

    Private Sub ExportData()
        Dim datenow As String
        Dim dates As Date = Date.Now

        datenow = Format(dates, "MM-dd-yyyy")

        Dim xlapp As Excel.Application
        Dim xlwrkbook As Excel.Workbook
        Dim xlwrksheet As Excel.Worksheet
        Dim misvalue As Object = System.Reflection.Missing.Value
        Dim filename As String = "OUTPUT_MONITORING_ " & datenow
        Dim formatrange As Excel.Range

        Dim SV As SaveFileDialog = New SaveFileDialog()
        SV.FileName = filename
        SV.Filter = "EXCEL FILES|*.xlsx;*.xls"
        Dim result As DialogResult = SV.ShowDialog()
        Dim record As Integer
        Try

            If result = DialogResult.OK Then
                tslexport.Text = "Exporting......."
                xlapp = New Excel.Application
                xlwrkbook = xlapp.Workbooks.Add(misvalue)
                xlwrksheet = xlwrkbook.Sheets("Sheet1")

                filename = SV.FileName
                For i As Integer = 0 To dgmain.Rows.Count - 1
                    For j As Integer = 2 To dgmain.ColumnCount - 1
                        xlwrksheet.Cells(i + 1, j + 1) = dgmain(j, i).Value.ToString
                        record = i
                    Next
                Next

                'FORMATS

                For t As Integer = 1 To 4
                    formatrange = xlwrksheet.Columns(1)
                    formatrange.Delete()
                Next
                formatrange = xlwrksheet.Rows(1)
                formatrange.Insert()
                ' rows value
                formatrange = xlwrksheet.Cells(1, 1)
                formatrange.Value = "LINE"
                formatrange = xlwrksheet.Cells(1, 2)
                formatrange.Value = "RUN DATE"
                formatrange = xlwrksheet.Cells(1, 3)
                formatrange.Value = "TIME MODIFIED"
                formatrange = xlwrksheet.Cells(1, 4)
                formatrange.Value = "DATE/TIME MODIFIED"
                formatrange = xlwrksheet.Cells(1, 5)
                formatrange.Value = "SHIFT"
                formatrange = xlwrksheet.Cells(1, 6)
                formatrange.Value = "MODEL"
                formatrange = xlwrksheet.Cells(1, 7)
                formatrange.Value = "BRD TYPE"
                formatrange = xlwrksheet.Cells(1, 8)
                formatrange.Value = "SUB ASSY"
                formatrange = xlwrksheet.Cells(1, 9)
                formatrange.Value = "TLA DJ NO"
                formatrange = xlwrksheet.Cells(1, 10)
                formatrange.Value = "SUB DJ NO"
                formatrange = xlwrksheet.Cells(1, 11)
                formatrange.Value = "SUB QTY"
                formatrange = xlwrksheet.Cells(1, 12)
                formatrange.Value = "QTY TRANSACTED"
                formatrange = xlwrksheet.Cells(1, 13)
                formatrange.Value = "OUTPUT"
                formatrange = xlwrksheet.Cells(1, 14)
                formatrange.Value = "BALANCE"
                formatrange = xlwrksheet.Cells(1, 15)
                formatrange.Value = "PRODUCTION UPD"
                formatrange = xlwrksheet.Cells(1, 16)
                formatrange.Value = "ACTUAL UPH"
                formatrange = xlwrksheet.Cells(1, 17)
                formatrange.Value = "NOC"
                formatrange = xlwrksheet.Cells(1, 18)
                formatrange.Value = "USERNAME"
                formatrange = xlwrksheet.Cells(1, 19)
                formatrange.Value = "START TIME"
                formatrange = xlwrksheet.Cells(1, 20)
                formatrange.Value = "END TIME PROCESS"
                formatrange = xlwrksheet.Cells(1, 21)
                formatrange.Value = "TTL HOUR"
                formatrange = xlwrksheet.Cells(1, 22)
                formatrange.Value = "ENDORSE TO"
                formatrange = xlwrksheet.Cells(1, 23)
                formatrange.Value = "UPH REMARKS"
                formatrange = xlwrksheet.Cells(1, 24)
                formatrange.Value = "PROGRAM NAME"
                formatrange = xlwrksheet.Cells(1, 25)
                formatrange.Value = "PROGRAM CPH"
                formatrange = xlwrksheet.Cells(1, 26)
                formatrange.Value = "ACTUAL PLACEMENT"
                'formatrange = xlwrksheet.Range(record, 13)
                'formatrange = xlwrksheet.Columns(32)
                'formatrange.Delete()
                'formatrange = xlwrksheet.Columns(33)
                'formatrange.Delete()



                For ctr As Integer = 1 To dgmain.Columns.Count - 1
                    formatrange = xlwrksheet.Cells(1, ctr)
                    formatrange.Font.Bold = True
                    formatrange.Font.Color = Color.White
                    formatrange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black)
                Next


                xlwrksheet.SaveAs(filename)
                'xlwrkbook.Open()
                xlwrkbook.Close()
                xlapp.Quit()

                releasedobject(xlapp)
                releasedobject(xlwrksheet)
                releasedobject(xlwrkbook)
                MsgBox("SUCCESSFULLY IMPORTED", vbInformation)
                tslexport.Text = "EXPORT"
            End If
        Catch ex As Exception
            MessageBox.Show("Failed to save !!!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            tslexport.Text = "EXPORT"
            Return
        End Try
    End Sub

    Private Sub releasedobject(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        End Try
        GC.Collect()
    End Sub

    Private Sub tsldelete_Click(sender As Object, e As EventArgs) Handles tsldelete.Click
        If dgmain.Rows.Count > 0 Then
            If MsgBox("Do you Really want to delete selected Data?", vbYesNo + vbQuestion, Title:="Delete") = vbYes Then
                Delete()
            End If
        Else
            MsgBox("No Data To Delete!", MsgBoxStyle.Exclamation, Title:="Delete")
        End If

    End Sub

    Private Sub dgmain_KeyDown(sender As Object, e As KeyEventArgs) Handles dgmain.KeyDown
        If e.KeyCode = Keys.Delete Then
            tsldelete.PerformClick()
        End If
    End Sub

    Private Sub tslopen_ButtonClick(sender As Object, e As EventArgs) Handles tslopen.ButtonClick

    End Sub
End Class