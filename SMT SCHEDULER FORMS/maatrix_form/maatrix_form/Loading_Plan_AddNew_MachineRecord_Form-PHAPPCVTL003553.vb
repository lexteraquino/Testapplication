Public Class Loading_Plan_AddNew_MachineRecord_Form
    Public sql As New dataclass
    Dim val As Integer
    Dim compare As Integer = 0
    Dim greatval As Integer

    Public Sub LoadDataUPH()
        sql.executequery("SELECT * FROM LINE_TYPE WHERE LINE='" & cbline.Text & "' AND MACHINE='" & cbmachine.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrline As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM MACHINE_ALLOCATION WHERE ID_LINE='" & ctrline("ID_LINE") & "';")
                For Each ctrmachine As DataRow In sql.dbdt.Rows
                    val = ctrmachine("UPH_THEORITICAL")
                    If compare < val Then
                        compare = val
                    End If
                Next
            Next
        End If
        txtuph.Text = compare
        compare = 0
        val = 0
    End Sub

    Public Sub LoadDataLine()
        sql.executequery("SELECT * FROM LINE_TYPE WHERE MACHINE='" & cbmachine.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrline As DataRow In sql.dbdt.Rows
                cbline.Items.Add(ctrline("LINE").ToString)
            Next
        End If
    End Sub

    Public Sub LoadDataMachine()
        cbline.Items.Clear()
        cbmachine.Items.Clear()
        sql.executequery("SELECT TOP 1* FROM MATRIX WHERE MODEL='" & Loading_Plan_Add_Machine_Alloc_Form.cbmodel.Text & "' AND BRD_TYPE='" & Loading_Plan_Add_Machine_Alloc_Form.cbbrdtype.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrmatrix As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT Distinct MACHINE FROM LINE_TYPE WHERE LINE_TYPE='" & ctrmatrix("AI_SMT") & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrline As DataRow In sql.dbdt.Rows
                        cbmachine.Items.Add(ctrline("MACHINE").ToString)
                    Next
                End If
            Next
        End If
    End Sub

    Public Sub SaveData()
        sql.executequery("SELECT TOP 1* FROM MODELS WHERE MODEL='" & Loading_Plan_Add_Machine_Alloc_Form.cbmodel.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrmodel As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT TOP 1* FROM MATRIX WHERE MODEL='" & Loading_Plan_Add_Machine_Alloc_Form.cbmodel.Text & "' AND BRD_TYPE='" & Loading_Plan_Add_Machine_Alloc_Form.cbbrdtype.Text & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrmatrix As DataRow In sql.dbdt.Rows
                        sql.executequery("SELECT TOP 1* FROM LINE_TYPE WHERE MACHINE='" & cbmachine.Text & "' AND LINE='" & cbline.Text & "';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each ctrline As DataRow In sql.dbdt.Rows
                                sql.executequery("SELECT * FROM MACHINE_ALLOCATION WHERE ID_CODE='" & ctrmatrix("NO_CODE") & "' AND ID_LINE ='" & ctrline("ID_LINE") & "';")
                                If sql.hasexception(True) Then Exit Sub
                                If sql.recordcount = 0 Then
                                    sql.executequery("INSERT INTO MACHINE_ALLOCATION(ID_MODELS,ID_CODE1,ID_CODE,MODEL,UPH,UPH_THEORITICAL,ID_LINE,Active_Inactive,PROGRAM_STATUS)" & _
                                                     "VALUES('" & ctrmodel("ID") & "','" & ctrmatrix("NO_CODE") & "','" & ctrmatrix("NO_CODE") & "','" & Loading_Plan_Add_Machine_Alloc_Form.cbmodel.Text & "'," & _
                                                     "'" & txtuph.Text & "','" & txtuph.Text & "','" & ctrline("ID_LINE") & "','Active','Available');")
                                    If sql.hasexception(True) Then Exit Sub
                                    MsgBox("Successfull Add Line!", MsgBoxStyle.Information, Title:="Add Line")
                                Else
                                    MsgBox("Line Already Included!", MsgBoxStyle.Critical, Title:="Add Line")
                                End If
                            Next


                        End If
                    Next
                End If
            Next
        End If
    End Sub


    Private Sub Loading_Plan_AddNew_MachineRecord_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbline.Items.Clear()
        cbmachine.Items.Clear()
        cbline.SelectedIndex = -1
        cbmachine.SelectedIndex = -1
        txtuph.Text = ""
        LoadDataMachine()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.Close()
    End Sub

    Private Sub cbmachine_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbmachine.SelectedIndexChanged
        cbline.Items.Clear()
        cbline.SelectedIndex = -1
        txtuph.Text = ""
        LoadDataLine()
    End Sub

    Private Sub cbline_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbline.SelectedIndexChanged
        LoadDataUPH()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If cbline.SelectedIndex <> -1 And cbmachine.SelectedIndex <> -1 And txtuph.Text <> "" Then
            SaveData()
        Else
            MsgBox("Please Inser Machine and Line", MsgBoxStyle.Exclamation, Title:="Add Line")
        End If
    End Sub

    Private Sub txtuph_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtuph.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub txtuph_TextChanged(sender As Object, e As EventArgs) Handles txtuph.TextChanged

    End Sub
End Class