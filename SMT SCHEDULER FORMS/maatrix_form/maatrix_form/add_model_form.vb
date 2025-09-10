Public Class add_model_form
    Public sql As New dataclass
    Dim val As String = "ACTIVE"

    Private Sub errortrap()
        If sql.hasexception(True) Then Exit Sub
    End Sub

    Private Sub params()
        sql.addparam("@type", cbproducttype.Text)
        sql.addparam("@model", cbmodel.Text)
        sql.addparam("@category", cbcategory.Text)
        sql.addparam("@id", txtid.Text)
        sql.addparam("@active", val)
    End Sub
    Private Sub selectid()
        sql.executequery("SELECT * FROM MODELS WHERE MODEL ='" & cbmodel.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each r As DataRow In sql.dbdt.Rows
                txtid.Text = r("ID")
                If cbmodel.Text <> "" Then
                    txtstatus.Text = r("MODEL_TYPE")
                    cbcategory.Text = r("PROCAT")
                End If
            Next
        End If
    End Sub

    Private Sub selectdata()
        cbmodel.Items.Clear()
        sql.executequery("SELECT * FROM MODELS WHERE PROMODEL ='" & cbproducttype.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each r As DataRow In sql.dbdt.Rows
                cbmodel.Items.Add(r("MODEL").ToString)
            Next
        End If
    End Sub

    Private Sub insertdata()
        sql.executequery("SELECT * FROM MODELS WHERE MODEL ='" & cbmodel.Text & "';")
        errortrap()
        If sql.recordcount = 0 Then
            params()
            sql.executequery("INSERT INTO MODELS(PROMODEL,PROCAT,MODEL,MODEL_TYPE) " & _
                             "VALUES(@type,@category,@model,@active);")
            errortrap()
            MsgBox("Model Added!", vbInformation)
            clears()
        ElseIf sql.recordcount > 0 Then
            'If MsgBox("Model is Already Included You Only need to Activate the Model do you want to Activate?", vbYesNo + vbQuestion) = vbYes Then
            'sql.executequery("UPDATE MODELS Set MODEL_TYPE = 'ACTIVATE' " & _
            '                  "WHERE MODEL ='" & cbmodel.Text & "';")
            'If sql.hasexception(True) Then Exit Sub
            sql.executequery("SELECT * FROM MODELS WHERE MODEL ='" & cbmodel.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each x As DataRow In sql.dbdt.Rows
                    txtstatus.Text = x("MODEL_TYPE").ToStrings
                Next
            End If
            'MsgBox("Model Is Now Active!", vbInformation)
            'End If
        Else
            MsgBox("Model already in Matrix", vbCritical)
        End If
    End Sub

    Private Sub updatedata()
        sql.executequery("SELECT MODEL FROM MODELS WHERE MODEL = '" & cbmodel.Text & "';")
        errortrap()
        If sql.recordcount > 0 Then
            sql.executequery("UPDATE MODELS Set PROMODEL='" & cbproducttype.Text & "', PROCAT='" & cbcategory.Text & "', MODEL_TYPE ='" & txtstatus.Text & "'" & _
                            "WHERE ID ='" & txtid.Text & "';")
            errortrap()
            MsgBox("Successfully Updated", vbInformation)
            clears()
        Else
            MsgBox("Cannot Update Model Is not Included in Matrix!!", vbCritical)
            clears()
        End If
    End Sub

    Private Sub selectprocat()
        If cbmodel.Text <> "" Then
            sql.executequery("SELECT PROCAT FROM MODELS WHERE MODEL ='" & cbmodel.Text & "';")
            errortrap()
            If sql.recordcount > 0 Then
                For Each r As DataRow In sql.dbdt.Rows
                    cbcategory.Text = r("PROCAT").ToString
                Next

            End If

        End If
    End Sub

    Private Sub clears()
        cbcategory.SelectedIndex = -1
        cbmodel.Text = ""
        txtid.Text = ""
        txtstatus.Text = ""
        cbproducttype.SelectedIndex = -1
    End Sub

    Private Sub add_model_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbmodel.Text = add_maatrix_form.cbmodel.Text
        cbproducttype.Text = add_maatrix_form.cbcategory.Text
        selectid()
        selectprocat()

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbproducttype.SelectedIndexChanged
        txtid.Text = ""
        selectdata()
        selectid()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If cbcategory.SelectedIndex <> -1 And cbproducttype.SelectedIndex <> -1 And cbmodel.Text <> "" Then
            insertdata()
        Else
            MsgBox("All Field Are Required To Fill!!", vbCritical)
        End If
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Close()
        clears()
    End Sub

    Private Sub cbmodel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbmodel.SelectedIndexChanged
        txtid.Text = ""
        selectid()
        selectprocat()
    End Sub

    Private Sub cbmodel_TextChanged(sender As Object, e As EventArgs) Handles cbmodel.TextChanged
        txtid.Text = ""
        selectid()
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If cbcategory.SelectedIndex > -1 And cbproducttype.SelectedIndex > -1 And cbmodel.Text <> "" Then
            If txtstatus.Text = "ACTIVE" Then
                If MsgBox("Do You Really Want To Update Changes?", vbYesNo + vbQuestion) = vbYes Then
                    updatedata()
                End If
            Else
                If MsgBox("Model Is Not Active, Do You Want To Active Model Before Updating?", vbYesNo + vbQuestion) = vbYes Then
                    txtstatus.Text = "ACTIVE"
                    updatedata()
                    If sql.hasexception(True) Then Exit Sub
                Else
                    updatedata()
                End If
            End If
        Else
            MsgBox("All Field Are Required To Fill!!", vbCritical)
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub
End Class