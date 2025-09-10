Public Class new_model_npi_form
    Public sql As New dataclass
    Private Sub LoadData()
        sql.executequery("SELECT * FROM MODELS WHERE PROMODEL ='" & cbcategory.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                cbmodel.Items.Add(ctr("MODEL").ToString)
            Next
        End If
    End Sub

    Private Sub save_input_data()
        sql.executequery("SELECT * FROM MODELS WHERE MODEL ='" & cbmodel.Text & "' AND PROMODEL='" & cbcategory.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            'Dim result As MsgBoxResult = MsgBox("Model Is Not Registered!!, Do You want To Register This data?", vbYesNo, Title:="Save/Input")
            'If result = MsgBoxResult.Yes Then
            '    sql.executequery("INSERT INTO MODELS (PROMODEL,MODEL,MODEL_TYPE)" & _
            '                     "Values('" & cbcategory.Text & "','" & cbmodel.Text & "','INACTIVE')")
            '    If sql.hasexception(True) Then Exit Sub
            MsgBox("Model Found!", vbInformation, Title:="Input Model")
            add_npi_form.txtmodel.Text = cbmodel.Text
            clears()
            Me.Hide()
            'End If
            'Else
            'add_npi_form.txtmodel.Text = cbmodel.Text
            'clears()
            'Me.Hide()
        Else
            MsgBox("Model is not Registered!!", vbCritical, Title:="ERROR!")
        End If
    End Sub

    Private Sub new_model_npi_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbmodel.Items.Clear()

    End Sub

    Private Sub cbcategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbcategory.SelectedIndexChanged
        cbmodel.Items.Clear()
        cbmodel.SelectedIndex = -1
        cbmodel.Text = ""
        LoadData()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        clears()
        Me.Hide()

    End Sub
    Private Sub clears()
        cbmodel.Text = ""
        cbmodel.Items.Clear()
        cbcategory.SelectedIndex = -1
    End Sub

    Private Sub btninput_save_Click(sender As Object, e As EventArgs) Handles btninput_save.Click
        save_input_data()
    End Sub
End Class