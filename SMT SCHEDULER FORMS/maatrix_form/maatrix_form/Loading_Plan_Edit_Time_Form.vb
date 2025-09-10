Public Class Loading_Plan_Edit_Time_Form
    Public sql As New dataclass

    Private Sub Loading_Plan_Edit_Time_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbhrs.SelectedIndex = 0
        cbmin.SelectedIndex = 0
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Close()

    End Sub
    Private Sub AddHrs()
        Dim val1 As Integer
        Dim val2 As Integer
        Dim strdate As String
        Dim hrsval As Integer
        Dim minval As Integer
        Dim dataval1 As Integer
        Dim dataval2 As Integer
        Dim combi As String
        Dim compmin As Integer
        Dim comphr As Integer
        Dim strconvhr As String
        Dim strconvmin As String

        

        hrsval = cbhrs.Text
        minval = cbmin.Text


        val1 = Mid(Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(22).Value, 1, 2)
        val2 = Mid(Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(22).Value, 4, 2)
        strdate = Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(4).Value & " " & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(22).Value

        sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrplan As DataRow In sql.dbdt.Rows
                
                dataval1 = Mid(ctrplan("TTLHRS1"), 1, 2)
                dataval2 = Mid(ctrplan("TTLHRS1"), 4, 2)

                compmin = val2 - dataval2
                If compmin < 0 Then
                    If val1 < 1 Then
                        strconvhr = "00"
                        strconvmin = "00"
                        val1 = 0
                        val2 = 0
                    Else
                        val1 = val1 - 1
                        comphr = val1 - dataval1
                        compmin = 60 - dataval2
                        val1 = comphr
                        If val1 < 1 Then
                            strconvhr = "00"
                        Else
                            If val1 < 10 Then
                                strconvhr = "0" & val1
                            Else
                                strconvhr = val1
                            End If
                        End If
                       
                        val2 = compmin
                        If val2 = 0 Then
                            strconvmin = "00"
                        Else
                            strconvmin = val2
                        End If

                    End If
                Else

                    val1 = val1 - dataval1
                    val2 = compmin
                    If val1 < 1 Then
                        val1 = 0
                        strconvhr = "00"
                    Else
                        If val1 < 10 Then
                            strconvhr = "0" & val1
                        End If
                    End If
                    If val2 = 0 Then
                        strconvmin = "00"
                    Else
                        strconvmin = val2
                    End If
                End If
            Next
        End If

        'update TTLHRS
        combi = strconvhr & ":" & strconvmin
        sql.executequery("UPDATE LOADING_PLAN_TEST SET TTLHRS='" & combi & "'" & _
                         "WHERE ID_code='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(22).Value = combi

        val1 = 0
        val2 = 0
        strdate = ""
        hrsval = 0
        minval = 0
        dataval1 = 0
        dataval2 = 0
        combi = ""
        compmin = 0
        comphr = 0
        strconvhr = ""
        strconvmin = ""

    End Sub

    Private Sub NewTime()
        Dim val1 As String
        Dim val2 As String
        Dim strdate As Date
        Dim minval As Integer
        Dim mincov As String
        Dim hrsval As Integer
        Dim hrscon As String
        Dim dateconv As Date
        Dim totalhrs As Integer
        Dim totalmin As Integer
        Dim ctrmin As String
        Dim remainmin As String
        Dim comb As String
        Dim addtime As String
        Dim dataval1 As Integer
        Dim dataval2 As Integer

        'MsgBox(Loading_Plan_Form.index)
        sql.executequery("SELECT * FROM LOADING_PLAN_TEST WHERE ID_code='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrplan As DataRow In sql.dbdt.Rows
                dataval1 = Mid(ctrplan("TTLHRS"), 1, 2)
                dataval2 = Mid(ctrplan("TTLHRS"), 4, 2)
                strdate = Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(4).Value
                If dataval1 < 10 Then
                    val1 = "0" & dataval1
                Else
                    val1 = dataval1
                End If
                If dataval2 = 0 Then
                    val2 = "00"
                Else
                    val2 = dataval2
                End If


            Next
        End If


        minval = cbmin.Text
        hrsval = cbhrs.Text
        addtime = cbhrs.Text & ":" & cbmin.Text

        totalmin = minval + val2
        If totalmin > 59 Then
            totalmin = 60 - totalmin
            If totalmin = 0 Then
                ctrmin = 1
                remainmin = "00"
            Else
                ctrmin = 1
                remainmin = totalmin
            End If
        Else
            ctrmin = 0
            remainmin = totalmin
        End If
        If remainmin = 0 Then
            remainmin = "00"
        End If
        'MsgBox(val1)
        totalhrs = ctrmin + hrsval + val1
        If totalhrs < 10 Then
            comb = "0" & totalhrs & ":" & remainmin
        Else
            comb = totalhrs & ":" & remainmin
        End If

        sql.executequery("UPDATE LOADING_PLAN_TEST SET TTLHRS='" & comb & "', TTLHRS1='" & addtime & "'" & _
                         "WHERE ID_code='" & Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(1).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        Loading_Plan_Form.dgmain.Rows(Loading_Plan_Form.index).Cells(22).Value = comb

        comb = ""
        totalhrs = 0
        totalmin = 0
        ctrmin = ""
        remainmin = ""
        minval = 0
        hrsval = 0

        Me.Close()
        Loading_Plan_Form.tslrefresh.PerformClick()

    End Sub


    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        AddHrs()
        NewTime()
        
        ''dateconv = comb
        ''comb = FormatDateTime(dateconv, "hh:mm")

        ''mincov = DateAdd(DateInterval.Minute, minval, strdate)
        ''strdate = mincov
        ''mincov = FormatDateTime(mincov, DateFormat.LongTime)

        ''hrscon = DateAdd(DateInterval.Hour, hrsval, strdate)
        ''dateconv = hrscon

        ''hrscon = Format(dateconv, "hh:mm tt")


    End Sub
End Class