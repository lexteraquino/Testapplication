Imports System.Linq
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports Microsoft.Office.Core
Imports Excel = Microsoft.Office.Interop.Excel
Imports ExcelAutoFormat = Microsoft.Office.Interop.Excel.XlRangeAutoFormat
Imports Microsoft.Office.Interop
Imports System.IO
Imports System.Xml.XPath
Imports System.Data
Imports System.Xml


Public Class Loading_Plan_Form
    Public selectedval As String
    Public colindex As Integer
    Public selectedqtytorun As String
    Public sql As New dataclass
    Public table As New DataTable
    Public bs As New BindingSource
    Public index As Integer
    Public indexval As String
    Public indexdate As String
    Dim buttonCol = New DataGridViewButtonColumn()
    Public datenow As String = Date.Now().Day.ToString + "_" + Date.Now().Month.ToString + "_" + Date.Now().Year.ToString

    Private Sub ColumnHeadersdgmain()
        'Dim btn As DataGridViewButtonColumn = New DataGridViewButtonColumn
        'Dim combo As DataGridViewComboBoxColumn = New DataGridViewComboBoxColumn


        'btn.UseColumnTextForButtonValue = True
        'btn.FlatStyle = FlatStyle.Flat
        'btn.DefaultCellStyle.BackColor = Color.Green
        ''dgmain.Columns.Add(btn)
        ''dgmain.Columns.Add()
        ''dgmain.Columns(2).Name = "Seq No."
        'combo.Name = "ML/DB NEED DATE"
        'combo.HeaderText = "ML/DB NEED DATE"
        'dgmain.Columns.Add(combo)
    End Sub

    Public Sub ChangeColor()
        'Try
        '    For x As Integer = 0 To dgmain.Rows.Count - 1
        '        If dgmain.Rows(x).Cells(27).Value IsNot DBNull.Value Then
        '            If Mid(dgmain.Rows(x).Cells(27).Value, 1, 7) = "For kit" Or Mid(dgmain.Rows(x).Cells(27).Value, 1, 7) = "for kit" Then
        '                dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Red
        '            ElseIf Mid(dgmain.Rows(x).Cells(27).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(27).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(27).Value, 1, 2) = "OK" Then
        '                dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Green
        '            Else
        '                dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Blue
        '            End If
        '        End If
        '        If dgmain.Rows(x).Cells(28).Value IsNot DBNull.Value Then
        '            If Mid(dgmain.Rows(x).Cells(28).Value, 1, 7) = "For kit" Or Mid(dgmain.Rows(x).Cells(28).Value, 1, 7) = "for kit" Then
        '                dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Red
        '            ElseIf Mid(dgmain.Rows(x).Cells(28).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(28).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(28).Value, 1, 2) = "OK" Then
        '                dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Green
        '            Else
        '                dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Blue
        '            End If
        '        End If
        '        If dgmain.Rows(x).Cells(29).Value IsNot DBNull.Value Then
        '            If Mid(dgmain.Rows(x).Cells(29).Value, 1, 7) = "For kit" Or Mid(dgmain.Rows(x).Cells(29).Value, 1, 7) = "for kit" Then
        '                dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Red
        '            ElseIf Mid(dgmain.Rows(x).Cells(29).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(29).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(29).Value, 1, 2) = "OK" Then
        '                dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Green
        '            Else
        '                dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Blue
        '            End If
        '        End If
        '        If dgmain.Rows(x).Cells(30).Value IsNot DBNull.Value Then
        '            If Mid(dgmain.Rows(x).Cells(30).Value, 1, 10) = "For update" Or Mid(dgmain.Rows(x).Cells(30).Value, 1, 10) = "for update" Then
        '                dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Red
        '            ElseIf Mid(dgmain.Rows(x).Cells(30).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(30).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(30).Value, 1, 2) = "OK" Then
        '                dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Green
        '            Else
        '                dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Blue
        '            End If
        '        End If
        '        If dgmain.Rows(x).Cells(31).Value IsNot DBNull.Value Then
        '            If Mid(dgmain.Rows(x).Cells(31).Value, 1, 10) = "For update" Or Mid(dgmain.Rows(x).Cells(31).Value, 1, 10) = "for update" Then
        '                dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Red
        '            ElseIf Mid(dgmain.Rows(x).Cells(31).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(31).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(31).Value, 1, 2) = "OK" Then
        '                dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Green
        '            Else
        '                dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Blue
        '            End If
        '        End If
        '        If dgmain.Rows(x).Cells(33).Value IsNot DBNull.Value Then
        '            If Mid(dgmain.Rows(x).Cells(33).Value, 1, 10) = "For update" Or Mid(dgmain.Rows(x).Cells(33).Value, 1, 10) = "for update" Then
        '                dgmain.Rows(x).Cells(33).Style.ForeColor = Color.Red
        '            ElseIf Mid(dgmain.Rows(x).Cells(31).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(33).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(33).Value, 1, 2) = "OK" Then
        '                dgmain.Rows(x).Cells(33).Style.ForeColor = Color.Green
        '            Else
        '                dgmain.Rows(x).Cells(33).Style.ForeColor = Color.Blue
        '            End If
        '        End If
        '    Next
        'Catch ex As Exception

        'End Try

    End Sub

    Private Sub ColumnHeaders()
        Dim combo As DataGridViewComboBoxColumn = New DataGridViewComboBoxColumn



        table.Columns.Add("ID") '1
        table.Columns.Add("Seq No.") '2

        combo.Name = "My Combo"
        combo.HeaderText = "ML/DB NEED DATE"
        dgmain.Columns.Add(combo)
        'table.Columns.Add("ML/DB NEED DATE") '3
        table.Columns.Add("Run Date") '4
        table.Columns.Add("Model") '5
        table.Columns.Add("Assy Level") '6
        table.Columns.Add("Assy Type") '7
        table.Columns.Add("PCB Partnumber") '8
        table.Columns.Add("Main DJ No.") '9
        table.Columns.Add("Sub DJ No.") '10
        table.Columns.Add("Glue/Paste") '11
        table.Columns.Add("Job Qty") '12
        table.Columns.Add("WIP Bal") '13
        table.Columns.Add("Qty To Run") '14
        table.Columns.Add("MSD") '15
        table.Columns.Add("Material Status") '16
        table.Columns.Add("PROCESS") '17
        table.Columns.Add("UPH") '18
        table.Columns.Add("NOC") '19
        table.Columns.Add("COC") '20
        table.Columns.Add("HRS") '21
        table.Columns.Add("TTLHRS") '22
        table.Columns.Add("FROM") '23
        table.Columns.Add("TO") '24
        table.Columns.Add("PPC Remarks") '25
        table.Columns.Add("PRODUCT TYPE") '26
        table.Columns.Add("KITTING STATUS NAME/DATE/TIME") '27
        table.Columns.Add("E TRACE/MANL7 STATUS") '28
        table.Columns.Add("RCVD BY NAME DATE/TIME") '29
        table.Columns.Add("PCB Update") '30
        table.Columns.Add("PCB STATUS") '31
        table.Columns.Add("No of Aging DJ") '32
        table.Columns.Add("SET UP STATUS") '33
        table.Columns.Add("CPH") '34
        table.Columns.Add("ID_LOAD") '35
        table.Columns.Add("Other Line") '36
        table.Columns.Add("ID_ASSYLOAD") '37
        table.Columns.Add("IMPORT") '38
        table.Columns.Add("REUPDATE") '39

        bs.DataSource = table
        dgmain.DataSource = table



        'dgmain.Columns(21).Visible = False
        dgmain.Columns(0).Visible = False

        dgmain.Columns(0).Width = 25
        dgmain.Columns(1).Width = 50
        dgmain.Columns(2).Width = 50
        dgmain.Columns(3).Width = 140
        dgmain.Columns(4).Width = 140
        dgmain.Columns(5).Width = 140
        dgmain.Columns(7).Width = 140
        dgmain.Columns(15).Width = 140
        dgmain.Columns(17).Width = 70
        dgmain.Columns(18).Width = 70
        dgmain.Columns(19).Width = 70
        dgmain.Columns(20).Width = 70
        dgmain.Columns(25).Width = 220
        dgmain.Columns(26).Width = 160
        dgmain.Columns(27).Width = 160
        dgmain.Columns("FROM").DefaultCellStyle.ForeColor = Color.Red



    End Sub

    Public Sub AddingTime()

        Try

            Dim ttlhrsval As Integer
            Dim ttlminuteval As Integer
            Dim strdate As Date
            Dim hrsval As Integer
            Dim minval As Integer
            Dim hrsconv As String
            Dim conv As Integer
            Dim val As Double
            Dim dayconv As String
            Dim daycomb As String
            Dim minconv As String
            Dim midconvtime As String
            Dim midconv As String
            Dim dateconv As Date
            Dim dateval As String
            Dim datefor As Date

            Dim day1 As String
            Dim month1 As String
            Dim hrsmin As String


            dgmain.Rows(0).Cells(23).Value = "06:00 AM"

            If dgmain.Rows.Count > 0 Then
                For x As Integer = 0 To dgmain.Rows.Count - 1
                    strdate = dgmain.Rows(x).Cells(4).Value & " " & dgmain.Rows(x).Cells(23).Value
                    'dayconv = Format(strdate, "dd-MM-yyyy HH:mm:ss tt")
                    'day1 = Mid(dayconv, 1, 2)
                    'month1 = Mid(dayconv, 4, 2)
                    'hrsmin = Mid(dayconv, 12, 11)
                    'dayconv = 

                    ttlminuteval = Mid(dgmain.Rows(x).Cells(22).Value, 4, 2)
                    '1st add minute
                    minconv = DateAdd(DateInterval.Minute, ttlminuteval, strdate)
                    '2nd input new date to a new start date
                    strdate = minconv
                    '3rd convert the time to gather the hours
                    minconv = FormatDateTime(minconv, DateFormat.ShortTime)
                    'get hrs
                    hrsval = Mid(dgmain.Rows(x).Cells(22).Value, 1, 2)
                    'add hrsval to new start date
                    hrsconv = DateAdd(DateInterval.Hour, hrsval, strdate)
                    'conv day for new date to be put in next seq
                    minconv = FormatDateTime(hrsconv, DateFormat.GeneralDate)
                    dayconv = FormatDateTime(hrsconv, DateFormat.LongDate)
                    minconv = FormatDateTime(hrsconv, DateFormat.LongTime)
                    dateconv = minconv
                    dateval = Format(dateconv, "hh:mm tt")
                    dgmain.Rows(x).Cells(24).Value = dateval
                    strdate = hrsconv

                    If x < dgmain.Rows.Count - 1 Then

                        If dgmain.Rows(x + 1).Cells(21).Value <> "0" Then
                            If dgmain.Rows(x).Cells(21).Value <> "0" Then
                                'add 30 mins for set up display to next row
                                minconv = DateAdd(DateInterval.Minute, 30, strdate)
                                dayconv = FormatDateTime(minconv, DateFormat.LongDate)
                                minconv = FormatDateTime(minconv, DateFormat.LongTime)
                                dateconv = minconv
                                dateval = Format(dateconv, "hh:mm tt")
                            End If
                        End If

                        datefor = dayconv
                        dayconv = Format(datefor, "MMM/dd/yyyy")
                        dgmain.Rows(x + 1).Cells(4).Value = dayconv
                        dgmain.Rows(x + 1).Cells(23).Value = dateval
                    End If
                    minconv = ""
                    'dateconv = ""
                    dateval = ""
                    'strdate = ""
                    dayconv = ""
                    hrsconv = ""
                    ttlminuteval = 0
                    hrsval = 0
                    'MsgBox("HRS : " & hrsval & vbNewLine & "MIN : " & minuteval)
                Next
            End If
            'MsgBox("Data Successfully Refreshed", MsgBoxStyle.Information, Title:="Refresh")
        Catch ex As Exception
            'Dim exc As String
            'exc = "EXEC QUERY ERROR:" & vbNewLine & ex.Message
            'MsgBox(exc, MsgBoxStyle.Critical, Title:="Public sub AddingTime")
        End Try
    End Sub

    Private Sub InsertRow()
        'Dim row As ArrayList = New ArrayList
        Dim dates As Date = Date.Now
        Dim datesconv As String
        Dim row As DataGridViewRow
        Dim dr As DataRow = table.NewRow
        'index = 0

        datesconv = Format(dates, "MMM/dd/yyyy")
        If dgmain.Rows.Count = 0 Then
            'index = 0
            dgmain.Rows.Add("", "", 1, datesconv, "", "Insert Text Here", "", "", "", "", "", "", "", "", 0, "", "", "", "", "", "", 0, "00:00", "00:00 AM/PM", "00:00 AM/PM")
        Else
            dgmain.Rows.Insert(index)
            dgmain.Rows(index).Cells(4).Value = datesconv
            dgmain.Rows(index).Cells(5).Value = "Insert Text Here"
            dgmain.Rows(index).Cells(22).Value = "00:00"
            dgmain.Rows(index).Cells(23).Value = "00:00 AM/PM"
            dgmain.Rows(index).Cells(24).Value = "00:00 AM/PM"
            dgmain.Rows(index).Cells(21).Value = "0"
            If dgmain.Rows.Count = 1 Then
                dgmain.Rows(index).Cells(2).Value = 0.5
            Else
                dgmain.Rows(index).Cells(2).Value = dgmain.Rows(index + 1).Cells(2).Value - 0.5
            End If

        End If
        'table.Rows.InsertAt(dr, index)


        dgmain.Rows(index).DefaultCellStyle.ForeColor = Color.Red

        sql.executequery("INSERT INTO LOADING_PLAN_TEST (ID_LINE,MODEL,TTLHRS,[FROM],[TO],HRS,SEQNO,RUNDATE,HRS1,WIPBALANCE,TTLHRS1,LINE,QTYTORUN) " & _
                         "VALUES('" & loading_plan_category_form.idlines & "','" & dgmain.Rows(index).Cells(5).Value & "','" & dgmain.Rows(index).Cells(22).Value & "'," & _
                         "'" & dgmain.Rows(index).Cells(23).Value & "','" & dgmain.Rows(index).Cells(24).Value & "','" & dgmain.Rows(index).Cells(21).Value & "','" & dgmain.Rows(index).Cells(2).Value & "','" & datesconv & "','1','0','00:00','" & lblline.Text & "','0')")
        If sql.hasexception(True) Then Exit Sub

    End Sub

    Public Sub UpdateColors()
        ''Try
        'If dgmain.Rows.Count > 0 Then
        '    For x As Integer = 0 To dgmain.Rows.Count - 1
        '        'On Error Resume Next
        '        Try
        '            If dgmain.Rows(x).Cells(39).Value Is Nothing Or dgmain.Rows(x).Cells(39).Value <> "RE UPDATE" Then
        '                dgmain.Rows(x).DefaultCellStyle.BackColor = Color.White

        '            Else
        '                dgmain.Rows(x).DefaultCellStyle.BackColor = Color.Pink
        '            End If
        '        Catch ex As Exception
        '            dgmain.Rows(x).DefaultCellStyle.BackColor = Color.White
        '        End Try

        '    Next
        'End If
        ''Catch ex As Exception

        ''End Try
    End Sub

    Public Sub UpdateMtlsRemarks()
        Dim val As String
        Dim updateval As String
        Dim cntresult As String
        Dim cntrep As Integer = 0
        Dim splitdata() As String

        sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE HRS1 ='1';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrplan As DataRow In sql.dbdt.Rows
                cntresult = CStr(ctrplan("ID_IMPORTED").ToString.Contains("/"))
                If cntresult = True Then
                    splitdata = ctrplan("ID_IMPORTED").split("/")
                    For i As Integer = 0 To splitdata.Length - 1
                        sql.executequery("SELECT TOP 1* FROM IMPORTED WHERE ID_CODE = '" & splitdata(i) & "';")
                        If sql.recordcount > 0 Then
                            For Each ctrimp As DataRow In sql.dbdt.Rows
                                If i = 0 Then
                                    val = ctrimp("REMARKS")
                                Else
                                    val = val & "/" & ctrimp("REMARKS")
                                End If

                                If ctrimp("RE_UPDATE").ToString.Trim <> "" Then
                                    updateval = ctrimp("RE_UPDATE")
                                End If


                                'If IsDBNull(ctrimp("RE_UPDATE")) = False Then
                                '    updateval = ctrimp("RE_UPDATE")
                                'End If
                            Next
                        End If
                    Next
                    sql.executequery("UPDATE LOADING_PLAN_TEST SET MATERIALSTATUS='" & val & "', RE_UPDATE='" & updateval & "' WHERE ID_code='" & ctrplan("ID_code") & "';")
                    If sql.hasexception(True) Then Exit Sub
                Else
                    'identify if already updated so it wont repeat

                    'If cntrep = 0 Then
                    sql.executequery("SELECT * FROM IMPORTED WHERE ID_CODE='" & ctrplan("ID_IMPORTED") & "';")
                    If sql.recordcount > 0 Then
                        For Each ctrimport As DataRow In sql.dbdt.Rows
                            sql.executequery("UPDATE LOADING_PLAN_TEST SET MATERIALSTATUS='" & ctrimport("REMARKS") & "', RE_UPDATE='" & ctrimport("RE_UPDATE") & "' WHERE ID_code='" & ctrplan("ID_code") & "';")
                            If sql.hasexception(True) Then Exit Sub
                        Next
                    End If
                    ' End If
                    cntrep += 1
                End If
            Next
            val = ""
            updateval = ""
            cntresult = ""
        End If
        cntrep = 0
    End Sub

    Public Sub LoadDataPerLine()
        Try
            Dim x As Integer = 0
            dgmain.Rows.Clear()
            'UpdateMtlsRemarks()
            sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_LINE ='" & loading_plan_category_form.idlines & "' AND HRS1='1' ORDER BY SEQNO;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrloading As DataRow In sql.dbdt.Rows
                    'dgmain.Rows.Add("", ctrloading("ID_code"), ctrloading("SEQNO"), ctrloading("MAINLINENEEDDATE").ToString, ctrloading("RUNDATE").ToString, ctrloading("MODEL"), _
                    '               ctrloading("SUBASSY"), ctrloading("BRD_TYPE"), ctrloading("ORACLE_PCB_PART_NO"), ctrloading("tla_dj"), ctrloading("dj_no"), ctrloading("PASTE_GLUE"), ctrloading("sub_qty"), _
                    '               ctrloading("WIPBALANCE"), ctrloading("QTYTORUN"), ctrloading("MSD"), ctrloading("MaterialStatus"), ctrloading("PROCESS"), ctrloading("UPH"), ctrloading("NOC"), ctrloading("COC"), _
                    '               ctrloading("HRS"), ctrloading("TTLHRS"), ctrloading("FROM"), ctrloading("TO"), ctrloading("REMARKS"), "0", ctrloading("MCupdate1"), ctrloading("MCupdate4"), ctrloading("MCupdate5"), ctrloading("pcbupdate"), _
                    '               ctrloading("NOOFAGING"), ctrloading("set_up_status"), ctrloading("CPH"), ctrloading("ID_LIST"), "0", ctrloading("id"), "", ctrloading("ID_IMPORTED"), ctrloading("RE_UPDATE"))

                    dgmain.Rows.Add("", ctrloading("ID_code"), ctrloading("SEQNO"), ctrloading("MAINLINENEEDDATE"), ctrloading("RUNDATE"), ctrloading("MODEL"), _
                                   ctrloading("SUBASSY"), ctrloading("BRD_TYPE"), ctrloading("ORACLE_PCB_PART_NO"), ctrloading("tla_dj"), ctrloading("dj_no"), ctrloading("PASTE_GLUE"), ctrloading("sub_qty"), _
                                   ctrloading("WIPBALANCE"), ctrloading("QTYTORUN"), ctrloading("MSD"), ctrloading("MaterialStatus"), ctrloading("PROCESS"), ctrloading("UPH"), ctrloading("NOC"), ctrloading("COC"), _
                                   ctrloading("HRS"), ctrloading("TTLHRS"), ctrloading("FROM"), ctrloading("TO"), ctrloading("REMARKS"), "0", ctrloading("MCupdate1"), ctrloading("MCupdate4"), ctrloading("MCupdate5"), ctrloading("MCupdate6"), ctrloading("pcbupdate"), _
                                   ctrloading("NOOFAGING"), ctrloading("set_up_status"), ctrloading("CPH"), ctrloading("ID_LIST"), ctrloading("sequence"), ctrloading("id"), ctrloading("ID_IMPORTED"), ctrloading("RE_UPDATE"))


                    Try

                        'For x As Integer = 0 To dgmain.Rows.Count - 1
                        If dgmain.Rows(x).Cells(27).Value IsNot DBNull.Value Then
                            If Mid(dgmain.Rows(x).Cells(27).Value, 1, 7) = "For kit" Or Mid(dgmain.Rows(x).Cells(27).Value, 1, 7) = "for kit" Then
                                dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Red
                            ElseIf Mid(dgmain.Rows(x).Cells(27).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(27).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(27).Value, 1, 2) = "OK" Then
                                dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Green
                            Else
                                dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Blue
                            End If
                        End If
                        If dgmain.Rows(x).Cells(28).Value IsNot DBNull.Value Then
                            If Mid(dgmain.Rows(x).Cells(28).Value, 1, 7) = "For kit" Or Mid(dgmain.Rows(x).Cells(28).Value, 1, 7) = "for kit" Then
                                dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Red
                            ElseIf Mid(dgmain.Rows(x).Cells(28).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(28).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(28).Value, 1, 2) = "OK" Then
                                dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Green
                            Else
                                dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Blue
                            End If
                        End If
                        If dgmain.Rows(x).Cells(29).Value IsNot DBNull.Value Then
                            If Mid(dgmain.Rows(x).Cells(29).Value, 1, 7) = "For kit" Or Mid(dgmain.Rows(x).Cells(29).Value, 1, 7) = "for kit" Then
                                dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Red
                            ElseIf Mid(dgmain.Rows(x).Cells(29).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(29).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(29).Value, 1, 2) = "OK" Then
                                dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Green
                            Else
                                dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Blue
                            End If
                        End If
                        If dgmain.Rows(x).Cells(30).Value IsNot DBNull.Value Then
                            If Mid(dgmain.Rows(x).Cells(30).Value, 1, 10) = "For update" Or Mid(dgmain.Rows(x).Cells(30).Value, 1, 10) = "for update" Then
                                dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Red
                            ElseIf Mid(dgmain.Rows(x).Cells(30).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(30).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(30).Value, 1, 2) = "OK" Then
                                dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Green
                            Else
                                dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Blue
                            End If
                        End If
                        If dgmain.Rows(x).Cells(31).Value IsNot DBNull.Value Then
                            If Mid(dgmain.Rows(x).Cells(31).Value, 1, 10) = "For update" Or Mid(dgmain.Rows(x).Cells(31).Value, 1, 10) = "for update" Then
                                dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Red
                            ElseIf Mid(dgmain.Rows(x).Cells(31).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(31).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(31).Value, 1, 2) = "OK" Then
                                dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Green
                            Else
                                dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Blue
                            End If
                        End If
                        If dgmain.Rows(x).Cells(33).Value IsNot DBNull.Value Then
                            If Mid(dgmain.Rows(x).Cells(33).Value, 1, 10) = "For update" Or Mid(dgmain.Rows(x).Cells(33).Value, 1, 10) = "for update" Then
                                dgmain.Rows(x).Cells(33).Style.ForeColor = Color.Red
                            ElseIf Mid(dgmain.Rows(x).Cells(31).Value, 1, 2) = "Ok" Or Mid(dgmain.Rows(x).Cells(33).Value, 1, 2) = "ok" Or Mid(dgmain.Rows(x).Cells(33).Value, 1, 2) = "OK" Then
                                dgmain.Rows(x).Cells(33).Style.ForeColor = Color.Green
                            Else
                                dgmain.Rows(x).Cells(33).Style.ForeColor = Color.Blue
                            End If
                        End If

                        If dgmain.Rows(x).Cells(21).Value = "0" Then
                            dgmain.Rows(x).DefaultCellStyle.ForeColor = Color.Red
                        End If

                        Try
                            If dgmain.Rows(x).Cells(39).Value Is Nothing Or dgmain.Rows(x).Cells(39).Value <> "RE UPDATE" Then
                                dgmain.Rows(x).DefaultCellStyle.BackColor = Color.White

                            Else
                                dgmain.Rows(x).DefaultCellStyle.BackColor = Color.Pink
                            End If
                        Catch ex As Exception
                            dgmain.Rows(x).DefaultCellStyle.BackColor = Color.White
                        End Try

                        ' Next
                        x = x + 1
                    Catch ex As Exception

                    End Try



                Next
            End If
        Catch ex As Exception
            'Dim exc As String
            'exc = "EXEC QUERY ERROR:" & vbNewLine & ex.Message
            'MsgBox(exc, MsgBoxStyle.Critical, Title:="Load Data")
        End Try
        ChangeColor()
        UpdateColors()
    End Sub

    Public Sub UpdateData()
        Dim dates As Date
        Dim dateconv As String

        dates = Date.Now
        dateconv = Format(dates, "MMM/dd/yyyy")
        For x As Integer = 0 To dgmain.Rows.Count - 1
            sql.executequery("UPDATE LOADING_PLAN_TEST SET SEQNO='" & dgmain.Rows(x).Cells(2).Value & "', MODEL='" & dgmain.Rows(x).Cells(5).Value & "',REMARKS='" & dgmain.Rows(x).Cells(25).Value & "',RUNDATE='" & dgmain.Rows(x).Cells(4).Value & "',[FROM]='" & dgmain.Rows(x).Cells(23).Value & "',[TO]='" & dgmain.Rows(x).Cells(24).Value & "',TTLHRS='" & dgmain.Rows(x).Cells(22).Value & "',MAINLINENEEDDATE='" & dgmain.Rows(x).Cells(3).Value & "'," & _
                             "yearmodified='" & Year(Date.Now) & "',monthmodified='" & MonthName(Month(Date.Now)) & "',datemodified='" & dateconv & "'" & _
                             "WHERE ID_code='" & dgmain.Rows(x).Cells(1).Value & "';")
            If sql.hasexception(True) Then Exit Sub
        Next
    End Sub


    Private Sub SortingColumn()
        dgmain.Sort(dgmain.Columns(2), System.ComponentModel.ListSortDirection.Ascending)
        dgmain.Columns(2).SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub Clears()
        txtbrdtype.Text = ""
        btnbrdtype.Text = ""
        txtfrom.Text = ""
        btnfrom.Text = ""
        txtmodel.Text = ""
        btnmodels.Text = ""
        txtqty.Text = ""
        btnqty.Text = ""
        txtqtyrun.Text = ""
        btnqtytorun.Text = ""
        txtsubdj.Text = ""
        btnsubdj.Text = ""
        txtto.Text = ""
        btnto.Text = ""
        txtwipbal.Text = ""
        btnwipbal.Text = ""

    End Sub

    Private Sub SequenceNumber()
        Dim ctr As Integer = 0
        For x As Integer = 0 To dgmain.Rows.Count - 1
            ctr += 1
            dgmain.Rows(x).Cells(2).Value = ctr
        Next
        ctr = 0
    End Sub

    Private Sub tslopen_Click(sender As Object, e As EventArgs) Handles tslopen.Click
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND loading_plan_ppc='ACCESS'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            loading_plan_category_form.tscbstatus.Enabled = True
            loading_plan_category_form.tscbmachine.Enabled = True
            loading_plan_category_form.tscbreports.Enabled = True
        Else
            loading_plan_category_form.tscbstatus.Enabled = False
            loading_plan_category_form.tscbmachine.Enabled = False
            loading_plan_category_form.tscbreports.Enabled = False
        End If
        loading_plan_category_form.ShowDialog()
    End Sub

    Private Sub Loading_Plan_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Dim comboBoxColumn As DataGridViewComboBoxColumn = New DataGridViewComboBoxColumn
        'comboBoxColumn.HeaderText = "Country"
        'comboBoxColumn.Width = 100
        'comboBoxColumn.Name = "comboBoxColumn"
        'dgmain.Columns.Add(comboBoxColumn)
        'ColumnHeaders()
        'ColumnHeadersdgmain()
        tsusername.Text = login_form.username
        tstime.Text = login_form.logintime
        tsdate.Text = Date.Now.ToShortDateString
        tstusername1.Text = login_form.username
        tsttime1.Text = login_form.logintime
        tstdate1.Text = Date.Now.ToShortDateString
        'If dgmain.Rows.Count > 0 Then

        'Else
        '    Timer1.Stop()
        '    'LoadDataPerLine()
        'End If
        DataAccess()
    End Sub

    Private Sub DataAccess()
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username ='" & login_form.username & "' AND loading_plan_ppc='ACCESS'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For x As Integer = 27 To dgmain.Columns.Count - 1
                dgmain.Columns(x).ReadOnly = True
            Next
            dgmain.ContextMenuStrip = ContextMenuStrip1
        Else
            sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username ='" & login_form.username & "' AND loading_plan_others='ACCESS'")
            If sql.hasexception(True) Then Exit Sub
            For x As Integer = 1 To 26
                dgmain.Columns(x).ReadOnly = True
                tsladd.Enabled = False
                tslrefresh.Enabled = False
                tslmachine.Enabled = False
            Next
            dgmain.ContextMenuStrip = ContextMenuStrip2
        End If
        dgmain.Columns(32).ReadOnly = True
        dgmain.Columns(34).ReadOnly = True
    End Sub

    Private Sub tslopen_MouseEnter(sender As Object, e As EventArgs) Handles tslopen.MouseEnter
        tslopen.BackColor = Color.DeepSkyBlue
        tslopen.ForeColor = Color.White
    End Sub

    Private Sub tslopen_MouseLeave(sender As Object, e As EventArgs) Handles tslopen.MouseLeave
        tslopen.BackColor = Color.LightGray
        tslopen.ForeColor = Color.Black
    End Sub

    Private Sub tsladd_MouseEnter(sender As Object, e As EventArgs) Handles tsladd.MouseEnter
        tsladd.BackColor = Color.DeepSkyBlue
        tsladd.ForeColor = Color.White
    End Sub

    Private Sub tsladd_MouseLeave(sender As Object, e As EventArgs) Handles tsladd.MouseLeave
        tsladd.BackColor = Color.LightGray
        tsladd.ForeColor = Color.Black
    End Sub

    Private Sub tslexport_MouseEnter(sender As Object, e As EventArgs) Handles tslexport.MouseEnter
        tslexport.BackColor = Color.DeepSkyBlue
        tslexport.ForeColor = Color.White
    End Sub

    Private Sub tslexport_MouseLeave(sender As Object, e As EventArgs) Handles tslexport.MouseLeave
        tslexport.BackColor = Color.LightGray
        tslexport.ForeColor = Color.Black
    End Sub

    Private Sub tslmachine_MouseEnter(sender As Object, e As EventArgs) Handles tslmachine.MouseEnter
        tslmachine.BackColor = Color.DeepSkyBlue
        tslmachine.ForeColor = Color.White
    End Sub

    Private Sub tslmachine_MouseLeave(sender As Object, e As EventArgs) Handles tslmachine.MouseLeave
        tslmachine.BackColor = Color.LightGray
        tslmachine.ForeColor = Color.Black
    End Sub

    Private Sub tslclose_MouseEnter(sender As Object, e As EventArgs) Handles tslclose.MouseEnter
        tslclose.BackColor = Color.DeepSkyBlue
        tslclose.ForeColor = Color.White
    End Sub

    Private Sub tslclose_MouseLeave(sender As Object, e As EventArgs) Handles tslclose.MouseLeave
        tslclose.BackColor = Color.LightGray
        tslclose.ForeColor = Color.Black
    End Sub
    Private Sub tslclose_Click(sender As Object, e As EventArgs) Handles tslclose.Click
        If MsgBox("Do you Really Want To Close this Form?", vbYesNo + vbQuestion, Title:="Close") = vbYes Then
            txtbrdtype.Text = ""
            btnbrdtype.Text = ""
            txtfrom.Text = ""
            btnfrom.Text = ""
            txtmodel.Text = ""
            btnmodels.Text = ""
            txtqty.Text = ""
            btnqty.Text = ""
            txtqtyrun.Text = ""
            btnqtytorun.Text = ""
            txtsubdj.Text = ""
            btnsubdj.Text = ""
            txtto.Text = ""
            btnto.Text = ""
            txtwipbal.Text = ""
            btnwipbal.Text = ""
            lblline.Text = "LINE"
            lblupdate.Text = ""
            loading_plan_category_form.cataismt = ""
            dgdetails.Rows.Clear()
            dgmain.Rows.Clear()
            Me.Close()
            main_form.Show()
            Loading_Plan_Export.Close()
        End If
    End Sub

    Private Sub dgmain_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgmain.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub tsladd_Click(sender As Object, e As EventArgs) Handles tsladd.Click
        Loading_Plan_Addnew_Form.Show()
    End Sub

    'Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick
    '    'If e.ColumnIndex = 0 Then
    '    '    dgmain.Rows(index).Cells(2).Selected = True
    '    '    dgmain.BeginEdit(True)
    '    'End If
    'End Sub

    Private Sub tslmachine_Click(sender As Object, e As EventArgs) Handles tslmachine.Click
        Loading_Plan_Add_Machine_Alloc_Form.Show()
    End Sub

    Private Sub UpdateAge()
        Dim datevalage As Date
        Dim dateage As Date
        Dim ageval As String
        sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_LINE ='" & dgmain.Rows(index).Cells(0).Value & "' ORDER BY SEQNO;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrloading As DataRow In sql.dbdt.Rows
                datevalage = ctrloading("datereleased")
                dateage = Date.Now
                ageval = DateDiff(DateInterval.Day, datevalage, dateage)
                sql.executequery("UPDATE LOADING_PLAN_TEST SET NOOFAGING='" & ageval & "' WHERE ID_code='" & ctrloading("ID_code") & "';")
                If sql.hasexception(True) Then Exit Sub

            Next
            'Else
            '    MsgBox("No Plan For Line : " & dgmain.Rows(index).Cells(1).Value, vbInformation, Title:="Line")
        End If
    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick
        'dgmain.ReadOnly = True
        ' dgmain.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgdetails.Rows.Clear()
        dgoutput.Rows.Clear()
        Try
            Dim selectedrow As DataGridViewRow
            Dim selectcolumn As DataGridViewColumn
            Clears()
            index = e.RowIndex
            colindex = e.ColumnIndex
            indexval = dgmain.Rows(index).Cells(2).Value

            'MsgBox(index)
            'If e.ColumnIndex = 0 Then
            '    dgmain.Rows(index).Cells(2).Selected = True
            '    dgmain.BeginEdit(True)
            'End If
            selectedval = dgmain.Rows(index).Cells(13).Value
            selectedqtytorun = dgmain.Rows(index).Cells(14).Value
            txtmodel.Text = dgmain.Rows(index).Cells(5).Value '
            btnmodels.Visible = True
            btnmodels.Text = dgmain.Rows(index).Cells(5).Value
            txtfrom.Text = dgmain.Rows(index).Cells(23).Value '
            btnfrom.Text = dgmain.Rows(index).Cells(23).Value '
            txtto.Text = dgmain.Rows(index).Cells(24).Value '
            btnto.Text = dgmain.Rows(index).Cells(24).Value '
            txtsubdj.Text = dgmain.Rows(index).Cells(10).Value '
            btnsubdj.Text = dgmain.Rows(index).Cells(10).Value
            btnsubdj.Visible = True
            txtqty.Text = dgmain.Rows(index).Cells(12).Value '
            btnqty.Text = dgmain.Rows(index).Cells(12).Value '
            btnqty.Visible = True
            txtwipbal.Text = dgmain.Rows(index).Cells(13).Value '
            btnwipbal.Text = dgmain.Rows(index).Cells(13).Value '
            btnwipbal.Visible = True
            txtqtyrun.Text = dgmain.Rows(index).Cells(14).Value '
            btnqtytorun.Text = dgmain.Rows(index).Cells(14).Value '
            btnqtytorun.Visible = True
            btnbrdtype.Visible = True
            btnfrom.Visible = True
            btnto.Visible = True



            sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_CODE='" & dgmain.Rows(index).Cells(1).Value & "';")
            If sql.hasexception(True) Then Exit Sub
            For Each ctrplan As DataRow In sql.dbdt.Rows
                txtbrdtype.Text = ctrplan("BRD_TYPE")
                btnbrdtype.Text = ctrplan("BRD_TYPE")
            Next

            'details
            dgdetails.Rows.Clear()
            'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_LIST ='" & dgmain.Rows(index).Cells(35).Value & "' AND HRS1='1' ORDER BY SEQNO;")
            sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_IMPORTED ='" & dgmain.Rows(index).Cells(38).Value & "' AND HRS1='1' ORDER BY SEQNO;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrload As DataRow In sql.dbdt.Rows
                    dgdetails.Rows.Add(ctrload("SEQNO"), ctrload("LINE"), ctrload("RUNDATE"), ctrload("MODEL"), ctrload("BRD_TYPE"), ctrload("dj_no"), _
                                       ctrload("sub_qty"), ctrload("WIPBALANCE"), ctrload("QTYTORUN"), ctrload("PROCESS"), ctrload("UPH"), ctrload("NOC"), _
                                       ctrload("TTLHRS"), ctrload("FROM"), ctrload("TO"))
                Next

            End If
            dgoutput.Rows.Clear()
            sql.executequery("SELECT * FROM WIP_TEST WHERE BRD_TYPE ='" & dgmain.Rows(index).Cells(7).Value & "' AND DJ_NO='" & dgmain.Rows(index).Cells(10).Value & "' ORDER BY DATETIMEMODIFIED;")
            'sql.executequery("SELECT * FROM WIP_TEST WHERE DJ_NO ='" & dgmain.Rows(index).Cells(10).Value & "' ORDER BY DATETIMEMODIFIED;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    dgoutput.Rows.Add(ctrwip("line"), ctrwip("BRD_TYPE"), ctrwip("PROCESS"), ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("WIPBALANCE"), ctrwip("OUTPUT"), ctrwip("actualmountedparts"), _
                                      ctrwip("ACTUAL_UPH"), ctrwip("Plan_UPH"), ctrwip("NOC"), ctrwip("AI_SMT"), ctrwip("MPROCAT"), ctrwip("ENDORSEDTO"), ctrwip("USERNAME"))
                Next
            End If

            ChangeColor()
        Catch ex As Exception

        End Try


    End Sub

    'Private Sub dgmain_DoubleClick(sender As Object, e As EventArgs) Handles dgmain.DoubleClick
    '    dgmain.Rows(index).Cells(2).Selected = True
    '    dgmain.BeginEdit(False)
    'End Sub

    Private Sub tslrefresh_MouseEnter(sender As Object, e As EventArgs) Handles tslrefresh.MouseEnter
        tslrefresh.BackColor = Color.DeepSkyBlue
        tslrefresh.ForeColor = Color.White
    End Sub

    Private Sub tslrefresh_MouseLeave(sender As Object, e As EventArgs) Handles tslrefresh.MouseLeave
        tslrefresh.BackColor = Color.LightGray
        tslrefresh.ForeColor = Color.Black
    End Sub



    Private Sub dgdetails_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgdetails.CellContentClick

    End Sub

    Private Sub dgdetails_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgdetails.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub dgoutput_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgoutput.CellContentClick

    End Sub

    Private Sub tslrefresh_Click(sender As Object, e As EventArgs) Handles tslrefresh.Click
        Try
            'dgmain.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            Dim dates As Date = Date.Now
            Dim dateconv As String
            If dgmain.Rows.Count > 0 Then
                dateconv = Format(dates, "MMM/dd/yyyy")
                sql.executequery("UPDATE LOADING_PLAN_TEST SET RUNDATE ='" & dateconv & "' WHERE ID_code='" & dgmain.Rows(0).Cells(1).Value & "';")
                If sql.hasexception(True) Then Exit Sub
                'UpdateMtlsRemarks()
                LoadDataPerLine()
                'UpdateAge()
                UpdateData()
                ''LoadDataPerLine()
                SequenceNumber()
                AddingTime()
                UpdateData()
                LoadDataPerLine()
                dgoutput.Rows.Clear()
                dgdetails.Rows.Clear()
            Else
                LoadDataPerLine()
            End If

        Catch ex As Exception
            LoadDataPerLine()
        End Try



    End Sub

    Private Sub InsertPMToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InsertPMToolStripMenuItem.Click
        InsertRow()
        SequenceNumber()
        UpdateData()
        LoadDataPerLine()
        ChangeColor()
    End Sub

    'Private Sub dgmain_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgmain.CellFormatting
    '    'Try
    '    '    For Each row As DataGridViewRow In dgmain.Rows
    '    '        If row.Cells(21).Value = "0" Then
    '    '            row.DefaultCellStyle.ForeColor = Color.Red
    '    '        End If

    '    '        'Do Until Mid(row.Cells(27).Value, 1, 7) = "For kit"
    '    '        '    row.Cells(27).Style.ForeColor = Color.Red
    '    '        'Loop

    '    '        'If Mid(row.Cells(27).Value, 1, 7) = "For kit" Then
    '    '        '    row.Cells(27).Style.ForeColor = Color.Red
    '    '        'End If

    '    '    Next
    '    'Catch ex As Exception

    '    'End Try

    'End Sub

    'Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
    '    'For x As Integer = 0 To dgmain.Rows.Count - 1
    '    '    If dgmain.Rows(x).Cells(20).Value = "0" Then
    '    '        dgmain.Rows(index).DefaultCellStyle.ForeColor = Color.Red
    '    '    End If
    '    'Next
    '    'Timer1.Stop()
    'End Sub

    Private Sub dgmain_KeyDown(sender As Object, e As KeyEventArgs) Handles dgmain.KeyDown
        'If dgmain.Rows(index).Cells(5).Selected = True Then
        If e.KeyCode = Keys.F2 Then
            dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
            selectedval = dgmain.Rows(index).Cells(13).Value
            selectedqtytorun = dgmain.Rows(index).Cells(14).Value
            dgmain.Rows(index).Cells(colindex).Selected = True
        End If
        'End If

        If e.KeyCode = Keys.Delete Then
            DeletedToolStripMenuItem.PerformClick()
        End If
    End Sub

    Private Sub dgmain_CellLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellLeave

        'For x As Integer = 0 To dgmain.Rows.Count - 1
        Try
            sql.executequery("UPDATE LOADING_PLAN_TEST SET MAINLINENEEDDATE='" & dgmain.Rows(index).Cells(3).Value & "'" & _
                        "WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
            If sql.hasexception(True) Then Exit Sub
        Catch ex As Exception

        End Try

        'Next
    End Sub

    Private Sub UpdateOthers()
        sql.executequery("UPDATE LOADING_PLAN_TEST SET MCupdate1='" & dgmain.Rows(index).Cells(27).Value & "', MCupdate4='" & dgmain.Rows(index).Cells(28).Value & "',MCupdate5='" & dgmain.Rows(index).Cells(29).Value & "',pcbupdate='" & dgmain.Rows(index).Cells(30).Value & "',set_up_status='" & dgmain.Rows(index).Cells(33).Value & "'" & _
                                "WHERE ID_code ='" & dgmain.Rows(index).Cells(1).Value & "';")
        If sql.hasexception(True) Then Exit Sub
    End Sub

    Private Sub WipBal()
        Dim newval As Integer = 0
        Dim resultval As Integer = 0
        Dim remainval As Integer = 0
        Dim convint As Integer = 0
        Dim output As Integer
        newval = dgmain.Rows(index).Cells(13).Value

        sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & newval & "'" & _
                                     "WHERE ID='" & dgmain.Rows(index).Cells(37).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        sql.executequery("UPDATE LOADING_PLAN_TEST SET WIPBALANCE='" & newval & "'" & _
                                   "WHERE id='" & dgmain.Rows(index).Cells(37).Value & "';")
        If sql.hasexception(True) Then Exit Sub

        'If newval < selectedval Then
        '    resultval = selectedval - newval
        '    sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & dgmain.Rows(index).Cells(37).Value & "';")
        '    If sql.hasexception(True) Then Exit Sub
        '    If sql.recordcount > 0 Then
        '        For Each ctrassy As DataRow In sql.dbdt.Rows
        '            convint = ctrassy("WIPBALANCE")
        '            output = ctrassy("OUTPUT")
        '            output = output + resultval
        '            remainval = convint - resultval

        '            If remainval < 0 Then
        '                remainval = 0
        '            End If


        '            sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & remainval & "', OUTPUT='" & output & "'" & _
        '                             "WHERE ID='" & dgmain.Rows(index).Cells(37).Value & "';")
        '            If sql.hasexception(True) Then Exit Sub

        '            sql.executequery("UPDATE LOADING_PLAN_TEST SET WIPBALANCE='" & newval & "'" & _
        '                             "WHERE id='" & dgmain.Rows(index).Cells(37).Value & "';")
        '            If sql.hasexception(True) Then Exit Sub

        '        Next
        '    End If
        'Else
        '    resultval = newval - selectedval
        '    sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & dgmain.Rows(index).Cells(37).Value & "';")
        '    If sql.hasexception(True) Then Exit Sub
        '    If sql.recordcount > 0 Then
        '        For Each ctrassy As DataRow In sql.dbdt.Rows
        '            convint = ctrassy("WIPBALANCE")
        '            output = ctrassy("OUTPUT")
        '            output = output - resultval
        '            remainval = convint + resultval
        '            If output < 0 Then
        '                output = 0
        '            End If

        '            sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & remainval & "', OUTPUT='" & output & "'" & _
        '                             "WHERE ID='" & dgmain.Rows(index).Cells(37).Value & "';")
        '            If sql.hasexception(True) Then Exit Sub

        '            sql.executequery("UPDATE LOADING_PLAN_TEST SET WIPBALANCE='" & newval & "'" & _
        '                             "WHERE id='" & dgmain.Rows(index).Cells(37).Value & "';")
        '            If sql.hasexception(True) Then Exit Sub

        '        Next
        '    End If
        'End If
        LoadDataPerLine()

    End Sub

    Private Sub dgmain_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellEndEdit

        'table.Columns.Add("KITTING STATUS NAME/DATE/TIME") '27
        'table.Columns.Add("E TRACE/MANL7 STATUS") '28
        'table.Columns.Add("RCVD BY NAME DATE/TIME") '29
        'table.Columns.Add("PCB Update") '30
        'table.Columns.Add("PCB STATUS") '31
        'table.Columns.Add("No of Aging DJ") '32
        'table.Columns.Add("SET UP STATUS") '33
        'table.Columns.Add("CPH") '34
        'table.Columns.Add("ID_LOAD") '35
        'table.Columns.Add("Other Line") '36
        'table.Columns.Add("ID_ASSYLOAD") '37
        'table.Columns.Add("IMPORT") '38
        'table.Columns.Add("REUPDATE") '39

        If dgmain.Rows(index).Cells(18).Selected = True Then
            If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="UPH") = vbYes Then
                Dim formatsdeci As String
                Dim splitdata() As String
                Dim ttlhrs As String
                Dim remainhrs As String
                Dim seqno As Integer = 0
                Dim compare As Integer = 0
                Dim starttime As DateTime
                Dim addtime As DateTime
                Dim timespan As TimeSpan
                Dim datetimecomb As String
                Dim firsttimeval As String
                Dim strdate As Date
                Dim dateval As String
                Dim strconv As Integer
                'time compute
                ' formatsdeci = Format(Val(dgmain.Rows(index).Cells(14).Value / dgmain.Rows(index).Cells(19).Value), "00.00")
                formatsdeci = Format(Val(dgmain.Rows(index).Cells(14).Value / dgmain.Rows(index).Cells(18).Value), "00.00")
                splitdata = formatsdeci.Split(".")

                For i As Integer = 0 To splitdata.Length - 1
                    If i = 0 Then
                        ttlhrs = splitdata(i)
                    Else
                        remainhrs = splitdata(i)
                    End If
                Next

                If remainhrs <= 10 Then
                    remainhrs = 15
                ElseIf remainhrs > 10 And remainhrs <= 30 Then
                    remainhrs = 30
                ElseIf remainhrs > 30 And remainhrs <= 44 Then
                    remainhrs = 45
                Else
                    ttlhrs = ttlhrs + 1
                    remainhrs = "00"
                End If

                If ttlhrs < 24 Then
                        strconv = Len(ttlhrs)
                        If strconv = 1 Then
                            ttlhrs = "0" & ttlhrs
                        End If
                        ttlhrs = ttlhrs & ":" & remainhrs

                        'update data in database
                        sql.executequery("UPDATE LOADING_PLAN_TEST SET UPH='" & dgmain.Rows(index).Cells(18).Value & "', HRS='" & formatsdeci & "', TTLHRS='" & ttlhrs & "',COC='" & formatsdeci * dgmain.Rows(index).Cells(18).Value * dgmain.Rows(index).Cells(19).Value & "'" & _
                                            "WHERE ID_code ='" & dgmain.Rows(index).Cells(1).Value & "';")
                        sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each ctrload As DataRow In sql.dbdt.Rows
                                'MsgBox(dgmain.Rows(index).Cells(18).Value)
                                sql.executequery("UPDATE MACHINE_ALLOCATION SET UPH='" & dgmain.Rows(index).Cells(18).Value & "', UPH_THEORITICAL = '" & dgmain.Rows(index).Cells(18).Value & "'" & _
                                            "WHERE ID ='" & ctrload("ID_MACHINE") & "';")
                            Next
                        End If
                        LoadDataPerLine()
                        AddingTime()
                        'UpdateData()
                        'LoadDataPerLine()
                Else
                    MsgBox("The TOTAL HRS is greater than 24HRS change UPH!", MsgBoxStyle.Critical)
                End If
            End If
        End If

        Try
            Dim result As String = ""
            Dim splitdata() As String
            Dim strval As String = ""
            'If dgmain.Rows(index).Cells(26).Value <> "" Or dgmain.Rows(index).Cells(27).Value <> "" Or dgmain.Rows(index).Cells(28).Value <> "" Or dgmain.Rows(index).Cells(29).Value <> "" Or dgmain.Rows(index).Cells(31).Value <> "" Then
            If dgmain.Rows(index).Cells(27).Selected = True Then
                If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="KITTING STATUS") = vbYes Then
                    ' dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
                    result = CStr(dgmain.Rows(index).Cells(27).Value.Contains("'"))
                    If result = True Then
                        splitdata = dgmain.Rows(index).Cells(27).Value.Split("'")
                        For i As Integer = 0 To splitdata.Length - 1

                            strval = strval & splitdata(i)

                        Next
                    Else
                        strval = dgmain.Rows(index).Cells(27).Value
                    End If
                    sql.executequery("UPDATE LOADING_PLAN_TEST SET MCupdate1='" & strval & "'" & _
                                    "WHERE ID_code ='" & dgmain.Rows(index).Cells(1).Value & "';")
                    If sql.hasexception(True) Then Exit Sub
                    'LoadDataPerLine()
                    ChangeColor()
                End If
            ElseIf dgmain.Rows(index).Cells(28).Selected = True Then
                ' dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
                If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="ETRACE/MANL7 STATUS") = vbYes Then
                    result = CStr(dgmain.Rows(index).Cells(28).Value.Contains("'"))
                    If result = True Then
                        splitdata = dgmain.Rows(index).Cells(28).Value.Split("'")
                        For i As Integer = 0 To splitdata.Length - 1

                            strval = strval & splitdata(i)

                        Next
                    Else
                        strval = dgmain.Rows(index).Cells(28).Value
                    End If
                    sql.executequery("UPDATE LOADING_PLAN_TEST SET MCupdate4='" & strval & "'" & _
                                     "WHERE ID_code ='" & dgmain.Rows(index).Cells(1).Value & "';")
                    If sql.hasexception(True) Then Exit Sub
                    'LoadDataPerLine()
                    ChangeColor()
                End If
            ElseIf dgmain.Rows(index).Cells(29).Selected = True Then
                If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="RCVD BY NAME") = vbYes Then
                    'dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
                    result = CStr(dgmain.Rows(index).Cells(29).Value.Contains("'"))
                    If result = True Then
                        splitdata = dgmain.Rows(index).Cells(29).Value.Split("'")
                        For i As Integer = 0 To splitdata.Length - 1

                            strval = strval & splitdata(i)

                        Next
                    Else
                        strval = dgmain.Rows(index).Cells(29).Value
                    End If
                    sql.executequery("UPDATE LOADING_PLAN_TEST SET MCupdate5='" & strval & "'" & _
                                     "WHERE ID_code ='" & dgmain.Rows(index).Cells(1).Value & "';")
                    If sql.hasexception(True) Then Exit Sub
                    'LoadDataPerLine()
                    ChangeColor()
                End If
            ElseIf dgmain.Rows(index).Cells(30).Selected = True Then
                If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="Pcb Update") = vbYes Then
                    ' dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
                    result = CStr(dgmain.Rows(index).Cells(30).Value.Contains("'"))
                    If result = True Then
                        splitdata = dgmain.Rows(index).Cells(30).Value.Split("'")
                        For i As Integer = 0 To splitdata.Length - 1

                            strval = strval & splitdata(i)

                        Next
                    Else
                        strval = dgmain.Rows(index).Cells(30).Value
                    End If
                    sql.executequery("UPDATE LOADING_PLAN_TEST SET MCupdate6='" & strval & "'" & _
                                    "WHERE ID_code ='" & dgmain.Rows(index).Cells(1).Value & "';")
                    If sql.hasexception(True) Then Exit Sub
                    ' LoadDataPerLine()
                    ChangeColor()
                End If
            ElseIf dgmain.Rows(index).Cells(31).Selected = True Then
                If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="Pcb Status") = vbYes Then
                    'dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
                    result = CStr(dgmain.Rows(index).Cells(31).Value.Contains("'"))
                    If result = True Then
                        splitdata = dgmain.Rows(index).Cells(31).Value.Split("'")
                        For i As Integer = 0 To splitdata.Length - 1

                            strval = strval & splitdata(i)

                        Next
                    Else
                        strval = dgmain.Rows(index).Cells(31).Value
                    End If
                    sql.executequery("UPDATE LOADING_PLAN_TEST SET pcbupdate='" & strval & "'" & _
                                  "WHERE ID_code ='" & dgmain.Rows(index).Cells(1).Value & "';")
                    If sql.hasexception(True) Then Exit Sub
                    ' LoadDataPerLine()
                    ChangeColor()
                End If
            ElseIf dgmain.Rows(index).Cells(33).Selected = True Then
                If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="SET UP STATUS") = vbYes Then
                    'dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
                    result = CStr(dgmain.Rows(index).Cells(33).Value.Contains("'"))
                    If result = True Then
                        splitdata = dgmain.Rows(index).Cells(33).Value.Split("'")
                        For i As Integer = 0 To splitdata.Length - 1

                            strval = strval & splitdata(i)

                        Next
                    Else
                        strval = dgmain.Rows(index).Cells(33).Value
                    End If
                    sql.executequery("UPDATE LOADING_PLAN_TEST SET set_up_status='" & strval & "'" & _
                                   "WHERE ID_code ='" & dgmain.Rows(index).Cells(1).Value & "';")
                    If sql.hasexception(True) Then Exit Sub
                    'LoadDataPerLine()
                    ChangeColor()
                End If
            End If

            'End If

        Catch ex As Exception

        End Try


        'If dgmain.Rows(index).Cells(2).Selected = True Then
        Dim cellval As Integer
        Dim dates As Date = Date.Now
        Dim dateconv As String
        dateconv = Format(dates, "MMM/dd/yyyy")
        If indexval <> "" Then


            'new code
            If dgmain.Rows(index).Cells(2).Value = "1" Then
                sql.executequery("UPDATE LOADING_PLAN_TEST SET RUNDATE='" & dateconv & "' WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                If sql.hasexception(True) Then Exit Sub
                dgmain.Rows(index).Cells(4).Value = dateconv
            End If
            'end of new code

            If indexval <> dgmain.Rows(index).Cells(2).Value Then
                cellval = dgmain.Rows(index).Cells(2).Value
                'MsgBox(dgmain.Rows(index).Cells(2).Value)
                If indexval < cellval Then
                    indexval = dgmain.Rows(index).Cells(2).Value + 0.5
                    dgmain.Rows(index).Cells(2).Value = indexval
                ElseIf indexval > cellval Then

                    dgmain.Rows(index).Cells(2).Value = dgmain.Rows(index).Cells(2).Value - 0.5
                End If



                UpdateAge()
                UpdateData()
                LoadDataPerLine()
                SequenceNumber()
                dateconv = Format(dates, "MMM/dd/yyyy")
                dgmain.Rows(0).Cells(4).Value = dateconv
                AddingTime()
                UpdateData()
                'LoadDataPerLine()
                ChangeColor()
            End If
        End If
        cellval = 0
        ' End If
        If dgmain.Rows(index).Cells(25).Selected = True Then
            If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="PPC REMARKS") = vbYes Then
                sql.executequery("UPDATE LOADING_PLAN_TEST SET REMARKS='" & dgmain.Rows(index).Cells(25).Value & "' WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                If sql.hasexception(True) Then Exit Sub
            End If
            'LoadDataPerLine()
        End If


        If dgmain.Rows(index).Cells(5).Selected = True Then

            If dgmain.Rows(index).Cells(5).Value = "Q" Or dgmain.Rows(index).Cells(5).Value = "q" Then
                If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="INSERT PM") = vbYes Then
                    'dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
                    dgmain.Rows(index).Cells(5).Value = "Quarterly PM"
                    dgmain.Rows(index).Cells(22).Value = "04:00" '
                    'End If
                End If
                'If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="INSERT PM") = vbYes Then
            ElseIf dgmain.Rows(index).Cells(5).Value = "W" Or dgmain.Rows(index).Cells(5).Value = "w" Then
                If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="INSERT PM") = vbYes Then
                    'dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
                    dgmain.Rows(index).Cells(5).Value = "Weekly PM"
                    dgmain.Rows(index).Cells(22).Value = "02:00"
                End If
                'End If
                'If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="INSERT PM") = vbYes Then
            ElseIf dgmain.Rows(index).Cells(5).Value = "M" Or dgmain.Rows(index).Cells(5).Value = "m" Then
                If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="INSERT PM") = vbYes Then
                    'dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
                    dgmain.Rows(index).Cells(5).Value = "Monthly PM"
                    dgmain.Rows(index).Cells(22).Value = "03:00"
                    'End If
                End If
                'LoadDataPerLine()
                'End If
            End If
            UpdateAge()
            AddingTime()
            SequenceNumber()
            UpdateData()
        End If

        ' MsgBox(dgmain.Rows(index).Cells(3).Value)


        If dgmain.Rows(index).Cells(3).Selected = True Then
            dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
            UpdateAge()
            AddingTime()
            UpdateData()
            'LoadDataPerLine()
        End If

        Try


            If selectedval <> dgmain.Rows(index).Cells(13).Value Then
                If MsgBox("Do You Really Want To edit This Cell?", vbYesNo + vbQuestion, Title:="WIP BAL") = vbYes Then
                    WipBal()
                End If
                '1st minus BAL QTY TO RUN
                'Dim remainval As Integer = 0
                'Dim newval As Integer = 0
                'Dim dataval As Integer = 0
                'Dim outputval As Integer
                'Dim dataoutput As Integer

                'Dim loadplanoutput As Integer

                'newval = dgmain.Rows(index).Cells(13).Value

                'If newval < selectedval Then
                '    remainval = newval - selectedval
                '    If remainval < 0 Then
                '        remainval = remainval * -1
                '    End If
                '    outputval = remainval

                '    call id of smt assy
                '        sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                '        If sql.hasexception(True) Then Exit Sub
                '        If sql.recordcount > 0 Then
                '            For Each ctrplan As DataRow In sql.dbdt.Rows
                '                sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & ctrplan("id") & "';")
                '                If sql.hasexception(True) Then Exit Sub
                '                If sql.recordcount > 0 Then
                '                    For Each ctrassy As DataRow In sql.dbdt.Rows
                '                        dataval = ctrassy("WIPBALANCE")
                '                        dataoutput = ctrassy("OUTPUT")
                '                        loadplanoutput = ctrplan("OUTPUT")
                '                        remainval = dataval - remainval
                '                        If remainval < 0 Then
                '                            remainval = 0
                '                        End If

                '                    update wipba in loading plan\
                '                        sql.executequery("UPDATE LOADING_PLAN_TEST SET WIPBALANCE='" & newval & "',OUTPUT='" & loadplanoutput + dataoutput & "'" & _
                '                                         "WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                '                        If sql.hasexception(True) Then Exit Sub

                '                        updatewipbal()
                '                        sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & remainval & "',OUTPUT='" & outputval + dataoutput & "'" & _
                '                                         "WHERE ID='" & ctrplan("id") & "';")
                '                        If sql.hasexception(True) Then Exit Sub


                '                    compute for new HRS

                '                    Next
                '                End If
                '            Next
                '            LoadDataPerLine()
                '            AddingTime()
                '        End If

                '    Else

                '        remainval = newval - selectedval
                '        outputval = remainval
                '    call id of smt assy
                '        sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                '        If sql.hasexception(True) Then Exit Sub
                '        If sql.recordcount > 0 Then
                '            For Each ctrplan As DataRow In sql.dbdt.Rows
                '                sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & ctrplan("id") & "';")
                '                If sql.hasexception(True) Then Exit Sub
                '                If sql.recordcount > 0 Then
                '                    For Each ctrassy As DataRow In sql.dbdt.Rows
                '                        dataval = ctrassy("WIPBALANCE")
                '                        dataoutput = ctrassy("OUTPUT")
                '                        loadplanoutput = ctrplan("OUTPUT")
                '                        remainval = dataval + remainval

                '                        outputval = dataoutput - outputval
                '                        loadplanoutput = loadplanoutput - outputval
                '                        If remainval < 0 Then
                '                            remainval = 0
                '                        End If
                '                    update wipba in loading plan\
                '                        sql.executequery("UPDATE LOADING_PLAN_TEST SET WIPBALANCE='" & newval & "',OUTPUT='" & loadplanoutput & "'" & _
                '                                         "WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                '                        If sql.hasexception(True) Then Exit Sub

                '                        updatewipbal()
                '                        sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & remainval & "',OUTPUT='" & outputval & "'" & _
                '                                         "WHERE ID='" & ctrplan("id") & "';")
                '                        If sql.hasexception(True) Then Exit Sub


                '                    compute for new HRS

                '                    Next
                '                End If
                '            Next
                '            LoadDataPerLine()
                '            AddingTime()
                '        End If
                'End If
            End If

            'MsgBox(newval)




            If selectedqtytorun <> dgmain.Rows(index).Cells(14).Value Then

                Dim newval As Integer = 0
                Dim dataval As Integer = 0
                Dim timeval As Integer = 0
                Dim datarun As Integer


                Dim remainval As Integer
                Dim strdate As Date
                Dim dateval As String
                Dim strconv As Integer
                Dim formatsdeci As String
                Dim formatstime As String
                Dim ttlhrs As String
                Dim splitdata() As String
                Dim remainhrs As String
                Dim dataval1 As Integer
                Dim dataval2 As Integer

                newval = dgmain.Rows(index).Cells(14).Value

                If newval < selectedqtytorun Then
                    remainval = newval - selectedqtytorun
                    If remainval < 0 Then
                        remainval = remainval * -1
                    End If
                    timeval = remainval

                    'call id of smt assy
                    sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        For Each ctrplan As DataRow In sql.dbdt.Rows
                            sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & ctrplan("id") & "';")
                            If sql.hasexception(True) Then Exit Sub
                            If sql.recordcount > 0 Then
                                For Each ctrassy As DataRow In sql.dbdt.Rows
                                    dataval = ctrassy("QTYTORUN")
                                    dataval1 = Mid(ctrplan("TTLHRS1"), 1, 2)
                                    dataval2 = Mid(ctrplan("TTLHRS1"), 4, 2)
                                    remainval = dataval - remainval
                                    If remainval < 0 Then
                                        remainval = 0
                                    End If

                                    'compute for new HRS
                                    formatsdeci = Format(Val(newval / dgmain.Rows(index).Cells(18).Value), "00.00")
                                    splitdata = formatsdeci.Split(".")
                                    For i As Integer = 0 To splitdata.Length - 1
                                        If i = 0 Then
                                            ttlhrs = splitdata(i)
                                        Else
                                            remainhrs = splitdata(i)
                                        End If
                                    Next
                                    'MsgBox("TOTAL HRS :" & ttlhrs & vbNewLine & "REMAINING TIME :" & remainhrs)

                                    'Getting TTL HRS

                                    If remainhrs <= 10 Then
                                        remainhrs = 15
                                    ElseIf remainhrs > 10 And remainhrs <= 30 Then
                                        remainhrs = 30
                                    ElseIf remainhrs > 30 And remainhrs <= 44 Then
                                        remainhrs = 45
                                    Else
                                        ttlhrs = ttlhrs + 1
                                        remainhrs = "00"
                                    End If

                                    If ttlhrs < 24 Then

                                        remainhrs = remainhrs + dataval2
                                        If remainhrs > 59 Then
                                            remainhrs = 60 - remainhrs
                                            ttlhrs = ttlhrs + 1
                                        End If

                                        ttlhrs = dataval1 + ttlhrs
                                        strconv = Len(ttlhrs)
                                        If strconv = 1 Then
                                            ttlhrs = "0" & ttlhrs
                                        End If
                                        strconv = Len(remainhrs)
                                        If strconv = 1 Then
                                            remainhrs = "0" & remainhrs
                                        End If
                                        ttlhrs = ttlhrs & ":" & remainhrs

                                        Dim valcoc As Long

                                        valcoc = dgmain.Rows(index).Cells(19).Value * newval

                                        'update wipba in loading plan\
                                        sql.executequery("UPDATE LOADING_PLAN_TEST SET QTYTORUN='" & newval & "',HRS='" & formatsdeci & "',TTLHRS='" & ttlhrs & "', COC='" & valcoc & "'" & _
                                                         "WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                                        If sql.hasexception(True) Then Exit Sub

                                        'updatewipbal  
                                        sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET QTYTORUN='" & remainval & "'" & _
                                                         "WHERE ID='" & ctrplan("id") & "';")
                                        If sql.hasexception(True) Then Exit Sub


                                        'compute for new HRS
                                    Else
                                        MsgBox("The TOTAL HRS is greater than 24HRS change QTY TO RUN!", MsgBoxStyle.Critical)
                                    End If
                                Next
                            End If
                        Next
                        LoadDataPerLine()
                        AddingTime()
                    End If
                Else

                    remainval = newval - selectedqtytorun
                    timeval = remainval
                    'call id of smt assy
                    sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        For Each ctrplan As DataRow In sql.dbdt.Rows
                            sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & ctrplan("id") & "';")
                            If sql.hasexception(True) Then Exit Sub
                            If sql.recordcount > 0 Then
                                For Each ctrassy As DataRow In sql.dbdt.Rows
                                    dataval = ctrassy("QTYTORUN")
                                    dataval1 = Mid(ctrplan("TTLHRS1"), 1, 2)
                                    dataval2 = Mid(ctrplan("TTLHRS1"), 4, 2)
                                    remainval = remainval + dataval

                                    If remainval < 0 Then
                                        remainval = 0
                                    End If

                                    'compute for new HRS
                                    formatsdeci = Format(Val(newval / dgmain.Rows(index).Cells(18).Value), "00.00")
                                    splitdata = formatsdeci.Split(".")
                                    For i As Integer = 0 To splitdata.Length - 1
                                        If i = 0 Then
                                            ttlhrs = splitdata(i)
                                        Else
                                            remainhrs = splitdata(i)
                                        End If
                                    Next
                                    'MsgBox("TOTAL HRS :" & ttlhrs & vbNewLine & "REMAINING TIME :" & remainhrs)

                                    'Getting TTL HRS

                                    If remainhrs <= 10 Then
                                        remainhrs = 15
                                    ElseIf remainhrs > 10 And remainhrs <= 30 Then
                                        remainhrs = 30
                                    ElseIf remainhrs > 30 And remainhrs <= 44 Then
                                        remainhrs = 45
                                    Else
                                        ttlhrs = ttlhrs + 1
                                        remainhrs = "00"
                                    End If

                                    If ttlhrs < 24 Then

                                        remainhrs = remainhrs + dataval2
                                        If remainhrs > 59 Then
                                            remainhrs = remainhrs - 60
                                            ttlhrs = ttlhrs + 1
                                        End If

                                        ttlhrs = dataval1 + ttlhrs
                                        strconv = Len(ttlhrs)
                                        If strconv = 1 Then
                                            ttlhrs = "0" & ttlhrs
                                        End If
                                        strconv = Len(remainhrs)
                                        If strconv = 1 Then
                                            remainhrs = "0" & remainhrs
                                        End If
                                        ttlhrs = ttlhrs & ":" & remainhrs

                                        Dim valcoc As Long
                                        valcoc = dgmain.Rows(index).Cells(19).Value * newval
                                        'update wipba in loading plan\
                                        sql.executequery("UPDATE LOADING_PLAN_TEST SET QTYTORUN='" & newval & "',HRS='" & formatsdeci & "',TTLHRS='" & ttlhrs & "',COC='" & valcoc & "'" & _
                                                         "WHERE ID_code='" & dgmain.Rows(index).Cells(1).Value & "';")
                                        If sql.hasexception(True) Then Exit Sub

                                        'updatewipbal 
                                        sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET QTYTORUN='" & remainval & "'" & _
                                                         "WHERE ID='" & ctrplan("id") & "';")
                                        If sql.hasexception(True) Then Exit Sub


                                    Else
                                        MsgBox("The TOTAL HRS is greater than 24HRS change QTY TO RUN!", MsgBoxStyle.Critical)
                                    End If
                                Next
                            End If
                        Next
                        LoadDataPerLine()
                        AddingTime()
                    End If
                End If

            End If
        Catch ex As Exception

        End Try
        'nolly
        'table.Columns.Add("KITTING STATUS NAME/DATE/TIME") '26
        'table.Columns.Add("E TRACE/MANL7 STATUS") '27
        'table.Columns.Add("RCVD BY NAME DATE/TIME") '28
        'table.Columns.Add("PCB Update") '29
        'table.Columns.Add("No of Aging DJ") '30
        'table.Columns.Add("SET UP STATUS") '31
        'table.Columns.Add("CPH") '32
        'table.Columns.Add("ID_LOAD") '33
        'table.Columns.Add("Other Line") '34

        ' dgmain.Rows(index).Cells(27).Selected = True Or dgmain.Rows(index).Cells(28).Selected = True Or dgmain.Rows(index).Cells(29).Selected = True Or dgmain.Rows(index).Cells(31).Selected = True Then

        ChangeColor()
        LoadDataPerLine()
        dgmain.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        'Try
        '    'dgmain.Rows(0).Selected = True
        '    dgmain.Rows(index + 1).Selected = True
        '    'If dgmain.SelectedCells.Count > 0 Then 

        '    'End If
        'Catch
        'End Try
        'dgmain.MultiSelect = False
        'dgmain.Rows(0).Selected = True
        'dgmain.MultiSelect = True
    End Sub

    Private Sub AddchangeProgrammingHrToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddchangeProgrammingHrToolStripMenuItem.Click
        Loading_Plan_Edit_Time_Form.ShowDialog()
    End Sub

    Private Sub deletesub()
        Dim wip As Integer = 0
        Dim wiptotal As Integer = 0
        Dim newqtyrun As Integer = 0
        Dim qtyplan As Integer = 0
        Dim balqtyrun As Integer = 0
        Dim qtytorun As Integer = 0
        Dim wipbal As Integer = 0
        For Each ctrdel As DataGridViewRow In dgmain.SelectedRows
            sql.executequery("SELECT * FROM WIP_TEST WHERE ID_LOADING_PLAN='" & ctrdel.Cells(1).Value & "'")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrwip As DataRow In sql.dbdt.Rows
                    wip = ctrwip("OUTPUT")
                    wiptotal = wip + wiptotal
                Next
            End If
            qtyplan = ctrdel.Cells(14).Value
            newqtyrun = wiptotal - qtyplan
            If newqtyrun < 0 Then
                newqtyrun = newqtyrun * -1
            End If
            'update SMT ASSY LOADING PLAN
            sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrdel.Cells(1).Value & "'")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrplan As DataRow In sql.dbdt.Rows
                    sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & ctrplan("id") & "'")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        For Each ctrassy As DataRow In sql.dbdt.Rows
                            If wiptotal > 0 Then
                                balqtyrun = ctrassy("BALQTYTORUN") + newqtyrun
                                qtytorun = ctrassy("QTYTORUN") - ctrdel.Cells(14).Value
                                wipbal = ctrassy("WIPBALANCE") - wiptotal
                                If balqtyrun < 0 Then
                                    balqtyrun = balqtyrun * -1
                                End If
                                If qtytorun < 0 Then
                                    qtytorun = qtytorun * -1
                                End If
                                If wipbal < 0 Then
                                    wipbal = wipbal * -1
                                End If
                                'UPDATE DATA
                                sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & wipbal & "',OUTPUT='" & ctrassy("OUTPUT") + wiptotal & "',QTYTORUN='" & qtytorun & "',BALQTYTORUN='" & balqtyrun & "' WHERE ID='" & ctrplan("id") & "'")
                                If sql.hasexception(True) Then Exit Sub
                            Else
                                balqtyrun = ctrassy("BALQTYTORUN") + newqtyrun
                                qtytorun = ctrassy("QTYTORUN") - ctrdel.Cells(14).Value
                                If balqtyrun < 0 Then
                                    balqtyrun = balqtyrun * -1
                                End If
                                If qtytorun < 0 Then
                                    qtytorun = qtytorun * -1
                                End If
                                sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET QTYTORUN='" & qtytorun & "',BALQTYTORUN='" & balqtyrun & "' WHERE ID='" & ctrplan("id") & "'")
                                If sql.hasexception(True) Then Exit Sub
                            End If
                           
                        Next                       
                    End If
                Next
            End If
            sql.executequery("UPDATE LOADING_PLAN_TEST SET HRS1='0'" & _
                                                 "WHERE ID_code='" & ctrdel.Cells(1).Value & "';")
            If sql.hasexception(True) Then Exit Sub
            wip = 0
            wiptotal = 0
            newqtyrun = 0
            qtyplan = 0
            balqtyrun = 0
            qtytorun = 0
            wipbal = 0
        Next
        LoadDataPerLine()
        SequenceNumber()
        ChangeColor()
        If dgmain.Rows.Count > 0 Then
            Dim dates As Date = Date.Now
            Dim dateconv As String
            dateconv = Format(dates, "MMM/dd/yyyy")
            SequenceNumber()
            dgmain.Rows(0).Cells(4).Value = dateconv
            AddingTime()
            UpdateData()
            LoadDataPerLine()
            ChangeColor()

        End If
        MsgBox("Successfully Deleted!", MsgBoxStyle.Information, Title:="DELETE")
        dgoutput.Rows.Clear()
        dgdetails.Rows.Clear()
    End Sub

    Private Sub DeletedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeletedToolStripMenuItem.Click
        Dim totalval As String
        Dim remainrun As String
        Dim ctrval As Integer = 0
        Dim wip As Integer = 0
        Dim wiptotal As Integer = 0
        Dim newqtyrun As Integer = 0
        Dim qtyplan As Integer = 0

        If MsgBox("Do you Really Want To Delete Selected Data?", vbYesNo + vbQuestion, Title:="DELETE") = vbYes Then
            deletesub()
        End If


        'If MsgBox("Do you Really Want To Delete Selected Data?", vbYesNo + vbQuestion, Title:="DELETE") = vbYes Then
        '    'Subtract all wip of production if QTy to run
        '    For Each ctrdel As DataGridViewRow In dgmain.SelectedRows
        '        sql.executequery("SELECT * FROM WIP_TEST WHERE ID_LOADING_PLAN='" & dgmain.Rows(index).Cells(1).Value & "'")
        '        If sql.hasexception(True) Then Exit Sub
        '        If sql.recordcount > 0 Then
        '            For Each ctrwip As DataRow In sql.dbdt.Rows
        '                wip = ctrwip("OUTPUT")
        '                wiptotal = wip + wiptotal
        '            Next
        '        End If
        '        qtyplan = ctrdel.Cells(14).Value
        '        newqtyrun = wiptotal - qtyplan
        '        If newqtyrun < 0 Then
        '            ctrdel.Cells(14).Value = newqtyrun * -1
        '        Else
        '            ctrdel.Cells(14).Value = newqtyrun
        '        End If
        '    Next


        '    'count datarow if has remaining val before deleting
        '    For Each ctrrow As DataGridViewRow In dgmain.SelectedRows
        '        'MsgBox(ctrrow.Cells(12).Value)
        '        If ctrrow.Cells(13).Value > 0 Then
        '            ctrval += 1
        '        End If
        '    Next

        '    If ctrval > 0 Then
        '        'If MsgBox("Some Data Still has Wip Balance Do you Really Want to Delete?", vbYesNo + vbQuestion, Title:="Delete") = vbYes Then
        '        For Each ctrdel As DataGridViewRow In dgmain.SelectedRows
        '            'If ctrdel.Cells(12).Value > -1 Then
        '            sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrdel.Cells(1).Value & "';")
        '            If sql.hasexception(True) Then Exit Sub
        '            For Each ctrplan As DataRow In sql.dbdt.Rows
        '                'update loading plan
        '                sql.executequery("UPDATE LOADING_PLAN_TEST SET HRS1='0'" & _
        '                                        "WHERE ID_code='" & ctrdel.Cells(1).Value & "';")
        '                If sql.hasexception(True) Then Exit Sub
        '                sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & ctrplan("id") & "';")
        '                If sql.hasexception(True) Then Exit Sub
        '                If sql.recordcount > 0 Then
        '                    For Each ctrassy As DataRow In sql.dbdt.Rows
        '                        Dim conval As Integer
        '                        'update SMT ASSY LOAD RECORD
        '                        conval = ctrassy("BALQTYTORUN")
        '                        ' totalval = dgmain.Rows(index).Cells(14).Value + conval
        '                        totalval = ctrdel.Cells(14).Value + conval
        '                        conval = ctrassy("QTYTORUN")
        '                        ' remainrun = conval - dgmain.Rows(index).Cells(14).Value
        '                        remainrun = conval - ctrdel.Cells(14).Value
        '                        If remainrun < 0 Then
        '                            remainrun = 0
        '                        End If

        '                        'compute wip
        '                        Dim val As Long = 0
        '                        Dim mainval As Long = 0
        '                        sql.executequery("SELECT * FROM WIP_TEST WHERE ID_LOADING_PLAN='" & ctrdel.Cells(1).Value & "';")
        '                        If sql.hasexception(True) Then Exit Sub
        '                        If sql.recordcount > 0 Then
        '                            For Each ctrwip As DataRow In sql.dbdt.Rows
        '                                val = ctrwip("OUTPUT")
        '                                mainval = val + mainval
        '                            Next
        '                        Else

        '                        End If

        '                        Dim wipval As Long = ctrdel.Cells(13).Value
        '                        If mainval > 0 Then
        '                            mainval = wipval - mainval
        '                            If mainval < 0 Then
        '                                mainval = mainval * -1
        '                            End If
        '                            sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET BALQTYTORUN = '" & totalval & "', QTYTORUN='" & remainrun & "', WIPBALANCE='" & mainval & "'" & _
        '                                        "WHERE ID='" & ctrplan("id") & "';")
        '                            If sql.hasexception(True) Then Exit Sub

        '                            sql.executequery("UPDATE LOADING_PLAN_TEST SET WIPBALANCE='" & mainval & "'")
        '                            If sql.hasexception(True) Then Exit Sub
        '                        Else
        '                            sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET BALQTYTORUN = '" & totalval & "', QTYTORUN='" & remainrun & "'" & _
        '                                        "WHERE ID='" & ctrplan("id") & "';")
        '                            If sql.hasexception(True) Then Exit Sub
        '                        End If

        '                        'sql.executequery("UPDATE LOADING_PLAN_TEST SET WIPBALANCE='0' " & _
        '                        '               "WHERE ID_code='" & ctrdel.Cells(1).Value & "';")

        '                        'MsgBox("Successfully Deleted!", MsgBoxStyle.Information, Title:="DELETE")

        '                    Next
        '                End If

        '            Next

        '            'End If
        '            dgmain.Rows.Remove(ctrdel)
        '        Next



        '        LoadDataPerLine()
        '        SequenceNumber()
        '        ChangeColor()
        '        If dgmain.Rows.Count > 0 Then
        '            Dim dates As Date = Date.Now
        '            Dim dateconv As String
        '            dateconv = Format(dates, "MMM/dd/yyyy")
        '            SequenceNumber()
        '            dgmain.Rows(0).Cells(4).Value = dateconv
        '            AddingTime()
        '            UpdateData()
        '            LoadDataPerLine()
        '            ChangeColor()

        '        End If
        '        MsgBox("Successfully Deleted!", MsgBoxStyle.Information, Title:="DELETE")
        '        dgoutput.Rows.Clear()
        '        dgdetails.Rows.Clear()
        '        'End If
        '    Else
        '        For Each ctrdel As DataGridViewRow In dgmain.SelectedRows
        '            'If ctrdel.Cells(12).Value > 0 Then
        '            sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & ctrdel.Cells(1).Value & "';")
        '            If sql.hasexception(True) Then Exit Sub
        '            For Each ctrplan As DataRow In sql.dbdt.Rows
        '                'update loading plan
        '                sql.executequery("UPDATE LOADING_PLAN_TEST SET HRS1='0'" & _
        '                                 "WHERE ID_code='" & ctrdel.Cells(1).Value & "';")
        '                If sql.hasexception(True) Then Exit Sub
        '                sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & ctrplan("id") & "';")
        '                If sql.hasexception(True) Then Exit Sub
        '                If sql.recordcount > 0 Then
        '                    For Each ctrassy As DataRow In sql.dbdt.Rows
        '                        'update SMT ASSY LOAD RECORD
        '                        totalval = dgmain.Rows(index).Cells(14).Value + ctrassy("BALQTYTORUN")
        '                        sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET BALQTYTORUN = '" & totalval & "'" & _
        '                                         "WHERE ID='" & ctrplan("id") & "';")
        '                        If sql.hasexception(True) Then Exit Sub


        '                        'wip computation
        '                        Dim val As Long = 0
        '                        Dim mainval As Long = 0
        '                        sql.executequery("SELECT * FROM WIP_TEST WHERE ID_LOADING_PLAN='" & dgmain.Rows(index).Cells(1).Value & "';")
        '                        If sql.hasexception(True) Then Exit Sub
        '                        If sql.recordcount > 0 Then
        '                            For Each ctrwip As DataRow In sql.dbdt.Rows
        '                                val = ctrwip("OUTPUT")
        '                                mainval = val + mainval
        '                            Next
        '                        Else

        '                        End If

        '                        Dim wipval As Long = dgmain.Rows(index).Cells(13).Value
        '                        If mainval > 0 Then
        '                            mainval = wipval - mainval
        '                            If mainval < 0 Then
        '                                mainval = mainval * -1
        '                            End If
        '                            sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET BALQTYTORUN = '" & totalval & "', WIPBALANCE='" & mainval & "'" & _
        '                                         "WHERE ID='" & ctrplan("id") & "';")
        '                            If sql.hasexception(True) Then Exit Sub

        '                            sql.executequery("UPDATE LOADING_PLAN_TEST SET WIPBALANCE='" & mainval & "'")
        '                            If sql.hasexception(True) Then Exit Sub
        '                        Else
        '                            sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET BALQTYTORUN = '" & totalval & "'" & _
        '                                          "WHERE ID='" & ctrplan("id") & "';")
        '                            If sql.hasexception(True) Then Exit Sub
        '                        End If



        '                    Next
        '                End If

        '            Next

        '            'End If
        '            dgmain.Rows.Remove(ctrdel)
        '        Next


        '        If dgmain.Rows.Count > 0 Then
        '            Dim dates As Date = Date.Now
        '            Dim dateconv As String
        '            dateconv = Format(dates, "MMM/dd/yyyy")
        '            SequenceNumber()
        '            dgmain.Rows(0).Cells(4).Value = dateconv
        '            AddingTime()
        '            UpdateData()
        '            LoadDataPerLine()
        '            'ChangeColor()
        '        End If
        '        MsgBox("Successfully Deleted!", MsgBoxStyle.Information, Title:="DELETE")
        '        dgoutput.Rows.Clear()
        '        dgdetails.Rows.Clear()
        '    End If
        '    ctrval = 0

        'End If
    End Sub

    Private Sub dgmain_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgmain.DataError
        If e.Exception.Message = "DataGridViewComboBoxCell value is not valid" Then
        End If
    End Sub

    Private Sub ChangeMachineToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChangeMachineToolStripMenuItem.Click
        Loading_Plan_Change_Line_Form.ShowDialog()
    End Sub

    Private Sub tslupdate_Click(sender As Object, e As EventArgs)
        LoadDataPerLine()
        SequenceNumber()
        AddingTime()
        UpdateData()
        LoadDataPerLine()
    End Sub

    Private Sub ExportData()
        Dim xlapp As Excel.Application
        Dim xlwrkbook As Excel.Workbook
        Dim xlwrksheet As Excel.Worksheet
        Dim misvalue As Object = System.Reflection.Missing.Value
        Dim filename As String = "LOADING_PLAN_" & loading_plan_category_form.strlineval & "_" & datenow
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

                For t As Integer = 1 To 2
                    formatrange = xlwrksheet.Columns(1)
                    formatrange.Delete()
                Next
                formatrange = xlwrksheet.Rows(1)
                formatrange.Insert()
                ' rows value
                formatrange = xlwrksheet.Cells(1, 1)
                formatrange.Value = "Seq No."

                formatrange = xlwrksheet.Cells(1, 2)
                formatrange.Value = "ML/DB NEED DATE"
                formatrange = xlwrksheet.Cells(1, 3)
                formatrange.Value = "Run Date"
                formatrange = xlwrksheet.Cells(1, 4)
                formatrange.Value = "Model"
                formatrange = xlwrksheet.Cells(1, 5)
                formatrange.Value = "Assy Level"
                formatrange = xlwrksheet.Cells(1, 6)
                formatrange.Value = "Assy TYPE"
                formatrange = xlwrksheet.Cells(1, 7)
                formatrange.Value = "PCB PartNumber"
                formatrange = xlwrksheet.Cells(1, 8)
                formatrange.Value = "Main DJ No."
                formatrange = xlwrksheet.Cells(1, 9)
                formatrange.Value = "Sub DJ No."
                formatrange = xlwrksheet.Cells(1, 10)
                formatrange.Value = "Glue/Paste"
                formatrange = xlwrksheet.Cells(1, 11)
                formatrange.Value = "Job Qty"
                formatrange = xlwrksheet.Cells(1, 12)
                formatrange.Value = "Wip Bal"
                formatrange = xlwrksheet.Cells(1, 13)
                formatrange.Value = "Qty To Run"
                'formatrange = xlwrksheet.Cells(1, 13)
                'formatrange.Value = "MSD"
                formatrange = xlwrksheet.Cells(1, 15)
                formatrange.Value = "Material Status"
                formatrange = xlwrksheet.Cells(1, 16)
                formatrange.Value = "PROCESS"
                formatrange = xlwrksheet.Cells(1, 17)
                formatrange.Value = "UPH"
                formatrange = xlwrksheet.Cells(1, 18)
                formatrange.Value = "NOC"
                formatrange = xlwrksheet.Cells(1, 19)
                formatrange.Value = "COC"
                formatrange = xlwrksheet.Cells(1, 20)
                formatrange.Value = "HRS"
                formatrange = xlwrksheet.Cells(1, 21)
                formatrange.Value = "TTLHRS"
                formatrange = xlwrksheet.Cells(1, 22)
                formatrange.Value = "FROM"
                formatrange = xlwrksheet.Cells(1, 23)
                formatrange.Value = "TO"
                formatrange = xlwrksheet.Cells(1, 24)
                formatrange.Value = "PPC REMARKS"
                formatrange = xlwrksheet.Cells(1, 25)
                formatrange.Value = "PRODUCT TYPE"
                formatrange = xlwrksheet.Cells(1, 26)
                formatrange.Value = "KITTING STATUS NAME/DATE/TIME"
                formatrange = xlwrksheet.Cells(1, 27)
                formatrange.Value = "E TRACE/MANL7 STATUS"
                formatrange = xlwrksheet.Cells(1, 28)
                formatrange.Value = "RCVD BY NAME DATE/TIME"
                formatrange = xlwrksheet.Cells(1, 29)
                formatrange.Value = "PCB UPDATE RCVD"
                formatrange = xlwrksheet.Cells(1, 30)
                formatrange.Value = "PCB Status"
                formatrange = xlwrksheet.Cells(1, 31)
                formatrange.Value = "No Of Aging DJ"
                formatrange = xlwrksheet.Cells(1, 32)
                formatrange.Value = "Set UP STATUS"
                formatrange = xlwrksheet.Cells(1, 33)
                formatrange.Value = "CPH"
                'formatrange = xlwrksheet.Range(record, 13)
                formatrange = xlwrksheet.Columns(34)
                formatrange.Delete()
                formatrange = xlwrksheet.Columns(35)
                formatrange.Delete()
                formatrange = xlwrksheet.Columns(14)
                formatrange.Delete()



                For ctr As Integer = 1 To 32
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
                Process.Start(SV.FileName)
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

    Private Sub tslexport_Click(sender As Object, e As EventArgs) Handles tslexport.Click
        Try
            'If dgmain.Rows.Count > 0 Then
            Loading_Plan_Export.ShowDialog()
            Loading_Plan_Export.cballlaguna.Checked = False
            Loading_Plan_Export.cballcavite.Checked = False
            ' ExportData()
            'Else
            '    MsgBox("No Data To Export For this Line!", MsgBoxStyle.Critical, Title:="Export")
            'End If
        Catch ex As Exception
            MsgBox("EXEC QUERY ERROR:" & vbNewLine & ex.Message, MsgBoxStyle.Critical, "EXCEPTION")
        End Try

    End Sub

    Private Sub ToolStrip2_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ToolStrip2.ItemClicked

    End Sub

    Private Sub dgmain_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellDoubleClick
        'Try
        '    'dgmain.ReadOnly = False
        '    dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
        '    selectedval = dgmain.Rows(index).Cells(13).Value
        '    selectedqtytorun = dgmain.Rows(index).Cells(14).Value
        '    'MsgBox(selectedval)
        'Catch ex As Exception

        'End Try

    End Sub

    Private Sub dgmain_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dgmain.KeyPress
        If Asc(e.KeyChar) = 39 Then
            e.Handled = True
        End If
    End Sub

    Private Sub dgmain_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles dgmain.CellValidating
        If e.ColumnIndex = 2 Then
            If dgmain.IsCurrentCellDirty Then
                If Not IsNumeric(e.FormattedValue) Then
                    e.Cancel = True
                    MsgBox("Numbers Only allowed", MsgBoxStyle.Exclamation, Title:="Seq No")
                End If
            End If
        End If
        If e.ColumnIndex = 13 Then
            If dgmain.IsCurrentCellDirty Then
                If Not IsNumeric(e.FormattedValue) Then
                    e.Cancel = True
                    MsgBox("Numbers Only allowed", MsgBoxStyle.Exclamation, Title:="Wip Bal")
                End If
            End If
        End If

        If e.ColumnIndex = 14 Then
            If dgmain.IsCurrentCellDirty Then
                If Not IsNumeric(e.FormattedValue) Then
                    e.Cancel = True
                    MsgBox("Numbers Only allowed", MsgBoxStyle.Exclamation, Title:="Qty To Run")
                End If
            End If
        End If

        'If e.ColumnIndex = 27 Then
        '    If dgmain.IsCurrentCellDirty Then
        '        If Not (e.FormattedValue) Then
        '            e.Cancel = True
        '            MsgBox("Numbers Only allowed", MsgBoxStyle.Exclamation, Title:="Qty To Run")
        '        End If
        '    End If
        'End If

    End Sub

    Private Sub ToolStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ToolStrip1.ItemClicked

    End Sub

    Private Sub dgoutput_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgoutput.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub btnmodels_Click(sender As Object, e As EventArgs) Handles btnmodels.Click
        btnmodels.Visible = False

        btnbrdtype.Visible = True
        btnsubdj.Visible = True
        btnqty.Visible = True
        btnwipbal.Visible = True
        btnqtytorun.Visible = True
        btnfrom.Visible = True
        btnto.Visible = True
        txtmodel.Focus()
    End Sub

    Private Sub btnbrdtype_Click(sender As Object, e As EventArgs) Handles btnbrdtype.Click
        btnbrdtype.Visible = False

        btnmodels.Visible = True
        btnsubdj.Visible = True
        btnqty.Visible = True
        btnwipbal.Visible = True
        btnqtytorun.Visible = True
        btnfrom.Visible = True
        btnto.Visible = True
        txtbrdtype.Focus()
    End Sub

    Private Sub btnsubdj_Click(sender As Object, e As EventArgs) Handles btnsubdj.Click
        btnsubdj.Visible = False

        btnbrdtype.Visible = True
        btnmodels.Visible = True
        btnqty.Visible = True
        btnwipbal.Visible = True
        btnqtytorun.Visible = True
        btnfrom.Visible = True
        btnto.Visible = True
        txtsubdj.Focus()
    End Sub

    Private Sub btnqty_Click(sender As Object, e As EventArgs) Handles btnqty.Click
        btnqty.Visible = False

        btnbrdtype.Visible = True
        btnmodels.Visible = True
        btnsubdj.Visible = True
        btnwipbal.Visible = True
        btnqtytorun.Visible = True
        btnfrom.Visible = True
        btnto.Visible = True
        txtqty.Focus()
    End Sub

    Private Sub btnwipbal_Click(sender As Object, e As EventArgs) Handles btnwipbal.Click
        btnwipbal.Visible = False

        btnbrdtype.Visible = True
        btnmodels.Visible = True
        btnsubdj.Visible = True
        btnqty.Visible = True
        btnqtytorun.Visible = True
        btnfrom.Visible = True
        btnto.Visible = True
        txtwipbal.Focus()
    End Sub

    Private Sub btnqtytorun_Click(sender As Object, e As EventArgs) Handles btnqtytorun.Click
        btnqtytorun.Visible = False

        btnbrdtype.Visible = True
        btnmodels.Visible = True
        btnsubdj.Visible = True
        btnqty.Visible = True
        btnwipbal.Visible = True
        btnfrom.Visible = True
        btnto.Visible = True
        txtqtyrun.Focus()
    End Sub

    Private Sub btnfrom_Click(sender As Object, e As EventArgs) Handles btnfrom.Click
        btnfrom.Visible = False

        btnbrdtype.Visible = True
        btnmodels.Visible = True
        btnsubdj.Visible = True
        btnqty.Visible = True
        btnwipbal.Visible = True
        btnqtytorun.Visible = True
        btnto.Visible = True
        txtfrom.Focus()
    End Sub

    Private Sub btnto_Click(sender As Object, e As EventArgs) Handles btnto.Click
        btnto.Visible = False

        btnbrdtype.Visible = True
        btnmodels.Visible = True
        btnsubdj.Visible = True
        btnqty.Visible = True
        btnwipbal.Visible = True
        btnqtytorun.Visible = True
        btnfrom.Visible = True
        txtto.Focus()
    End Sub

    Private Sub dgmain_CellContentDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentDoubleClick
        Try
            'dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick

    End Sub

    Private Sub SplitQtyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SplitQtyToolStripMenuItem.Click
        Loading_Plan_Splitqty_Plan.ShowDialog()
    End Sub
End Class