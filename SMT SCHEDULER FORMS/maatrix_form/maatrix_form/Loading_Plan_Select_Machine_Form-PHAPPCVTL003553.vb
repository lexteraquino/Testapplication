Public Class Loading_Plan_Select_Machine_Form
    Public sql As New dataclass
    Public index As Integer
    Public remainval As Integer
    Public formatsdeci As String
    Public formatstime As String
    Dim ttlhrs As String
    Dim splitdata() As String
    Dim remainhrs As String
    Dim seqno As Integer = 0
    Dim compare As Integer = 0
    Dim starttime As DateTime
    Dim addtime As DateTime
    Dim timespan As TimeSpan
    Dim datetimecomb As String
    Dim firsttimeval As String
    Private Sub LoadData()
        'sql.executequery("SELECT MATRIX.NO_CODE,MODELS.ID,MODELS.PROMODEL,MATRIX.MODEL,MATRIX.BRD_TYPE,MATRIX.USAGE_ASSY_NO,MATRIX.ORACLE_ASSY,MATRIX.DESCRIPTION,MATRIX.PASTE_GLUE,MATRIX.NOC,MATRIX.PROCESS,MATRIX.SEQUENCE,MATRIX.LCM,MATRIX.ORACLE_PCB_PART_NO,MATRIX.PROCESS_TYPE,MODELS.MODEL_TYPE FROM MATRIX inner join MODELS on MATRIX.ID=MODELS.ID WHERE MODELS.PROMODEL ='" & Val() & "';")
        'dgmain.DataSource = sql.dbdt
        'sql.executequery("SELECT FROM MACHINE_ALLOCATION.ID,MACHINE_ALLOCATION.MODEL," & _
        '                 "MATRIX.NO_CODE," & _
        '                 "LINE_TYPE.ID_LINE,")
        sql.executequery("SELECT * FROM MACHINE_ALLOCATION WHERE ID_CODE='" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(2).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrmachine As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM LINE_TYPE WHERE ID_LINE='" & ctrmachine("ID_LINE").ToString & "' ORDER BY LINE;")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrline As DataRow In sql.dbdt.Rows
                        sql.executequery("SELECT * FROM MATRIX WHERE NO_CODE='" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(2).Value & "' AND AI_SMT='" & loading_plan_category_form.cataismt & "';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each ctrmatrix As DataRow In sql.dbdt.Rows
                                sql.executequery("SELECT * FROM MODELS WHERE ID='" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(1).Value & "';")
                                If sql.hasexception(True) Then Exit Sub
                                If sql.recordcount > 0 Then
                                    For Each ctrmodel As DataRow In sql.dbdt.Rows
                                        dgmain.Rows.Add(ctrmachine("ID"), ctrmodel("ID"), ctrmatrix("NO_CODE"), ctrmachine("Active_Inactive"), ctrline("LINE"), ctrline("MACHINE"), ctrmatrix("PASTE_GLUE"), _
                                                        ctrmachine("UPH_THEORITICAL"), ctrmatrix("NOC"), ctrmatrix("PROCESS"), ctrmatrix("ORACLE_PCB_PART_NO"), ctrline("ID_LINE"))
                                    Next
                                End If
                            Next
                        End If
                    Next
                End If
            Next
        End If
    End Sub

    Private Sub LoadToLoadingPlan()
        Dim strdate As Date
        Dim dateval As String
        Dim strconv As Integer
       
        sql.executequery("SELECT TOP 1* FROM MATRIX WHERE NO_CODE='" & dgmain.Rows(index).Cells(2).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrmatrix As DataRow In sql.dbdt.Rows
                formatsdeci = Format(Val(Loading_Plan_Addnew_Form.qtytorun / dgmain.Rows(index).Cells(7).Value), "00.00")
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

                strconv = Len(ttlhrs)

                If strconv = 1 Then
                    ttlhrs = "0" & ttlhrs
                End If

                If ttlhrs >= 24 Then
                    If MsgBox("The TOTAL HRS is greater than 24HRS Do you still want to continue to load in this MACHINE?", vbYesNo + vbQuestion) = vbYes Then
                        ttlhrs = ttlhrs & ":" & remainhrs
                        'starttime = ttlhrs & ":" & remainhrs
                        'ttlhrs = Format(ttlhrs, "hh:mm")
                        'MsgBox("TOTAL HRS :" & ttlhrs & vbNewLine & "REMAINING TIME :" & remainhrs)

                        'identify if there has already plan in this line
                        sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_LINE='" & dgmain.Rows(index).Cells(11).Value & "' AND HRS1='1';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each ctrloadplan As DataRow In sql.dbdt.Rows
                                compare = ctrloadplan("SEQNO")
                                If seqno < compare Then
                                    seqno = compare
                                End If

                            Next
                            seqno = seqno + 1
                            firsttimeval = "00:00"
                            dateval = "00/00/0000"
                        Else
                            seqno = 1
                            firsttimeval = "06:00 AM"
                            strdate = Date.Now.ToShortDateString
                            dateval = Format(strdate, "MMM/dd/yyyy")
                            'datetimecomb = "6:00 AM"

                            'starttime = New DateTime
                            'addtime = New DateTime

                            'starttime = Convert.ToDateTime(datetimecomb)
                            'addtime = Convert.ToDateTime(ttlhrs & "AM")
                            'timespan = addtime.AddHours(starttime.ToOADate())
                        End If
                        sql.executequery("SELECT * FROM MODELS WHERE ID='" & dgmain.Rows(index).Cells(1).Value & "';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            Dim datemod As Date
                            Dim dateconv As String

                            datemod = Date.Now.ToShortDateString
                            dateconv = Format(datemod, "MMM/dd/yyyy")
                            For Each ctrmodels As DataRow In sql.dbdt.Rows
                                Dim datevalage As Date
                                Dim dateage As Date
                                Dim ageval As String
                                'query to insert data in loading plan database
                                sql.executequery("INSERT INTO LOADING_PLAN_TEST(id,ID_MODELS,ID_MATRIX,ID_LIST,id_machine_num,id_MACHINE,ID_LINE,LINE,MACHINE,MODEL,SUBASSY,BRD_TYPE,ORACLE_PCB_PART_NO,tla_dj,dj_no,PASTE_GLUE,start_qty,sub_qty,QTYTORUN,UPH,NOC,COC,HRS,TTLHRS,SEQNO,[FROM],[TO],REMARKS,smtstatus1,flag,MPROCAT,combined,productionupdate,username,CurrentDate,STENCIL_TYPE,ai_smt,STENCIL_RACK_NO,STENCIL_NO,STD_MINUTE,PROCESS,WIPBALANCE,OUTPUT,Printer_Template,Inspection_Template_No," & _
                                                 "yearmodified,monthmodified,datemodified,datereleased,RUNDATE,MAINLINENEEDDATE,MaterialStatus,PLANNED_PLACEMENT,HRS1,TTLHRS1,CPH,MCupdate1,MCupdate4,MCupdate5,pcbupdate,MCupdate6,ID_IMPORTED,RE_UPDATE,set_up_status)" & _
                                                 "VALUES('" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(0).Value & "','" & dgmain.Rows(index).Cells(1).Value & "','" & dgmain.Rows(index).Cells(2).Value & "'," & _
                                                 "'" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(17).Value & "','" & dgmain.Rows(index).Cells(0).Value & "','" & dgmain.Rows(index).Cells(0).Value & "','" & dgmain.Rows(index).Cells(11).Value & "'," & _
                                                 "'" & dgmain.Rows(index).Cells(4).Value & "','" & dgmain.Rows(index).Cells(5).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(3).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(9).Value & "'," & _
                                                 "'" & ctrmatrix("BRD_TYPE") & "','" & ctrmatrix("ORACLE_PCB_PART_NO") & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(4).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(6).Value & "'," & _
                                                 "'" & dgmain.Rows(index).Cells(6).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(5).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(7).Value & "','" & Loading_Plan_Addnew_Form.qtytorun & "','" & dgmain.Rows(index).Cells(7).Value & "'," & _
                                                 "'" & ctrmatrix("NOC") & "','" & ctrmatrix("NOC") * Loading_Plan_Addnew_Form.qtytorun & "','" & formatsdeci & "','" & ttlhrs & "','" & seqno & "','" & firsttimeval & "','00:00','None','Planned','True','" & ctrmodels("PROMODEL") & "','" & ctrmatrix("BRD_TYPE") & "/" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(6).Value & "'," & _
                                                 "'For update','" & Loading_Plan_Addnew_Form.tsusername.Text & "','" & Date.Now.ToShortDateString.ToString & "','" & ctrmatrix("STENCIL_TYPE") & "','" & ctrmatrix("AI_SMT") & "','" & ctrmatrix("STENCIL_RACK_NO") & "','" & ctrmatrix("STENCIL_PCB_NO") & "','" & ctrmatrix("STD_MINUTE") & "','" & ctrmatrix("PROCESS") & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(10).Value & "','0','" & ctrmatrix("Printer_Template") & "'," & _
                                                 "'" & ctrmatrix("Inspection_Template_No") & "','" & Year(Date.Now).ToString & "','" & MonthName(Month(Date.Now)).ToString & "','" & dateconv & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(18).Value & "','" & dateval & "','00/00/0000','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(14).Value & "','" & ctrmatrix("NOC") * Loading_Plan_Addnew_Form.qtytorun & "','1','00:00','" & ctrmatrix("NOC") * Loading_Plan_Addnew_Form.qtytorun & "'," & _
                                                 "'For kit','For kit','For kit','For update','For update','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(19).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(20).Value & "','For update');")
                                If sql.hasexception(True) Then Exit Sub
                            Next
                        End If

                        'for formats only

                        remainval = Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(11).Value
                        'remainval = Loading_Plan_Addnew_Form.remainval
                        If remainval > 0 Then
                            Loading_Plan_Addnew_Form.qtytorun = remainval + Loading_Plan_Addnew_Form.qtytorun
                        End If
                        sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET QTYTORUN='" & Loading_Plan_Addnew_Form.qtytorun & "',BALQTYTORUN='" & Loading_Plan_Addnew_Form.remainval & "'" & _
                                         "WHERE ID ='" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(0).Value & "' ;")
                        If sql.hasexception(True) Then Exit Sub
                        remainval = 0
                        Loading_Plan_Addnew_Form.qtytorun = 0
                        Loading_Plan_Addnew_Form.remainval = 0
                        dgmain.Rows.Clear()
                        Me.Hide()
                        If Loading_Plan_Addnew_Form.clickmenu = 1 Then
                            Loading_Plan_Addnew_Form.ASPToolStripMenuItem.PerformClick()
                        ElseIf Loading_Plan_Addnew_Form.clickmenu = 2 Then
                            Loading_Plan_Addnew_Form.DCDCToolStripMenuItem.PerformClick()
                        Else
                            Loading_Plan_Addnew_Form.DCDCToolStripMenuItem1.PerformClick()
                        End If

                        Loading_Plan_Addnew_Form.Activate()
                        Loading_Plan_Addnew_Form.UpdateColors()
                        btnselect.Enabled = False
                        MsgBox("Successfully Plan!", vbInformation, Title:="Plan")
                    Else
                        Me.Close()
                    End If
                Else
                    ttlhrs = ttlhrs & ":" & remainhrs
                    'starttime = ttlhrs & ":" & remainhrs
                    'ttlhrs = Format(ttlhrs, "hh:mm")
                    'MsgBox("TOTAL HRS :" & ttlhrs & vbNewLine & "REMAINING TIME :" & remainhrs)

                    'identify if there has already plan in this line
                    sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_LINE='" & dgmain.Rows(index).Cells(11).Value & "' AND HRS1='1';")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        For Each ctrloadplan As DataRow In sql.dbdt.Rows
                            compare = ctrloadplan("SEQNO")
                            If seqno < compare Then
                                seqno = compare
                            End If

                        Next
                        seqno = seqno + 1
                        firsttimeval = "00:00"
                        dateval = "00/00/0000"
                    Else
                        seqno = 1
                        firsttimeval = "06:00 AM"
                        strdate = Date.Now.ToShortDateString
                        dateval = Format(strdate, "MMM/dd/yyyy")
                        'datetimecomb = "6:00 AM"

                        'starttime = New DateTime
                        'addtime = New DateTime

                        'starttime = Convert.ToDateTime(datetimecomb)
                        'addtime = Convert.ToDateTime(ttlhrs & "AM")
                        'timespan = addtime.AddHours(starttime.ToOADate())
                    End If
                    sql.executequery("SELECT * FROM MODELS WHERE ID='" & dgmain.Rows(index).Cells(1).Value & "';")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        Dim datemod As Date
                        Dim dateconv As String

                        datemod = Date.Now.ToShortDateString
                        dateconv = Format(datemod, "MMM/dd/yyyy")
                        For Each ctrmodels As DataRow In sql.dbdt.Rows
                            Dim datevalage As Date
                            Dim dateage As Date
                            Dim ageval As String
                            'query to insert data in loading plan database
                            sql.executequery("INSERT INTO LOADING_PLAN_TEST(id,ID_MODELS,ID_MATRIX,ID_LIST,id_machine_num,id_MACHINE,ID_LINE,LINE,MACHINE,MODEL,SUBASSY,BRD_TYPE,ORACLE_PCB_PART_NO,tla_dj,dj_no,PASTE_GLUE,start_qty,sub_qty,QTYTORUN,UPH,NOC,COC,HRS,TTLHRS,SEQNO,[FROM],[TO],REMARKS,smtstatus1,flag,MPROCAT,combined,productionupdate,username,CurrentDate,STENCIL_TYPE,ai_smt,STENCIL_RACK_NO,STENCIL_NO,STD_MINUTE,PROCESS,WIPBALANCE,OUTPUT,Printer_Template,Inspection_Template_No," & _
                                             "yearmodified,monthmodified,datemodified,datereleased,RUNDATE,MAINLINENEEDDATE,MaterialStatus,PLANNED_PLACEMENT,HRS1,TTLHRS1,CPH,MCupdate1,MCupdate4,MCupdate5,pcbupdate,MCupdate6,ID_IMPORTED,RE_UPDATE,set_up_status)" & _
                                             "VALUES('" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(0).Value & "','" & dgmain.Rows(index).Cells(1).Value & "','" & dgmain.Rows(index).Cells(2).Value & "'," & _
                                             "'" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(17).Value & "','" & dgmain.Rows(index).Cells(0).Value & "','" & dgmain.Rows(index).Cells(0).Value & "','" & dgmain.Rows(index).Cells(11).Value & "'," & _
                                             "'" & dgmain.Rows(index).Cells(4).Value & "','" & dgmain.Rows(index).Cells(5).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(3).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(9).Value & "'," & _
                                             "'" & ctrmatrix("BRD_TYPE") & "','" & ctrmatrix("ORACLE_PCB_PART_NO") & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(4).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(6).Value & "'," & _
                                             "'" & dgmain.Rows(index).Cells(6).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(5).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(7).Value & "','" & Loading_Plan_Addnew_Form.qtytorun & "','" & dgmain.Rows(index).Cells(7).Value & "'," & _
                                             "'" & ctrmatrix("NOC") & "','" & ctrmatrix("NOC") * Loading_Plan_Addnew_Form.qtytorun & "','" & formatsdeci & "','" & ttlhrs & "','" & seqno & "','" & firsttimeval & "','00:00','None','Planned','True','" & ctrmodels("PROMODEL") & "','" & ctrmatrix("BRD_TYPE") & "/" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(6).Value & "'," & _
                                             "'For update','" & Loading_Plan_Addnew_Form.tsusername.Text & "','" & Date.Now.ToShortDateString.ToString & "','" & ctrmatrix("STENCIL_TYPE") & "','" & ctrmatrix("AI_SMT") & "','" & ctrmatrix("STENCIL_RACK_NO") & "','" & ctrmatrix("STENCIL_PCB_NO") & "','" & ctrmatrix("STD_MINUTE") & "','" & ctrmatrix("PROCESS") & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(10).Value & "','0','" & ctrmatrix("Printer_Template") & "'," & _
                                             "'" & ctrmatrix("Inspection_Template_No") & "','" & Year(Date.Now).ToString & "','" & MonthName(Month(Date.Now)).ToString & "','" & dateconv & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(18).Value & "','" & dateval & "','00/00/0000','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(14).Value & "','" & ctrmatrix("NOC") * Loading_Plan_Addnew_Form.qtytorun & "','1','00:00','" & ctrmatrix("NOC") * Loading_Plan_Addnew_Form.qtytorun & "'," & _
                                             "'For kit','For kit','For kit','For update','For update','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(19).Value & "','" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(20).Value & "','For update');")
                            If sql.hasexception(True) Then Exit Sub
                        Next
                    End If

                    'for formats only

                    remainval = Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(11).Value
                    'remainval = Loading_Plan_Addnew_Form.remainval
                    If remainval > 0 Then
                        Loading_Plan_Addnew_Form.qtytorun = remainval + Loading_Plan_Addnew_Form.qtytorun
                    End If
                    sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET QTYTORUN='" & Loading_Plan_Addnew_Form.qtytorun & "',BALQTYTORUN='" & Loading_Plan_Addnew_Form.remainval & "'" & _
                                     "WHERE ID ='" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(0).Value & "' ;")
                    If sql.hasexception(True) Then Exit Sub
                    remainval = 0
                    Loading_Plan_Addnew_Form.qtytorun = 0
                    Loading_Plan_Addnew_Form.remainval = 0
                    dgmain.Rows.Clear()
                    Me.Hide()
                    If Loading_Plan_Addnew_Form.clickmenu = 1 Then
                        Loading_Plan_Addnew_Form.ASPToolStripMenuItem.PerformClick()
                    ElseIf Loading_Plan_Addnew_Form.clickmenu = 2 Then
                        Loading_Plan_Addnew_Form.DCDCToolStripMenuItem.PerformClick()
                    Else
                        Loading_Plan_Addnew_Form.DCDCToolStripMenuItem1.PerformClick()
                    End If

                    Loading_Plan_Addnew_Form.Activate()
                    Loading_Plan_Addnew_Form.UpdateColors()
                    btnselect.Enabled = False
                    MsgBox("Successfully Plan!", vbInformation, Title:="Plan")
                End If
            Next
        End If

        seqno = 0
        compare = 0
        dateval = ""
    End Sub

    Private Sub Loading_Plan_Select_Machine_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnselect.Enabled = False
        dgmain.Rows.Clear()
        tsmodel.Text = Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(3).Value
        tsbrdtype.Text = Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(8).Value
        LoadData()
        dgmain.Sort(dgmain.Columns(4), System.ComponentModel.ListSortDirection.Ascending)
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        dgmain.Rows.Clear()
        Me.Hide()
    End Sub

    Private Sub btnselect_Click(sender As Object, e As EventArgs) Handles btnselect.Click
        LoadToLoadingPlan()
        'remainval = Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(11).Value
        ''remainval = Loading_Plan_Addnew_Form.remainval
        'If remainval > 0 Then
        '    Loading_Plan_Addnew_Form.qtytorun = remainval + Loading_Plan_Addnew_Form.qtytorun
        'End If
        'sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET QTYTORUN='" & Loading_Plan_Addnew_Form.qtytorun & "',BALQTYTORUN='" & Loading_Plan_Addnew_Form.remainval & "'" & _
        '                 "WHERE ID ='" & Loading_Plan_Addnew_Form.dgmain.Rows(Loading_Plan_Addnew_Form.index).Cells(0).Value & "' ;")
        'If sql.hasexception(True) Then Exit Sub
        'remainval = 0
        'Loading_Plan_Addnew_Form.qtytorun = 0
        'Loading_Plan_Addnew_Form.remainval = 0
        'dgmain.Rows.Clear()
        'Me.Hide()
        'If Loading_Plan_Addnew_Form.clickmenu = 1 Then
        '    Loading_Plan_Addnew_Form.ASPToolStripMenuItem.PerformClick()
        'ElseIf Loading_Plan_Addnew_Form.clickmenu = 2 Then
        '    Loading_Plan_Addnew_Form.DCDCToolStripMenuItem.PerformClick()
        'Else
        '    Loading_Plan_Addnew_Form.DCDCToolStripMenuItem1.PerformClick()
        'End If

        'Loading_Plan_Addnew_Form.Activate()
        'Loading_Plan_Addnew_Form.UpdateColors()
        'btnselect.Enabled = False
    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick
        Try
            btnselect.Enabled = True
            index = e.RowIndex
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick

    End Sub
End Class