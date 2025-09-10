Public Class loading_plan_category_form
    Public sql As New dataclass
    Public val As String
    Public index As Integer
    Public valupdate As String
    Public idlineval As Integer
    Public strlineval As String
    Public datecomp As String
    Public datadate As String
    Public datamod As String
    Public dateid As Integer
    Public dateinput As String
    Public cataismt As String
    Public selectedrow As DataGridViewRow
    Public idlines As String
    Dim intval As Integer


    Private Sub LoadPerLine()

        Loading_Plan_Form.combo.Items.Clear()
        Dim ctr As Integer = 0
        Dim x As Integer = 0
        Dim strdate As Date
        Dim conv As String
        Dim dateconv As Date

        Try
            '    'update aging
            '    Dim datevalage As Date
            '    Dim dateage As Date
            '    Dim convdate As String
            '    Dim ageval As String
            '    Dim ctrcheck As String
            '    sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_LINE ='" & dgmain.Rows(index).Cells(0).Value & "' AND datereleased <> '""'  ORDER BY SEQNO;")
            '    If sql.hasexception(True) Then Exit Sub
            '    If sql.recordcount > 0 Then
            '        For Each ctrloading As DataRow In sql.dbdt.Rows

            '            ' MsgBox(ctrloading("datereleased"))
            '            'dateconv = ctrloading("datereleased").ToString
            '            'datevalage = dateconv
            '            datevalage = ctrloading("datereleased")
            '            'convdate = Format(datevalage, "MM/dd/yyyy")
            '            datevalage = convdate
            '            dateage = Date.Now.ToShortDateString
            '            'ageval = DateDiff(DateInterval.Day, datevalage, dateage)
            '            ageval = DateDiff(DateInterval.Day, datevalage, dateage)

            '            sql.executequery("UPDATE LOADING_PLAN_TEST SET NOOFAGING='" & ageval & "' WHERE ID_code='" & ctrloading("ID_code") & "';")
            '            If sql.hasexception(True) Then Exit Sub

            sql.executequery("UPDATE LOADING_PLAN_TEST SET NOOFAGING='0';")
            If sql.hasexception(True) Then Exit Sub


            '        Next
            '    Else
            '        'MsgBox("No Plan For Line : " & dgmain.Rows(index).Cells(1).Value, vbInformation, Title:="Line")
            '    End If

            'dispaly data
            sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_LINE ='" & dgmain.Rows(index).Cells(0).Value & "' AND HRS1='1' ORDER BY SEQNO;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then

                For Each ctrloading As DataRow In sql.dbdt.Rows

                    Dim mc1strval As String
                    'Loading_Plan_Form.combo.Items.Clear()
                    'Loading_Plan_Form.dgmain.Rows.Add("", ctrloading("ID_code"), ctrloading("SEQNO"), ctrloading("MAINLINENEEDDATE"), ctrloading("RUNDATE"), ctrloading("MODEL"), _
                    '               ctrloading("SUBASSY"), ctrloading("BRD_TYPE"), ctrloading("ORACLE_PCB_PART_NO"), ctrloading("tla_dj"), ctrloading("dj_no"), ctrloading("PASTE_GLUE"), ctrloading("sub_qty"), _
                    '               ctrloading("WIPBALANCE"), ctrloading("QTYTORUN"), ctrloading("MSD"), ctrloading("MaterialStatus"), ctrloading("PROCESS"), ctrloading("UPH"), ctrloading("NOC"), ctrloading("COC"), _
                    '               ctrloading("HRS"), ctrloading("TTLHRS"), ctrloading("FROM"), ctrloading("TO"), ctrloading("REMARKS"), "0", ctrloading("MCupdate1"), ctrloading("MCupdate4"), ctrloading("MCupdate5"), ctrloading("pcbupdate"), ctrloading("MCupdate6"), _
                    '               ctrloading("NOOFAGING"), ctrloading("set_up_status"), ctrloading("CPH"), ctrloading("ID_LIST"), ctrloading("sequence"), ctrloading("id"), ctrloading("ID_IMPORTED"), ctrloading("RE_UPDATE"))
                    Loading_Plan_Form.dgmain.Rows.Add("", ctrloading("ID_code"), ctrloading("SEQNO"), ctrloading("MAINLINENEEDDATE"), ctrloading("RUNDATE"), ctrloading("MODEL"), _
                                   ctrloading("SUBASSY"), ctrloading("BRD_TYPE"), ctrloading("ORACLE_PCB_PART_NO"), ctrloading("tla_dj"), ctrloading("dj_no"), ctrloading("PASTE_GLUE"), ctrloading("sub_qty"), _
                                   ctrloading("WIPBALANCE"), ctrloading("QTYTORUN"), ctrloading("MSD"), ctrloading("MaterialStatus"), ctrloading("PROCESS"), ctrloading("UPH"), ctrloading("NOC"), ctrloading("COC"), _
                                   ctrloading("HRS"), ctrloading("TTLHRS"), ctrloading("FROM"), ctrloading("TO"), ctrloading("REMARKS"), "0", ctrloading("MCupdate1"), ctrloading("MCupdate4"), ctrloading("MCupdate5"), ctrloading("MCupdate6"), ctrloading("pcbupdate"), _
                                   ctrloading("NOOFAGING"), ctrloading("set_up_status"), ctrloading("CPH"), ctrloading("ID_LIST"), ctrloading("sequence"), ctrloading("id"), ctrloading("ID_IMPORTED"), ctrloading("RE_UPDATE"))



                    'For x As Integer = 0 To Loading_Plan_Form.dgmain.Rows.Count - 1
                    If Loading_Plan_Form.dgmain.Rows(x).Cells(27).Value IsNot DBNull.Value Then
                        If Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(27).Value, 1, 7) = "For kit" Then
                            Loading_Plan_Form.dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Red
                        ElseIf Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(27).Value, 1, 2) = "Ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(27).Value, 1, 2) = "ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(27).Value, 1, 2) = "OK" Then
                            Loading_Plan_Form.dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Green
                        Else

                            Loading_Plan_Form.dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Blue
                        End If
                    End If
                    If Loading_Plan_Form.dgmain.Rows(x).Cells(28).Value IsNot DBNull.Value Then
                        If Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(28).Value, 1, 7) = "For kit" Then
                            Loading_Plan_Form.dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Red
                        ElseIf Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(28).Value, 1, 2) = "Ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(28).Value, 1, 2) = "ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(28).Value, 1, 2) = "OK" Then
                            Loading_Plan_Form.dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Green
                        Else
                            Loading_Plan_Form.dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Blue
                        End If
                    End If
                    If Loading_Plan_Form.dgmain.Rows(x).Cells(29).Value IsNot DBNull.Value Then
                        If Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(29).Value, 1, 7) = "For kit" Then
                            Loading_Plan_Form.dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Red
                        ElseIf Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(29).Value, 1, 2) = "Ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(29).Value, 1, 2) = "ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(29).Value, 1, 2) = "OK" Then
                            Loading_Plan_Form.dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Green
                        Else
                            Loading_Plan_Form.dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Blue
                        End If
                    End If
                    If Loading_Plan_Form.dgmain.Rows(x).Cells(30).Value IsNot DBNull.Value Then
                        If Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(30).Value, 1, 10) = "For update" Then
                            Loading_Plan_Form.dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Red
                        ElseIf Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(30).Value, 1, 2) = "Ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(30).Value, 1, 2) = "ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(30).Value, 1, 2) = "OK" Then
                            Loading_Plan_Form.dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Green
                        Else
                            Loading_Plan_Form.dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Blue
                        End If
                    End If
                    If Loading_Plan_Form.dgmain.Rows(x).Cells(31).Value IsNot DBNull.Value Then
                        If Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(31).Value, 1, 10) = "For update" Then
                            Loading_Plan_Form.dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Red
                        ElseIf Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(31).Value, 1, 2) = "Ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(31).Value, 1, 2) = "ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(31).Value, 1, 2) = "OK" Then
                            Loading_Plan_Form.dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Green
                        Else
                            Loading_Plan_Form.dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Blue
                        End If
                    End If



                    If Loading_Plan_Form.dgmain.Rows(x).Cells(21).Value = "0" Then
                        Loading_Plan_Form.dgmain.Rows(x).DefaultCellStyle.ForeColor = Color.Red
                    End If

                    Try
                        If Loading_Plan_Form.dgmain.Rows(x).Cells(39).Value Is Nothing Or Loading_Plan_Form.dgmain.Rows(x).Cells(39).Value <> "RE UPDATE" Then
                            Loading_Plan_Form.dgmain.Rows(x).DefaultCellStyle.BackColor = Color.White

                        Else
                            Loading_Plan_Form.dgmain.Rows(x).DefaultCellStyle.BackColor = Color.Pink
                        End If
                    Catch ex As Exception
                        Loading_Plan_Form.dgmain.Rows(x).DefaultCellStyle.BackColor = Color.White
                    End Try

                    'Next



                    'If Mid(ctrloading("MCupdate1").ToString, 1, 7) = "For kit" Then
                    '    Loading_Plan_Form.dgmain.Rows(ctr).Cells(27).Style.ForeColor = Color.Red
                    'End If
                    'If Mid(ctrloading("MCupdate4").ToString, 1, 7) = "For kit" Then
                    '    Loading_Plan_Form.dgmain.Rows(ctr).Cells(28).Style.ForeColor = Color.Red
                    'End If
                    'If Mid(ctrloading("MCupdate5").ToString, 1, 7) = "For kit" Then
                    '    Loading_Plan_Form.dgmain.Rows(ctr).Cells(29).Style.ForeColor = Color.Red
                    'End If
                    'If Mid(ctrloading("pcbupdate").ToString, 1, 7) = "For kit" Then
                    '    Loading_Plan_Form.dgmain.Rows(ctr).Cells(27).Style.ForeColor = Color.Red
                    'End If

                    ctr += 1
                    x += 1
                    'Loading_Plan_Form.combo.Items.Add(ctr)

                Next

                dgmain.Rows.Clear()
                'Loading_Plan_Form.UpdateMtlsRemarks()
                'Loading_Plan_Form.UpdateColors()
                ''Loading_Plan_Form.ChangeColor()
                strdate = Date.Now
                conv = Format(strdate, "MMM/dd/yyyy")
                Loading_Plan_Form.combo.Items.Add(conv)
                For x = 1 To 7
                    conv = DateAdd(DateInterval.Day, x, strdate)
                    dateconv = conv
                    conv = Format(dateconv, "MMM/dd/yyyy")
                    Loading_Plan_Form.combo.Items.Add(conv)
                Next


                Dim val As String
                x = 0
                For x = 0 To Loading_Plan_Form.dgmain.Rows.Count - 1
                    sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & Loading_Plan_Form.dgmain.Rows(x).Cells(1).Value & "';")
                    If sql.hasexception(True) Then Exit Sub
                    For Each ctrload As DataRow In sql.dbdt.Rows
                        Loading_Plan_Form.combo.Items.Add(ctrload("MAINLINENEEDDATE"))
                    Next
                    'Loading_Plan_Form.combo.Items.Clear()
                Next
                lblwait.Visible = False
            Else
                MsgBox("No Plan For Line : " & dgmain.Rows(index).Cells(1).Value, vbInformation, Title:="Line")
                lblwait.Visible = False
            End If

            'For x As Integer = 0 To Loading_Plan_Form.dgmain.Rows.Count - 1
            '    If Loading_Plan_Form.dgmain.Rows(x).Cells(27).Value IsNot DBNull.Value Then
            '        If Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(27).Value, 1, 7) = "For kit" Then
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Red
            '        ElseIf Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(27).Value, 1, 2) = "Ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(27).Value, 1, 2) = "ok" Then
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Green
            '        Else

            '            Loading_Plan_Form.dgmain.Rows(x).Cells(27).Style.ForeColor = Color.Blue
            '        End If
            '    End If
            '    If Loading_Plan_Form.dgmain.Rows(x).Cells(28).Value IsNot DBNull.Value Then
            '        If Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(28).Value, 1, 7) = "For kit" Then
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Red
            '        ElseIf Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(28).Value, 1, 2) = "Ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(28).Value, 1, 2) = "ok" Then
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Green
            '        Else
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(28).Style.ForeColor = Color.Blue
            '        End If
            '    End If
            '    If Loading_Plan_Form.dgmain.Rows(x).Cells(29).Value IsNot DBNull.Value Then
            '        If Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(29).Value, 1, 7) = "For kit" Then
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Red
            '        ElseIf Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(29).Value, 1, 2) = "Ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(29).Value, 1, 2) = "ok" Then
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Green
            '        Else
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(29).Style.ForeColor = Color.Blue
            '        End If
            '    End If
            '    If Loading_Plan_Form.dgmain.Rows(x).Cells(30).Value IsNot DBNull.Value Then
            '        If Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(30).Value, 1, 10) = "For update" Then
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Red
            '        ElseIf Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(30).Value, 1, 2) = "Ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(30).Value, 1, 2) = "ok" Then
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Green
            '        Else
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(30).Style.ForeColor = Color.Blue
            '        End If
            '    End If
            '    If Loading_Plan_Form.dgmain.Rows(x).Cells(31).Value IsNot DBNull.Value Then
            '        If Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(31).Value, 1, 10) = "For update" Then
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Red
            '        ElseIf Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(31).Value, 1, 2) = "Ok" Or Mid(Loading_Plan_Form.dgmain.Rows(x).Cells(31).Value, 1, 2) = "ok" Then
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Green
            '        Else
            '            Loading_Plan_Form.dgmain.Rows(x).Cells(31).Style.ForeColor = Color.Blue
            '        End If
            '    End If

            'Next
            x = 0
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation)
        End Try


    End Sub
    Private Sub LoadData()
        sql.executequery("SELECT * FROM LINE_TYPE WHERE LOCATION='" & login_form.loc & "' AND LINE_TYPE='" & val & "' ORDER BY LINE ASC;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                dgmain.Rows.Add(ctr("ID_LINE"), ctr("LINE"), ctr("MACHINE"), ctr("STATUS_LINE"), ctr("LINE_TYPE"))
            Next
        End If
    End Sub

    Private Sub DataUpdate()
        dateinput = Format(Date.Now, "MMM/dd/yyyy hh:mm tt")

        If valupdate = "Final" Then
            sql.executequery("UPDATE LINE_TYPE SET STATUS_LINE='" & valupdate & "',DATE_TIME_RELEASED='" & dateinput & "'" & _
                             "WHERE ID_LINE='" & dgmain.Rows(index).Cells(0).Value & "';")
            If sql.hasexception(True) Then Exit Sub
        Else
            sql.executequery("UPDATE LINE_TYPE SET STATUS_LINE='" & valupdate & "',DATE_TIME_RELEASED='00/00/0000'" & _
                             "WHERE ID_LINE='" & dgmain.Rows(index).Cells(0).Value & "';")
            If sql.hasexception(True) Then Exit Sub
        End If

        If sql.hasexception(True) Then Exit Sub
        dgmain.Rows.Clear()
        LoadData()
        'dgmain.MultiSelect = False
        dgmain.Rows(index).Selected = True
        valupdate = ""
    End Sub

    Private Sub DataUpdateline()
        dateinput = Format(Date.Now, "MMM/dd/yyyy hh:mm tt")
        If valupdate = "Final" Then
            sql.executequery("UPDATE LINE_TYPE SET STATUS_LINE='" & valupdate & "',DATE_TIME_RELEASED='" & dateinput & "'" & _
                             "WHERE ID_LINE='" & idlineval & "';")
            If sql.hasexception(True) Then Exit Sub
        Else
            sql.executequery("UPDATE LINE_TYPE SET STATUS_LINE='" & valupdate & "',DATE_TIME_RELEASED='00/00/0000'" & _
                             "WHERE ID_LINE='" & idlineval & "';")
            If sql.hasexception(True) Then Exit Sub
        End If


        'dgmain.Rows.Clear()
        'LoadData()
        ''dgmain.MultiSelect = False
        'dgmain.Rows(index).Selected = True
        valupdate = ""
    End Sub

    Private Sub UpdateDate()
        Dim dfirst As DateTime
        Dim dto As DateTime
        'Dim sdatefirst As String
        'Dim sdateto As String = Date.Now
        Dim sdatefirst As Date
        Dim sdateto As Date = Date.Now
        Dim hour As Integer
        Dim TS As TimeSpan


        ''sql.executequery("SELECT * FROM LINE_TYPE WHERE LINE_TYPE='" & val & "' AND LOCATION='" & login_form.loc & "';")
        'sql.executequery("SELECT * FROM LINE_TYPE WHERE ID_LINE='" & dgmain.Rows(index).Cells(0).Value & "' AND LOCATION='" & login_form.loc & "';")
        'If sql.hasexception(True) Then Exit Sub
        'If sql.recordcount > 0 Then
        '    For Each ctr As DataRow In sql.dbdt.Rows
        '        datadate = ctr("currentdatemodified").ToString
        '        datamod = ctr("DATE_TIME_RELEASED").ToString
        '        dateid = ctr("ID_LINE")
        '        datadate = Format(datadate, "hh:mm tt")
        '        'code to reset
        '        If datadate <> datecomp Then
        '            sdatefirst = datamod
        '            If datamod <> "00/00/0000" Then
        '                If DateTime.TryParse(dfirst, sdatefirst) AndAlso DateTime.TryParse(dto, sdateto) Then
        '                    TS = dfirst - dto
        '                    hour = TS.Hours
        '                    If hour < 1 Then
        '                        sql.executequery("UPDATE LINE_TYPE SET currentdatemodified='" & datecomp & "',DATE_TIME_RELEASED='00/00/0000',STATUS_LINE='For Update'" & _
        '                                     "WHERE ID_LINE='" & dateid & "';")
        '                        If sql.hasexception(True) Then Exit Sub
        '                    End If
        '                End If
        '            End If

        '        End If
        '    Next
        '    'LoadData()
        'End If

        'sql.executequery("SELECT * FROM LINE_TYPE WHERE LINE_TYPE='" & val & "' AND LOCATION='" & login_form.loc & "';")
        Dim newdate As String
        Dim compdate As String
        Dim datedif As Integer
        sql.executequery("SELECT * FROM LINE_TYPE WHERE ID_LINE='" & dgmain.Rows(index).Cells(0).Value & "' AND LOCATION='" & login_form.loc & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                datadate = ctr("currentdatemodified").ToString
                datamod = ctr("DATE_TIME_RELEASED").ToString
                dateid = ctr("ID_LINE")
                compdate = Format(Date.Now, "MMM/dd/yyyy")
                'code to reset
                If datamod <> "00/00/0000" Then
                    newdate = Format(DateAdd("d", 1, datamod), "MMM/dd/yyyy")
                    If newdate = compdate Then
                        newdate = newdate & " 06:00 AM"
                        'compdate = "Dec/08/2021 07:00 AM"
                        datedif = DateDiff("h", Date.Now, newdate)
                        If datedif < 1 Then
                            sql.executequery("UPDATE LINE_TYPE SET currentdatemodified='" & datecomp & "',DATE_TIME_RELEASED='00/00/0000',STATUS_LINE='For Update'" & _
                                         "WHERE ID_LINE='" & dateid & "';")
                            If sql.hasexception(True) Then Exit Sub
                        End If
                    Else
                        newdate = newdate & " 06:00 AM"
                        'compdate = "Dec/08/2021 07:00 AM"
                        datedif = DateDiff("h", Date.Now, newdate)
                        If datedif < 1 Then
                            sql.executequery("UPDATE LINE_TYPE SET currentdatemodified='" & datecomp & "',DATE_TIME_RELEASED='00/00/0000',STATUS_LINE='For Update'" & _
                                         "WHERE ID_LINE='" & dateid & "';")
                            If sql.hasexception(True) Then Exit Sub
                        End If
                    End If
                End If
            Next
        End If
      
    End Sub

    Private Sub loading_plan_category_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        datecomp = Format(Date.Now, "MMM/dd/yyyy hh:mm tt")
        tscbmachine.Text = "   Machine" & vbNewLine & "   Type"
        tscbstatus.Text = "    Change" & vbNewLine & "    Status"
    End Sub

    Private Sub dgmain_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgmain.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub ToolStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ToolStrip1.ItemClicked

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        If dgmain.Rows.Count > 1 Then
            dgmain.Rows.Clear()
            Me.Close()
        Else
            Me.Close()
        End If
    End Sub

    Private Sub tscbsmt_Click(sender As Object, e As EventArgs) Handles tscbsmt.Click
        val = "SMT"
        'UpdateDate()
        If dgmain.Rows.Count > 1 Then
            dgmain.Rows.Clear()
        End If
        LoadData()
        index = 0
        selectedrow = dgmain.Rows(index)
    End Sub

    Private Sub tscbai_Click(sender As Object, e As EventArgs) Handles tscbai.Click
        val = "AI"
        'UpdateDate()
        If dgmain.Rows.Count > 1 Then
            dgmain.Rows.Clear()
        End If

        LoadData()
        index = 0
        selectedrow = dgmain.Rows(index)
        'dgmain.Sort(dgmain.Columns(1), System.ComponentModel.ListSortDirection.Descending)
    End Sub

    Private Sub ForPlanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ForPlanToolStripMenuItem.Click
        Try
            If dgmain.Rows.Count > 0 Then
                valupdate = "Final"
                DataUpdate()
                'Loading_Plan_Form.lblupdate.Text = "Final"
            Else
                If Loading_Plan_Form.lblline.Text <> "LINE" Then
                    valupdate = "Final"
                    DataUpdateline()
                    Loading_Plan_Form.lblupdate.Text = "Final"
                ElseIf Loading_Plan_Form.lblline.Text = "LINE" Then
                    MsgBox("Choose Line To Change Status!", MsgBoxStyle.Exclamation, Title:="LINE")

                End If
            End If
        Catch ex As Exception

        End Try

    End Sub
    Private Sub ForUpdateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ForUpdateToolStripMenuItem.Click
        Try
            If dgmain.Rows.Count > 0 Then
                valupdate = "For Update"
                DataUpdate()
                'Loading_Plan_Form.lblupdate.Text = "For Update"
            Else
                If Loading_Plan_Form.lblline.Text <> "LINE" Then
                    valupdate = "For Update"
                    DataUpdateline()
                    Loading_Plan_Form.lblupdate.Text = "For Update"
                ElseIf Loading_Plan_Form.lblline.Text = "LINE" Then
                    MsgBox("Choose Line To Change Status!", MsgBoxStyle.Exclamation, Title:="LINE")
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick
        Try
            index = e.RowIndex
            selectedrow = dgmain.Rows(index)

        Catch ex As Exception

        End Try
        
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnopen.Click
        lblwait.Visible = True
        Try

            idlineval = dgmain.Rows(index).Cells(0).Value
            strlineval = dgmain.Rows(index).Cells(1).Value

            Loading_Plan_Form.lblline.Text = dgmain.Rows(index).Cells(1).Value
            cataismt = dgmain.Rows(index).Cells(4).Value
            Loading_Plan_Form.dgdetails.Rows.Clear()
            Loading_Plan_Form.dgoutput.Rows.Clear()
            Loading_Plan_Form.txtbrdtype.Text = ""
            Loading_Plan_Form.txtfrom.Text = ""
            Loading_Plan_Form.txtmodel.Text = ""
            Loading_Plan_Form.txtqty.Text = ""
            Loading_Plan_Form.txtqtyrun.Text = ""
            Loading_Plan_Form.txtsubdj.Text = ""
            Loading_Plan_Form.txtto.Text = ""
            Loading_Plan_Form.txtwipbal.Text = ""
            idlines = dgmain.Rows(index).Cells(0).Value

            ' MsgBox(idlines)
            UpdateDate()
            sql.executequery("SELECT * FROM LINE_TYPE WHERE ID_LINE='" & idlineval & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrline As DataRow In sql.dbdt.Rows
                    Loading_Plan_Form.lblupdate.Text = ctrline("STATUS_LINE")
                Next
            End If

            'Loading_Plan_Form.dgmain.Rows.Clear()
            Loading_Plan_Form.dgmain.Rows.Clear()
            LoadPerLine()
            Me.Hide()
            Loading_Plan_Form.Timer1.Start()
        Catch ex As Exception
            Dim exc As String
            exc = "EXEC QUERY ERROR:" & vbNewLine & ex.Message
            MsgBox(exc, MsgBoxStyle.Critical, Title:="Button Open")
        End Try


    End Sub

    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick

    End Sub

    
End Class