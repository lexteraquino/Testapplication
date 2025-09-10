Public Class edit_matrix_data
    Public sql As New dataclass
    Dim stroption As String

    Private Sub updatedata()
        If cboption.Text = "PRODCAT" Then
            sql.addparam("@value", txttype.Text)
            sql.executequery("UPDATE MODELS Set PROMODEL='" & txttype.Text & "'" & _
                            "WHERE ID='" & Form1.globmodels_id & "';")
            If sql.hasexception(True) Then Exit Sub
            MsgBox("SUCCESSFULLY UPDATED", vbInformation)
        Else
            sql.addparam("@value", txttype.Text)
            sql.executequery("UPDATE MATRIX Set " & stroption & "='" & txttype.Text & "'" & _
                            "WHERE NO_CODE='" & Form1.globalid & "';")
            If sql.hasexception(True) Then Exit Sub
            MsgBox("SUCCESSFULLY UPDATED", vbInformation)
        End If
    End Sub

    Private Sub edit_matrix_data_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'sql.executequery("SELECT MATRIX.NO_CODE,MODELS.ID,MODELS.PROMODEL,MATRIX.MODEL,MATRIX.BRD_TYPE,MATRIX.USAGE_ASSY_NO,MATRIX.ORACLE_ASSY,MATRIX.DESCRIPTION,MATRIX.PASTE_GLUE,MATRIX.NOC,MATRIX.PROCESS,MATRIX.SEQUENCE,MATRIX.LCM FROM MATRIX inner join MODELS on MATRIX.ID=MODELS.ID WHERE MODELS.PROMODEL ='" & Form1 & "';")
        'dgmain.DataSource = sql.dbdt
        cboption.SelectedIndex = -1
        txttype.Text = ""
    End Sub

    Private Sub cboption_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboption.SelectedIndexChanged
        Try
            stroption = cboption.Text
            If cboption.Text = "PRODCAT" Then
                stroption = "PROMODEL"
                sql.executequery("SELECT PROMODEL FROM MODELS WHERE ID ='" & Form1.globmodels_id & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount < 1 Then
                    MsgBox("NO DATA FOUND!!", vbCritical)
                Else
                    For Each ctr As DataRow In sql.dbdt.Rows
                        txttype.Text = ctr(stroption)
                    Next
                End If
            Else
                sql.executequery("SELECT * FROM MATRIX WHERE NO_CODE ='" & Form1.globalid & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount < 1 Then MsgBox("NO DATA FOUND!!", vbCritical)
                For Each ctr As DataRow In sql.dbdt.Rows
                    txttype.Text = ctr(stroption)
                Next
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnchange_Click(sender As Object, e As EventArgs) Handles btnchange.Click
        If MsgBox("Do You Really Want To Save the Changes?", vbYesNo + vbQuestion) = vbYes Then
            updatedata()
            txttype.Text = ""
            cboption.SelectedIndex = -1
        End If
    End Sub
    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.Close()
        txttype.Text = ""
        cboption.SelectedIndex = -1
        Form1.tslupdate.Enabled = False
        Form1.Enabled = True
        Form1.Show()
    End Sub
End Class