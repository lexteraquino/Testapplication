Public Class main_form
    Public sql As New dataclass
    Private Sub pbmatrix_Click(sender As Object, e As EventArgs) Handles pbmatrix.Click
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE matrix='ACCESS' AND username='" & login_form.username & "'  ;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            lblload.Visible = True
            lblload.Text = "Opening " & lblmatrix.Text.ToLower & " Please wait......"
            Form1.Show()
            lblload.Visible = False
        Else
            sql.executequery("SELECT * FROM USER_ACCOUNT WHERE matrix_view='ACCESS' AND username='" & login_form.username & "'  ;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                lblload.Visible = True
                lblload.Text = "Opening " & lblmatrix.Text.ToLower & " Please wait......"
                Form1.Show()
                lblload.Visible = False
            Else
                MsgBox("You Dont Have Access for this Form, Contact your administrator!", MsgBoxStyle.Exclamation, Title:="Matrix form")
            End If
        End If

    End Sub
    Private Sub pbdjmonitoring_Click(sender As Object, e As EventArgs) Handles pbdjmonitoring.Click
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND dj_monitoring_ppc='ACCESS';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            lblload.Visible = True
            lblload.Text = "Opening " & lbldjmonitoring.Text.ToLower & " Please wait......"
            dj_monitoring_report.Show()
            lblload.Visible = False

        Else
            sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND dj_monitoring_pmc='ACCESS';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                lblload.Visible = True
                lblload.Text = "Opening " & lbldjmonitoring.Text.ToLower & " Please wait......"
                dj_monitoring_report.Show()
                lblload.Visible = False

            Else
                MsgBox("You Dont Have Access for this Form, Contact your administrator!", MsgBoxStyle.Exclamation, Title:="Matrix form")
            End If

        End If


    End Sub

    Private Sub pbmatrix_MouseEnter(sender As Object, e As EventArgs) Handles pbmatrix.MouseEnter
        pbmatrix.BackColor = Color.DeepSkyBlue
        lblmatrix.ForeColor = Color.White
    End Sub

    Private Sub pbmatrix_MouseLeave(sender As Object, e As EventArgs) Handles pbmatrix.MouseLeave
        pbmatrix.BackColor = Color.FromArgb(48, 56, 79)
        lblmatrix.ForeColor = Color.Aqua

    End Sub

    Private Sub pbdjmonitoring_MouseEnter(sender As Object, e As EventArgs) Handles pbdjmonitoring.MouseEnter
        pbdjmonitoring.BackColor = Color.DeepSkyBlue
        lbldjmonitoring.ForeColor = Color.White
    End Sub
    Private Sub pbdjmonitoring_Mouseleave(sender As Object, e As EventArgs) Handles pbdjmonitoring.MouseLeave
        pbdjmonitoring.BackColor = Color.FromArgb(48, 56, 79)
        lbldjmonitoring.ForeColor = Color.Aqua
    End Sub

    Private Sub pblogout_Click(sender As Object, e As EventArgs) Handles pblogout.Click
        If MsgBox("Do You Really Want to Log-Out?", vbYesNo + vbQuestion, Title:="LOG OUT") = vbYes Then
            lblload.Text = "LOG OUT......."
            login_form.Close()
            Me.Close()
            User_Form.Close()
            Form1.Close()
            Loading_Plan_Form.Close()
            dj_monitoring_report.Close()
            Output_Monitoring_Form.Close()
            login_form.username = ""
            login_form.password = ""
            UPH_Form.Close()
            login_form.Show()
        End If
    End Sub

    Private Sub pblogout_MouseEnter(sender As Object, e As EventArgs) Handles pblogout.MouseEnter
        pblogout.BackColor = Color.DeepSkyBlue
        lbllogout.ForeColor = Color.White
    End Sub

    Private Sub pblogout_MouseLeave(sender As Object, e As EventArgs) Handles pblogout.MouseLeave
        pblogout.BackColor = Color.FromArgb(48, 56, 79)
        lbllogout.ForeColor = Color.Aqua
    End Sub
    Private Sub pbloadingplan_MouseEnter(sender As Object, e As EventArgs) Handles pbloadingplan.MouseEnter
        pbloadingplan.BackColor = Color.DeepSkyBlue
        lblloadingplan.ForeColor = Color.White
    End Sub

    Private Sub pbloadingplan_MouseLeave(sender As Object, e As EventArgs) Handles pbloadingplan.MouseLeave
        pbloadingplan.BackColor = Color.FromArgb(48, 56, 79)
        lblloadingplan.ForeColor = Color.Aqua
    End Sub

    Private Sub pbloadingplan_Click(sender As Object, e As EventArgs) Handles pbloadingplan.Click
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND loading_plan_ppc='ACCESS';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            lblload.Visible = True
            lblload.Text = "Opening " & lblloadingplan.Text.ToLower & " Please wait......"
            Loading_Plan_Form.Show()
            'Loading_Plan_Form.Activate()
            lblload.Visible = False

        Else
            sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND loading_plan_others='ACCESS';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                lblload.Visible = True
                lblload.Text = "Opening " & lblloadingplan.Text.ToLower & " Please wait......"
                Loading_Plan_Form.Show()
                lblload.Visible = False

            Else
                MsgBox("You Dont Have Access for this Form, Contact your administrator!", MsgBoxStyle.Exclamation, Title:="Matrix form")
            End If


        End If

    End Sub

    Private Sub pboutputmonitoring_Click(sender As Object, e As EventArgs) Handles pboutputmonitoring.Click
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND output_monitoring_edit='ACCESS';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            lblload.Visible = True
            lblload.Text = "Opening " & lbloutputmonitoring.Text.ToLower & " Please wait......"
            Output_Monitoring_Form.Show()
            lblload.Visible = False

        Else
            sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND output_monitoring_view='ACCESS';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                lblload.Visible = True
                lblload.Text = "Opening " & lbloutputmonitoring.Text.ToLower & " Please wait......"
                Output_Monitoring_Form.Show()
                lblload.Visible = False

            Else
                MsgBox("You Dont Have Access for this Form, Contact your administrator!", MsgBoxStyle.Exclamation, Title:="Matrix form")
            End If

        End If

    End Sub

    Private Sub pboutputmonitoring_MouseEnter(sender As Object, e As EventArgs) Handles pboutputmonitoring.MouseEnter
        pboutputmonitoring.BackColor = Color.DeepSkyBlue
        lbloutputmonitoring.ForeColor = Color.White
    End Sub

    Private Sub pboutputmonitoring_MouseLeave(sender As Object, e As EventArgs) Handles pboutputmonitoring.MouseLeave
        pboutputmonitoring.BackColor = Color.FromArgb(48, 56, 79)
        lbloutputmonitoring.ForeColor = Color.Aqua
    End Sub

    Private Sub pbuser_MouseEnter(sender As Object, e As EventArgs) Handles pbuser.MouseEnter
        pbuser.BackColor = Color.DeepSkyBlue
        lbluser.ForeColor = Color.White
    End Sub

    Private Sub pbuser_MouseLeave(sender As Object, e As EventArgs) Handles pbuser.MouseLeave
        pbuser.BackColor = Color.FromArgb(48, 56, 79)
        lbluser.ForeColor = Color.Aqua
    End Sub

    Private Sub pbuser_Click(sender As Object, e As EventArgs) Handles pbuser.Click
            lblload.Visible = True
            lblload.Text = "Opening " & lbluser.Text.ToLower & " Please wait......"
            User_Form.Show()
            lblload.Visible = False

    End Sub

    Private Sub main_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub pbuph_Click(sender As Object, e As EventArgs) Handles pbuph.Click
        lbluph.Visible = True
        lblload.Text = "Opening " & lblmatrix.Text.ToLower & " Please wait......"
        UPH_Form.Show()
        lblload.Visible = False
    End Sub

    Private Sub pbuph_MouseEnter(sender As Object, e As EventArgs) Handles pbuph.MouseEnter
        pbuph.BackColor = Color.DeepSkyBlue
        lbluph.ForeColor = Color.White
    End Sub

    Private Sub pbuph_MouseLeave(sender As Object, e As EventArgs) Handles pbuph.MouseLeave
        pbuph.BackColor = Color.FromArgb(48, 56, 79)
        lbluph.ForeColor = Color.Aqua
    End Sub
End Class