Public Class Output_Monitoring_Add_New_Form
    Public sql As New dataclass
    Public index As Integer
    Public codetime As String
    Public remainingbal As Integer
    Public formatsdeci As String
    Public formatstime As String
    Public firstseqnum As Integer = 0
    Public seqnum As Integer = 0
    Dim strconv As Integer
    Dim ttlhrs As String
    Dim splitdata() As String
    Dim remainhrs As String

    'FORM LOAD
    Private Sub Output_Monitoring_Add_New_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgmain.Rows.Clear()
        cbmachineline.Items.Clear()
        LoadLine()
    End Sub

    '\\this code for check if the first process has same output on other process
    'get the value of selected row
    Private Sub Getvalue()

        Dim idmatrix As String
        sql.executequery("SELECT * FROM MATRIX WHERE BRD_TYPE = '" & dgmain.Rows(index).Cells(6).Value & "' AND ORACLE_ASSY = '" & dgmain.Rows(index).Cells(21).Value & "'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrmatrix As DataRow In sql.dbdt.Rows
                seqnum = ctrmatrix("SEQUENCE")
            Next
        End If

        'get the first seq
        Dim val As Integer = 0
        If seqnum > 1 Then
            sql.executequery("SELECT * FROM MATRIX WHERE MODEL = '" & dgmain.Rows(index).Cells(5).Value & "' AND ORACLE_ASSY = '" & dgmain.Rows(index).Cells(21).Value & "' ")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrmatrix As DataRow In sql.dbdt.Rows
                    If ctrmatrix("SEQUENCE") = "1" Then
                        'MsgBox(dgmain.Rows(index).Cells(8).Value & ctrmatrix("BRD_TYPE"))

                        sql.executequery("SELECT TOP 1* FROM WIP_TEST WHERE DJ_NO='" & dgmain.Rows(index).Cells(8).Value & "' AND BRD_TYPE='" & ctrmatrix("BRD_TYPE") & "'")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each ctroutput As DataRow In sql.dbdt.Rows
                                val = ctroutput("OUTPUT")
                                firstseqnum = firstseqnum + val
                            Next
                        End If
                    End If

                Next
            End If
            'firstseqnum = 0
        Else
            firstseqnum = 0
        End If

    End Sub


    Private Sub UpdateLoadingPlan()
      
    End Sub

    Private Sub LoadLine()

        sql.executequery("SELECT * FROM LINE_TYPE WHERE LINE_TYPE='" & Output_Monitoring_Form.val & "' AND LOCATION='" & login_form.loc & "' ORDER BY LINE;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrline As DataRow In sql.dbdt.Rows
                cbmachineline.Items.Add(ctrline("LINE"))
            Next
        End If
    End Sub

    Private Sub LoadDataPlan()
        Dim ctr As Integer
        sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE LINE='" & cbmachineline.Text & "' AND WIPBALANCE > '0' AND HRS1='1' AND RUNDATE <> '00/00/0000' ORDER BY SEQNO;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrloadplan As DataRow In sql.dbdt.Rows
                ctr += 1
                sql.executequery("SELECT * FROM MATRIX NO_CODE WHERE NO_CODE = '" & ctrloadplan("ID_MATRIX") & "'")
                If sql.hasexception(True) Then Exit Sub
                For Each ctrmatrix As DataRow In sql.dbdt.Rows
                    dgmain.Rows.Add(ctrloadplan("ID_code"), ctrloadplan("id"), ctrloadplan("ID_MATRIX"), ctr, ctrloadplan("RUNDATE"), ctrloadplan("MODEL"), ctrloadplan("BRD_TYPE"), _
                                    ctrloadplan("tla_dj"), ctrloadplan("dj_no"), ctrloadplan("sub_qty"), ctrloadplan("WIPBALANCE"), ctrloadplan("QTYTORUN"), ctrloadplan("UPH"), _
                                    ctrloadplan("HRS"), ctrloadplan("TTLHRS"), ctrloadplan("FROM"), ctrloadplan("TO"), ctrloadplan("REMARKS"), ctrloadplan("PROCESS"), _
                                    ctrloadplan("MPROCAT"), ctrloadplan("productionupdate"), ctrloadplan("SUBASSY"), ctrmatrix("PANEL_BRD"), ctrloadplan("COC"), ctrloadplan("NOC"))
                Next
            Next
        Else
            MsgBox("No Data Found For Line : " & cbmachineline.Text, MsgBoxStyle.Critical, Title:="Output Monitoring")
        End If
        ctr = 0

        For x As Integer = 0 To dgmain.Rows.Count - 1

        Next
    End Sub
    Private Sub GetData()
        Dim convint As Integer
        Dim outputval As Integer = 0
        Try

            sql.executequery("SELECT * FROM WIP_TEST WHERE ID_LOADING_PLAN = '" & dgmain.Rows(index).Cells(0).Value & "';")
            If sql.hasexception(True) Then Exit Sub
            'MsgBox(dgmain.Rows(index).Cells(0).Value)
            If sql.recordcount > 0 Then
                For Each ctrplan As DataRow In sql.dbdt.Rows
                    convint = ctrplan("OUTPUT")
                    outputval = outputval + convint
                Next
            End If

            outputval = dgmain.Rows(index).Cells(10).Value - outputval
            If outputval < 1 Then
                outputval = 0
            End If

            txtbalance.Text = outputval
            txtactualuph.Text = dgmain.Rows(index).Cells(12).Value
            'txtactualcomponents.Text = dgmain.Rows(index).Cells(23).Value
            txtbrdpanel.Text = dgmain.Rows(index).Cells(22).Value
        Catch ex As Exception

        End Try
        convint = 0
        outputval = 0
    End Sub

    Private Sub GetData01()
        Dim convint As Integer
        Dim outputval As Integer = 0
        Dim bal As Integer = 0
        Try

            sql.executequery("SELECT * FROM WIP_TEST WHERE DJ_NO='" & dgmain.Rows(index).Cells(8).Value & "' AND BRD_TYPE='" & dgmain.Rows(index).Cells(6).Value & "';")
            If sql.hasexception(True) Then Exit Sub
            'MsgBox(dgmain.Rows(index).Cells(0).Value)
            If sql.recordcount > 0 Then
                For Each ctrplan As DataRow In sql.dbdt.Rows
                    convint = ctrplan("OUTPUT")
                    outputval = outputval + convint


                Next
            End If

            '\\for check code

            sql.executequery("SELECT TOP 1* FROM SMT_ASSY_LOAD_RECORD_TEST WHERE dj_no='" & dgmain.Rows(index).Cells(8).Value & "' AND BRD_TYPE='" & dgmain.Rows(index).Cells(6).Value & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctrload As DataRow In sql.dbdt.Rows
                    bal = ctrload("BALANCE")
                Next
            End If

            'outputval = dgmain.Rows(index).Cells(10).Value - outputval
            outputval = bal - outputval
            If outputval < 1 Then
                outputval = 0
            End If


            txtbalance.Text = outputval
            txtactualuph.Text = dgmain.Rows(index).Cells(12).Value
            'txtactualcomponents.Text = dgmain.Rows(index).Cells(23).Value
            txtbrdpanel.Text = dgmain.Rows(index).Cells(22).Value
            txtnoc.Text = dgmain.Rows(index).Cells(24).Value
        Catch ex As Exception

        End Try
        convint = 0
        outputval = 0
        bal = 0
    End Sub


    Public Sub UpdateRemainingBal()

        Dim wipval As Integer = 0
        Dim outputval As Integer = 0
        Dim qtytorunval As Integer


        sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & dgmain.Rows(index).Cells(1).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrassy As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & dgmain.Rows(index).Cells(0).Value & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrload As DataRow In sql.dbdt.Rows
                        'SMT_ASSY_LOAD_RECORD DATABASE
                        wipval = ctrassy("WIPBALANCE")
                        outputval = ctrassy("OUTPUT")
                        qtytorunval = ctrassy("QTYTORUN")

                        wipval = wipval - txtoutput.Text
                        outputval = outputval + txtoutput.Text
                        qtytorunval = qtytorunval - txtoutput.Text

                        If wipval < 0 Then
                            wipval = 0
                        End If
                        'Update Value
                        sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & wipval & "',OUTPUT='" & outputval & "',QTYTORUN='" & qtytorunval & "'" & _
                                         "WHERE ID='" & dgmain.Rows(index).Cells(1).Value & "';")
                        If sql.hasexception(True) Then Exit Sub

                        'LOADING PLAN DATABASE
                        wipval = ctrload("WIPBALANCE")
                        outputval = ctrload("OUTPUT")
                        qtytorunval = ctrload("QTYTORUN")

                        wipval = wipval - txtoutput.Text
                        outputval = outputval + txtoutput.Text
                        qtytorunval = qtytorunval - txtoutput.Text

                        If wipval < 0 Then
                            wipval = 0
                        End If


                        'update TTHRS RUN
                        formatsdeci = Format(Val(qtytorunval / ctrload("UPH")), "00.00")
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



                        ttlhrs = ttlhrs & ":" & remainhrs

                        'updatevalue
                        sql.executequery("UPDATE LOADING_PLAN_TEST SET WIPBALANCE='" & wipval & "',QTYTORUN='" & qtytorunval & "', OUTPUT='" & outputval & "',TTLHRS='" & ttlhrs & "',HRS='" & formatsdeci & "'" & _
                                         "WHERE ID_code='" & dgmain.Rows(index).Cells(0).Value & "';")
                        If sql.hasexception(True) Then Exit Sub


                    Next
                End If
            Next
        End If


    End Sub

    Public Sub InsertDataWip()
        Dim dates As Date
        Dim dateconv As String
        Dim datestr As String
        Dim dateday As String


        dates = Date.Now
        dateconv = Format(dates, "MM/dd/yyyy")
        datestr = Format(dates, "MM-dd-yyyy HH:mm:ss ")
        dateday = Format(dates, "dd")

        sql.executequery("SELECT * FROM MATRIX WHERE NO_CODE='" & dgmain.Rows(index).Cells(2).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrmatrix As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & dgmain.Rows(index).Cells(0).Value & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrload As DataRow In sql.dbdt.Rows
                        sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & dgmain.Rows(index).Cells(1).Value & "';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each ctrassy As DataRow In sql.dbdt.Rows
                                remainingbal = txtbalance.Text - txtoutput.Text
                                If remainingbal < 0 Then
                                    remainingbal = 0
                                End If
                                Dim val As Integer
                                Dim category As String
                                If Output_Monitoring_Form.val = "SMT" Or Output_Monitoring_Form.val = "AI" Then
                                    category = "AI_SMT"
                                End If
                                val = ctrload("HRS") * ctrmatrix("STD_MINUTE")
                                sql.executequery("INSERT INTO WIP_TEST (ID_LOADING_PLAN,ID_ASSY_LOAD_RECORD,ID_MODELS,ID_MATRIX,ORACLE_PCB_PART_NO,STENCIL_REFERENCE_NO,BRD_PER_PANEL,line,machine," & _
                                                 "YEARMODIFIED,MONTHMODIFIED,DAYS,DATETIMEMODIFIED,DAYSHIFT,TIMEMODIFIED,TIMECODE,MODEL,BRD_TYPE,TLA_DJ,DJ_NO,START_QTY,QTR,WIPBALANCE,SUBASSY,OUTPUT,PROCESS," & _
                                                 "ACTUAL_UPH,Plan_UPH,REMARKSUPH,NOC,REMARKS,AI_SMT,USERNAME,MPROCAT,actualmountedparts,ENDORSEDTO,planrundatefrom,planrundateto,PLANPMCREMARKS , planrundate,STD_MINUTE, " & _
                                                 "Count,category_type,combinedsubqty,PROGRAM_NAME,PROGRAM_CPH,PRINTER_TACK_TIME,DATEMODIFIED,DAYMODIFIED,TTLHRS) " & _
                                                 "VALUES ('" & dgmain.Rows(index).Cells(0).Value & "','" & dgmain.Rows(index).Cells(1).Value & "','0','" & dgmain.Rows(index).Cells(2).Value & "'," & _
                                                 "'" & ctrmatrix("ORACLE_PCB_PART_NO") & "','" & ctrmatrix("STENCIL_REFERENCE_NO") & "','" & txtbrdpanel.Text & "','" & cbmachineline.Text & "'," & _
                                                 "'" & ctrload("MACHINE") & "','" & Year(Date.Now) & "','" & MonthName(Month(Date.Now)) & "','" & cbday.Text & "','" & datestr & "','" & cbdayshift.Text & "'," & _
                                                 "'" & cbtimeprocess.Text & "','" & codetime & "','" & dgmain.Rows(index).Cells(5).Value & "','" & dgmain.Rows(index).Cells(6).Value & "'," & _
                                                 "'" & dgmain.Rows(index).Cells(7).Value & "','" & dgmain.Rows(index).Cells(8).Value & "','" & ctrassy("combinedsubqty") & "','" & dgmain.Rows(index).Cells(11).Value & "'," & _
                                                 "'" & remainingbal & "','" & ctrmatrix("ORACLE_ASSY") & "','" & txtoutput.Text & "','" & dgmain.Rows(index).Cells(18).Value & "','" & txtactualuph.Text & "'," & _
                                                 "'" & dgmain.Rows(index).Cells(12).Value & "','" & txtremarksuph.Text & "','" & ctrmatrix("NOC") & "','" & txtremarks.Text & "','" & ctrmatrix("AI_SMT") & "','" & login_form.username & "'," & _
                                                 "'" & ctrload("MPROCAT") & "','" & txtactualcomponents.Text & "','" & cbendorse.Text & "','" & ctrload("FROM") & "','" & ctrload("TO") & "'," & _
                                                 "'" & dgmain.Rows(index).Cells(17).Value & "','" & ctrload("RUNDATE") & "','" & val & "','1','AI_SMT','" & ctrassy("start_qty") & "'," & _
                                                 "'" & txtprogramname.Text & "','" & txtprogramcycle.Text & "','" & txtprinter.Text & "','" & dateconv & "','" & dateday & "','" & ctrload("TTLHRS") & "');")
                                If sql.hasexception(True) Then Exit Sub
                            Next

                        End If
                    Next
                End If
            Next
            MsgBox("Data Successfully Save!", MsgBoxStyle.Information, Title:="Save Data")

        End If
        codetime = ""
        remainingbal = 0
    End Sub

    Public Sub TimeCodeComp()
        If cbdayshift.SelectedIndex = 0 Then
            codetime = "A"
        ElseIf cbdayshift.SelectedIndex = 1 Then
            codetime = "B"
        ElseIf cbdayshift.SelectedIndex = 2 Then
            codetime = "C"
        ElseIf cbdayshift.SelectedIndex = 3 Then
            If cbtimeprocess.SelectedIndex < 8 Then
                codetime = "A"
            Else
                codetime = "B"
            End If
        ElseIf cbdayshift.SelectedIndex = 4 Then
            If cbtimeprocess.SelectedIndex < 4 Then
                codetime = "B"
            ElseIf cbtimeprocess.SelectedIndex < 10 Then
                codetime = "C"
            Else
                codetime = "A"
            End If
        End If
    End Sub


    Private Sub Clears()
        txtactualcomponents.Text = ""
        txtactualuph.Text = ""
        txtbalance.Text = ""
        txtbrdpanel.Text = ""
        txtoutput.Text = ""
        'txtprinter.Text = ""
        'txtprogramcycle.Text = ""
        'txtprogramname.Text = ""
        txtremarks.Text = ""
        txtremarksuph.Text = ""
        txtnoc.Text = ""

        cbday.SelectedIndex = -1
        cbdayshift.SelectedIndex = -1
        cbendorse.SelectedIndex = -1

        cbtimeprocess.SelectedIndex = -1
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        If cbmachineline.SelectedIndex <> -1 Then
            If MsgBox("Do You Really Want To Cancel? The Data Will Not be Save", vbYesNo + vbQuestion, Title:="Output Monitoring") = vbYes Then
                cbmachineline.Items.Clear()
                Clears()
                Me.Hide()
            End If
        Else
            cbmachineline.Items.Clear()
            Clears()
            Me.Hide()
        End If

    End Sub



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick
        index = e.RowIndex
        GetData01()
        'Clears()
    End Sub

    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick
        'index = e.RowIndex
        'GetData()
    End Sub

    Private Sub cbmachineline_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbmachineline.SelectedIndexChanged
        dgmain.Rows.Clear()
        Clears()
        LoadDataPlan()
    End Sub

    Private Sub cbdayshift_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbdayshift.SelectedIndexChanged
        cbtimeprocess.Items.Clear()
        If cbdayshift.SelectedIndex = 0 Then 'Ashift
            cbtimeprocess.Items.Add("06:00-07:00")
            cbtimeprocess.Items.Add("07:00-08:00")
            cbtimeprocess.Items.Add("08:00-09:00")
            cbtimeprocess.Items.Add("09:00-10:00")
            cbtimeprocess.Items.Add("10:00-11:00")
            cbtimeprocess.Items.Add("11:00-12:00")
            cbtimeprocess.Items.Add("12:00-13:00")
            cbtimeprocess.Items.Add("13:00-14:00")
        ElseIf cbdayshift.SelectedIndex = 1 Then 'Bshift
            cbtimeprocess.Items.Add("14:00-15:00")
            cbtimeprocess.Items.Add("15:00-16:00")
            cbtimeprocess.Items.Add("16:00-17:00")
            cbtimeprocess.Items.Add("17:00-18:00")
            cbtimeprocess.Items.Add("18:00-19:00")
            cbtimeprocess.Items.Add("19:00-20:00")
            cbtimeprocess.Items.Add("20:00-21:00")
            cbtimeprocess.Items.Add("21:00-22:00")
        ElseIf cbdayshift.SelectedIndex = 2 Then 'Cshift
            cbtimeprocess.Items.Add("22:00-23:00")
            cbtimeprocess.Items.Add("23:00-24:00")
            cbtimeprocess.Items.Add("24:00-01:00")
            cbtimeprocess.Items.Add("01:00-02:00")
            cbtimeprocess.Items.Add("02:00-03:00")
            cbtimeprocess.Items.Add("03:00-04:00")
            cbtimeprocess.Items.Add("04:00-05:00")
            cbtimeprocess.Items.Add("05:00-06:00")
        ElseIf cbdayshift.SelectedIndex = 3 Then 'Dshift
            cbtimeprocess.Items.Add("06:00-07:00")
            cbtimeprocess.Items.Add("07:00-08:00")
            cbtimeprocess.Items.Add("08:00-09:00")
            cbtimeprocess.Items.Add("09:00-10:00")
            cbtimeprocess.Items.Add("10:00-11:00")
            cbtimeprocess.Items.Add("11:00-12:00")
            cbtimeprocess.Items.Add("12:00-13:00")
            cbtimeprocess.Items.Add("13:00-14:00")
            cbtimeprocess.Items.Add("14:00-15:00")
            cbtimeprocess.Items.Add("15:00-16:00")
            cbtimeprocess.Items.Add("16:00-17:00")
            cbtimeprocess.Items.Add("17:00-18:00")
        ElseIf cbdayshift.SelectedIndex = 4 Then 'Eshift
            cbtimeprocess.Items.Add("18:00-19:00")
            cbtimeprocess.Items.Add("19:00-20:00")
            cbtimeprocess.Items.Add("20:00-21:00")
            cbtimeprocess.Items.Add("21:00-22:00")
            cbtimeprocess.Items.Add("22:00-23:00")
            cbtimeprocess.Items.Add("23:00-24:00")
            cbtimeprocess.Items.Add("24:00-01:00")
            cbtimeprocess.Items.Add("01:00-02:00")
            cbtimeprocess.Items.Add("02:00-03:00")
            cbtimeprocess.Items.Add("03:00-04:00")
            cbtimeprocess.Items.Add("04:00-05:00")
            cbtimeprocess.Items.Add("05:00-06:00")
        End If

        cbday.Items.Clear()
        Dim datefirst As Date
        Dim datesecond As Date
        Dim dateval1 As String
        Dim dateval2 As String

        datefirst = Date.Now.ToShortDateString
        datesecond = DateAdd(DateInterval.Day, 1, datefirst)
        dateval2 = Format(datesecond, "MM/dd/yyyy")
        dateval1 = Format(datefirst, "MM/dd/yyyy")
        cbday.Items.Add(dateval1)
        cbday.Items.Add(dateval2)
    End Sub

    Private Sub txtoutput_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtoutput.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub txtactualcomponents_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtactualcomponents.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub txtactualuph_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtactualuph.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub txtbrdpanel_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtbrdpanel.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        '\\ DO NOT REMOVE REF if has issue on new code
        'If cbday.SelectedIndex <> -1 And cbdayshift.SelectedIndex <> -1 And cbendorse.SelectedIndex <> -1 And cbmachineline.SelectedIndex <> -1 And cbtimeprocess.SelectedIndex <> -1 _
        '    And txtactualcomponents.Text <> "" And txtactualuph.Text <> "" And txtbalance.Text <> "" And txtbrdpanel.Text <> "" And txtoutput.Text <> "" And txtprinter.Text <> "" _
        '    And txtprogramcycle.Text <> "" And txtprogramname.Text <> "" Then
        '    If MsgBox("Do You Really Want To Save Changes?", vbYesNo + vbQuestion, Title:="Output Monitoring") = vbYes Then

        '            InsertDataWip()
        '            TimeCodeComp()
        '            'UpdateRemainingBal()
        '            Clears()
        '            dgmain.Rows.Clear()
        '            LoadDataPlan()
        '    End If
        'Else
        '    MsgBox("All Field Are Required Except Remarks!", MsgBoxStyle.Exclamation, Title:="Save")
        'End If

        Getvalue()

        If cbday.SelectedIndex <> -1 And cbdayshift.SelectedIndex <> -1 And cbendorse.SelectedIndex <> -1 And cbmachineline.SelectedIndex <> -1 And cbtimeprocess.SelectedIndex <> -1 _
            And txtactualcomponents.Text <> "" And txtactualuph.Text <> "" And txtbalance.Text <> "" And txtbrdpanel.Text <> "" And txtoutput.Text <> "" And txtprinter.Text <> "" _
            And txtprogramcycle.Text <> "" And txtprogramname.Text <> "" Then
            If MsgBox("Do You Really Want To Save Changes?", vbYesNo + vbQuestion, Title:="Output Monitoring") = vbYes Then

                If seqnum = 1 Then
                    InsertDataWip()
                    TimeCodeComp()
                    'UpdateRemainingBal()
                    'Clears()
                    GetData01()
                    dgmain.Rows.Clear()
                    LoadDataPlan()
                ElseIf firstseqnum > txtoutput.Text Then
                    MsgBox("The OUTPUT is lesser than the first Process! " & vbNewLine & "First process output : " & firstseqnum, vbCritical)
                ElseIf firstseqnum < txtoutput.Text Then
                    MsgBox("The OUTPUT is Greater than the first Process! " & vbNewLine & "First process output : " & firstseqnum, vbCritical)
                Else
                    InsertDataWip()
                    TimeCodeComp()
                    'UpdateRemainingBal()
                    'Clears()
                    GetData01()
                    dgmain.Rows.Clear()
                    LoadDataPlan()
                End If
            End If
            Else
                MsgBox("All Field Are Required Except Remarks!", MsgBoxStyle.Exclamation, Title:="Save")
            End If
        firstseqnum = 0
    End Sub


    Private Sub txtoutput_TextChanged(sender As Object, e As EventArgs) Handles txtoutput.TextChanged
        Try
            If txtoutput.Text <> "" Then
                Dim val1 As Long
                Dim val2 As Long
                Dim totalval As Long

                sql.executequery("SELECT * FROM MATRIX WHERE NO_CODE='" & dgmain.Rows(index).Cells(2).Value & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrmatrix As DataRow In sql.dbdt.Rows
                        val2 = ctrmatrix("NOC")
                    Next
                End If
                val1 = txtoutput.Text
                totalval = val1 * val2
                txtactualcomponents.Text = ""
                txtactualcomponents.Text = totalval
            Else
                txtactualcomponents.Text = 0
            End If
        Catch ex As Exception

        End Try

    End Sub
    
    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        If MsgBox("Do you want to clear the data?", vbYesNo + vbQuestion) = vbYes Then
            Clears()
        End If

    End Sub

    Private Sub txtprogramcycle_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtprogramcycle.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub
End Class