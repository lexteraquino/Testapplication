Public Class Output_Monitoring_Edit_Form
    Public sql As New dataclass
    Public formatsdeci As String
    Public formatstime As String
    Dim strconv As Integer
    Dim ttlhrs As String
    Dim splitdata() As String
    Dim remainhrs As String

    Private Sub Clears()
        cbdays.SelectedIndex = -1
        cbdayshift.SelectedIndex = -1
        cbendorsed.SelectedIndex = -1
        cbmachine.SelectedIndex = -1
        cbdays.Items.Clear()
        cbmachine.Items.Clear()

        txtbalance.Text = ""
        txtbrdtype.Text = ""
        txtmodel.Text = ""
        txtoutput.Text = ""
        txtremarks.Text = ""
        txtremarksuph.Text = ""
        txtsubdj.Text = ""
        txtsubqty.Text = ""
        txttladj.Text = ""

    End Sub

    Private Sub UpdateData()
        Dim convint As Integer
        Dim remainval As Integer
        Dim wipremain As Integer
        Dim qtyrunremain As Integer
        Dim balqtyrun As Integer
        Dim outputsval As Integer
        'sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(3).Value & "';")
        'If sql.hasexception(True) Then Exit Sub
        'If sql.recordcount > 0 Then
        '    For Each ctrplan As DataRow In sql.dbdt.Rows
        '        If ctrplan("HRS1") = "1" Then
        '            convint = txtoutput.Text
        '            If convint < ctrplan("OUTPUT") Then
        '                remainval = ctrplan("OUTPUT") - convint
        '                outputsval = remainval + ctrplan("QTYTORUN")
        '                'UPDATE LOADING PLAN


        '                'update TTHRS RUN
        '                formatsdeci = Format(Val(outputsval / ctrplan("UPH")), "00.00")
        '                splitdata = formatsdeci.Split(".")
        '                For i As Integer = 0 To splitdata.Length - 1
        '                    If i = 0 Then
        '                        ttlhrs = splitdata(i)
        '                    Else
        '                        remainhrs = splitdata(i)
        '                    End If
        '                Next
        '                'MsgBox("TOTAL HRS :" & ttlhrs & vbNewLine & "REMAINING TIME :" & remainhrs)

        '                'Getting TTL HRS

        '                If remainhrs <= 10 Then
        '                    remainhrs = 15
        '                ElseIf remainhrs > 10 And remainhrs <= 30 Then
        '                    remainhrs = 30
        '                ElseIf remainhrs > 30 And remainhrs <= 44 Then
        '                    remainhrs = 45
        '                Else
        '                    ttlhrs = ttlhrs + 1
        '                    remainhrs = "00"
        '                End If

        '                strconv = Len(ttlhrs)

        '                If strconv = 1 Then
        '                    ttlhrs = "0" & ttlhrs
        '                End If

        '                ttlhrs = ttlhrs & ":" & remainhrs

        '                'updatevalue
        '                sql.executequery("UPDATE LOADING_PLAN_TEST SET OUTPUT='" & ctrplan("OUTPUT") - remainval & "',WIPBALANCE='" & remainval + ctrplan("WIPBALANCE") & "',QTYTORUN='" & remainval + ctrplan("QTYTORUN") & "',TTLHRS='" & ttlhrs & "',HRS='" & formatsdeci & "'" &
        '                                 "WHERE ID_code='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(3).Value & "';")
        '                If sql.hasexception(True) Then Exit Sub


        '                'UPDATE ASSYLOADRECORD

        '                sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(1).Value & "'")
        '                If sql.hasexception(True) Then Exit Sub
        '                If sql.recordcount > 0 Then
        '                    For Each ctrassyload As DataRow In sql.dbdt.Rows
        '                        remainval = ctrplan("OUTPUT") - convint
        '                        sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & ctrassyload("WIPBALANCE") + remainval & "',QTYTORUN='" & ctrassyload("QTYTORUN") + remainval & "',OUTPUT='" & ctrassyload("OUTPUT") - remainval & "'" & _
        '                                         "WHERE ID='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(1).Value & "'")
        '                        If sql.hasexception(True) Then Exit Sub
        '                    Next
        '                End If

        '                'if Ouput is greater than previous output
        '            Else
        '                'UPDATE LOADING PLAN
        '                remainval = convint - ctrplan("OUTPUT")
        '                wipremain = ctrplan("WIPBALANCE") - remainval
        '                qtyrunremain = ctrplan("QTYTORUN") - remainval
        '                If wipremain < 0 Then
        '                    wipremain = 0
        '                End If
        '                If qtyrunremain < 0 Then
        '                    qtyrunremain = 0
        '                End If

        '                formatsdeci = Format(Val(qtyrunremain / ctrplan("UPH")), "00.00")
        '                splitdata = formatsdeci.Split(".")
        '                For i As Integer = 0 To splitdata.Length - 1
        '                    If i = 0 Then
        '                        ttlhrs = splitdata(i)
        '                    Else
        '                        remainhrs = splitdata(i)
        '                    End If
        '                Next
        '                'MsgBox("TOTAL HRS :" & ttlhrs & vbNewLine & "REMAINING TIME :" & remainhrs)

        '                'Getting TTL HRS
        '                If remainhrs <= 10 Then
        '                    remainhrs = 15
        '                ElseIf remainhrs > 10 And remainhrs <= 30 Then
        '                    remainhrs = 30
        '                ElseIf remainhrs > 30 And remainhrs <= 44 Then
        '                    remainhrs = 45
        '                Else
        '                    ttlhrs = ttlhrs + 1
        '                    remainhrs = "00"
        '                End If
        '                strconv = Len(ttlhrs)
        '                If strconv = 1 Then
        '                    ttlhrs = "0" & ttlhrs
        '                End If
        '                ttlhrs = ttlhrs & ":" & remainhrs

        '                sql.executequery("UPDATE LOADING_PLAN_TEST SET OUTPUT='" & ctrplan("OUTPUT") + remainval & "',WIPBALANCE='" & wipremain & "',QTYTORUN='" & qtyrunremain & "',TTLHRS='" & ttlhrs & "',HRS='" & formatsdeci & "'" & _
        '                                "WHERE ID_code='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(3).Value & "';")
        '                If sql.hasexception(True) Then Exit Sub


        '                'UPDATE ASSYLOADRECORD
        '                sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(1).Value & "'")
        '                If sql.hasexception(True) Then Exit Sub
        '                If sql.recordcount > 0 Then
        '                    For Each ctrassyload As DataRow In sql.dbdt.Rows
        '                        wipremain = ctrassyload("WIPBALANCE") - remainval
        '                        qtyrunremain = ctrassyload("QTYTORUN") - remainval

        '                        If wipremain < 0 Then
        '                            wipremain = 0
        '                        End If
        '                        If qtyrunremain < 0 Then
        '                            qtyrunremain = 0
        '                        End If

        '                        If ctrassyload("BALQTYTORUN") > 0 Then
        '                            balqtyrun = ctrassyload("BALQTYTORUN") - convint
        '                            If balqtyrun < 0 Then
        '                                balqtyrun = 0
        '                            End If
        '                            sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & wipremain & "',QTYTORUN='" & qtyrunremain & "',OUTPUT='" & ctrassyload("OUTPUT") + remainval & "',BALQTYTORUN='" & balqtyrun & "'" & _
        '                                       "WHERE ID='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(1).Value & "'")
        '                        Else
        '                            sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & wipremain & "',QTYTORUN='" & qtyrunremain & "',OUTPUT='" & ctrassyload("OUTPUT") + remainval & "'" & _
        '                                       "WHERE ID='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(1).Value & "'")
        '                        End If


        '                    Next
        '                End If

        '            End If
        '        Else
        '            'UPDATE ASSYLOADRECORD IF NOT INCLUDED IN LOADING PLAN
        '            convint = txtoutput.Text
        '            sql.executequery("SELECT * FROM WIP_TEST WHERE ID_WIP='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(0).Value & "'")
        '            If sql.hasexception(True) Then Exit Sub
        '            If sql.recordcount > 0 Then
        '                For Each ctrwip As DataRow In sql.dbdt.Rows

        '                    If convint < ctrwip("OUTPUT") Then
        '                        sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(1).Value & "'")
        '                        If sql.hasexception(True) Then Exit Sub
        '                        If sql.recordcount > 0 Then
        '                            For Each ctrassyload As DataRow In sql.dbdt.Rows
        '                                remainval = ctrwip("OUTPUT") - convint
        '                                sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & ctrassyload("WIPBALANCE") + remainval & "',OUTPUT='" & ctrassyload("OUTPUT") - remainval & "',BALQTYTORUN='" & ctrassyload("BALQTYTORUN") + remainval & "'" & _
        '                                             "WHERE ID='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(1).Value & "'")
        '                                If sql.hasexception(True) Then Exit Sub
        '                            Next
        '                        End If

        '                    Else
        '                        remainval = convint - ctrwip("OUTPUT")
        '                        'update if output is greater than the 1st input
        '                        'UPDATE ASSYLOADRECORD
        '                        sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(1).Value & "'")
        '                        If sql.hasexception(True) Then Exit Sub
        '                        If sql.recordcount > 0 Then
        '                            For Each ctrassyload As DataRow In sql.dbdt.Rows
        '                                remainval = convint - ctrwip("OUTPUT")
        '                                wipremain = ctrassyload("WIPBALANCE") - remainval
        '                                qtyrunremain = ctrassyload("OUTPUT") + remainval

        '                                If wipremain < 0 Then
        '                                    wipremain = 0
        '                                End If

        '                                balqtyrun = ctrassyload("BALQTYTORUN") - remainval
        '                                If balqtyrun < 0 Then
        '                                    balqtyrun = 0
        '                                End If
        '                                sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET WIPBALANCE='" & wipremain & "',OUTPUT='" & qtyrunremain & "',BALQTYTORUN='" & balqtyrun & "'" & _
        '                                             "WHERE ID='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(1).Value & "'")
        '                                If sql.hasexception(True) Then Exit Sub


        '                            Next
        '                        End If
        '                    End If


        '                Next
        '            End If


        '        End If
        '    Next
        'End If

        'Update WIP_TEST table
        'remainval = txtbalance.Text - txtoutput.Text
        'If remainval < 0 Then
        '    remainval = 0
        'End If
        sql.executequery("SELECT * FROM WIP_TEST WHERE ID_WIP='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(0).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrwip As DataRow In sql.dbdt.Rows
                If ctrwip("OUTPUT") > txtoutput.Text Then
                    remainval = ctrwip("OUTPUT") - txtoutput.Text
                    wipremain = ctrwip("WIPBALANCE") + remainval
                    'If wipremain < 0 Then
                    '    wipremain = 0
                    'End If
                    sql.executequery("UPDATE WIP_TEST SET DAYSHIFT='" & cbdayshift.Text & "',DAYS='" & cbdays.Text & "',ENDORSEDTO='" & cbendorsed.Text & "',WIPBALANCE='" & wipremain & "',OUTPUT='" & ctrwip("OUTPUT") - remainval & "', actualmountedparts='" & ctrwip("NOC") * txtoutput.Text & "', REMARKSUPH='" & txtremarksuph.Text & "',REMARKS='" & txtremarks.Text & "'" & _
                                     "WHERE ID_WIP='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(0).Value & "'")
                Else
                    remainval = txtoutput.Text - ctrwip("OUTPUT")
                    wipremain = ctrwip("WIPBALANCE") - remainval
                    If wipremain < 0 Then
                        wipremain = 0
                    End If
                    sql.executequery("UPDATE WIP_TEST SET DAYSHIFT='" & cbdayshift.Text & "',DAYS='" & cbdays.Text & "',ENDORSEDTO='" & cbendorsed.Text & "',WIPBALANCE='" & wipremain & "',OUTPUT='" & ctrwip("OUTPUT") + remainval & "', actualmountedparts='" & ctrwip("NOC") * txtoutput.Text & "', REMARKSUPH='" & txtremarksuph.Text & "',REMARKS='" & txtremarks.Text & "'" & _
                                    "WHERE ID_WIP='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(0).Value & "'")
                    If sql.hasexception(True) Then Exit Sub
                End If
            Next
            MsgBox("SUCCESSFULLY UPDATED!", MsgBoxStyle.Information, Title:="EDIT")
        End If
    End Sub


    Private Sub Output_Monitoring_Edit_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Clears()

    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.Hide()
    End Sub

    Private Sub pbsearch_Click(sender As Object, e As EventArgs) Handles pbsearch.Click
        lblloading.Visible = True
        pbsearch.Cursor = Cursors.AppStarting
        Output_Monitoring_Select_DJ_Form.ShowDialog()

    End Sub

    Private Sub cbdays_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbdays.SelectedIndexChanged

    End Sub

    Private Sub cbendorsed_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbendorsed.SelectedIndexChanged

    End Sub

    Private Sub DataRefresh()
        sql.executequery("SELECT * FROM WIP_TEST WHERE ID_WIP='" & Output_Monitoring_Select_DJ_Form.dgmain.Rows(Output_Monitoring_Select_DJ_Form.index).Cells(0).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrwip As DataRow In sql.dbdt.Rows
                'txtmodel.Text = ctrwip("MODEL")
                txtbalance.Text = ctrwip("WIPBALANCE")
                'txtbrdtype.Text = ctrwip("BRD_TYPE")
                txtoutput.Text = ctrwip("OUTPUT")
                cbdays.SelectedItem = ctrwip("DAYS")
                cbdayshift.SelectedItem = ctrwip("DAYSHIFT")
                cbendorsed.SelectedItem = ctrwip("ENDORSEDTO")
                txtremarks.Text = ctrwip("REMARKS")
                txtremarksuph.Text = ctrwip("REMARKSUPH")
            Next
        End If
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If MsgBox("Do You Really Want To Update Data?", vbYesNo + vbQuestion, Title:="Update") = vbYes Then
            If txtmodel.Text <> "" Then
                UpdateData()
                DataRefresh()
            Else
                MsgBox("No Data To Update!", MsgBoxStyle.Exclamation, Title:="Update")
            End If
        End If
    End Sub

    Private Sub cbmachine_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbmachine.SelectedIndexChanged

    End Sub

    Private Sub lblloading_Click(sender As Object, e As EventArgs) Handles lblloading.Click

    End Sub

    Private Sub txtbalance_TextChanged(sender As Object, e As EventArgs) Handles txtbalance.TextChanged

    End Sub

    Private Sub txtoutput_TextChanged(sender As Object, e As EventArgs) Handles txtoutput.TextChanged

    End Sub
End Class