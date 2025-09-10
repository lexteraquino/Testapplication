Public Class add_maatrix_form
    Dim strid As String
    Dim val As String
    Dim autoval As Integer
    Public sql As New dataclass

    'fill in value category
    Private Sub datacat()
        val = cbcategory.Text
        cbmodel.Items.Clear()
        'run query
        sql.executequery("SELECT MODEL FROM MODELS WHERE PROMODEL  ='" & val & "';")
        If sql.hasexception(True) Then Exit Sub
        'loop
        For Each ctr As DataRow In sql.dbdt.Rows
            cbmodel.Items.Add(ctr("MODEL").ToString())
        Next
    End Sub
    'fill in value board type
    Private Sub boardtype()
        cbboardtype.Items.Clear()
        sql.executequery("SELECT BRD_TYPE FROM BOARD_ASSY_TYPE;")
        If sql.hasexception(True) Then Exit Sub
        For Each ctr As DataRow In sql.dbdt.Rows
            cbboardtype.Items.Add(ctr("BRD_TYPE").ToString())
        Next
    End Sub

    Private Sub processtype()
        cbprocess.Items.Clear()
        sql.executequery("SELECT Distinct PROCESS FROM MATRIX;")
        If sql.hasexception(True) Then Exit Sub
        For Each ctrprocess As DataRow In sql.dbdt.Rows
            cbprocess.Items.Add(ctrprocess("PROCESS").ToString())
        Next
    End Sub

    Private Sub callparams()
        sql.addparam("@model", cbmodel.Text)
        sql.addparam("@brdtype", cbboardtype.Text)
        sql.addparam("@assy", txtoracleassem.Text)
        sql.addparam("@descrip", txtdesc.Text)
        sql.addparam("@pcb", txtpcb.Text)
        sql.addparam("@smt", cbaismt.Text)
        sql.addparam("@panel", txtboardpp.Text)
        sql.addparam("@process", cbprocess.Text)
        sql.addparam("@sequence", cbseq.Text)
        sql.addparam("@paste", cbpaste.Text)
        sql.addparam("@noc1", txtnoc.Text)
        sql.addparam("@noc", txtnoc.Text)
        sql.addparam("@lcm", txtlcm.Text)
        sql.addparam("@category", cbcategory.Text)
        sql.addparam("@id", txtvalue.Text)

    End Sub
    Private Sub insertdata()
        'sql.executequery("SELECT MODEL FROM MODELS WHERE MODELS ='" & cbmodel.Text & "';")
        'callparams()
        'If txtvalue.Text <> "" Then
        '    sql.executequery("INSERT INTO MATRIX (ID,MODEL,BRD_TYPE,ORACLE_ASSY,DESCRIPTION,ORACLE_PCB_PART_NO,AI_SMT,PANEL_BRD,PROCESS,SEQUENCE,PASTE_GLUE,NOC1,NOC,LCM) " & _
        '                        "VALUES (@id,@model,@brdtype,@assy,@descrip,@pcb,@smt,@panel,@process,@sequence,@paste,@noc1,@noc,@lcm);")
        '    If sql.hasexception(True) Then Exit Sub
        '    MsgBox("DONE!!", vbInformation)
        'Else
        '    sql.executequery("INSERT INTO MODELS (PROMODEL,MODEL) " & _
        '                        "VALUES(@category,@model);", True)
        '    If sql.hasexception(True) Then Exit Sub
        '    If sql.dbdt.Rows.Count > 0 Then
        '        Dim r As DataRow = sql.dbdt.Rows(0)
        '        txtvalue.Text = r("lastid")
        '    End If
        sql.executequery("SELECT MODEL FROM MODELS WHERE MODEL ='" & cbmodel.Text & "' AND PROMODEL='" & cbcategory.Text & "';")
        If sql.recordcount > 0 Then
            callparams()
            sql.executequery("INSERT INTO MATRIX (ID,MODEL,BRD_TYPE,ORACLE_ASSY,DESCRIPTION,ORACLE_PCB_PART_NO,AI_SMT,PANEL_BRD,PROCESS,SEQUENCE,PASTE_GLUE,NOC1,NOC,LCM) " & _
                                "VALUES (@id,@model,@brdtype,@assy,@descrip,@pcb,@smt,@panel,@process,@sequence,@paste,@noc1,@noc,@lcm);")
            If sql.hasexception(True) Then Exit Sub
            MsgBox("Saving Data Done!", vbInformation)
        Else
            MsgBox("Model is not Included in Matrix!!", vbCritical)
        End If
        'End If
    End Sub
    'for every each type find model
    'Private Sub findtype()
    '    sql.addparam("@MODEL", "%" & cbmodel.Text & "%")
    '    'sql.executequery("SELECT MODEL FROM MODELS WHERE MODEL LIKE @MODEL;")
    '    sql.executequery("SELECT MODEL FROM MODELS WHERE PROMODEL = '" & cbcategory.Text & "' AND WHERE MODEL LIKE @MODEL;")
    '    If sql.hasexception(True) Then Exit Sub
    '    'loop
    '    For Each ctr As DataRow In sql.dbdt.Rows
    '        cbmodel.Items.Add(ctr("MODEL").ToString())
    '    Next
    'End Sub


    Private Sub test()
        callparams()
        sql.executequery("INSERT INTO TEST (CAT,MODELNAME)" & _
                         "VALUES(@category,@model);", True)
        If sql.hasexception(True) Then Exit Sub
        If sql.dbdt.Rows.Count > 0 Then
            Dim r As DataRow = sql.dbdt.Rows(0)
            txtvalue.Text = r("lastid").ToString
        End If

        MsgBox("DONE!!", vbInformation)
    End Sub

    Private Sub cleardata()
        cbaismt.SelectedIndex = -1
        cbpaste.SelectedIndex = -1
        cbcategory.SelectedIndex = -1
        cbseq.SelectedIndex = -1
        cbboardtype.Text = ""
        cbmodel.Text = ""
        cbprocess.SelectedIndex = -1
        txtboardpp.Text = ""
        txtdesc.Text = ""
        txtlcm.Text = ""
        txtnoc.Text = ""
        txtoracleassem.Text = ""
        txtpcb.Text = ""
        txtvalue.Text = ""
    End Sub


    Private Sub add_maatrix_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        boardtype()
        processtype()
    End Sub
   Private Sub cbcategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbcategory.SelectedIndexChanged
        cbmodel.Text = ""
        datacat()
    End Sub

    Private Sub cbmodel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbmodel.SelectedIndexChanged
        sql.executequery("SELECT * FROM MODELS WHERE MODEL = '" & cbmodel.Text & "'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                txtvalue.Text = ctr("ID")
            Next
        Else
            txtvalue.Text = ""
        End If
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If cbaismt.Text = "" Or cbboardtype.Text = "" Or cbcategory.Text = "" Or cbmodel.Text = "" Or cbpaste.Text = "" _
           Or cbprocess.Text = "" Or cbseq.Text = "" Or txtboardpp.Text = "" Or txtdesc.Text = "" Or txtlcm.Text = "" _
           Or txtnoc.Text = "" Or txtoracleassem.Text = "" Or txtpcb.Text = "" Then

            MsgBox("FILL ALL REQUIRED DATA!!", vbCritical)
        Else
            'error trapping to identify FamBrd

            insertdata()
            sql.executequery("UPDATE MATRIX SET LCM = '" & txtlcm.Text & "' WHERE MODEL = '" & cbmodel.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            cleardata()


        End If

    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        cleardata()
        Me.Close()

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        add_brdtype_form.ShowDialog()
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        add_model_form.ShowDialog()
    End Sub

    Private Sub cbmodel_TextChanged(sender As Object, e As EventArgs) Handles cbmodel.TextChanged
        If cbmodel.Text <> "" Then
            sql.executequery("SELECT * FROM MODELS WHERE MODEL = '" & cbmodel.Text & "'")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctr As DataRow In sql.dbdt.Rows
                    txtvalue.Text = ctr("ID")
                Next
            Else
                txtvalue.Text = ""
            End If
        Else
            txtvalue.Text = ""
        End If
    End Sub
    Private Sub txtnoc_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtnoc.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub txtlcm_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtlcm.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub cbprocess_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbprocess.SelectedIndexChanged
        cbseq.Items.Clear()
        Dim cnt As Integer = 1
        If cbprocess.Text = "" Then
            cnt = 0
        Else
            For i As Integer = 1 To Len(cbprocess.Text)
                If Mid(cbprocess.Text, i, 1) = " " Or Mid(cbprocess.Text, i, 1) = "-" Then
                    cbseq.Items.Add(cnt)
                    cnt += 1
                End If
            Next
        End If

        If cnt = 1 Then
            cbseq.Items.Add(cnt)
        ElseIf cnt > 1 Then
            cbseq.Items.Add(cnt)
        End If
    End Sub

    Private Sub txtoracleassem_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtoracleassem.KeyPress
        If Asc(e.KeyChar) = 32 Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtboardpp_Leave(sender As Object, e As EventArgs) Handles txtboardpp.Leave
        Dim highval As Long = 0
        Dim val As Long = 0
        Dim cntval As Integer = 0
        Dim n() As Integer

        If cbmodel.SelectedIndex - 1 And txtboardpp.Text <> "" Then
            txtlcm.Text = 0
            sql.executequery("SELECT * FROM MATRIX WHERE MODEL = '" & cbmodel.Text & "';")
            If sql.hasexception = True Then Exit Sub
            ReDim n(sql.recordcount)
            If sql.recordcount > 0 Then
                For Each ctrmatrx As DataRow In sql.dbdt.Rows
                    val = ctrmatrx("PANEL_BRD")
                    n(cntval) = val
                    cntval = cntval + 1
                    If val > highval Then
                        highval = val
                    End If
                Next

                'loop to identify LCM
                Dim modulval As Integer = 0
                Dim recval As Integer = 0
                Dim valmod As Integer = 0
                Dim mainval As Integer = 0
                Dim brdval As Integer = 0
                If highval < txtboardpp.Text Then
                    highval = txtboardpp.Text
                    'brdval = txtboardpp.Text
                    For x As Integer = 1 To 1000
                        valmod = 0
                        For i As Integer = 0 To cntval - 1
                            recval = highval * x
                            ' modulval = recval Mod brdval
                            modulval = recval Mod n(i)
                            ' MsgBox(n(i))
                            valmod = valmod + modulval
                        Next
                        If valmod = 0 Then
                            mainval = recval
                            x = 1000
                        End If
                    Next
                Else
                    brdval = txtboardpp.Text
                    For x As Integer = 1 To 1000
                        valmod = 0
                        For i As Integer = 0 To cntval - 1
                            recval = highval * x
                            modulval = recval Mod brdval
                            valmod = valmod + modulval
                            modulval = recval Mod n(i)
                            ' MsgBox(n(i))
                            valmod = valmod + modulval
                        Next
                        If valmod = 0 Then
                            mainval = recval
                            x = 1000
                        End If
                    Next
                End If
                'updating of data

                txtlcm.Text = recval
            Else
                txtlcm.Text = txtboardpp.Text
            End If






        End If
    End Sub

    Private Sub txtboardpp_TextChanged(sender As Object, e As EventArgs) Handles txtboardpp.TextChanged

    End Sub
End Class