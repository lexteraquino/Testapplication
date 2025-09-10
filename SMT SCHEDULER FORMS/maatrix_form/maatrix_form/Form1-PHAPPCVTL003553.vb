Imports System.Linq
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports Microsoft.Office.Core
Imports Excel = Microsoft.Office.Interop.Excel
Imports ExcelAutoFormat = Microsoft.Office.Interop.Excel.XlRangeAutoFormat
Imports Microsoft.Office.Interop
Imports System.IO
Imports System.Xml.XPath
Imports System.Data
Imports System.Xml


Public Class Form1
    Dim val As String
    Public sql As New dataclass
    Public globalid As Integer
    Public globmodels_id As Integer
    Public datenow As String = Date.Now().Day.ToString + "_" + Date.Now().Month.ToString + "_" + Date.Now().Year.ToString
    Dim val1 As String = "INACTIVE"

    ' sub to call
    Public Sub datagrid()
        sql.executequery("SELECT MATRIX.NO_CODE,MODELS.ID,MODELS.PROMODEL,MATRIX.MODEL,MATRIX.BRD_TYPE,MATRIX.USAGE_ASSY_NO,MATRIX.ORACLE_ASSY,MATRIX.DESCRIPTION,MATRIX.PASTE_GLUE,MATRIX.NOC,MATRIX.PROCESS,MATRIX.SEQUENCE,MATRIX.LCM,MATRIX.ORACLE_PCB_PART_NO,MATRIX.PROCESS_TYPE,MODELS.MODEL_TYPE,MATRIX.PANEL_BRD FROM MATRIX inner join MODELS on MATRIX.ID=MODELS.ID;")

        'error if has
        If sql.hasexception(True) Then Exit Sub
        'captured data
        dgmain.DataSource = sql.dbdt
        'For Each row As DataGridViewRow In dgmain.Rows
        '    On Error Resume Next
        '    If row.Cells(15).Value = "INACTIVE" Then
        '        row.DefaultCellStyle.ForeColor = Color.DarkBlue
        '    Else
        '        row.DefaultCellStyle.ForeColor = Color.Black
        '    End If
        'Next
        dgmain.Columns(0).Visible = False
        dgmain.Columns(1).Visible = False


    End Sub

    Private Sub filteredval()
        If tscbsearchby.SelectedIndex <> -1 Then
            If tscbsearchby.Text = "MODEL" Then
                sql.executequery("SELECT MATRIX.NO_CODE,MODELS.ID,MODELS.PROMODEL,MATRIX.MODEL,MATRIX.BRD_TYPE,MATRIX.USAGE_ASSY_NO,MATRIX.ORACLE_ASSY,MATRIX.DESCRIPTION,MATRIX.PASTE_GLUE,MATRIX.NOC,MATRIX.PROCESS,MATRIX.SEQUENCE,MATRIX.LCM,MATRIX.ORACLE_PCB_PART_NO,MATRIX.PROCESS_TYPE,MODELS.MODEL_TYPE,MATRIX.PANEL_BRD FROM MATRIX inner join MODELS on MATRIX.ID=MODELS.ID " & _
                                 "WHERE MODELS." & tscbsearchby.Text & " LIKE '%" & tstsearch.Text & "%';")
                If sql.hasexception(True) Then Exit Sub
                dgmain.DataSource = sql.dbdt
                dgmain.Columns(0).Visible = False
                dgmain.Columns(1).Visible = False
        Else
                sql.executequery("SELECT MATRIX.NO_CODE,MODELS.ID,MODELS.PROMODEL,MATRIX.MODEL,MATRIX.BRD_TYPE,MATRIX.USAGE_ASSY_NO,MATRIX.ORACLE_ASSY,MATRIX.DESCRIPTION,MATRIX.PASTE_GLUE,MATRIX.NOC,MATRIX.PROCESS,MATRIX.SEQUENCE,MATRIX.LCM,MATRIX.ORACLE_PCB_PART_NO,MATRIX.PROCESS_TYPE,MODELS.MODEL_TYPE,MATRIX.PANEL_BRD FROM MATRIX inner join MODELS on MATRIX.ID=MODELS.ID " & _
                             "WHERE MATRIX." & tscbsearchby.Text & " LIKE '%" & tstsearch.Text & "%';")
            If sql.hasexception(True) Then Exit Sub
                dgmain.DataSource = sql.dbdt
                dgmain.Columns(0).Visible = False
                dgmain.Columns(1).Visible = False
        End If
        End If
    End Sub

    Private Sub datagridtest()
        'sql.executequery("SELECT * FROM MODELS")
        sql.executequery("SELECT MODEL FROM MATRIX")
        dgmain.DataSource = sql.dbdt
    End Sub

    Private Sub getid(formid As Integer)

        sql.addparam("@getid", formid)
        sql.executequery("SELECT TOP 1 * FROM MATRIX WHERE NO_CODE = @getid;")

        If sql.recordcount > 0 Then Exit Sub

        For Each ctr As DataRow In sql.dbdt.Rows
            txtnocid.Text = ctr("NO_CODE")
        Next

    End Sub

    Private Sub deletedata()
        sql.executequery("DELETE FROM MATRIX WHERE NO_CODE ='" & globalid & "';")
        If sql.hasexception(True) Then Exit Sub
        MsgBox("Data Successfully Deleted!!", vbInformation)
    End Sub
    Public Sub category()
        sql.executequery("SELECT MATRIX.NO_CODE,MODELS.ID,MODELS.PROMODEL,MATRIX.MODEL,MATRIX.BRD_TYPE,MATRIX.USAGE_ASSY_NO,MATRIX.ORACLE_ASSY,MATRIX.DESCRIPTION,MATRIX.PASTE_GLUE,MATRIX.NOC,MATRIX.PROCESS,MATRIX.SEQUENCE,MATRIX.LCM,MATRIX.ORACLE_PCB_PART_NO,MATRIX.PROCESS_TYPE,MODELS.MODEL_TYPE,MATRIX.PANEL_BRD FROM MATRIX inner join MODELS on MATRIX.ID=MODELS.ID WHERE MODELS.PROMODEL ='" & val & "';")
        dgmain.DataSource = sql.dbdt
        For Each row As DataGridViewRow In dgmain.Rows
            On Error Resume Next
            If row.Cells(15).Value = "INACTIVE" Then
                row.DefaultCellStyle.ForeColor = Color.DarkBlue
            Else
                row.DefaultCellStyle.ForeColor = Color.Black
            End If
        Next
    End Sub
    Private Sub SaveGridToExcel()
        'Dim DGV As New DataGridView
        Dim formatrange As Excel.Range
        Dim dates As Date = Date.Now
        Dim dateconv As String = Format(dates, "MM-dd-yyyy")
        If dgmain.Rows.Count > 0 Then
            Dim filename As String = "MATRIX As Of " & dateconv
            Dim SV As SaveFileDialog = New SaveFileDialog()
            SV.FileName = filename
            SV.Filter = "EXCEL FILES|*.xlsx;*.xls"
            Dim result As DialogResult = SV.ShowDialog()

            If result = DialogResult.OK Then
                dgmain.Cursor = Cursors.AppStarting
                tslexport.Text = "EXPORTING....."

                filename = SV.FileName
                Dim multiselect As Boolean = dgmain.MultiSelect
                dgmain.MultiSelect = True
                dgmain.SelectAll()
                dgmain.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText
                Clipboard.SetDataObject(dgmain.GetClipboardContent())
                Dim results = System.Convert.ToString(Clipboard.GetData(DataFormats.Text))
                dgmain.ClearSelection()
                dgmain.MultiSelect = multiselect
                Dim XCELAPP As Microsoft.Office.Interop.Excel.Application = Nothing
                Dim XWORKBOOK As Microsoft.Office.Interop.Excel.Workbook = Nothing
                Dim XSHEET As Microsoft.Office.Interop.Excel.Worksheet = Nothing
                Dim misValue As Object = System.Reflection.Missing.Value
                XCELAPP = New Excel.Application()
                XWORKBOOK = XCELAPP.Workbooks.Add(misValue)
                'XSHEET.Columns.Width = 20

                XCELAPP.DisplayAlerts = False
                XCELAPP.Visible = False
                XSHEET = XWORKBOOK.ActiveSheet
                XSHEET.Paste()
                'formatting 
                For x As Integer = 1 To 13
                    formatrange = XSHEET.Columns(x)
                    formatrange.ColumnWidth = 20
                Next
                'formatrange = XSHEET.Rows(1)
                'formatrange.Font.Background = Color.Blue

                XWORKBOOK.SaveAs(filename, Excel.XlFileFormat.xlOpenXMLWorkbook)
                XWORKBOOK.Close(False)
                XCELAPP.Quit()

                MsgBox("Exporting Done!", MsgBoxStyle.Information, Title:="Export")
                Process.Start(SV.FileName)

                Try
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(XSHEET)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(XWORKBOOK)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(XCELAPP)
                Catch
                End Try
            End If
        End If
    End Sub

    Private Sub exportdata5()
        Dim xlapp As Excel.Application
        Dim xlwrkbook As Excel.Workbook
        Dim xlwrksheet As Excel.Worksheet
        Dim misvalue As Object = System.Reflection.Missing.Value
        Dim filename As String = "MATRIX_DATA_AS_OF_" + datenow
        Dim formatrange As Excel.Range
        Dim SV As SaveFileDialog = New SaveFileDialog()
        SV.FileName = filename
        SV.Filter = "EXCEL FILES|*.xlsx;*.xls"
        Dim result As DialogResult = SV.ShowDialog()
        Dim record As Integer
        Try

            If result = DialogResult.OK Then
                tslabel1.Text = "Exporting......."
                xlapp = New Excel.Application
                xlwrkbook = xlapp.Workbooks.Add(misvalue)
                xlwrksheet = xlwrkbook.Sheets("Sheet1")

                filename = SV.FileName
                For i As Integer = 0 To dgmain.Rows.Count - 2
                    For j As Integer = 2 To dgmain.ColumnCount - 1
                        xlwrksheet.Cells(i + 1, j + 1) = dgmain(j, i).Value.ToString
                        record = i
                    Next
                Next

                'FORMATS

                For t As Integer = 1 To 2
                    formatrange = xlwrksheet.Columns(1)
                    formatrange.Delete()
                Next
                formatrange = xlwrksheet.Rows(1)
                formatrange.Insert()
                ' rows value
                formatrange = xlwrksheet.Cells(1, 1)
                formatrange.Value = "MODEL CATEGORY"
                formatrange = xlwrksheet.Cells(1, 2)
                formatrange.Value = "MODEL"
                formatrange = xlwrksheet.Cells(1, 3)
                formatrange.Value = "BRD_TYPE"
                formatrange = xlwrksheet.Cells(1, 4)
                formatrange.Value = "USAGE ASSY NO"
                formatrange = xlwrksheet.Cells(1, 5)
                formatrange.Value = "ORACLE ASSY NO"
                formatrange = xlwrksheet.Cells(1, 6)
                formatrange.Value = "DESCRIPTION"
                formatrange = xlwrksheet.Cells(1, 7)
                formatrange.Value = "PASTE_GLUE"
                formatrange = xlwrksheet.Cells(1, 8)
                formatrange.Value = "NOC"
                formatrange = xlwrksheet.Cells(1, 9)
                formatrange.Value = "PROCESS"
                formatrange = xlwrksheet.Cells(1, 10)
                formatrange.Value = "SEQUENCE"
                formatrange = xlwrksheet.Cells(1, 11)
                formatrange.Value = "LCM"
                formatrange = xlwrksheet.Cells(1, 12)
                formatrange.Value = "PCB PART NO"
                formatrange = xlwrksheet.Cells(1, 13)
                formatrange.Value = "PROCESS TYPE"
                formatrange = xlwrksheet.Cells(1, 14)
                formatrange.Value = "STATUS"
                formatrange = xlwrksheet.Cells(1, 14)
                formatrange.Value = "BRD_PANEL"

                'formatrange = xlwrksheet.Range(record, 13)


                xlwrksheet.SaveAs(filename)
                xlwrkbook.Close()
                xlapp.Quit()

                releasedobject(xlapp)
                releasedobject(xlwrksheet)
                releasedobject(xlwrkbook)
                MsgBox("SUCCESSFULLY IMPORTED", vbInformation)
            End If
        Catch ex As Exception
            MessageBox.Show("Failed to save !!!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

    End Sub

    Private Sub releasedobject(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        End Try
        GC.Collect()
    End Sub

    Public Sub AccessUser()
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE matrix_view='ACCESS' AND username='" & login_form.username & "';")
        If sql.recordcount > 0 Then
            tsladdnew.Visible = False
            tsldelete.Visible = False
            tslupdate.Visible = False
            dgmain.ContextMenuStrip = ContextMenuStrip2

        End If
    End Sub

    'form user
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AccessUser()
        datagrid()
        'txtnocid.Text = Date.Now().Day


        'datagridtest()
    End Sub
    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs)
        add_maatrix_form.ShowDialog()
    End Sub

    Private Sub ToolStripSplitButton1_ButtonClick(sender As Object, e As EventArgs) Handles ToolStripSplitButton1.ButtonClick
        'mainform.Show()
        datagrid()
    End Sub

    Private Sub ASPToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ASPToolStripMenuItem.Click
        val = "ASP"
        category()
    End Sub

    Private Sub DCDCToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DCDCToolStripMenuItem.Click
        val = "DCDC"
        category()
    End Sub

    Private Sub CUSTOMToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CUSTOMToolStripMenuItem.Click
        val = "CUSTOM"
        category()

    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick
        Try

        Dim index As Integer
        index = e.RowIndex
        Dim selectedrow As DataGridViewRow
        selectedrow = dgmain.Rows(index)
        txtnocid.Text = selectedrow.Cells(0).Value
        globalid = selectedrow.Cells(0).Value
        globmodels_id = selectedrow.Cells(1).Value
            tslupdate.Enabled = True
            tsldelete.Enabled = True
        Catch ex As Exception
            'MsgBox("Click On Cell Value!!", vbCritical)
        End Try
    End Sub

    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        sql.executequery("SELECT MATRIX.NO_CODE,MODELS.ID,MODELS.PROMODEL,MATRIX.MODEL,MATRIX.BRD_TYPE,MATRIX.USAGE_ASSY_NO,MATRIX.ORACLE_ASSY,MATRIX.DESCRIPTION,MATRIX.PASTE_GLUE,MATRIX.NOC,MATRIX.PROCESS,MATRIX.SEQUENCE,MATRIX.LCM,MATRIX.ORACLE_PCB_PART_NO,MATRIX.PROCESS_TYPE FROM MATRIX inner join MODELS on MATRIX.ID=MODELS.ID WHERE MODELS.MODEL ='" & TextBox1.Text & "';")
        'sql.executequery("SELECT MODEL,ID FROM MATRIX WHERE MODEL = '" & TextBox1.Text & "'")
        dgmain.DataSource = sql.dbdt

    End Sub
    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs)
        edit_matrix_data.ShowDialog()
    End Sub
    Private Sub tsdelete_Click(sender As Object, e As EventArgs)
        If MsgBox("DO you Really Want To Delete The Selected Data?", vbYesNo + vbQuestion) = vbYes Then
            deletedata()
            datagrid()
            tslupdate.Enabled = False
        End If
    End Sub

    Private Sub ToolStripButton4_Click(sender As Object, e As EventArgs)
        datagrid()
    End Sub

    Private Sub ToolStripButton5_Click(sender As Object, e As EventArgs)
        'exportdata3()
        'exportdata4()
        'SaveGridToExcel()
        exportdata5()
        tslabel1.Text = "Ready"
    End Sub

    Private Sub tsmain_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles tsmain.ItemClicked

    End Sub


    Private Sub AddNewToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddNewToolStripMenuItem.Click
        tsladdnew.PerformClick()
    End Sub

    Private Sub DeleteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteToolStripMenuItem.Click
        tsldelete.PerformClick()
    End Sub

    Private Sub UpdateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UpdateToolStripMenuItem.Click
        tslupdate.PerformClick()
    End Sub

    Private Sub dgmain_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgmain.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub
    Private Sub tsladdnew_MouseEnter(sender As Object, e As EventArgs) Handles tsladdnew.MouseEnter
       
        tsladdnew.BackColor = Color.DeepSkyBlue
        tsladdnew.ForeColor = Color.White
    End Sub

    Private Sub tsladdnew_MouseLeave(sender As Object, e As EventArgs) Handles tsladdnew.MouseLeave
        tsladdnew.BackColor = Color.LightGray
        tsladdnew.ForeColor = Color.Black
    End Sub

    Private Sub tsladdnew_Click(sender As Object, e As EventArgs) Handles tsladdnew.Click
        add_maatrix_form.ShowDialog()
    End Sub

    Private Sub tslupdate_MouseEnter(sender As Object, e As EventArgs) Handles tslupdate.MouseEnter
        tslupdate.BackColor = Color.DeepSkyBlue
        tslupdate.ForeColor = Color.White
    End Sub

    Private Sub tslupdate_MouseLeave(sender As Object, e As EventArgs) Handles tslupdate.MouseLeave
        tslupdate.BackColor = Color.LightGray
        tslupdate.ForeColor = Color.Black
    End Sub

    Private Sub tslupdate_Click(sender As Object, e As EventArgs) Handles tslupdate.Click
        edit_matrix_data.ShowDialog()
    End Sub

    Private Sub tsldelete_MouseEnter(sender As Object, e As EventArgs) Handles tsldelete.MouseEnter
        tsldelete.BackColor = Color.DeepSkyBlue
        tsldelete.ForeColor = Color.White
    End Sub

    Private Sub tsldelete_MouseLeave(sender As Object, e As EventArgs) Handles tsldelete.MouseLeave
        tsldelete.BackColor = Color.LightGray
        tsldelete.ForeColor = Color.Black
    End Sub

    Private Sub tsldelete_Click(sender As Object, e As EventArgs) Handles tsldelete.Click
        If MsgBox("DO you Really Want To Delete The Selected Data?", vbYesNo + vbQuestion) = vbYes Then
            deletedata()
            datagrid()
            tsldelete.Enabled = False
        End If
    End Sub

    Private Sub tslrefresh_MouseEnter(sender As Object, e As EventArgs) Handles tslrefresh.MouseEnter
        tslrefresh.BackColor = Color.DeepSkyBlue
        tslrefresh.ForeColor = Color.White
    End Sub

    Private Sub tslrefresh_MouseLeave(sender As Object, e As EventArgs) Handles tslrefresh.MouseLeave
        tslrefresh.BackColor = Color.LightGray
        tslrefresh.ForeColor = Color.Black
    End Sub

    Private Sub tslrefresh_DoubleClick(sender As Object, e As EventArgs) Handles tslrefresh.DoubleClick
        datagrid()
    End Sub

    Private Sub tslexport_MouseEnter(sender As Object, e As EventArgs) Handles tslexport.MouseEnter
        tslexport.BackColor = Color.DeepSkyBlue
        tslexport.ForeColor = Color.White
    End Sub

    Private Sub tslexport_MouseLeave(sender As Object, e As EventArgs) Handles tslexport.MouseLeave
        tslexport.BackColor = Color.LightGray
        tslexport.ForeColor = Color.Black
    End Sub

    Private Sub tslexport_Click(sender As Object, e As EventArgs) Handles tslexport.Click
        Try
           

            SaveGridToExcel()
            tslexport.Text = "EXPORT"
            dgmain.Cursor = Cursors.Default
            'exportdata5()
            tslabel1.Text = "Ready"
        Catch ex As Exception

            MsgBox("EXEC QUERY ERROR:" & vbNewLine & ex.Message, MsgBoxStyle.Critical, "EXCEPTION")
        End Try
        
    End Sub
    Private Sub tslclose_Click(sender As Object, e As EventArgs) Handles tslclose.Click
        If MsgBox("Do You Really Want To Close Matrix Form?", vbYesNo + vbQuestion) = vbYes Then
            Me.Close()
            main_form.Show()
        End If
    End Sub
    Private Sub tslclose_MouseEnter(sender As Object, e As EventArgs) Handles tslclose.MouseEnter
        tslclose.BackColor = Color.DeepSkyBlue
        tslclose.ForeColor = Color.White
    End Sub

    Private Sub tslclose_MouseLeave(sender As Object, e As EventArgs) Handles tslclose.MouseLeave
        tslclose.BackColor = Color.LightGray
        tslclose.ForeColor = Color.Black
    End Sub

   
    Private Sub StatusStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles StatusStrip1.ItemClicked

    End Sub

    Private Sub tstsearch_Click(sender As Object, e As EventArgs) Handles tstsearch.Click

    End Sub

    Private Sub tstsearch_TextChanged(sender As Object, e As EventArgs) Handles tstsearch.TextChanged
        filteredval()
    End Sub

    Private Sub txtnocid_TextChanged(sender As Object, e As EventArgs) Handles txtnocid.TextChanged

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

    End Sub

    Private Sub dgmain_KeyDown(sender As Object, e As KeyEventArgs) Handles dgmain.KeyDown
        If e.KeyCode = Keys.Delete Then
            tsldelete.PerformClick()
        End If
    End Sub

    Private Sub tscbsearchby_Click(sender As Object, e As EventArgs) Handles tscbsearchby.Click

    End Sub
End Class
