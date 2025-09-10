Imports System.Data.SqlClient
Public Class dataclass
    Private dbcon As New SqlConnection("Server=EWDSQLD02;Database=PLANNING_SCHEDULER;user=svc_webapps;password=WebApps!123;Trusted_Connection=true")
    Private dbcmd As SqlCommand
    'Public dbcmd As SqlCommand
    'Public sqlreader As SqlDataReader

    'DB DATA
    Public dbda As SqlDataAdapter
    Public dbdt As DataTable

    'Query parameters
    Public params As New List(Of SqlParameter)

    'Query statistics
    Public recordcount As Integer
    Public exception As String

    Public Sub New()
    End Sub

    'allow connection overdrive
    Public Sub New(connectionstring As String)
        dbcon = New SqlConnection(connectionstring)
    End Sub

    'excecute query
    Public Sub executequery(query As String, Optional returnid As Boolean = False)
        'reset query
        recordcount = 0
        exception = ""

        Try
            dbcon.Open()

            'create database command
            dbcmd = New SqlCommand(query, dbcon)
            'load params into DB command
            params.ForEach(Sub(p) dbcmd.Parameters.Add(p))
            'clear params list
            params.Clear()

            'execute command & fill data set
            dbdt = New DataTable
            dbda = New SqlDataAdapter(dbcmd)
            recordcount = dbda.Fill(dbdt)
            'identify last value 
            If returnid = True Then
                Dim returnquery As String = "SELECT @@identity as lastid;"
                dbcmd = New SqlCommand(returnquery, dbcon)
                dbdt = New DataTable
                dbda = New SqlDataAdapter(dbcmd)
                recordcount = dbda.Fill(dbdt)
            End If
        Catch ex As Exception
            'capture error
            exception = "EXEC QUERY ERROR:" & vbNewLine & ex.Message
        Finally
            'closed connection
            If dbcon.State = ConnectionState.Open Then dbcon.Close()
        End Try
    End Sub

    'ADD PARAMS
    Public Sub addparam(name As String, value As Object)
        Dim newparam As New SqlParameter(name, value)
        params.Add(newparam)
    End Sub

    'error checking
    Public Function hasexception(Optional report As Boolean = False) As Boolean
        If String.IsNullOrEmpty(exception) Then Return False
        If report = True Then MsgBox(exception, MsgBoxStyle.Critical, "EXCEPTION")
        Return True
    End Function
End Class
