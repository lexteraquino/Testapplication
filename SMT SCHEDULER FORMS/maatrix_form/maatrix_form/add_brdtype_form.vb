Public Class add_brdtype_form
    Public sql As New dataclass

    Private Sub params()
        sql.addparam("@type", cbtype.Text)
        sql.addparam("@brdtype", txtboardtype.Text)
    End Sub

    Private Sub insert_brd()
        sql.executequery("SELECT * FROM BOARD_ASSY_TYPE WHERE BRD_TYPE ='" & txtboardtype.Text & "';")
        If sql.recordcount = 0 Then
            params()
            sql.executequery("INSERT INTO BOARD_ASSY_TYPE(TYPE,BRD_TYPE) " & _
                             " VALUES(@type,@brdtype);")
            If sql.hasexception(True) Then Exit Sub
            MsgBox("Data Successfully Added", vbInformation)
        Else
            MsgBox("Data Is Already Included!", vbInformation)
        End If
    End Sub

    Private Sub add_brdtype_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtboardtype.Text = add_maatrix_form.cbboardtype.Text
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If cbtype.Text = "" Or txtboardtype.Text = "" Then
            MsgBox("All Data Is Required To Fill!!", vbCritical)
        Else
            insert_brd()
            add_maatrix_form.cbboardtype.Text = txtboardtype.Text
        End If
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Close()
        add_maatrix_form.Show()
    End Sub
End Class