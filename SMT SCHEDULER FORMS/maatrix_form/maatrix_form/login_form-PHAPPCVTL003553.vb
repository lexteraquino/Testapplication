Imports System.Deployment.Application
Public Class login_form

    Public sql As New dataclass
    Public username As String
    Public password As String
    Public mopath As String
    Public loc As String

    Public logintime As String

    Private Sub UpdateACtiveDays()
        Dim dates As Date = Date.Now.ToShortDateString
        Dim intconv As Integer
        Dim dateconv As Date

        dates = Format(dates, "MMM/dd/yyyy")

        'dateconv = Format(dates,"MM/dd/yyyy")
        sql.executequery("SELECT * FROM USER_ACCOUNT")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctruser As DataRow In sql.dbdt.Rows
                dateconv = ctruser("date_time_login")
                intconv = DateDiff(DateInterval.Day, dateconv, dates)
                If intconv > 90 Then
                    sql.executequery("UPDATE USER_ACCOUNT SET status='INACTIVE'" & _
                                "WHERE userid='" & ctruser("userid") & "';")
                    If sql.hasexception(True) Then Exit Sub
                End If
                sql.executequery("UPDATE USER_ACCOUNT SET day_active='" & intconv & "'" & _
                                 "WHERE userid='" & ctruser("userid") & "';")
                If sql.hasexception(True) Then Exit Sub
            Next
        End If
    End Sub

    Private Sub login_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UpdateACtiveDays()
        Dim info As UpdateCheckInfo
        If ApplicationDeployment.IsNetworkDeployed Then
            Dim ad As ApplicationDeployment = ApplicationDeployment.CurrentDeployment
            Try
                info = ad.CheckForDetailedUpdate


                If info.UpdateAvailable Then
                    pbinfo.Visible = True
                Else
                    pbinfo.Visible = False
                End If
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        'Dim passval As String
        Dim dates As Date = Date.Now
        Dim intconv As Integer
        Dim strdate As String
        Try
            If cblocation.SelectedIndex = -1 Or cbuser.Text = "" Or txtpassword.Text = "" Then
                MsgBox("All Fields Are Required!!", vbCritical, Title:="LOG IN")
            Else
                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & cbuser.Text & "' AND location='" & cblocation.Text & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctr As DataRow In sql.dbdt.Rows

                        If txtpassword.Text = encrypt.decode(ctr("password")) Then
                            strdate = Format(dates, "MMM/dd/yyyy")
                            sql.executequery("UPDATE USER_ACCOUNT SET date_time_login='" & strdate & "'" & _
                               "WHERE userid='" & ctr("userid") & "';")
                            If sql.hasexception(True) Then Exit Sub
                            'refresh other account
                            sql.executequery("SELECT * FROM USER_ACCOUNT WHERE userid='" & ctr("userid") & "0" & "';")
                            If sql.hasexception(True) Then Exit Sub
                            If sql.recordcount > 0 Then
                                sql.executequery("UPDATE USER_ACCOUNT SET date_time_login='" & strdate & "'" & _
                               "WHERE userid='" & ctr("userid") & "0" & "';")
                            End If

                            If ctr("status").ToString.Trim = "ACTIVE" Then
                                MsgBox("WELCOME " & cbuser.Text, vbInformation, Title:="LOG IN")
                                username = cbuser.Text
                                password = txtpassword.Text
                                loc = cblocation.Text
                                logintime = Date.Now
                                cbuser.Text = ""
                                cblocation.SelectedIndex = -1
                                txtpassword.Text = ""
                                Me.Hide()
                                main_form.Show()
                            Else
                                MsgBox("User Is Inactive Contact Admin to Active!", MsgBoxStyle.Information, Title:="User")
                                cbuser.Text = ""
                                txtpassword.Text = ""

                            End If
                        Else
                            MsgBox("Wrong Username or Password", vbCritical, Title:="LOG IN")
                            txtpassword.Focus()
                            txtpassword.Text = ""
                        End If
                    Next
                Else
                    MsgBox("Wrong Username or Password", vbCritical, Title:="LOG IN")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical, Title:="EXCEPTION")
        End Try

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        If MsgBox("Do You Really Want To Exit Scheduler?", vbYesNo + MsgBoxStyle.Question, Title:="Exit") = vbYes Then
            End
        End If
    End Sub

    Private Sub cblocation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cblocation.SelectedIndexChanged
        cbuser.Items.Clear()
        cbuser.Text = ""
        txtpassword.Text = ""
        'sql.executequery("SELECT * FROM USER_ACCOUNT WHERE location ='" & cblocation.Text & "' AND status='ACTIVE' AND day_active < 91 ORDER BY username")
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE location ='" & cblocation.Text & "' ORDER BY username")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                cbuser.Items.Add(ctr("username"))
            Next
            If cblocation.Text = "LAGUNA" Then
                mopath = "\\phapplagstorage\MPC$\Customs\CUSTOM PMC\CUSTOM_MO"
            Else
                mopath = "\\phappcvtstorage\MPC$\PMC\ASP\PLANNERS\MO"
            End If
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)

    End Sub


    Private Sub txtpassword_TextChanged(sender As Object, e As EventArgs) Handles txtpassword.TextChanged

    End Sub

    Private Sub cbuser_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbuser.SelectedIndexChanged
        txtpassword.Text = ""
        txtpassword.Focus()
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim info As UpdateCheckInfo
        If ApplicationDeployment.IsNetworkDeployed Then
            Dim ad As ApplicationDeployment = ApplicationDeployment.CurrentDeployment
            Try
                info = ad.CheckForDetailedUpdate

                If info.UpdateAvailable Then
                    If MsgBox("New version is available. Would you like to update it now?", vbYesNo + MsgBoxStyle.Question, Title:="Update") = vbYes Then

                        ad.Update()

                        Application.Restart()

                    End If
                Else
                    MsgBox("You are Running The Latest Version!", MsgBoxStyle.Information, Title:="Update")
                End If
            Catch ex As Exception
                MsgBox("New Version of the application cant be downloaded this time plesed contact your administrator", MsgBoxStyle.Information, Title:="Update")
            End Try
        End If
    End Sub

    Private Sub LinkLabel1_MouseEnter(sender As Object, e As EventArgs) Handles LinkLabel1.MouseEnter
        LinkLabel1.LinkColor = Color.Blue
    End Sub

    Private Sub LinkLabel1_MouseLeave(sender As Object, e As EventArgs) Handles LinkLabel1.MouseLeave
        LinkLabel1.LinkColor = Color.ForestGreen
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
End Class