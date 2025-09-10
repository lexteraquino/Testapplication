Imports System.Data.SqlClient
Imports System.Deployment.Application

Public Class Splash_Screen

    Private Sub Splash_Screen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim dbcon As New SqlConnection("Server=EWDSQLD02;Database=PLANNING_SCHEDULER;user=svc_webapps;password=WebApps!123;Trusted_Connection=true")
            dbcon.Open()
            'Dim info As UpdateCheckInfo

            ''//update purposes
            'If ApplicationDeployment.IsNetworkDeployed Then
            '    Dim ad As ApplicationDeployment = ApplicationDeployment.CurrentDeployment
            '    Try
            '        info = ad.CheckForDetailedUpdate
            '    Catch ex As Exception

            '    End Try
            'End If

            'If ApplicationDeployment.IsNetworkDeployed Then
            '    Dim ad As ApplicationDeployment = ApplicationDeployment.CurrentDeployment
            '    Try
            '        info = ad.CheckForDetailedUpdate
            '        '
            '        'If MsgBox("New version is available. Would you like to update it now?", vbYesNo + MsgBoxStyle.Question, Title:="Update") = vbYes Then
            '        ad.Update()
            '        Application.Restart()

            '        'End If
            '        'Else
            '        ' MsgBox("You are Running The Latest Version!", MsgBoxStyle.Information, Title:="Update")
            '        'End If
            '    Catch ex As Exception
            '        MsgBox("New Version of the application cant be downloaded this time plesed contact your administrator", MsgBoxStyle.Information, Title:="Update")
            '    End Try
            'End If
            Timer1.Start()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, Title:="Database Connection")
            End
        End Try
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Panel1.Width += 3
        If Panel1.Width >= 599 Then
            Timer1.Stop()
            Me.Hide()
            login_form.Show()
        End If
    End Sub
End Class