Public Class add_npi_form
    Public sql As New dataclass
    Public matrixid As String

    Private Sub LoadData()
        Dim splitdata() As String
        Dim cntresult As String
        Dim cnt As Integer = 0

        sql.executequery("SELECT DISTINCT ORACLE_ASSY FROM MATRIX  WHERE MODEL = '" & txtmodel.Text & "' Order by ORACLE_ASSY;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows

                For x As Integer = 1 To Len(Trim(ctr("ORACLE_ASSY")))
                    If Mid(Trim(ctr("ORACLE_ASSY")), x, 1) = "/" Then
                        cnt += 1
                    End If
                Next
                If cnt > 0 Then
                    splitdata = ctr("ORACLE_ASSY").split("/")
                    For i As Integer = 0 To splitdata.Length - 1
                        cbsubassy.Items.Add(splitdata(i))
                    Next
                Else
                    cbsubassy.Items.Add(ctr("ORACLE_ASSY").ToString)
                End If
                'matrixid = ctr("NO_CODE")
                cnt = 0
            Next
        End If
    End Sub
    Private Sub clears()
        txtmodel.Text = ""
        txtremarks.Text = ""
        txtsubdj.Text = ""
        txtsubqty.Text = ""
        txttladj.Text = ""
        txttlaqty.Text = ""
        cbsubassy.Text = ""
        cbsubassy.Items.Clear()
    End Sub

    Private Sub compares()
        Dim id, prod, model, tladj, tlaqty, subdj, subqty, subassy, description, status, remarks, dates, msl, promod, process, procat, modeltype, combined As String
        'sql.executequery("SELECT TOP 1* FROM MATRIX WHERE MODEL='" & txtmodel.Text & "' AND ORACLE_ASSY='" & cbsubassy.Text & "';")
        sql.executequery("SELECT TOP 1* FROM MATRIX WHERE MODEL='" & txtmodel.Text & "' AND ORACLE_ASSY LIKE '%" & cbsubassy.Text & "%';")
        'sql.executequery("SELECT TOP 1* FROM MATRIX WHERE MODEL='" & txtmodel.Text & "' AND CONTAINS(ORACLE_ASSY,'" & cbsubassy.Text & "');")
        'sql.executequery("SELECT TOP 1* FROM MATRIX WHERE MODEL='" & txtmodel.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT TOP 1* FROM MODELS WHERE MODEL='" & txtmodel.Text & "';")
                If sql.hasexception(True) Then Exit Sub
                For Each q As DataRow In sql.dbdt.Rows
                    id = q("ID").ToString
                    prod = "SI00AI"
                    model = ctr("MODEL").ToString
                    tladj = txttladj.Text
                    tlaqty = txttlaqty.Text
                    subdj = txtsubdj.Text
                    subqty = txtsubqty.Text
                    subassy = cbsubassy.Text
                    description = ctr("DESCRIPTION").ToString
                    status = "Unreleased"
                    remarks = txtremarks.Text
                    dates = Date.Now
                    msl = "MSL FOUND"
                    promod = q("PROMODEL").ToString
                    process = ctr("PROCESS").ToString
                    procat = q("PROCAT").ToString
                    modeltype = q("MODEL_TYPE")
                    combined = model & "\" & tladj & "\" & subassy & "\" & subdj

                    Dim datemod As String = Format(Date.Now, "MMM/dd/yyyy hh:mm tt")

                    'Identify if Already Added
                    sql.executequery("SELECT * FROM IMPORTED WHERE SUB_DJ='" & txtsubdj.Text & "' AND ASSY_LEVEL='" & cbsubassy.Text & "'")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        sql.executequery("SELECT * FROM IMPORTED WHERE SUB_DJ='" & txtsubdj.Text & "' AND MODEL='" & txtmodel.Text & "'")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount = 0 Then
                            sql.executequery("INSERT INTO IMPORTED(MODEL,TLA_DJ,TLA_QTY,SUB_DJ,SUB_QTY,ASSY_LEVEL,DESCRIPTION,DJ_STATUS,REMARKS,DATE_RELEASED,MSL_STATUS,DATE_MODIFIED,MODEL_TYPE,PROCESS_TYPE,PROMODEL,PMC_NAME,ACTIVE,SET_ID)" & _
                                     "VALUES('" & model & "','" & tladj & "','" & tlaqty & "','" & subdj & "','" & subqty & "','" & subassy & "','" & description & "'," & _
                                     "'" & status & "','" & remarks & "','" & dates & "','" & msl & "','" & datemod & "','" & promod & "','" & process & "','" & procat & "','" & login_form.username & "','" & modeltype & "','1');")
                            If sql.hasexception(True) Then Exit Sub
                        Else
                            MsgBox("Data Already Imported!", MsgBoxStyle.Information, Title:="IMPORT")
                        End If
                    Else
                        sql.executequery("INSERT INTO IMPORTED(MODEL,TLA_DJ,TLA_QTY,SUB_DJ,SUB_QTY,ASSY_LEVEL,DESCRIPTION,DJ_STATUS,REMARKS,DATE_RELEASED,MSL_STATUS,DATE_MODIFIED,MODEL_TYPE,PROCESS_TYPE,PROMODEL,PMC_NAME,ACTIVE,SET_ID)" & _
                                     "VALUES('" & model & "','" & tladj & "','" & tlaqty & "','" & subdj & "','" & subqty & "','" & subassy & "','" & description & "'," & _
                                     "'" & status & "','" & remarks & "','" & dates & "','" & msl & "','" & datemod & "','" & promod & "','" & process & "','" & procat & "','" & login_form.username & "','" & modeltype & "','1');")
                        If sql.hasexception(True) Then Exit Sub
                    End If


                    'insert to imported Database
                    'sql.executequery("INSERT INTO IMPORTED(MODEL,TLA_DJ,TLA_QTY,SUB_DJ,SUB_QTY,ASSY_LEVEL,DESCRIPTION,DJ_STATUS,REMARKS,DATE_RELEASED,MSL_STATUS,DATE_MODIFIED,MODEL_TYPE,PROCESS_TYPE,PROMODEL,PMC_NAME,ACTIVE,SET_ID)" & _
                    '                 "VALUES('" & model & "','" & tladj & "','" & tlaqty & "','" & subdj & "','" & subqty & "','" & subassy & "','" & description & "'," & _
                    '                 "'" & status & "','" & remarks & "','" & dates & "','" & msl & "','" & Date.Now & "','" & promod & "','" & process & "','" & procat & "','" & login_form.username & "','" & modeltype & "','1');")
                    'If sql.hasexception(True) Then Exit Sub

                    sql.executequery("SELECT * FROM IMPORTED WHERE SUB_DJ='" & txtsubdj.Text & "';")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        For Each ctrimport As DataRow In sql.dbdt.Rows
                            sql.executequery("INSERT INTO LISTING_REPORT_TEST(ID_Models,prod,model,tla_dj,tla_qty,dj_no,start_qty,assy_no,Description,status,remarks,datemodified,MSLStatus,protypemodel,sessionID,combined,username,ID_IMPORTED)" & _
                            "VALUES('" & id & "','" & prod & "','" & model & "','" & tladj & "','" & tlaqty & "','" & subdj & "','" & subqty & "','" & subassy & "','" & description & "','" & status & "','" & remarks & "','" & dates & "','" & msl & "','" & promod & "','newadd','" & combined & "'," & _
                            "'" & login_form.username & "','" & ctrimport("ID_CODE") & "');")
                            If sql.hasexception(True) Then Exit Sub
                        Next
                    End If





                    'sql.executequery("SELECT TOP 1* FROM LISTING_REPORT_TEST WHERE combined='" & combined & "';")
                    'If sql.hasexception(True) Then Exit Sub
                    'For Each x As DataRow In sql.dbdt.Rows
                    '    dj_monitoring_report.table.Rows.Add(x("ID_IMPORTED"), "SI00AI", ctr("MODEL"), txttladj.Text, txttlaqty.Text, txtsubdj.Text, txtsubqty.Text, _
                    '                                         cbsubassy.Text, ctr("DESCRIPTION"), "Unreleased", txtremarks.Text, Date.Now.ToShortDateString.ToString, "MSL FOUND", _
                    '                                         "", q("PROMODEL"), ctr("PROCESS"), q("PROCAT"), "", "ACTIVE", x("ID"), x("sessionID"))
                    'Next
                Next
            Next

            Me.Hide()
            clears()
            dj_monitoring_report.LoadImportAll()
        Else
            MsgBox("The Model or Sub Assy is Not Included in Matrix!!", vbOK + vbCritical, Title:="Error Saving!!")
        End If
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        new_model_npi_form.ShowDialog()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.Hide()
        clears()
    End Sub

    Private Sub txtmodel_TextChanged(sender As Object, e As EventArgs) Handles txtmodel.TextChanged
        cbsubassy.Items.Clear()
        LoadData()
    End Sub

    Private Sub add_npi_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbsubassy.Items.Clear()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim vallen As Integer
        vallen = Len(cbsubassy.Text)
        If txtmodel.Text <> "" And txtremarks.Text <> "" And txtsubdj.Text <> "" And txtsubqty.Text <> "" And txttladj.Text <> "" And txttlaqty.Text <> "" And cbsubassy.Text <> "" Then
            If vallen = 15 Then
                compares()
                clears()
            Else
                MsgBox("Oracle assy cannot identify!!", vbCritical)
            End If
        Else
            MsgBox("All Fields Are Required!", vbCritical, Title:="Error!")
        End If
    End Sub
    Private Sub txttlaqty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txttlaqty.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then

            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub
    Private Sub txtsubqty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtsubqty.KeyPress
        If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        add_maatrix_form.ShowDialog()
    End Sub

    Private Sub cbsubassy_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cbsubassy.KeyPress
        If Asc(e.KeyChar) = 32 Then
            e.Handled = True
        End If
    End Sub

    Private Sub cbsubassy_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbsubassy.SelectedIndexChanged

    End Sub

    Private Sub txttlaqty_TextChanged(sender As Object, e As EventArgs) Handles txttlaqty.TextChanged

    End Sub
End Class