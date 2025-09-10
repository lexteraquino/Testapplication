Public Class Loading_Plan_Change_Line_Form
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
    Dim strdate As Date
    Dim dateval As String
    Dim strconv As Integer


    Private Sub Loading_Plan_Change_Line_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgmain.Rows.Clear()
        LoadData()
    End Sub

    Private Sub UpdateLine()
        Try
            formatsdeci = Format(Val(Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(13).Value / dgmain.Rows(index).Cells(7).Value), "00.00")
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

                    sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_LINE='" & dgmain.Rows(index).Cells(11).Value & "';")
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
                        'dateval = "00/00/0000"
                        strdate = Date.Now.ToShortDateString
                        dateval = Format(strdate, "MM/dd/yyyy")
                    Else
                        seqno = 1
                        firsttimeval = "06:00 AM"
                        strdate = Date.Now.ToShortDateString
                        dateval = Format(strdate, "MM/dd/yyyy")
                    End If

                    'Update Data
                    sql.executequery("UPDATE LOADING_PLAN_TEST SET sequence = '1', id_machine_num='" & dgmain.Rows(index).Cells(0).Value & "', SEQNO='" & seqno & "',MACHINE='" & dgmain.Rows(index).Cells(5).Value & "'," & _
                                     "LINE='" & dgmain.Rows(index).Cells(4).Value & "',RUNDATE='" & dateval & "',UPH='" & dgmain.Rows(index).Cells(7).Value & "',HRS='" & formatsdeci & "',TTLHRS='" & ttlhrs & "',[FROM]='" & firsttimeval & "'," & _
                                     "[TO]='00/00/0000',yearmodified='" & Year(Date.Now) & "',monthmodified='" & MonthName(Month(Date.Now)) & "',datemodified='" & Date.Now.ToShortDateString & "',ID_LINE='" & dgmain.Rows(index).Cells(11).Value & "'" & _
                                     "WHERE ID_code = '" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "'")
                    If sql.hasexception(True) Then Exit Sub

                    Loading_Plan_Form.dgmain.Rows.RemoveAt(Loading_Plan_Form.index)
                    Loading_Plan_Form.tslrefresh.PerformClick()
                    Me.Hide()
                    MsgBox("Line Successfully Change", MsgBoxStyle.Information, Title:="Line Change")
                Else
                    Me.Hide()
                End If
            Else
                ttlhrs = ttlhrs & ":" & remainhrs

                sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_LINE='" & dgmain.Rows(index).Cells(11).Value & "';")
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
                    'dateval = "00/00/0000"
                    strdate = Date.Now.ToShortDateString
                    dateval = Format(strdate, "MM/dd/yyyy")
                Else
                    seqno = 1
                    firsttimeval = "06:00 AM"
                    strdate = Date.Now.ToShortDateString
                    dateval = Format(strdate, "MM/dd/yyyy")
                End If

                'Update Data
                sql.executequery("UPDATE LOADING_PLAN_TEST SET sequence = '1', id_machine_num='" & dgmain.Rows(index).Cells(0).Value & "', SEQNO='" & seqno & "',MACHINE='" & dgmain.Rows(index).Cells(5).Value & "'," & _
                                 "LINE='" & dgmain.Rows(index).Cells(4).Value & "',RUNDATE='" & dateval & "',UPH='" & dgmain.Rows(index).Cells(7).Value & "',HRS='" & formatsdeci & "',TTLHRS='" & ttlhrs & "',[FROM]='" & firsttimeval & "'," & _
                                 "[TO]='00/00/0000',yearmodified='" & Year(Date.Now) & "',monthmodified='" & MonthName(Month(Date.Now)) & "',datemodified='" & Date.Now.ToShortDateString & "',ID_LINE='" & dgmain.Rows(index).Cells(11).Value & "'" & _
                                 "WHERE ID_code = '" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "'")
                If sql.hasexception(True) Then Exit Sub

                Loading_Plan_Form.dgmain.Rows.RemoveAt(Loading_Plan_Form.index)
                Loading_Plan_Form.tslrefresh.PerformClick()
                Me.Hide()
                MsgBox("Line Successfully Change", MsgBoxStyle.Information, Title:="Line Change")
            End If
            seqno = 0
            compare = 0
            firsttimeval = ""
            formatsdeci = ""
        Catch ex As Exception
            Dim exc As String
            exc = "EXEC QUERY ERROR:" & vbNewLine & ex.Message
            MsgBox(exc, MsgBoxStyle.Critical, Title:="Public sub UpdateLine")
        End Try
    End Sub


    Private Sub LoadData()
        sql.executequery("SELECT TOP 1* FROM LOADING_PLAN_TEST WHERE ID_code='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrload As DataRow In sql.dbdt.Rows
                txtbrdtype.Text = ctrload("BRD_TYPE")
                txtline.Text = ctrload("LINE")
                txtmachine.Text = ctrload("MACHINE")
                txtmodel.Text = ctrload("MODEL")
            Next


            'select the ID_MATRIX throug model and brdtype
            sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "';")
            If sql.hasexception(True) Then Exit Sub
            For Each ctrloadplan As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM MACHINE_ALLOCATION WHERE ID_CODE='" & ctrloadplan("ID_MATRIX") & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrmachine As DataRow In sql.dbdt.Rows
                        sql.executequery("SELECT * FROM LINE_TYPE WHERE ID_LINE='" & ctrmachine("ID_LINE") & "';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each ctrline As DataRow In sql.dbdt.Rows
                                If ctrline("ID_LINE") <> ctrloadplan("ID_LINE") Then
                                    dgmain.Rows.Add(ctrmachine("ID"), ctrmachine("ID_MODELS"), ctrmachine("ID_CODE"), ctrmachine("Active_Inactive"), ctrline("LINE"), ctrline("MACHINE"), _
                                                    ctrloadplan("PASTE_GLUE"), ctrmachine("UPH_THEORITICAL"), ctrloadplan("NOC"), ctrloadplan("PROCESS"), ctrloadplan("ORACLE_PCB_PART_NO"), ctrline("ID_LINE"))
                                End If
                            Next
                        End If
                    Next
                End If
            Next

        Else
            MsgBox("No Data Found", MsgBoxStyle.Critical, Title:="Load Data")
        End If



    End Sub

    Private Sub btnchange_Click(sender As Object, e As EventArgs) Handles btnchange.Click
        If MsgBox("Do You Really Want to Change Line?", vbYesNo + MsgBoxStyle.Question, Title:="Change Line") = vbYes Then
            UpdateLine()
        End If

    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick
        index = e.RowIndex
    End Sub

    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick
        index = e.RowIndex
    End Sub
End Class