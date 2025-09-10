Imports System.Data.SqlClient
Public Class Splash_Screen

    Private Sub Splash_Screen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim dbcon As New SqlConnection("Server=EWDSQLD02;Database=PLANNING_SCHEDULER;user=svc_webapps;password=WebApps!123;Trusted_Connection=true")
            dbcon.Open()
            Timer1.Start()
        Catch ex As Exception
            MsgBox("No Connection With the Server, Conctact Your System Administrator", MsgBoxStyle.Critical, Title:="Database Connection")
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