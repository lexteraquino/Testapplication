Public Class add_listing_form
    Public sql As New dataclass
    Public index As Integer
    Private Sub AddData_Test()
        Dim cntresult As String
        Dim djval As String
        Dim combi() As String
        Dim rowsc As Integer
        Dim cntmodel As Integer = 0
        Dim cntval As Integer = 0
        Dim strval As String
        Dim qtycombi As String
        Dim convstr As String
        Dim djcombi As String
        Dim cnt As Integer
        Dim subassycombi As String
        Dim qtyval As String
        Dim remarkscombi As String
        Dim idimportcombi As String

        ReDim combi(1)
        For x As Integer = 0 To dgmain.Rows.Count - 1
            'first find model if has FAM BRD process
            If dgmain.Rows(x).Cells(2).Value <> "" Then
                sql.executequery("SELECT TOP 1* FROM MATRIX WHERE MODEL = '" & dgmain.Rows(x).Cells(2).Value & "' AND ORACLE_ASSY LIKE '%/%' AND ORACLE_ASSY LIKE '%" & dgmain.Rows(x).Cells(7).Value & "%' ;")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctr As DataRow In sql.dbdt.Rows
                        cntresult = CStr(ctr("ORACLE_ASSY").ToString.Contains(dgmain.Rows(x).Cells(7).Value))
                        If cntresult = True Then
                            'txtarray.Text = dgmain.Rows(x).Cells(7).Value
                            If dgmain.Rows(x).Cells(15).Value = "" Then
                                dgmain.Rows(x).Cells(15).Value = "MAIN"
                            End If

                            djval = dgmain.Rows(x).Cells(3).Value
                            qtyval = dgmain.Rows(x).Cells(4).Value
                            For i As Integer = 1 To Len(Trim(ctr("ORACLE_ASSY")))
                                If Mid(Trim(ctr("ORACLE_ASSY")), i, 1) = "/" Then
                                    cntmodel += 1
                                End If
                            Next
                            cntmodel += 1
                            If dgmain.Rows(x).Cells(2).Value <> "" Then
                                For q As Integer = 0 To dgmain.Rows.Count - 1
                                    cntresult = CStr(ctr("ORACLE_ASSY").ToString.Contains(dgmain.Rows(q).Cells(7).Value))
                                    If cntresult = True And djval = dgmain.Rows(q).Cells(3).Value And qtyval = dgmain.Rows(q).Cells(4).Value Then
                                        If dgmain.Rows(q).Cells(15).Value = "MAIN" Then
                                            cntval += 1
                                            'dgmain.Rows(q).Cells(7).Value = ctr("ORACLE_ASSY")
                                            dgmain.Rows(q).Cells(16).Value = ctr("ORACLE_ASSY")
                                            subassycombi = dgmain.Rows(q).Cells(7).Value
                                            djcombi = dgmain.Rows(q).Cells(5).Value
                                            qtycombi = dgmain.Rows(q).Cells(6).Value
                                            remarkscombi = dgmain.Rows(q).Cells(10).Value
                                            idimportcombi= dgmain.Rows(q).Cells(18).Value
                                            'combi(cntval) = dgmain.Rows(q).Cells(7).Value
                                            'MsgBox(combi(cntval))
                                        Else
                                            cntval += 1
                                            dgmain.Rows(q).Cells(15).Value = "DELETE"
                                            dgmain.Rows(q).Cells(16).Value = ctr("ORACLE_ASSY")
                                            'dgmain.Rows(q).Cells(7).Value = ctr("ORACLE_ASSY")
                                            subassycombi = subassycombi & "/" & dgmain.Rows(q).Cells(7).Value
                                            djcombi = djcombi & "/" & dgmain.Rows(q).Cells(5).Value
                                            qtycombi = qtycombi & "/" & dgmain.Rows(q).Cells(6).Value
                                            remarkscombi = remarkscombi & "/" & dgmain.Rows(q).Cells(10).Value
                                            idimportcombi = idimportcombi & "/" & dgmain.Rows(q).Cells(18).Value
                                            'combi(cntval) = dgmain.Rows(q).Cells(7).Value
                                            ''combi = dgmain.Rows(q).Cells(7).Value
                                            ''combi(cntval) = dgmain.Rows(q).Cells(7).Value
                                        End If

                                    End If

                                Next
                                dgmain.Rows(x).Cells(5).Value = djcombi
                                dgmain.Rows(x).Cells(6).Value = qtycombi
                                dgmain.Rows(x).Cells(7).Value = subassycombi
                                dgmain.Rows(x).Cells(10).Value = remarkscombi
                                dgmain.Rows(x).Cells(18).Value = idimportcombi
                                djcombi = ""
                                qtycombi = ""
                                subassycombi = ""
                                remarkscombi = ""
                                idimportcombi = ""
                            End If
                        End If
                        cntval = 0
                        cntmodel = 0
                        convstr = ""

                    Next
                End If

            End If
        Next

        smt_assy_load()

        For x As Integer = 0 To dgmain.Rows.Count - 1
            If dgmain.Rows(x).Cells(17).Value = "For released" Then
                'sql.executequery("UPDATE LISTING_REPORT_TEST SET dj_no='" & dgmain.Rows(x).Cells(5).Value & "', start_qty = '" & dgmain.Rows(x).Cells(6).Value & "', assy_no='" & dgmain.Rows(x).Cells(7).Value & "',sessionID='for plan'" & _
                '                    "WHERE ID='" & dgmain.Rows(x).Cells(0).Value & "';")
                sql.executequery("UPDATE LISTING_REPORT_TEST SET dj_no='" & dgmain.Rows(x).Cells(5).Value & "', start_qty = '" & dgmain.Rows(x).Cells(6).Value & "', verifyloaddj='Yes', sessionID='for plan'" & _
                                    "WHERE ID='" & dgmain.Rows(x).Cells(0).Value & "';")
                If sql.hasexception(True) Then Exit Sub
            End If
        Next
        dgmain.Rows.Clear()
        LoadData()
        FamBrd()
        MsgBox("Successfully Added!", vbInformation, Title:="Data Added")

        'update and delete
        'For x As Integer = 0 To dgmain.Rows.Count - 1
        '    If dgmain.Rows(x).Cells(15).Value = "DELETE" Then
        '        'sql.executequery("DELETE FROM LISTING_REPORT_TEST WHERE ID='" & dgmain.Rows(x).Cells(0).Value & "';")
        '        'If sql.hasexception(True) Then Exit Sub
        '    Else
        '        sql.executequery("UPDATE LISTING_REPORT_TEST SET dj_no='" & dgmain.Rows(x).Cells(5).Value & "', start_qty = '" & dgmain.Rows(x).Cells(6).Value & "', assy_no='" & dgmain.Rows(x).Cells(7).Value & "'" & _
        '                         "WHERE ID='" & dgmain.Rows(x).Cells(0).Value & "';")
        '        If sql.hasexception(True) Then Exit Sub
        '    End If
        'Next
        'dgmain.Rows.Clear()
        'LoadData()
    End Sub
    Private Sub smt_assy_load()
        Dim datemod As String
        Dim yearmod As String
        Dim monthmod As String
        Dim cntresult As String
        Dim greaterval As Integer
        Dim loopval() As String
        Dim convint As Integer
        Dim reldate As String
        For x As Integer = 0 To dgmain.Rows.Count - 1
            If dgmain.Rows(x).Cells(15).Value <> "DELETE" And dgmain.Rows(x).Cells(17).Value = "For released" Then
                If dgmain.Rows(x).Cells(15).Value = "MAIN" Then
                    sql.executequery("SELECT * FROM MATRIX WHERE MODEL='" & dgmain.Rows(x).Cells(2).Value & "' AND ORACLE_ASSY='" & dgmain.Rows(x).Cells(16).Value & "';")
                Else
                    sql.executequery("SELECT * FROM MATRIX WHERE MODEL='" & dgmain.Rows(x).Cells(2).Value & "' AND ORACLE_ASSY='" & dgmain.Rows(x).Cells(7).Value & "';")
                End If
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctr As DataRow In sql.dbdt.Rows
                        sql.executequery(" SELECT * FROM MODELS WHERE MODEL='" & dgmain.Rows(x).Cells(2).Value & "';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each q As DataRow In sql.dbdt.Rows
                                'datemod = dgmain.Rows(x).Cells(11).Value
                                'yearmod = Year(dgmain.Rows(x).Cells(11).Value)
                                'monthmod = MonthName(Month(dgmain.Rows(x).Cells(11).Value))
                                datemod = Date.Now
                                yearmod = Year(Date.Now)
                                monthmod = MonthName(Month(Date.Now))
                                'reldate = dgmain.Rows(x).Cells(11).Value
                                'reldate = Format(Date.Now, "MM/dd/yyyy")
                                reldate = Date.Now.ToShortDateString
                                loopval = dgmain.Rows(x).Cells(6).Value.split("/")
                                For i As Integer = 0 To loopval.Length - 1
                                    'greaterval = loopval(i)
                                    convint = loopval(i)
                                    If greaterval = 0 Then
                                        greaterval = convint
                                    Else
                                        If convint > greaterval Then
                                            greaterval = convint
                                        End If
                                    End If
                                    'MsgBox("Loop:" & loopval(i) & " Value: " & greaterval)
                                Next
                                If greaterval = 0 Then
                                    greaterval = dgmain.Rows(x).Cells(6).Value
                                End If

                                'MsgBox(" Value: " & greaterval)

                                cntresult = CStr(ctr("BRD_TYPE").ToString.Contains("AIA"))
                                If cntresult = True Then
                                    For y As Integer = 1 To 2
                                        sql.executequery("INSERT INTO SMT_ASSY_LOAD_RECORD_TEST(ID_Models,ID_MATRIX,id_list_num,id_list,Model,BRD_TYPE,TLA_DJ,TLA_QTY,dj_no,start_qty,SubAssy,Description,STATUS,PROCESS,yearmodified,monthmodified,datemodified,smtstatus1,AI_SMT,WIPBALANCE,OUTPUT,QTYTORUN,BALQTYTORUN,TTL_OUTPUT_PRODUCTION,TTL_OUTPUT_FG,TTL_OUTPUT_ML,BALANCE,ACTUAL_OUTPUT,EXCESS_OUTPUT,flag,alert,MaterialStatus,MSLStatus,PANEL_BRD,username,mcupdate,pcbupdate,productionupdate,tlacombined,combinedsubqty,combined,datereleased,ID_IMPORTED)" & _
                                               "VALUES('" & q("ID") & "','" & ctr("NO_CODE") & "','" & dgmain.Rows(x).Cells(0).Value & "','" & dgmain.Rows(x).Cells(0).Value & "','" & dgmain.Rows(x).Cells(2).Value & "','" & ctr("BRD_TYPE") & "','" & dgmain.Rows(x).Cells(3).Value & "','" & dgmain.Rows(x).Cells(4).Value & "'," & _
                                               "'" & dgmain.Rows(x).Cells(5).Value & "','" & greaterval & "','" & dgmain.Rows(x).Cells(7).Value & "','" & dgmain.Rows(x).Cells(8).Value & "','Released','" & ctr("PROCESS") & "','" & yearmod & "','" & monthmod & "','" & datemod & "'," & _
                                               "'Open','" & ctr("AI_SMT") & "','" & greaterval & "','0','0','" & greaterval & "','0','0','0','" & greaterval & "','0','0','1','0','" & dgmain.Rows(x).Cells(10).Value & "','MSL FOUND','" & ctr("PANEL_BRD") & "','" & login_form.username & "','For kit','For kit','For Update','" & dgmain.Rows(x).Cells(2).Value & "/" & dgmain.Rows(x).Cells(3).Value & "','" & dgmain.Rows(x).Cells(6).Value & "','" & ctr("BRD_TYPE") & "/" & dgmain.Rows(x).Cells(5).Value & "','" & reldate & "','" & dgmain.Rows(x).Cells(18).Value & "');")
                                        If sql.hasexception(True) Then Exit Sub
                                    Next
                                Else
                                    sql.executequery("INSERT INTO SMT_ASSY_LOAD_RECORD_TEST(ID_Models,ID_MATRIX,id_list_num,id_list,Model,BRD_TYPE,TLA_DJ,TLA_QTY,dj_no,start_qty,SubAssy,Description,STATUS,PROCESS,yearmodified,monthmodified,datemodified,smtstatus1,AI_SMT,WIPBALANCE,OUTPUT,QTYTORUN,BALQTYTORUN,TTL_OUTPUT_PRODUCTION,TTL_OUTPUT_FG,TTL_OUTPUT_ML,BALANCE,ACTUAL_OUTPUT,EXCESS_OUTPUT,flag,alert,MaterialStatus,MSLStatus,PANEL_BRD,username,mcupdate,pcbupdate,productionupdate,tlacombined,combinedsubqty,combined,datereleased,ID_IMPORTED)" & _
                                                "VALUES('" & q("ID") & "','" & ctr("NO_CODE") & "','" & dgmain.Rows(x).Cells(0).Value & "','" & dgmain.Rows(x).Cells(0).Value & "','" & dgmain.Rows(x).Cells(2).Value & "','" & ctr("BRD_TYPE") & "','" & dgmain.Rows(x).Cells(3).Value & "','" & dgmain.Rows(x).Cells(4).Value & "'," & _
                                                "'" & dgmain.Rows(x).Cells(5).Value & "','" & greaterval & "','" & dgmain.Rows(x).Cells(7).Value & "','" & dgmain.Rows(x).Cells(8).Value & "','Released','" & ctr("PROCESS") & "','" & yearmod & "','" & monthmod & "','" & datemod & "'," & _
                                                "'Open','" & ctr("AI_SMT") & "','" & greaterval & "','0','0','" & greaterval & "','0','0','0','" & greaterval & "','0','0','1','0','" & dgmain.Rows(x).Cells(10).Value & "','MSL FOUND','" & ctr("PANEL_BRD") & "','" & login_form.username & "','For kit','For kit','For Update','" & dgmain.Rows(x).Cells(2).Value & "/" & dgmain.Rows(x).Cells(3).Value & "','" & dgmain.Rows(x).Cells(6).Value & "','" & ctr("BRD_TYPE") & "/" & dgmain.Rows(x).Cells(5).Value & "','" & reldate & "','" & dgmain.Rows(x).Cells(18).Value & "');")
                                    If sql.hasexception(True) Then Exit Sub
                                End If
                                
                                'MsgBox("save")
                            Next
                        End If
                    Next
                End If
            End If
            greaterval = 0
        Next
    End Sub

    Private Sub AddData()
        Dim cntresult As String
        Dim djval As String
        Dim combi() As String
        Dim rowsc As Integer
        Dim cntmodel As Integer = 0
        Dim cntval As Integer = 0
        Dim strval As String
        Dim qtycombi As String
        Dim convstr As String
        Dim djcombi As String
        Dim cnt As Integer
        

        ReDim combi(1)
        For x As Integer = 0 To dgmain.Rows.Count - 1
            'first find model if has FAM BRD process
            If dgmain.Rows(x).Cells(2).Value <> "" Then
                sql.executequery("SELECT TOP 1* FROM MATRIX WHERE MODEL = '" & dgmain.Rows(x).Cells(2).Value & "' AND ORACLE_ASSY LIKE '%/%' AND ORACLE_ASSY LIKE '%" & dgmain.Rows(x).Cells(7).Value & "%' ;")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctr As DataRow In sql.dbdt.Rows
                        cntresult = CStr(ctr("ORACLE_ASSY").ToString.Contains(dgmain.Rows(x).Cells(7).Value))
                        If cntresult = True Then
                            'txtarray.Text = dgmain.Rows(x).Cells(7).Value
                            If dgmain.Rows(x).Cells(15).Value = "" Then
                                dgmain.Rows(x).Cells(15).Value = "MAIN"
                            End If

                            djval = dgmain.Rows(x).Cells(3).Value
                            For i As Integer = 1 To Len(Trim(ctr("ORACLE_ASSY")))
                                If Mid(Trim(ctr("ORACLE_ASSY")), i, 1) = "/" Then
                                    cntmodel += 1
                                End If
                            Next
                            cntmodel += 1
                            If dgmain.Rows(x).Cells(2).Value <> "" Then
                                For q As Integer = 0 To dgmain.Rows.Count - 1
                                    cntresult = CStr(ctr("ORACLE_ASSY").ToString.Contains(dgmain.Rows(q).Cells(7).Value))
                                    If cntresult = True And djval = dgmain.Rows(q).Cells(3).Value Then
                                        If dgmain.Rows(q).Cells(15).Value = "MAIN" Then
                                            cntval += 1

                                            dgmain.Rows(q).Cells(7).Value = ctr("ORACLE_ASSY")
                                            djcombi = dgmain.Rows(q).Cells(5).Value
                                            qtycombi = dgmain.Rows(q).Cells(6).Value
                                            'combi(cntval) = dgmain.Rows(q).Cells(7).Value
                                            'MsgBox(combi(cntval))
                                        Else
                                            cntval += 1
                                            dgmain.Rows(q).Cells(15).Value = "DELETE"
                                            dgmain.Rows(q).Cells(7).Value = ctr("ORACLE_ASSY")
                                            djcombi = djcombi & "/" & dgmain.Rows(q).Cells(5).Value
                                            qtycombi = qtycombi & "/" & dgmain.Rows(q).Cells(6).Value
                                            'combi(cntval) = dgmain.Rows(q).Cells(7).Value
                                            ''combi = dgmain.Rows(q).Cells(7).Value
                                            ''combi(cntval) = dgmain.Rows(q).Cells(7).Value
                                        End If

                                    End If
                                    
                                Next
                                dgmain.Rows(x).Cells(5).Value = djcombi
                                dgmain.Rows(x).Cells(6).Value = qtycombi
                                djcombi = ""
                                qtycombi = ""
                            End If

                            'For w As Integer = 1 To combi.Length - 1
                            '    'If w = cntmodel Then
                            '    strval = strval & "/" & combi(w)
                            '    'Else
                            '    'strval = strval & "/" & combi(w) & "/"
                            '    'End If
                            'Next

                            'dgmain.Rows(x).Cells(7).Value = strval
                        End If
                        cntval = 0
                        cntmodel = 0
                        convstr = ""

                    Next
                End If

            End If
        Next

        'update and delete
        For x As Integer = 0 To dgmain.Rows.Count - 1


            If dgmain.Rows(x).Cells(15).Value = "DELETE" Then
                'sql.executequery("DELETE FROM LISTING_REPORT_TEST WHERE ID='" & dgmain.Rows(x).Cells(0).Value & "';")
                'If sql.hasexception(True) Then Exit Sub
            Else
                sql.executequery("UPDATE LISTING_REPORT_TEST SET dj_no='" & dgmain.Rows(x).Cells(5).Value & "', start_qty = '" & dgmain.Rows(x).Cells(6).Value & "', assy_no='" & dgmain.Rows(x).Cells(7).Value & "'" & _
                                 "WHERE ID='" & dgmain.Rows(x).Cells(0).Value & "';")
                If sql.hasexception(True) Then Exit Sub
            End If
        Next
        dgmain.Rows.Clear()
        LoadData()

        'for save to SMT_ASSY_LOAD_RECORD
        'For x As Integer = 0 To dgmain.Rows.Count - 1
        '    sql.executequery("SELECT * FROM MATRIX WHERE MODEL='" & dgmain.Rows(x).Cells(2).Value & "' AND ORACLE_ASSY='" & dgmain.Rows(x).Cells(7).Value & "';")
        '    If sql.hasexception(True) Then Exit Sub
        '    If sql.recordcount > 0 Then
        '        For Each ctr As DataRow In sql.dbdt.Rows
        '            sql.executequery(" SELECT * FROM MODELS WHERE MODEL='" & dgmain.Rows(x).Cells(2).Value & "';")
        '            If sql.hasexception(True) Then Exit Sub
        '            If sql.recordcount > 0 Then
        '                For Each q As DataRow In sql.dbdt.Rows
        '                    datemod = dgmain.Rows(x).Cells(11).Value
        '                    yearmod = Year(dgmain.Rows(x).Cells(11).Value)
        '                    monthmod = MonthName(Month(dgmain.Rows(x).Cells(11).Value))
        '                    sql.executequery("INSERT INTO SMT_ASSY_LOAD_RECORD_TEST(ID_Models,ID_MATRIX,id_list_num,id_list,Model,BRD_TYPE,TLA_DJ,TLA_QTY,dj_no,start_qty,SubAssy,Description,STATUS,PROCESS,yearmodified,monthmodified,datemodified,smtstatus1,AI_SMT,WIPBALANCE,OUTPUT,QTYTORUN,BALQTYTORUN,TTL_OUTPUT_PRODUCTION,TTL_OUTPUT_FG,TTL_OUTPUT_ML,BALANCE,ACTUAL_OUTPUT,EXCESS_OUTPUT,flag,alert,remarks,MSLStatus,PANEL_BRD,username,mcupdate,pcbupdate,productionupdate,tlacombined,combinedsubqty,combined,datereleased)" & _
        '                                    "VALUES('" & q("ID") & "','" & ctr("NO_CODE") & "','" & dgmain.Rows(x).Cells(0).Value & "','" & dgmain.Rows(x).Cells(0).Value & "','" & dgmain.Rows(x).Cells(2).Value & "','" & ctr("BRD_TYPE") & "','" & dgmain.Rows(x).Cells(3).Value & "','" & dgmain.Rows(x).Cells(4).Value & "'," & _
        '                                    "'" & dgmain.Rows(x).Cells(5).Value & "','" & dgmain.Rows(x).Cells(6).Value & "','" & dgmain.Rows(x).Cells(7).Value & "','" & dgmain.Rows(x).Cells(8).Value & "','Released','" & ctr("PROCESS") & "','" & yearmod & "','" & monthmod & "','" & datemod & "'," & _
        '                                    "'Open','" & ctr("AI_SMT") & "','0','0','0','" & dgmain.Rows(x).Cells(6).Value & "','0','0','0','0','0','0','1','0','Complete','MSL FOUND','" & ctr("PANEL_BRD") & "','','For kit','For kit','For Update','" & dgmain.Rows(x).Cells(2).Value & "/" & dgmain.Rows(x).Cells(3).Value & "','" & dgmain.Rows(x).Cells(6).Value & "','" & ctr("DESCRIPTION") & "/" & dgmain.Rows(x).Cells(5).Value & "','" & datemod & "');")
        '                    If sql.hasexception(True) Then Exit Sub
        '                    MsgBox("save")
        '                Next
        '            End If
        '        Next
        '    End If
        'Next

    End Sub
    Private Sub FamBrd()
        Dim cntresult As String
        Dim cntmodel As Integer
        Dim djval As String = 0
        Dim cntval As String = 0
        Dim qtyval As String
        Dim valcntmodel As Integer
        Dim valcntval As Integer
        Dim cntmain As String

        For x As Integer = 0 To dgmain.Rows.Count - 1
            'first find model if has FAM BRD process
            If dgmain.Rows(x).Cells(2).Value <> "" Then
                sql.executequery("SELECT * FROM MATRIX WHERE MODEL = '" & dgmain.Rows(x).Cells(2).Value & "' AND ORACLE_ASSY LIKE '%/%' AND ORACLE_ASSY LIKE '%" & dgmain.Rows(x).Cells(7).Value & "%' ;")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctr As DataRow In sql.dbdt.Rows
                        cntresult = CStr(ctr("ORACLE_ASSY").ToString.Contains(dgmain.Rows(x).Cells(7).Value))
                        If cntresult = True Then
                            'count how many models
                            djval = dgmain.Rows(x).Cells(3).Value
                            qtyval = dgmain.Rows(x).Cells(4).Value
                            For i As Integer = 1 To Len(Trim(ctr("ORACLE_ASSY")))
                                If Mid(Trim(ctr("ORACLE_ASSY")), i, 1) = "/" Then
                                    cntmodel += 1
                                    valcntmodel += 1
                                End If
                            Next
                            cntmodel += 1
                            valcntmodel += 1
                            ''additional code no duplication
                            'cntval += 1
                            'valcntval += 1
                            'end of add code
                            'count all model in FamBrd
                            If dgmain.Rows(x).Cells(2).Value <> "" Then
                                For q As Integer = 0 To dgmain.Rows.Count - 1
                                    cntresult = CStr(ctr("ORACLE_ASSY").ToString.Contains(dgmain.Rows(q).Cells(7).Value))
                                    If cntresult = True And djval = dgmain.Rows(q).Cells(3).Value And qtyval = dgmain.Rows(q).Cells(4).Value Then
                                        'additional code no duplication
                                        'If dgmain.Rows(x).Cells(7).Value <> dgmain.Rows(q).Cells(7).Value Then
                                        cntval += 1
                                        valcntval += 1
                                        'End If
                                        'end of add code
                                    End If
                                Next
                            End If
                            'valcntmodel = cntmodel
                            'valcntval = cntval
                            If dgmain.Rows(x).Cells(17).Value = "" Then
                                If cntval = cntmodel Then
                                    dgmain.Rows(x).Cells(17).Value = "For released"
                                    cntmain = 1
                                Else
                                    dgmain.Rows(x).Cells(17).Value = "Not released"
                                End If
                            End If
                            cntval = 0
                            cntmodel = 0
                        End If

                    Next
                Else
                    cntmain = 1
                    dgmain.Rows(x).Cells(17).Value = "For released"
                End If

            End If
            If valcntval = valcntmodel Then
                btnadd.Enabled = True
            ElseIf cntmain = 1 Then
                btnadd.Enabled = True
            Else
                btnadd.Enabled = False
            End If
            'MsgBox("cntval : " & cntval & " cntmodel : " & cntmodel)
            'cntval = 0
            'cntmodel = 0
        Next
        If valcntval = 0 Then
            btnadd.Enabled = True
        End If
        'If valcntval = 0 And valcntmodel = 0 Then
        '    btnadd.Enabled = True
        'End If
        cntval = 0
        cntmodel = 0
        cntmain = 0
    End Sub

    Private Sub LoadData()
        ' sql.executequery("SELECT * FROM LISTING_REPORT_TEST WHERE sessionID ='released' AND username='" & dj_monitoring_report.ssusername.Text & "';")
        sql.executequery("SELECT * FROM LISTING_REPORT_TEST WHERE sessionID ='released' ORDER BY ID;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                dgmain.Rows.Add(ctr("ID"), ctr("prod"), ctr("model"), ctr("tla_dj"), ctr("tla_qty").ToString, ctr("dj_no"), ctr("start_qty"), ctr("assy_no"), ctr("Description"), ctr("status"), ctr("remarks"), _
                                ctr("dateandtimereleased"), ctr("MSLStatus"), ctr("datemodified"), "", "", "", "", ctr("ID_IMPORTED"))
            Next
        End If
        'FamBrd()

        'Dim valctr As Integer = 0
        'Dim cntfound As Integer
        'Dim cntresult As String
        'Dim djval As String
        'Dim cntdjval As Integer
        'For x As Integer = 0 To dgmain.Rows.Count - 1
        '    'first find model if has FAM BRD process
        '    If dgmain.Rows(x).Cells(2).Value <> "" Then
        '        MsgBox(dgmain.Rows(x).Cells(2).Value)
        '        djval = dgmain.Rows(x).Cells(3).Value
        '        sql.executequery("SELECT * FROM MATRIX WHERE MODEL = '" & dgmain.Rows(x).Cells(2).Value & "';")
        '        If sql.hasexception(True) Then Exit Sub
        '        If sql.recordcount > 0 Then
        '            For Each ctr As DataRow In sql.dbdt.Rows
        '                'identify if more than 1 assy
        '                If Len(Trim(ctr("ORACLE_ASSY").ToString)) > 20 Then
        '                    valctr += 1
        '                    'loop to identify how many assy
        '                    For i As Integer = 1 To Len(Trim(ctr("ORACLE_ASSY")))
        '                        If Mid(Trim(ctr("ORACLE_ASSY")), i, 1) = "/" Then
        '                            valctr += 1
        '                        End If
        '                    Next
        '                    For w As Integer = 0 To dgmain.Rows.Count - 1
        '                        If dgmain.Rows(w).Cells(7).Value <> "" Then
        '                            cntresult = CStr(ctr("ORACLE_ASSY").ToString.Contains(dgmain.Rows(w).Cells(7).Value))
        '                            If cntresult = True And djval = dgmain.Rows(w).Cells(3).Value Then
        '                                cntfound += 1
        '                                MsgBox("cntfound : " & cntfound)
        '                                MsgBox("valctr : " & valctr)
        '                            End If
        '                            MsgBox("ASSY" & ctr("ORACLE_ASSY").ToString & "  cntfound=" & dgmain.Rows(w).Cells(7).Value)
        '                        End If
        '                    Next
        '                End If
        '            Next
        '        End If
        '    End If
        'Next

        'If valctr = cntfound Then
        '    btnadd.Enabled = True
        'ElseIf cntfound = 0 Then
        '    btnadd.Enabled = True
        'Else
        '    btnadd.Enabled = False
        'End If

        'MsgBox("valctr=" & valctr & "  cntfound=" & cntfound)
        'valctr = 0
        'cntfound = 0
        'MsgBox(dgmain.Rows(1).Cells(2).Value.ToString)
    End Sub

    Private Sub RemoveDup()
        Dim combix As String
        Dim combi As String
        For firstval As Integer = 0 To dgmain.Rows.Count - 1
            If dgmain.Rows(firstval).Cells(7).Value <> "" Then
                combix = dgmain.Rows(firstval).Cells(7).Value & "_" & dgmain.Rows(firstval).Cells(3).Value
                For i As Integer = firstval + 1 To dgmain.Rows.Count - 1
                    If dgmain.Rows(i).Cells(7).Value <> "" Then
                        combi = dgmain.Rows(i).Cells(7).Value & "_" & dgmain.Rows(i).Cells(3).Value
                        If combix = combi Then
                            sql.executequery("DELETE FROM LISTING_REPORT_TEST WHERE ID='" & dgmain.Rows(i).Cells(0).Value & "';")
                            If sql.hasexception(True) Then Exit Sub
                        End If
                    End If
                Next
            End If
        Next
        combi = ""
        combix = ""
    End Sub

    Private Sub add_listing_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        RemoveDup()
        dgmain.Rows.Clear()
        LoadData()
        FamBrd()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.Hide()
        If dgmain.Rows.Count > 0 Then
            dgmain.Rows.Clear()
        End If
        dj_monitoring_report.Show()
    End Sub

    Private Sub unrel_data()
        dgmain.Rows(index).Cells(10).Value = "Unreleased"
        'for updating data
        sql.executequery("SELECT TOP 1* FROM LISTING_REPORT_TEST WHERE ID='" & dgmain.Rows(index).Cells(0).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            sql.executequery("UPDATE LISTING_REPORT_TEST SET datemodified='" & Date.Now.ToShortDateString & "',date='" & Date.Now & "',Yearmodified='" & Year(Date.Now) & "',Monthmodified='" & MonthName(Month(Date.Now)) & "',MSLStatus='MSL Not Found',status='Unreleased',sessionID='newadd'" & _
                             "WHERE ID='" & dgmain.Rows(index).Cells(0).Value & "';")
            If sql.hasexception(True) Then Exit Sub
        End If

        sql.executequery("SELECT TOP 1* FROM LISTING_REPORT_TEST WHERE ID='" & dgmain.Rows(index).Cells(0).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                'UPDATE IMPORTED TABLE
                sql.executequery("SELECT * FROM IMPORTED WHERE SUB_DJ='" & dgmain.Rows(index).Cells(5).Value & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    sql.executequery("UPDATE IMPORTED SET DJ_STATUS='Unreleased',SET_ID='1',ID_LISTING='" & ctr("ID") & "',SESSION='" & ctr("sessionID") & "'" & _
                                     "WHERE SUB_DJ='" & dgmain.Rows(index).Cells(5).Value & "';")
                End If

                'sql.executequery("SELECT TOP 1* FROM MODELS WHERE ID='" & ctr("ID_Models") & "';")
                'If sql.hasexception(True) Then Exit Sub
                'For Each x As DataRow In sql.dbdt.Rows
                '    sql.executequery("SELECT TOP 1* FROM MATRIX WHERE ID='" & ctr("ID_Models") & "' AND ORACLE_ASSY='" & ctr("assy_no") & "';")
                '    If sql.hasexception(True) Then Exit Sub
                '    If sql.recordcount > 0 Then
                '        For Each q As DataRow In sql.dbdt.Rows
                '            dj_monitoring_report.table.Rows.Add(x("ID"), ctr("prod"), ctr("Model"), ctr("tla_dj"), ctr("tla_qty"), ctr("dj_no"), ctr("start_qty"), ctr("assy_no"), ctr("Description"), "Unreleased", _
                '                                                 ctr("remarks"), "", ctr("MSLStatus"), Date.Now.ToString, x("PROMODEL"), q("PROCESS"), x("PROCAT"), "", x("MODEL_TYPE"), ctr("ID"), ctr("sessionID"))
                '        Next
                '    Else
                '        dj_monitoring_report.table.Rows.Add(x("ID"), ctr("prod"), ctr("Model"), ctr("tla_dj"), ctr("tla_qty"), ctr("dj_no"), ctr("start_qty"), ctr("assy_no"), ctr("Description"), "Unreleased", _
                '                                                 ctr("remarks"), "", ctr("MSLStatus"), Date.Now.ToString, x("PROMODEL"), "No Data Found In Database", x("PROCAT"), "", x("MODEL_TYPE"), ctr("ID"), ctr("sessionID"))
                '    End If
                'Next
            Next
        End If
    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        'AddData()
        If dgmain.Rows.Count > 0 Then
            AddData_Test()
        Else
            MsgBox("No Data To Released!", MsgBoxStyle.Exclamation, Title:="Released")
        End If

        'Dim valstr As String
        'If dgmain.Rows.Count > 1 Then
        '    For x As Integer = 0 To dgmain.Rows.Count - 1
        '        'updating
        '        sql.executequery("UPDATE LISTING_REPORT_TEST SET sessionID='for plan', verifyloaddj='Yes'" & _
        '                         "WHERE ID='" & dgmain.Rows(x).Cells(0).Value & "';")
        '        If sql.hasexception(True) Then Exit Sub
        '    Next
        '    dgmain.Rows.Clear()
        '    MsgBox("Data Added Successfully", vbInformation)
        'End If
    End Sub
    Private Sub UnreleasedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UnreleasedToolStripMenuItem.Click
        Dim valint As Integer
        valint = dgmain.Rows(index).Cells(0).Value
        Dim val As Integer = 0
        Dim result As MsgBoxResult = MsgBox("Do You Really Want To Unreleased Selected DJ?", vbYesNo + vbQuestion, Title:="Unreleased DJ")

        If result = MsgBoxResult.Yes Then
            unrel_data()
            dgmain.Rows.Clear()
            LoadData()
            'LoadData()
            FamBrd()
            'dgmain.Rows.RemoveAt(index)
            MsgBox("Successfully Unreleased!", vbInformation)
            dj_monitoring_report.table.Rows.Clear()
            dj_monitoring_report.LoadImportAll()
        End If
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
    Private Sub dgmain_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgmain.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub StatusStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles StatusStrip1.ItemClicked

    End Sub

    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick

    End Sub
End Class