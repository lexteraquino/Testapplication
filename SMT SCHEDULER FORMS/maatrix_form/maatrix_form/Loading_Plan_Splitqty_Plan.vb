Public Class Loading_Plan_Splitqty_Plan
    Public loadplanval As Integer
    Public idsmtassy As Integer
    Public sql As New dataclass

    Public Sub SplitQty()
        Dim planqty As Integer
        Dim newqty As Integer
        Dim resultval As Integer
        Dim balqty As Integer
        Dim newqtyrun As Integer
        Dim cocval As Long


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
        
        balqty = txtremainqtyrun.Text
        newqtyrun = txtqtyplan.Text
        newqty = txtqty.Text
        planqty = Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(14).Value
        cocval = newqty * Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(19).Value

        formatsdeci = Format(Val(newqty / Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(18).Value), "00.00")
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

        strconv = Len(ttlhrs)
        If strconv = 1 Then
            ttlhrs = "0" & ttlhrs
        End If
        ttlhrs = ttlhrs & ":" & remainhrs

        Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(21).Value = ttlhrs

        If newqty > planqty Then
            resultval = newqty - planqty
            If balqty >= resultval Then
                balqty = balqty - resultval
                newqtyrun = resultval + newqtyrun
                sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET BALQTYTORUN='" & balqty & "',QTYTORUN='" & newqtyrun & "' WHERE ID='" & idsmtassy & "'")
                If sql.hasexception(True) Then Exit Sub
                sql.executequery("UPDATE LOADING_PLAN_TEST SET QTYTORUN='" & txtqty.Text & "', COC='" & cocval & "',HRS='" & formatsdeci & "',TTLHRS='" & ttlhrs & "' WHERE ID_code='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "'")
                If sql.hasexception(True) Then Exit Sub
                MsgBox("Successfully Add Qty!", MsgBoxStyle.Information, Title:="ADD")
                Me.Close()
                Loading_Plan_Form.LoadDataPerLine()
                Loading_Plan_Form.AddingTime()
                Loading_Plan_Form.UpdateData()
                Loading_Plan_Form.LoadDataPerLine()

            Else
                MsgBox("Not Enough Balance to Add!", MsgBoxStyle.Critical, Title:="Split Qty")
            End If
        ElseIf planqty > newqty Then
            resultval = planqty - newqty
            balqty = resultval + balqty
            newqtyrun = newqtyrun - resultval
            sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET BALQTYTORUN='" & balqty & "',QTYTORUN='" & newqtyrun & "' WHERE ID='" & idsmtassy & "'")
            If sql.hasexception(True) Then Exit Sub
            sql.executequery("UPDATE LOADING_PLAN_TEST SET QTYTORUN='" & txtqty.Text & "', COC='" & cocval & "',HRS='" & formatsdeci & "',TTLHRS='" & ttlhrs & "' WHERE ID_code='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "'")
            If sql.hasexception(True) Then Exit Sub
            MsgBox("Successfully Split Qty!", MsgBoxStyle.Information, Title:="ADD")
            Me.Close()
            Loading_Plan_Form.LoadDataPerLine()
            Loading_Plan_Form.AddingTime()
            Loading_Plan_Form.UpdateData()
            Loading_Plan_Form.LoadDataPerLine()

        Else

        End If

    End Sub

    'Private Sub UpdateData()
    '    Dim dateconv As String = Format(Date.Now, "MMM/dd/yyyy")
    '    sql.executequery("UPDATE LOADING_PLAN_TEST SET RUNDATE='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(4).Value & "',[FROM]='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(23).Value & "',[TO]='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(24).Value & "',TTLHRS='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(22).Value & "',MAINLINENEEDDATE='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(3).Value & "'," & _
    '                         "yearmodified='" & Year(Date.Now) & "',monthmodified='" & MonthName(Month(Date.Now)) & "',datemodified='" & dateconv & "'" & _
    '                         "WHERE ID_code='" & dgmain.Rows(x).Cells(1).Value & "';")
    'End Sub

    Private Sub Loading_Plan_Splitqty_Plan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'MsgBox(Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value)
        loadplanval = Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value
        sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code ='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrplan As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & ctrplan("id") & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrassyload As DataRow In sql.dbdt.Rows
                        idsmtassy = ctrplan("id")
                        txtremainqtyrun.Text = ctrassyload("BALQTYTORUN")
                        txtqtyplan.Text = ctrassyload("QTYTORUN")
                    Next
                End If
            Next
        End If

        Dim val As Long = 0
        Dim mainval As Long = 0
        sql.executequery("SELECT * FROM WIP_TEST WHERE ID_LOADING_PLAN='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrwip As DataRow In sql.dbdt.Rows
                val = ctrwip("OUTPUT")
                mainval = val + mainval
            Next
        Else
            txtwip.Text = mainval
        End If
        txtwip.Text = mainval
        txtqty.Text = Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(14).Value
    End Sub

    Private Sub txtqty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtqty.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub btnsplit_Click(sender As Object, e As EventArgs) Handles btnsplit.Click
        If MsgBox("Do You Really Want To Split/add the Qty?", vbYesNo + vbQuestion, Title:="SPLIT/ADD") = vbYes Then
            SplitQty()
        End If
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles txtqtyplan.TextChanged

    End Sub
End Class